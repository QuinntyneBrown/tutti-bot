// A second loopback address through which a test in another process drives the double. It is not part of
// Tutti's API, and the API address serves none of it.
import http from 'node:http';

export async function startControl(double) {
  const routes = {
    script: (answers) => double.script(answers),
    hold: ({ title }) => double.hold(title),
    release: () => double.release(),
    fault: (fault) => double.fault(fault),
    wait: (waiting) => double.wait(waiting?.reason ? waiting : null),
    advance: ({ seconds }) => double.advance(seconds),
    stop: () => double.stop(),
    start: () => double.start(),
    jobs: () => [...double.jobs.values()].map(({ id, draft, status, cancelled }) => ({ id, draft, status, cancelled })),
    requests: () => double.requests,
    streams: () => double.streams(),
    say: ({ id, line }) => double.say(id, line),
    permissions: (flags) => double.setPermissions(flags),
    seedExternal: (items) => double.seedExternal(items),
    undocumented: () => double.undocumented(),
  };
  const server = http.createServer(async (request, response) => {
    let text = '';
    for await (const chunk of request) text += chunk;
    const route = routes[request.url.slice(1)];
    response.writeHead(route ? 200 : 404, { 'Content-Type': 'application/json' });
    response.end(JSON.stringify((route ? route(text ? JSON.parse(text) : {}) : null) ?? {}));
  });
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));
  return {
    url: `http://127.0.0.1:${server.address().port}`,
    close: () => new Promise((resolve) => { server.closeAllConnections(); server.close(resolve); }),
  };
}
