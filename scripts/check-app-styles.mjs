// Fails an application style that declares a colour, font or type size: those come from the design
// system (docs/detailed-designs/web/application-shell). The application states layout only.
import { readFileSync, readdirSync } from 'node:fs';
import { join, relative } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const APP = fileURLToPath(new URL('../src/tutti-bot-web/projects/app/src', import.meta.url));

const FORBIDDEN = [
  // A property that sets a colour or type, at the start of a declaration.
  /(?<=^|[{;\s])(color|fill|stroke|box-shadow|letter-spacing|line-height|font(-[a-z]+)?|background(-color)?|[a-z-]*(border|outline)[a-z-]*-color|border(-(block|inline)(-(start|end))?)?|outline)\s*:/g,
  // A colour written out, in any property.
  /#[0-9a-fA-F]{3,8}\b|\b(rgb|hsl|oklch)a?\(/g,
  /\sstyle\s*=|\[style[.\]]/g,
];

export function findViolations(root = APP) {
  return readdirSync(root, { recursive: true })
    .filter((name) => name.endsWith('.scss') || (name.endsWith('.html') && !name.endsWith('index.html')))
    .flatMap((name) => {
      const patterns = name.endsWith('.scss') ? FORBIDDEN.slice(0, 2) : FORBIDDEN.slice(2);
      return readFileSync(join(root, name), 'utf8')
        .split('\n')
        .flatMap((line, index) =>
          patterns.some((pattern) => new RegExp(pattern.source).test(line))
            ? [`${relative(root, join(root, name))}:${index + 1}: ${line.trim()}`]
            : [],
        );
    });
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) {
  const violations = findViolations();
  if (violations.length) {
    console.error(`Application styles may state layout only:\n${violations.join('\n')}`);
    process.exit(1);
  }
  console.log('Application styles state layout only.');
}
