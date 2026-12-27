// How each CLI is called for one timed decision. "tutti" is close to Tutti's built-in profile: the owner's
// settings load and the agent writes the answer file itself. It grants file writing instead of Tutti's
// unrestricted permissions. "lean" is a direct call with customisations and tools turned off, answering on
// stdout. "profile" is a lean call that still leaves the answer in the file, as a Tutti custom profile must.
import { mkdtemp, readFile, realpath, rm, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { nonce, PROMPT, readDecision, SCHEMA } from './decision.mjs';
import { agentBin, cleanEnv, jsonLines, run } from './process.mjs';

export const AGENTS = ['claude', 'codex', 'agy'];
export const MODES = ['tutti', 'lean', 'profile'];

const SYSTEM = 'You make one decision and answer in JSON.';

function tuttiPrompt(outputFile) {
  return 'Your working directory is empty. Nobody is watching, so do not wait for input.\n'
    + `Write your final answer to the file named by the environment variable TUTTI_OUTPUT_FILE (${outputFile}). `
    + 'Write exactly one JSON value to it, and nothing else.\n\nYour answer must match this JSON Schema:\n\n'
    + `${JSON.stringify(SCHEMA)}\n\nTask:\n\n${PROMPT}`;
}

export function timingArgs(agent, mode, { cold, outputFile, schemaFile, model, effort }) {
  const head = cold ? `${nonce()}\n` : '';
  const chosen = model ? ['--model', model] : [];
  const level = effort ?? (mode === 'tutti' ? null : 'low');
  const thinking = level ? ['--effort', level] : [];
  const asked = mode === 'tutti' ? tuttiPrompt(outputFile) : PROMPT;
  const prompt = mode === 'profile'
    ? `${tuttiPrompt(outputFile)} If you have no tool that writes files, reply with only the JSON value.`
    : asked;
  if (agent === 'claude') {
    const shared = ['--model', model ?? 'sonnet', ...thinking];
    if (mode === 'profile') {
      return ['-p', prompt, ...shared, '--restricted', '--safe-mode', '--strict-mcp-config', '--disable-slash-commands',
        '--no-session-persistence', '--tools', 'Write', '--permission-mode', 'dontAsk',
        ...(head ? ['--append-system-prompt', head] : []), '--allowedTools', 'Edit(.tutti-output)'];
    }
    return mode === 'tutti'
      ? ['-p', prompt, ...shared, '--permission-mode', 'acceptEdits', '--output-format', 'stream-json', '--verbose',
        ...(head ? ['--append-system-prompt', head] : [])]
      : ['-p', prompt, ...shared, '--restricted', '--safe-mode', '--strict-mcp-config', '--tools', '',
        '--no-session-persistence', '--system-prompt', head + SYSTEM, '--json-schema', JSON.stringify(SCHEMA),
        '--output-format', 'json'];
  }
  if (agent === 'codex') {
    const shared = ['exec', '--json', '--skip-git-repo-check', ...chosen, ...thinking];
    return mode === 'tutti'
      ? [...shared, '-s', 'workspace-write', '-c', 'approval_policy="never"', '--', head + prompt]
      : [...shared, '-s', 'read-only', '-c', 'approval_policy="never"', '--ignore-user-config', '--ignore-rules',
        '--ephemeral', '--disable', 'shell_tool', '--disable', 'unified_exec', '--disable', 'plugins',
        '--disable', 'apps', ...(mode === 'lean' ? ['--output-schema', schemaFile] : []), '-o', outputFile, '--',
        head + prompt];
  }
  if (agent === 'agy') {
    if (mode === 'profile') {
      const settings = { toolPermission: 'request-review', allowNonWorkspaceAccess: false,
        permissions: { allow: [`write_file(${outputFile})`], deny: ['command(*)', 'mcp(*)', 'execute_url(*)'] } };
      return [...chosen, ...thinking, '--sandbox', '--disable-slash-commands', '--settings', JSON.stringify(settings),
        '--output-format', 'json', '--print', head + prompt];
    }
    return mode === 'tutti'
      ? [...chosen, ...thinking, '--mode', 'accept-edits', '--output-format', 'json', '--print', head + prompt]
      : [...chosen, ...thinking, '--sandbox', '--disable-slash-commands', '--json-schema', JSON.stringify(SCHEMA),
        '--output-format', 'json', '--print', head + prompt];
  }
  throw new Error(`Unknown agent: ${agent}`);
}

/** The answer and the cache use each CLI reports on stdout. */
export function readRun(agent, stdout) {
  let events = jsonLines(stdout);
  if (events.length === 0) {
    try { events = [JSON.parse(stdout)]; } catch { /* not JSON */ }
  }
  if (agent === 'codex') {
    const usage = events.findLast((event) => event.type === 'turn.completed')?.usage;
    const message = events.findLast((event) => event.item?.type === 'agent_message')?.item.text;
    const error = events.findLast((event) => event.type === 'error' || event.type === 'turn.failed');
    return { answer: message, cached: usage?.cached_input_tokens, input: usage?.input_tokens,
      error: error?.message ?? error?.error?.message };
  }
  const result = events.findLast((event) => event.type === 'result' || 'response' in event || 'structured_output' in event);
  const usage = result?.usage;
  const cached = usage?.cache_read_input_tokens ?? usage?.cache_read_tokens;
  const input = agent === 'claude' && usage
    ? usage.input_tokens + usage.cache_read_input_tokens + usage.cache_creation_input_tokens
    : usage?.input_tokens;
  const failed = result?.is_error || (result?.status && result.status !== 'SUCCESS');
  return { answer: result?.structured_output ?? result?.result ?? result?.response, cached, input,
    error: failed ? String(result.result ?? result.error ?? result.status) : undefined };
}

export async function timeOnce(agent, mode, { cold, model, effort, timeoutMs }) {
  // The real path, or a file rule for the folder does not match where the temporary folder is a link (macOS).
  const folder = await realpath(await mkdtemp(join(tmpdir(), 'tutti-bot-think-')));
  const outputFile = join(folder, '.tutti-output');
  const schemaFile = join(folder, 'schema.json');
  try {
    if (agent === 'codex' && mode === 'lean') await writeFile(schemaFile, JSON.stringify(SCHEMA));
    const done = await run(agentBin(agent), timingArgs(agent, mode, { cold, outputFile, schemaFile, model, effort }),
      { cwd: folder, env: cleanEnv({ TUTTI_OUTPUT_FILE: outputFile }), timeoutMs });
    const read = readRun(agent, done.stdout);
    const file = await readFile(outputFile, 'utf8').catch(() => null);
    // Only "lean" may answer on stdout. The other shapes must leave the answer file, as Tutti requires.
    const answer = readDecision(mode === 'lean' ? (file ?? read.answer) : file);
    const ok = done.code === 0 && answer !== null;
    const why = done.timedOut ? 'timed out' : read.error ?? (done.stderr.trim().split('\n').at(-1) || 'no valid answer');
    return { ok, seconds: done.seconds, action: answer?.action, cached: read.cached, input: read.input,
      missing: done.missing, error: ok ? undefined : String(why).slice(0, 300) };
  } finally {
    await rm(folder, { recursive: true, force: true, maxRetries: 3 });
  }
}
