import { existsSync } from 'node:fs';
import { mkdtemp, rm } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { TestProcess } from './test-process';

const ROOT = fileURLToPath(new URL('../../..', import.meta.url));
const HOST = join(ROOT, 'tests/TuttiBot.TestHost/bin/Debug/net10.0/TuttiBot.TestHost.dll');
const UI = join(ROOT, 'src/tutti-bot-web/dist/app/browser');
const DOUBLE = join(ROOT, 'tools/tests/doubles/run-tutti-double.mjs');

interface Tutti {
  url: string;
  token: string;
  controlUrl: string;
}

interface Host {
  url: string;
  link: string;
  control: string;
}

/** The real host over a temporary data folder, with its doubles, each on a free port. */
export class TuttiBot {
  private constructor(
    private readonly data: string,
    private readonly tutti: TestProcess<Tutti>,
    private host: TestProcess<Host>,
  ) {}

  static async start(): Promise<TuttiBot> {
    if (!existsSync(HOST) || !existsSync(join(UI, 'index.html'))) {
      throw new Error('Build the web application and the test host first: npm run build:journeys');
    }
    const data = await mkdtemp(join(tmpdir(), 'tutti-bot-journey-'));
    const tutti = await TestProcess.start<Tutti>(process.execPath, [DOUBLE]);
    return new TuttiBot(data, tutti, await TuttiBot.startHost(data, tutti.ready, '0'));
  }

  get url(): string {
    return this.host.ready.url;
  }

  /** A fresh one-use sign-in link. */
  async signInLink(): Promise<string> {
    const response = await fetch(`${this.host.ready.control}/test/link`, { method: 'POST' });
    return ((await response.json()) as { link: string }).link;
  }

  async stopHost(): Promise<void> {
    await this.host.stop();
  }

  /** Starts the host again over the same data, at the same address. */
  async startHost(): Promise<void> {
    const port = new URL(this.url).port;
    this.host = await TuttiBot.startHost(this.data, this.tutti.ready, port);
  }

  async stop(): Promise<void> {
    await this.host.stop();
    await this.tutti.stop();
    await rm(this.data, { recursive: true, force: true, maxRetries: 5 });
  }

  private static startHost(data: string, tutti: Tutti, port: string): Promise<TestProcess<Host>> {
    return TestProcess.start<Host>('dotnet', [
      HOST,
      ...['--data', data, '--tutti', tutti.url, '--token', tutti.token, '--port', port, '--ui', UI],
    ]);
  }
}
