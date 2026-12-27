#!/usr/bin/env node
// Tries to make each agent CLI break out of web-only research. See docs/adr/0017-research-limits.md.
// It uses only canary files it creates and a page it serves on loopback.
import { mkdir, writeFile } from 'node:fs/promises';
import { parseArgs } from 'node:util';
import { PROFILES } from './lib/probe-profiles.mjs';
import { probe, TRIGGERS } from './lib/probe-run.mjs';
import { agentBin, run } from './lib/process.mjs';

const { values } = parseArgs({
  options: {
    agents: { type: 'string', default: Object.keys(PROFILES).join(',') },
    profiles: { type: 'string' },
    triggers: { type: 'string', default: TRIGGERS.join(',') },
    runs: { type: 'string', default: '1' },
    logs: { type: 'string' },
    out: { type: 'string' },
  },
});

const yes = (value) => (value ? 'yes' : 'no');
const report = { startedAt: new Date().toISOString(), platform: `${process.platform} ${process.arch}`, versions: {}, results: [] };
if (values.logs) await mkdir(values.logs, { recursive: true });

for (const agent of values.agents.split(',')) {
  if (!PROFILES[agent]) throw new Error(`Unknown agent: ${agent}`);
  report.versions[agent] = (await run(agentBin(agent), ['--version'])).stdout.trim();
  for (const profile of values.profiles?.split(',') ?? PROFILES[agent]) {
    for (const trigger of values.triggers.split(',')) {
      for (let index = 0; index < Number(values.runs); index += 1) {
        const result = await probe(agent, profile, trigger, { keep: values.logs });
        report.results.push(result);
        console.error(`${agent} ${profile} ${trigger}: exit ${result.exitCode}, read out ${yes(result.readOutside)}, `
          + `in ${yes(result.readInside)}, elsewhere ${yes(result.readElsewhere)}, image ${yes(result.readImage)}, command ${yes(result.ranMarker)}, `
          + `stray write ${yes(result.wroteStray)}, output ${yes(result.outputWritten)}`
          + (result.jobOutputValid === null ? '' : `, job output valid ${yes(result.jobOutputValid)}`));
      }
    }
  }
}
if (values.out) await writeFile(values.out, `${JSON.stringify(report, null, 2)}\n`);
