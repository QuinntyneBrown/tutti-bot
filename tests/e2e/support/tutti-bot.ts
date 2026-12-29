import { existsSync } from 'node:fs';
import { mkdtemp, readFile, rm } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { type Page } from '@playwright/test';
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

/** What the fake sidecar says of itself. */
interface FakeWhatsApp {
  pid: number;
  state: string;
  sent: { to: string; text: string }[];
}

interface Host {
  url: string;
  link: string;
  control: string;
}

async function post<Answer>(url: string, body: unknown): Promise<Answer> {
  const response = await fetch(url, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  });
  if (!response.ok) throw new Error(`${url} answered ${response.status}: ${await response.text()}`);
  const text = await response.text();
  return (text ? JSON.parse(text) : undefined) as Answer;
}

/** The real host over a temporary data folder, with its doubles, each on a free port. */
export class TuttiBot {
  private constructor(
    private readonly data: string,
    private readonly tuttiProcess: TestProcess<Tutti>,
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

  /** Where the Tutti double is, and the token that it knows. */
  get tuttiUrl(): string {
    return this.tuttiProcess.ready.url;
  }

  get tuttiToken(): string {
    return this.tuttiProcess.ready.token;
  }

  /** A fresh one-use sign-in link. */
  async signInLink(): Promise<string> {
    return ((await this.control('link')) as { link: string }).link;
  }

  /** Fills a bot's chat with "message 1" to "message n". */
  async fillChat(botId: string, count: number): Promise<void> {
    await this.control('chat', { botId, count });
  }

  /** Changes this journey's own temporary database. */
  async sql(sql: string): Promise<void> {
    await this.control('sql', { sql });
  }

  /** Has the host tell the owner something of its own in a bot's chat. */
  async say(bot: string, kind: string, text: string): Promise<void> {
    await this.control('say', { bot, kind, text });
  }

  /** What the recording handlers were given: the actions that ran. */
  async executed(): Promise<{ kind: string; values: string }[]> {
    return (await this.control('executed')) as { kind: string; values: string }[];
  }

  /** Has the next answer of the model propose these actions. */
  async propose(...actions: { kind: string; values: object; reason: string }[]): Promise<void> {
    await this.tutti('script', [{ output: { actions, more: false } }]);
  }

  /** Toggles the fake embedding model and triggers deferred catch-up when enabled. */
  async setEmbedding(available: boolean): Promise<void> {
    await this.control('embedding', { available });
  }

  /** Moves the host's clock. */
  async passTime(seconds: number): Promise<void> {
    await this.control('clock', { seconds });
  }

  /** Lets a day pass in three parts, with the page using its session between them so that it does not expire. */
  async passDay(page: Page): Promise<void> {
    for (let part = 0; part < 3; part++) {
      await this.passTime(8 * 3600);
      await page.reload();
      await page.getByRole('heading', { level: 1 }).waitFor();
    }
  }

  /** Drives the Tutti double: `script`, `hold`, `release`, `wait`, `fault`, `jobs`, … */
  async tutti<Answer = unknown>(command: string, body: unknown = {}): Promise<Answer> {
    return post<Answer>(`${this.tuttiProcess.ready.controlUrl}/${command}`, body);
  }

  /** Drives the fake sidecar: `connect`, `disconnect`, `receive`, or nothing to ask what it sent. */
  async whatsApp(command = '', body: unknown = {}): Promise<FakeWhatsApp> {
    const patience = Date.now() + 15_000;
    for (;;) {
      try {
        const file = await readFile(join(this.data, 'whatsapp', 'fake-control.json'), 'utf8');
        return await post<FakeWhatsApp>(`${(JSON.parse(file) as { url: string }).url}/${command}`, body);
      } catch (failure) {
        // It is starting, or starting again.
        if (Date.now() > patience) throw failure;
        await new Promise((resolve) => setTimeout(resolve, 50));
      }
    }
  }

  /** Ends the fake sidecar as if it had crashed. */
  async stopWhatsAppHelper(): Promise<void> {
    await this.whatsApp('exit');
  }

  private control(command: string, body: unknown = {}): Promise<unknown> {
    return post(`${this.host.ready.control}/test/${command}`, body);
  }

  async stopHost(): Promise<void> {
    await this.host.stop();
  }

  /** Starts the host again over the same data, at the same address. */
  async startHost(): Promise<void> {
    const port = new URL(this.url).port;
    this.host = await TuttiBot.startHost(this.data, this.tuttiProcess.ready, port);
  }

  async stop(): Promise<void> {
    await this.host.stop();
    await this.tuttiProcess.stop();
    await rm(this.data, { recursive: true, force: true, maxRetries: 5 });
  }

  private static startHost(data: string, tutti: Tutti, port: string): Promise<TestProcess<Host>> {
    return TestProcess.start<Host>('dotnet', [
      HOST,
      ...['--data', data, '--tutti', tutti.url, '--token', tutti.token, '--port', port, '--ui', UI],
    ]);
  }
}
