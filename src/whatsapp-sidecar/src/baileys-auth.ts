import { BufferJSON, initAuthCreds, proto, type AuthenticationState, type SignalDataTypeMap } from 'baileys';
import type { EncryptedAuthState } from './encrypted-auth-state.js';

/** Baileys' view of the encrypted state: its credentials and its typed key records. */
export async function baileysAuth(store: EncryptedAuthState): Promise<{
  state: AuthenticationState;
  saveCreds: () => Promise<void>;
}> {
  const read = async (name: string) => {
    const data = await store.read(name);
    return data ? JSON.parse(data.toString(), BufferJSON.reviver) : null;
  };
  const write = (name: string, value: unknown) =>
    store.write(name, Buffer.from(JSON.stringify(value, BufferJSON.replacer)));
  const creds = (await read('creds')) ?? initAuthCreds();

  return {
    state: {
      creds,
      keys: {
        async get<T extends keyof SignalDataTypeMap>(type: T, ids: string[]) {
          const found: { [id: string]: SignalDataTypeMap[T] } = {};
          for (const id of ids) {
            let value = await read(`${type}-${id}`);
            if (value && type === 'app-state-sync-key') value = proto.Message.AppStateSyncKeyData.fromObject(value);
            if (value) found[id] = value;
          }
          return found;
        },
        async set(data) {
          for (const [type, records] of Object.entries(data)) {
            for (const [id, value] of Object.entries(records ?? {})) {
              await (value ? write(`${type}-${id}`, value) : store.remove(`${type}-${id}`));
            }
          }
        },
      },
    },
    saveCreds: () => write('creds', creds),
  };
}
