// The job event stream: status events with ids, resume by Last-Event-ID, reset, end and keepalives.
import { ENDED } from './job-book.mjs';

const MAX_STREAMS = 20;

export function eventStreams(book) {
  let open = 0;
  return function stream(request, response, job) {
    if (open >= MAX_STREAMS) return false;
    open += 1;
    response.writeHead(200, { 'Content-Type': 'text/event-stream', 'Cache-Control': 'no-store' });
    response.write('retry: 2000\n\n');
    const write = ({ id, data }) => {
      response.write(`id: ${id}\nevent: status\ndata: ${JSON.stringify(data)}\n\n`);
      if (ENDED.includes(data.status)) response.end(`id: ${id}\nevent: end\ndata: {}\n\n`);
    };
    book.progress(job);
    const last = request.headers['last-event-id'] ?? new URL(request.url, 'http://x').searchParams.get('lastEventId');
    const from = last ? job.events.findIndex((event) => event.id === last) : -1;
    if (last && from < 0) response.write('event: reset\ndata: {}\n\n');
    job.listeners.add(write);
    const keepalive = setInterval(() => response.write(': keepalive\n\n'), 20_000).unref();
    response.on('close', () => {
      open -= 1;
      clearInterval(keepalive);
      job.listeners.delete(write);
    });
    for (const event of job.events.slice(from + 1)) write(event);
    if (ENDED.includes(job.status) && !response.writableEnded) response.end('event: end\ndata: {}\n\n');
    return true;
  };
}
