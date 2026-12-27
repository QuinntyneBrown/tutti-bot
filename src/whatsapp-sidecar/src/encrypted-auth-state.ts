import { createCipheriv, createDecipheriv, createHash, randomBytes } from 'node:crypto';
import { mkdir, readFile, readdir, rename, rm, writeFile } from 'node:fs/promises';
import { join } from 'node:path';

const IV = 12;
const TAG = 16;

/**
 * Baileys' sign-in state at rest: one AES-256-GCM file for each record, named by a digest so that the names
 * carry no phone number. The record's name is authenticated, so files cannot be swapped.
 */
export class EncryptedAuthState {
  private changes: Promise<unknown> = Promise.resolve();

  constructor(
    private readonly folder: string,
    private readonly key: Buffer,
  ) {
    if (key.length !== 32) throw new Error('The state key must be 32 bytes.');
  }

  async read(name: string): Promise<Buffer | null> {
    let stored: Buffer;
    try {
      stored = await readFile(this.path(name));
    } catch (error) {
      if ((error as NodeJS.ErrnoException).code === 'ENOENT') return null;
      throw error;
    }
    const decipher = createDecipheriv('aes-256-gcm', this.key, stored.subarray(0, IV));
    decipher.setAAD(Buffer.from(name));
    decipher.setAuthTag(stored.subarray(IV, IV + TAG));
    return Buffer.concat([decipher.update(stored.subarray(IV + TAG)), decipher.final()]);
  }

  write(name: string, data: Buffer): Promise<void> {
    return this.change(() => this.seal(name, data));
  }

  remove(name: string): Promise<void> {
    return this.change(() => rm(this.path(name), { force: true }));
  }

  /** Removes every record, and nothing else from the folder. */
  clear(): Promise<void> {
    return this.change(async () => {
      const names = await readdir(this.folder).catch(() => []);
      const records = names.filter((name) => /^[\w-]{43}(\.[0-9a-f]{8}\.tmp)?$/.test(name));
      await Promise.all(records.map((name) => rm(join(this.folder, name), { force: true })));
    });
  }

  /** Resolves when every change asked for so far has been made. */
  async settled(): Promise<void> {
    await this.changes;
  }

  /** Changes run one at a time in the order asked, so that a late save never follows a clear. */
  private change(make: () => Promise<void>): Promise<void> {
    const made = this.changes.then(make);
    this.changes = made.catch(() => {});
    return made;
  }

  private async seal(name: string, data: Buffer): Promise<void> {
    const iv = randomBytes(IV);
    const cipher = createCipheriv('aes-256-gcm', this.key, iv);
    cipher.setAAD(Buffer.from(name));
    const sealed = Buffer.concat([cipher.update(data), cipher.final()]);
    await mkdir(this.folder, { recursive: true, mode: 0o700 });
    const temporary = `${this.path(name)}.${randomBytes(4).toString('hex')}.tmp`;
    await writeFile(temporary, Buffer.concat([iv, cipher.getAuthTag(), sealed]), { mode: 0o600 });
    await rename(temporary, this.path(name));
  }

  private path(name: string): string {
    return join(this.folder, createHash('sha256').update(name).digest('base64url'));
  }
}
