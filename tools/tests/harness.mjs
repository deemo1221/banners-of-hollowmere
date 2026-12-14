// Shared helpers for the headless tests in tools/tests. Run them all with: node --test tools/tests/*.test.mjs
// Needs Playwright with Chromium (npm i -g playwright && npx playwright install chromium; set NODE_PATH to the global node_modules).
import { createRequire } from 'module';
import fs from 'fs';
import os from 'os';
import path from 'path';
import { execFileSync } from 'child_process';

/* require() honours NODE_PATH, so a global Playwright install works too */
const { chromium } = createRequire(import.meta.url)('playwright');

export const ROOT = path.resolve(path.dirname(new URL(import.meta.url).pathname), '../..');

/* Copies a game file with a test hook (window.__ev runs code inside the game script), like tools/sim/prep.py. */
export function prep(src, name) {
  let s = typeof src === 'string' && src.includes('<script') ? src : fs.readFileSync(src, 'utf8');
  const e = s.lastIndexOf('</script>'), b = s.lastIndexOf('}', e);
  s = s.slice(0, b) + '\nwindow.__ev=c=>eval(c);\n' + s.slice(b);
  const out = path.join(os.tmpdir(), `hm-test-${process.pid}-${name}.html`);
  fs.writeFileSync(out, s);
  return out;
}

/* The game as it is on a git ref (default: origin/main, else main), for before/after benchmarks. Null if git can't give it. */
export function gameAtRef(ref) {
  for (const r of ref ? [ref] : ['origin/main', 'main']) {
    try { return execFileSync('git', ['-C', ROOT, 'show', `${r}:index.html`], { maxBuffer: 64 << 20 }).toString(); } catch (_) {}
  }
  return null;
}

let browser = null;
export async function launch() { browser = browser || await chromium.launch(); return browser; }
export async function closeAll() { if (browser) await browser.close(); browser = null; }

/* Opens a prepared game file with the frame loop stopped and Math.random seeded, so every run plays out the same. */
export async function open(file, { seed = 12345, dpr = 1, width = 1400, height = 860 } = {}) {
  const b = await launch();
  const page = await b.newPage({ viewport: { width, height }, deviceScaleFactor: dpr });
  await page.addInitScript((seed) => {
    window.requestAnimationFrame = () => 0;
    let s = seed; Math.random = () => { s = (s * 1103515245 + 12345) & 0x7fffffff; return s / 0x7fffffff; };
    window.__seed = n => { s = n; };
  }, seed);
  const errors = []; page.on('pageerror', e => errors.push(String(e)));
  await page.goto('file://' + file);
  await page.waitForFunction(() => typeof window.__ev === 'function');
  await page.waitForTimeout(300);
  page.errors = errors;
  /* runs code inside the game script and returns its value */
  page.game = (code, arg) => page.evaluate(([c, a]) => window.__ev(`(()=>{const ARG=${JSON.stringify(a ?? null)};${c}})()`), [code, arg]);
  return page;
}
