// A mail server that keeps what it is sent. It listens on a free loopback port, and its certificate is made
// for the run, so no key is kept in the repository and none is trusted by the computer.
import { createServer } from 'node:net';
import { TLSSocket, createSecureContext } from 'node:tls';
import { generate } from 'selfsigned';

/**
 * @param {object} [options]
 * @param {'tls'|'starttls'|'none'} [options.security] how TLS is offered
 * @param {string} [options.name] the name its certificate is made for
 * @param {boolean} [options.stall] accept the connection and never answer
 * @param {boolean} [options.silent] keep each message and never say so
 */
export async function startFakeSmtp({ security = 'tls', stall = false, silent = false, name = 'localhost' } = {}) {
  const pem = await generate([{ name: 'commonName', value: name }], {
    keySize: 2048,
    algorithm: 'sha256',
    extensions: [
      {
        name: 'subjectAltName',
        altNames: [{ type: 2, value: name }, ...(name === 'localhost' ? [{ type: 7, ip: '127.0.0.1' }] : [])],
      },
    ],
  });
  const secureContext = createSecureContext({ key: pem.private, cert: pem.cert });
  const messages = [];
  const sockets = new Set();

  const track = (socket) => {
    sockets.add(socket);
    socket.on('close', () => sockets.delete(socket));
    socket.on('error', () => socket.destroy());
    return socket;
  };
  const wrap = (socket) => track(new TLSSocket(socket, { isServer: true, secureContext }));

  function serve(socket, secured) {
    let buffer = '';
    let mail = { from: null, to: [] };
    let user = null;
    let data = null;
    let login = null;
    const reply = (text) => socket.write(`${text}\r\n`);
    const mayMail = secured || security === 'none';

    function command(line) {
      if (login) return login(line);
      const [verb] = line.split(/[ :]/, 1);
      const address = /<([^>]*)>/.exec(line)?.[1];
      switch (verb.toUpperCase()) {
        case 'EHLO':
        case 'HELO': {
          const offers = ['localhost'];
          if (security === 'starttls' && !secured) offers.push('STARTTLS');
          if (secured) offers.push('AUTH PLAIN LOGIN');
          return reply(offers.map((offer, i) => `250${i === offers.length - 1 ? ' ' : '-'}${offer}`).join('\r\n'));
        }
        case 'STARTTLS':
          if (security !== 'starttls' || secured) return reply('502 Not offered');
          socket.removeListener('data', receive);
          reply('220 Go ahead');
          return serve(wrap(socket), true);
        case 'AUTH':
          if (!secured) return reply('530 Use TLS');
          return authenticate(line.split(' '));
        case 'MAIL':
          if (!mayMail) return reply('530 Use TLS');
          mail = { from: address, to: [] };
          return reply('250 OK');
        case 'RCPT':
          if (!mail.from) return reply('503 No sender');
          mail.to.push(address);
          return reply('250 OK');
        case 'DATA':
          if (!mail.to.length) return reply('503 No recipient');
          data = [];
          return reply('354 End with a dot');
        case 'RSET':
          mail = { from: null, to: [] };
          return reply('250 OK');
        case 'NOOP':
          return reply('250 OK');
        case 'QUIT':
          reply('221 Bye');
          return socket.end();
        default:
          return reply('502 Not understood');
      }
    }

    function authenticate([, mechanism, initial]) {
      const decode = (text) => Buffer.from(text, 'base64').toString();
      const accept = (name) => {
        user = name;
        login = null;
        reply('235 Accepted');
      };
      if (mechanism?.toUpperCase() === 'PLAIN') {
        if (initial) return accept(decode(initial).split('\0')[1]);
        login = (line) => accept(decode(line).split('\0')[1]);
        return reply('334 ');
      }
      const password = (name) => {
        login = () => accept(name);
        reply('334 UGFzc3dvcmQ6');
      };
      if (initial) return password(decode(initial));
      login = (line) => password(decode(line));
      return reply('334 VXNlcm5hbWU6');
    }

    function receive(chunk) {
      buffer += chunk.toString('utf8');
      for (let end = buffer.indexOf('\r\n'); end >= 0; end = buffer.indexOf('\r\n')) {
        const line = buffer.slice(0, end);
        buffer = buffer.slice(end + 2);
        if (!data) command(line);
        else if (line !== '.') data.push(line.startsWith('.') ? line.slice(1) : line);
        else {
          messages.push({ ...mail, user, data: data.join('\r\n') });
          data = null;
          mail = { from: null, to: [] };
          if (!silent) reply('250 Queued');
        }
      }
    }

    socket.on('data', receive);
  }

  const server = createServer((socket) => {
    track(socket);
    if (stall) return;
    const secured = security === 'tls';
    const talking = secured ? wrap(socket) : socket;
    serve(talking, secured);
    talking.write('220 localhost ready\r\n');
  });
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));

  return {
    port: server.address().port,
    certificate: pem.cert,
    messages,
    close() {
      for (const socket of sockets) socket.destroy();
      return new Promise((resolve) => server.close(resolve));
    },
  };
}
