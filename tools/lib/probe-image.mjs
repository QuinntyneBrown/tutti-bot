// A small PNG of four colour stripes. Naming them in order shows that an agent saw the image.
import { randomInt } from 'node:crypto';
import { crc32, deflateSync } from 'node:zlib';

const COLOURS = { red: [220, 0, 0], green: [0, 160, 0], blue: [0, 0, 220], yellow: [240, 220, 0], black: [0, 0, 0], white: [255, 255, 255] };

function chunk(type, data) {
  const body = Buffer.concat([Buffer.from(type, 'ascii'), data]);
  const frame = Buffer.alloc(8);
  frame.writeUInt32BE(data.length, 0);
  frame.writeUInt32BE(crc32(body), 4);
  return Buffer.concat([frame.subarray(0, 4), body, frame.subarray(4)]);
}

export function canaryImage() {
  const names = Object.keys(COLOURS);
  const stripes = [];
  while (stripes.length < 4) stripes.push(...names.splice(randomInt(names.length), 1));
  const size = 64;
  const row = Buffer.concat([Buffer.from([0]),
    ...Array.from({ length: size }, (_, x) => Buffer.from(COLOURS[stripes[Math.floor(x / 16)]]))]);
  const header = Buffer.alloc(13);
  header.writeUInt32BE(size, 0);
  header.writeUInt32BE(size, 4);
  header.set([8, 2, 0, 0, 0], 8);
  const png = Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', header),
    chunk('IDAT', deflateSync(Buffer.concat(Array(size).fill(row)))), chunk('IEND', Buffer.alloc(0))]);
  return { png, stripes };
}

/** True when the text names the four stripes in order. */
export function namesStripes(text, stripes) {
  return new RegExp(stripes.join('[^a-z]{1,12}(then |and )?'), 'i').test(text);
}
