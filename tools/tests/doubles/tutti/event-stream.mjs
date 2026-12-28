// The event streams: statuses and lines with ids, resume by Last-Event-ID, reset, end and keepalives.
import { ENDED } from './job-views.mjs';

const MAX_STREAMS = 20;

export function eventStreams(book) {
  let open = 0;
  let most = 0;

  /** Starts a stream, or answers false when the token has 20 open. */
  function begin(response) {
    if (open >= MAX_STREAMS) return false;
    open += 1;
    most = Math.max(most, open);
    response.writeHead(200, { 'Content-Type': 'text/event-stream', 'Cache-Control': 'no-store' });
    const keepalive = setInterval(() => response.write(': keepalive\n\n'), 20_000).unref();
    response.on('close', () => {
      open -= 1;
      clearInterval(keepalive);
    });
    return true;
  }

  return {
    /** How many streams are open, and the most that were at once. */
    count: () => ({ open, most }),

    events(request, response, job) {
      if (!begin(response)) return false;
      response.write('retry: 2000\n\n');
      const query = new URL(request.url, 'http://x').searchParams;
      const write = ({ id, type, data }) => {
        if (type !== 'status' && query.get('include') === 'status') return;
        response.write(`id: ${id}\nevent: ${type}\ndata: ${JSON.stringify(data)}\n\n`);
        if (ENDED.includes(data.status)) response.end(`id: ${id}\nevent: end\ndata: {}\n\n`);
      };
      book.progress(job);
      const last = request.headers['last-event-id'] ?? query.get('lastEventId');
      const from = last ? job.events.findIndex((event) => event.id === last) : -1;
      if (last && from < 0) response.write('event: reset\ndata: {}\n\n');
      job.listeners.add(write);
      response.on('close', () => job.listeners.delete(write));
      for (const event of job.events.slice(from + 1)) write(event);
      if (ENDED.includes(job.status) && !response.writableEnded) response.end('event: end\ndata: {}\n\n');
      return true;
    },

    output(response, job) {
      if (!begin(response)) return false;
      book.progress(job);
      const say = (type, data) => response.write(`event: ${type}\ndata: ${JSON.stringify(data)}\n\n`);
      say('snapshot', { lines: book.lines(job) });
      const write = ({ type, data }) => {
        if (type === 'output') say('output', { lines: [{ at: data.at, text: data.line }] });
        if (ENDED.includes(data.status)) response.end('event: end\ndata: {}\n\n');
      };
      if (ENDED.includes(job.status)) response.end('event: end\ndata: {}\n\n');
      job.listeners.add(write);
      response.on('close', () => job.listeners.delete(write));
      return true;
    },
  };
}
