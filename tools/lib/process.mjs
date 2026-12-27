// Starts one CLI without a shell and records what it printed and how long it took.
import { spawn } from 'node:child_process';

// Variables a surrounding agent session or Tutti job sets. A child CLI must not inherit them.
const SESSION_VARIABLE = /^(CLAUDECODE|CLAUDE_EFFORT|CLAUDE_PID|CLAUDE_CODE_(?!OAUTH_TOKEN)|TUTTI_)/;

export function cleanEnv(extra = {}, source = process.env) {
  const env = Object.fromEntries(Object.entries(source).filter(([name]) => !SESSION_VARIABLE.test(name)));
  return { ...env, ...extra };
}

/** The executable for an agent: TUTTI_AGENT_<NAME>_BIN, as Tutti reads it, or the name on PATH. */
export function agentBin(name, env = process.env) {
  return env[`TUTTI_AGENT_${name.toUpperCase()}_BIN`] || name;
}

export function run(bin, args, { cwd, env = cleanEnv(), timeoutMs = 180_000 } = {}) {
  const script = bin.endsWith('.mjs');
  const started = process.hrtime.bigint();
  const elapsed = () => Number(process.hrtime.bigint() - started) / 1e9;
  return new Promise((resolve) => {
    let stdout = '';
    let stderr = '';
    let timedOut = false;
    const detached = process.platform !== 'win32';
    const child = spawn(script ? process.execPath : bin, script ? [bin, ...args] : args, {
      cwd, env, detached, stdio: ['ignore', 'pipe', 'pipe'],
    });
    const kill = () => {
      try {
        if (detached) process.kill(-child.pid, 'SIGKILL');
        else child.kill('SIGKILL');
      } catch { /* it has already ended */ }
    };
    const timer = setTimeout(() => { timedOut = true; kill(); }, timeoutMs);
    child.stdout.setEncoding('utf8').on('data', (text) => { stdout += text; });
    child.stderr.setEncoding('utf8').on('data', (text) => { stderr += text; });
    child.on('error', (error) => {
      clearTimeout(timer);
      resolve({ code: null, stdout, stderr: error.message, seconds: elapsed(), timedOut, missing: error.code === 'ENOENT' });
    });
    child.on('close', (code) => {
      clearTimeout(timer);
      resolve({ code, stdout, stderr, seconds: elapsed(), timedOut, missing: false });
    });
  });
}

/** Every line of the text that is a JSON value. */
export function jsonLines(text) {
  return text.split('\n').flatMap((line) => {
    try { return [JSON.parse(line)]; } catch { return []; }
  });
}
