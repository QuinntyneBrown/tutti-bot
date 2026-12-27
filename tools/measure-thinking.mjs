#!/usr/bin/env node
// Times one short bot decision with fixed JSON output. See docs/adr/0004-thinking-through-tutti-jobs.md.
import { writeFile } from 'node:fs/promises';
import { parseArgs } from 'node:util';
import { AGENTS, MODES, timeOnce } from './lib/cli-timing.mjs';
import { agentBin, run } from './lib/process.mjs';
import { seconds, summarise } from './lib/stats.mjs';
import { timeJob, tuttiAddress, tuttiClient } from './lib/tutti-timing.mjs';

const HELP = `Usage:
  node tools/measure-thinking.mjs            time the decision as a Tutti job (needs TUTTI_TOKEN)
  node tools/measure-thinking.mjs --cli      time each agent CLI directly (no token needed)

Options:
  --agents claude,codex,agy   which agents (default: all three). Through Tutti, also the name of a
                              custom profile, such as tutti-bot-think
  --runs 5                    timed runs in each of the cold and warm series
  --mode tutti,lean,profile   CLI shapes to time with --cli (default: all)
  --model agent=name          model for one agent with --cli; repeat for more
  --effort agent=level        reasoning effort for one agent with --cli; repeat for more
  --timeout 180               seconds before one run is given up
  --out results.json          also save every run as JSON

Every call uses the signed-in account's quota.`;

const NO_TOKEN = `TUTTI_TOKEN is not set, so the queue time of a Tutti job can't be measured.

Missing: a client token for your Tutti.
  1. In Tutti, open Clients & network, select New client, and create a token.
  2. Run:  TUTTI_TOKEN=<token> node tools/measure-thinking.mjs
  Set TUTTI_URL if Tutti is not at https://tutti.local. If Node does not trust Tutti's certificate,
  set NODE_EXTRA_CA_CERTS to the certificate authority file you downloaded from Tutti.

This submits real jobs to that Tutti. To time the CLIs alone, without a token, add --cli.`;

const pairs = (values = []) => Object.fromEntries(values.map((value) => value.split('=')));
const list = (value, allowed, name) => {
  const items = value.split(',');
  const unknown = items.find((item) => !allowed.includes(item));
  if (unknown !== undefined) throw new Error(`Unknown ${name}: ${unknown}`);
  return items;
};

async function series(label, count, once) {
  const results = [];
  for (let index = 0; index < count; index += 1) {
    const result = await once();
    results.push(result);
    console.error(`  ${label} ${index + 1}/${count}: ${result.ok ? `${seconds(result.seconds)} s` : result.error}`);
    if (result.stop || result.missing) break;
  }
  return results;
}

async function main() {
  const { values } = parseArgs({
    options: {
      cli: { type: 'boolean' }, help: { type: 'boolean' },
      agents: { type: 'string', default: AGENTS.join(',') },
      runs: { type: 'string', default: '5' },
      mode: { type: 'string', default: MODES.join(',') },
      model: { type: 'string', multiple: true },
      effort: { type: 'string', multiple: true },
      timeout: { type: 'string', default: '180' },
      out: { type: 'string' },
    },
  });
  if (values.help) return console.log(HELP);

  // Through Tutti an agent is any profile name, as it appears in the capability agent:<name>.
  const agents = values.cli
    ? list(values.agents, AGENTS, 'agent')
    : values.agents.split(',');
  const badName = agents.find((agent) => !/^[a-z0-9._-]{1,58}$/.test(agent));
  if (badName !== undefined) throw new Error(`Not an agent profile name: ${badName}`);
  const runs = Number(values.runs);
  const timeoutMs = Number(values.timeout) * 1000;
  if (!Number.isInteger(runs) || runs < 1) throw new Error('--runs must be a whole number of 1 or more.');
  if (!(timeoutMs > 0)) throw new Error('--timeout must be a number of seconds above 0.');

  let api;
  if (!values.cli) {
    const token = process.env.TUTTI_TOKEN;
    if (!token) {
      console.error(NO_TOKEN);
      process.exitCode = 2;
      return;
    }
    api = tuttiClient(tuttiAddress(process.env.TUTTI_URL), token);
    await api('/api/client');
  }

  const models = pairs(values.model);
  const efforts = pairs(values.effort);
  const modes = values.cli ? list(values.mode, MODES, 'mode') : ['job'];
  const report = { startedAt: new Date().toISOString(), platform: `${process.platform} ${process.arch}`, series: [] };

  for (const agent of agents) {
    const version = values.cli ? (await run(agentBin(agent), ['--version'])).stdout.trim() : undefined;
    let unavailable;
    for (const mode of modes) {
      const once = (cold) => (values.cli
        ? timeOnce(agent, mode, { cold, model: models[agent], effort: efforts[agent], timeoutMs })
        : timeJob(api, agent, { cold, timeoutMs }));
      for (const temperature of ['cold', 'warm']) {
        if (unavailable) break;
        console.error(`${agent} ${mode} ${temperature}`);
        // A first identical call, not counted, fills the provider's cache for the warm series.
        const prime = temperature === 'warm' ? await once(false) : null;
        const results = prime && !prime.ok ? [prime] : await series(temperature, runs, () => once(temperature === 'cold'));
        if (results.every((result) => !result.ok)) unavailable = results.at(-1).error;
        report.series.push({ agent, mode, temperature, version, model: models[agent], effort: efforts[agent], results });
      }
    }
  }

  console.log('| Agent | Mode | Start | Runs | Median s | Worst s | Median queue s | Failed |');
  console.log('| --- | --- | --- | --- | --- | --- | --- | --- |');
  for (const item of report.series) {
    const good = item.results.filter((result) => result.ok);
    const total = summarise(good.map((result) => result.seconds));
    const queue = summarise(good.flatMap((result) => (result.queue === null || result.queue === undefined ? [] : [result.queue])));
    console.log(`| ${item.agent} | ${item.mode} | ${item.temperature} | ${total.runs} | ${seconds(total.median)} `
      + `| ${seconds(total.worst)} | ${seconds(queue.median)} | ${item.results.length - good.length} |`);
  }
  if (values.out) await writeFile(values.out, `${JSON.stringify(report, null, 2)}\n`);
  if (report.series.some((item) => item.results.some((result) => !result.ok))) process.exitCode = 1;
}

main().catch((error) => {
  console.error(error.cause?.message ? `${error.message}: ${error.cause.message}` : error.message);
  process.exitCode = 1;
});
