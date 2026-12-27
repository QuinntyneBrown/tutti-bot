import { EncryptedAuthState } from './encrypted-auth-state.js';
import { runSidecar } from './run-sidecar.js';
import { WhatsAppSocket } from './whats-app-socket.js';

try {
  await runSidecar(
    process.stdin,
    process.stdout,
    (start) => new WhatsAppSocket(new EncryptedAuthState(start.stateDir, Buffer.from(start.stateKey, 'base64'))),
  );
  process.exit(0);
} catch (error) {
  console.error(error instanceof Error ? error.message : 'The sidecar failed.');
  process.exit(1);
}
