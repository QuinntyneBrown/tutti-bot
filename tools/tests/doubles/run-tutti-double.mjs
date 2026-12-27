// Runs the Tutti double as its own process: one JSON line with its addresses, until standard input closes.
import { startTuttiDouble } from './tutti-double.mjs';

const tutti = await startTuttiDouble({ control: true, token: process.env.TUTTI_TEST_TOKEN });
console.log(JSON.stringify({ url: tutti.url, controlUrl: tutti.controlUrl, token: tutti.token }));
process.stdin.on('data', () => {});
process.stdin.on('end', () => tutti.close());
