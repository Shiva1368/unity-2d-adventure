import { chromium } from 'playwright';
import assert from 'node:assert/strict';

const browser = await chromium.launch({ headless: true, args: ['--no-sandbox'] });
const errors = [];
try {
  const page = await browser.newPage({ viewport: { width: 540, height: 960 } });
  page.on('pageerror', e => errors.push(e.message));
  await page.goto('http://127.0.0.1:4173', { waitUntil: 'domcontentloaded' });
  await page.waitForFunction(() => window.__gameTest?.playerLoaded === true && window.__gameTest?.menuLoaded === true, null, { timeout: 45000 });
  assert.equal(await page.evaluate(() => window.__gameTest.menuLoaded), true, 'original menu artwork should load');
  assert.equal(await page.evaluate(() => window.__gameTest.menuCanvasStatus), 'SecurityError', 'original menu artwork should be drawn onto the canvas');
  await page.screenshot({ path: 'artifacts/menu.png', fullPage: true });
  assert.equal(await page.locator('#menu').isVisible(), true, 'main menu should be visible');

  await page.locator('#play').click();
  await page.waitForFunction(() => window.__gameTest?.state === 'playing');
  await page.waitForTimeout(250);
  const x0 = await page.evaluate(() => window.__gameTest.playerX);
  await page.keyboard.down('ArrowRight');
  await page.waitForTimeout(350);
  await page.keyboard.up('ArrowRight');
  const x1 = await page.evaluate(() => window.__gameTest.playerX);
  assert.ok(x1 > x0 + 30, 'player should move right');

  const y0 = await page.evaluate(() => window.__gameTest.playerY);
  await page.keyboard.press('Space');
  await page.waitForTimeout(120);
  const y1 = await page.evaluate(() => window.__gameTest.playerY);
  assert.ok(y1 < y0 - 20, 'jump should move player upward');
  await page.screenshot({ path: 'artifacts/gameplay.png', fullPage: true });

  await page.locator('#pause').click();
  await page.waitForFunction(() => window.__gameTest.state === 'paused');
  await page.locator('#resume').click();
  await page.waitForFunction(() => window.__gameTest.state === 'playing');
  await page.locator('#musicToggle').click();
  assert.equal(await page.locator('#musicToggle').textContent(), '♪ OFF', 'music toggle should mute background music');
  await page.locator('#musicToggle').click();
  assert.equal(await page.locator('#musicToggle').textContent(), '♪ ON', 'music toggle should re-enable background music');

  const mobile = await browser.newPage({ viewport: { width: 390, height: 844 }, isMobile: true, hasTouch: true });
  await mobile.goto('http://127.0.0.1:4173', { waitUntil: 'domcontentloaded' });
  await mobile.waitForFunction(() => window.__gameTest?.playerLoaded === true && window.__gameTest?.menuLoaded === true, null, { timeout: 45000 });
  await mobile.locator('#play').click();
  assert.equal(await mobile.locator('#touch').evaluate(el => getComputedStyle(el).display), 'flex', 'touch controls should appear on mobile');
  const bounds = await mobile.locator('#shell').boundingBox();
  assert.ok(bounds && bounds.width <= 392 && bounds.height <= 846, 'portrait game frame should fit mobile viewport');

  const landscape = await browser.newPage({ viewport: { width: 844, height: 390 }, isMobile: true, hasTouch: true });
  await landscape.goto('http://127.0.0.1:4173', { waitUntil: 'domcontentloaded' });
  await landscape.waitForFunction(() => window.__gameTest?.playerLoaded === true && window.__gameTest?.menuLoaded === true, null, { timeout: 45000 });
  const landscapeBounds = await landscape.locator('#shell').boundingBox();
  assert.ok(landscapeBounds && landscapeBounds.width <= 846 && landscapeBounds.height <= 392, 'landscape game frame should fit viewport after rotation');

  assert.deepEqual(errors, [], 'browser should have no uncaught JavaScript errors');
  console.log(JSON.stringify({ result: 'PASS', playerLoaded: true, movement: true, jump: true, pauseResume: true, mobileTouch: true, portraitFit: true, landscapeFit: true, consoleErrors: errors.length }));
} finally {
  await browser.close();
}
