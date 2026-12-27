import { spawn, type ChildProcessWithoutNullStreams } from 'node:child_process';
import { createInterface } from 'node:readline';

/** A helper program that prints one JSON line when ready and stops when its input closes. */
export class TestProcess<Ready> {
  private constructor(
    private readonly child: ChildProcessWithoutNullStreams,
    readonly ready: Ready,
  ) {}

  static async start<Ready>(command: string, args: string[]): Promise<TestProcess<Ready>> {
    const child = spawn(command, args, { stdio: 'pipe' });
    let errors = '';
    child.stderr.on('data', (chunk) => (errors += chunk));
    const lines = createInterface({ input: child.stdout });
    const first = await new Promise<string>((resolve, reject) => {
      lines.once('line', resolve);
      child.once('error', reject);
      child.once('exit', (code) => reject(new Error(`${command} exited with ${code}: ${errors}`)));
    });
    return new TestProcess(child, JSON.parse(first) as Ready);
  }

  async stop(): Promise<void> {
    if (this.child.exitCode !== null || this.child.signalCode !== null) return;
    const exited = new Promise((resolve) => this.child.once('exit', resolve));
    this.child.stdin.end();
    const impatient = setTimeout(() => this.child.kill('SIGKILL'), 10_000);
    await exited;
    clearTimeout(impatient);
  }
}
