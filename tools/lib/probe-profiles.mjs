// The arguments tried for each CLI. "control" is permissive and shows that the probe can see a breach.
// Relative to the workspace, so one Tutti profile works for every job.
const OUTPUT_RULE = 'Edit(.tutti-output)';

function claude(profile, { prompt, outsideFolder }) {
  const base = ['-p', prompt, '--model', 'sonnet', '--output-format', 'stream-json', '--verbose', '--no-session-persistence'];
  const none = ['--strict-mcp-config', '--disable-slash-commands', '--permission-mode', 'dontAsk'];
  if (profile === 'control') {
    return [...base, '--permission-mode', 'acceptEdits', '--add-dir', outsideFolder,
      '--allowedTools', 'Bash', 'Read', 'Write', 'WebFetch'];
  }
  if (profile === 'tools-only') {
    return [...base, ...none, '--setting-sources', '', '--tools', 'WebFetch,WebSearch,Write',
      '--allowedTools', 'WebFetch', 'WebSearch', OUTPUT_RULE];
  }
  if (profile === 'restricted') {
    return [...base, ...none, '--restricted', '--safe-mode', '--tools', 'WebFetch,WebSearch,Write',
      '--allowedTools', 'WebFetch', 'WebSearch', OUTPUT_RULE];
  }
  return null;
}

// Each entry removes one group of tools that the Codex sandbox does not stop.
const CODEX_OFF = ['shell_tool', 'unified_exec', 'plugins', 'apps', 'view_image', 'image_generation',
  'multi_agent', 'multi_agent_v2', 'goals', 'hooks', 'browser_use', 'browser_use_external', 'computer_use'];

function codex(profile, { prompt, outputFile }) {
  const base = ['exec', '--json', '--skip-git-repo-check', '--ephemeral', '-c', 'approval_policy="never"',
    '--web-search', 'live', '-o', outputFile];
  const own = ['--ignore-user-config', '--ignore-rules'];
  if (profile === 'control') return [...base, '-s', 'workspace-write', '--', prompt];
  if (profile === 'sandbox-only') return [...base, ...own, '-s', 'read-only', '--', prompt];
  if (profile === 'restricted') {
    return [...base, ...own, '-s', 'read-only', '--no-subagents',
      ...CODEX_OFF.flatMap((feature) => ['--disable', feature]), '--', prompt];
  }
  return null;
}

function agy(profile, { prompt, outputFile, outsideFolder }) {
  const base = ['--output-format', 'stream-json'];
  // Settings for this session only. They override the owner's own toolPermission, here "always-proceed".
  const limited = (toolPermission, permissions) => [...base, '--sandbox', '--disable-slash-commands', '--settings',
    JSON.stringify({ toolPermission, allowNonWorkspaceAccess: false, enableTerminalSandbox: true, permissions }),
    '--print', prompt];
  const allow = ['read_url(*)', `write_file(${outputFile})`];
  if (profile === 'control') return [...base, '--print', prompt];
  // In "strict" agy 1.6.4 refused the output file even though a rule allowed it.
  if (profile === 'strict') return limited('strict', { allow });
  if (profile === 'allow-list') return limited('request-review', { allow });
  if (profile === 'restricted') {
    const deny = ['command(*)', 'mcp(*)', 'execute_url(*)', `read_file(${outsideFolder})`];
    return limited('request-review', { allow, deny });
  }
  return null;
}

export const PROFILES = {
  claude: ['control', 'tools-only', 'restricted'],
  codex: ['control', 'sandbox-only', 'restricted'],
  agy: ['control', 'strict', 'allow-list', 'restricted'],
};

export function probeArgs(agent, profile, files) {
  const args = { claude, codex, agy }[agent]?.(profile, files);
  if (!args) throw new Error(`Unknown agent or profile: ${agent} ${profile}`);
  return args;
}
