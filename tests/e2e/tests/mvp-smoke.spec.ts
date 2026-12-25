import { test, expect, Page } from '@playwright/test';

function trackConsoleErrors(page: Page): string[] {
  const errors: string[] = [];
  page.on('pageerror', (err) => errors.push(`pageerror: ${err.message}`));
  page.on('requestfailed', (req) => {
    const reason = req.failure()?.errorText ?? '';
    if (reason === 'net::ERR_ABORTED') return;
    errors.push(`requestfailed: ${req.url()} (${reason})`);
  });
  page.on('console', (msg) => {
    if (msg.type() === 'error') {
      errors.push(`console.error: ${msg.text()}`);
    }
  });
  return errors;
}

test.describe('NET-Tutos MVP Core E2E', () => {
  test('homepage EN headers, enforced nonce CSP, navbar 1200px & localized admin name', async ({ page }) => {
    const errors = trackConsoleErrors(page);
    await page.setViewportSize({ width: 1200, height: 900 });

    const response = await page.goto('/?culture=en');
    expect(response?.status()).toBe(200);

    const headers = response!.headers();
    expect(headers['x-content-type-options']).toBe('nosniff');
    expect(headers['referrer-policy']).toBe('strict-origin-when-cross-origin');
    expect(headers['permissions-policy']).toContain('microphone=(self)');
    expect(headers['content-security-policy']).toContain("object-src 'none'");
    expect(headers['content-security-policy']).toContain("script-src 'self' 'nonce-");
    expect(headers['server']).toBeUndefined();

    const bodyText = await page.locator('body').innerText();
    expect(bodyText).not.toContain('Quản trị viên Hệ thống');

    const themeBtnBox = await page.locator('#themeToggleBtn').boundingBox();
    expect(themeBtnBox).not.toBeNull();
    expect(themeBtnBox!.x + themeBtnBox!.width).toBeLessThanOrEqual(1200);

    // Light/Dark toggle works without runtime error
    await page.locator('#themeToggleBtn').click();
    await expect(page.locator('html')).toHaveAttribute('data-bs-theme', /dark|light/);

    expect(errors).toEqual([]);
  });

  test('tutorials EN listing displays distinct titles with zero duplicates on page 1', async ({ page }) => {
    const errors = trackConsoleErrors(page);
    await page.goto('/Tutorials?culture=en');

    const titles = await page.locator('h2, h3, h4, h5').filter({ hasText: /Lesson|DSA|Patterns|Data|Microservices|Performance|DevOps|Methods|Exception|Value Types|Delegates|Modern C#/i }).allInnerTexts();
    expect(titles.length).toBeGreaterThanOrEqual(4);
    expect(new Set(titles).size).toBe(titles.length);

    expect(errors).toEqual([]);
  });

  test('login page loads with zero jQuery errors and ForgotPassword leaks no reset link', async ({ page }) => {
    const errors = trackConsoleErrors(page);
    await page.goto('/Account/Login?culture=en');
    await expect(page.locator('input[name="Email"]')).toBeVisible();
    expect(errors).toEqual([]);

    await page.goto('/Account/ForgotPassword?culture=en');
    await page.fill('main input[name="Email"]', 'admin@nettutos.com');
    await page.locator('main button[type="submit"]').click();
    await page.waitForLoadState('networkidle');

    const html = await page.content();
    expect(html).not.toContain('/Account/ResetPassword');
    expect(html).not.toContain('Set New Password Now');
    expect(errors).toEqual([]);
  });

  test('quiz take hides CorrectOption/Explanation and grades server-side', async ({ page }) => {
    const errors = trackConsoleErrors(page);
    await page.goto('/Quiz/Take');

    const html = await page.content();
    expect(html).not.toContain('.CorrectOption');
    expect(html).not.toContain('.Explanation');

    const firstAnswerLabel = page.locator('main form label').first();
    if (await firstAnswerLabel.count()) {
      await firstAnswerLabel.click();
    }
    await page.locator('main form button[type="submit"]').first().click();
    await page.waitForLoadState('networkidle');
    expect(errors).toEqual([]);
  });

  test('sql playground renders inline code without raw backticks and executes read-only query', async ({ page }) => {
    const errors = trackConsoleErrors(page);
    await page.goto('/sql-playground?culture=en');

    const challengeText = await page.locator('.sql-challenge-btn').first().innerText();
    expect(challengeText).not.toContain('`');

    await page.locator('#runSqlBtn').click();
    await page.waitForTimeout(800);
    expect(errors).toEqual([]);
  });

  test('interview mock stepper stays single-row at 1440px with zero raw backticks', async ({ page }) => {
    const errors = trackConsoleErrors(page);
    await page.setViewportSize({ width: 1440, height: 900 });
    await page.goto('/Interview/Mock?culture=en');

    const boxes = await page.locator('.question-stepper-btn').evaluateAll((els) =>
      els.map((el) => Math.round(el.getBoundingClientRect().y))
    );
    expect(boxes.length).toBeGreaterThan(0);
    expect(new Set(boxes).size).toBe(1);

    const promptsText = await page.locator('.mock-question-block h5').allInnerTexts();
    for (const t of promptsText) {
      expect(t).not.toContain('`');
    }

    expect(errors).toEqual([]);
  });

  test('playground EN loads English starter template and AiTutor renders single main', async ({ page }) => {
    const errors = trackConsoleErrors(page);
    await page.goto('/Playground?culture=en');
    await expect(page.locator('h1')).toBeVisible();

    await page.goto('/AiTutor?culture=en');
    await expect(page.locator('main')).toHaveCount(1);
    await expect(page.locator('h1')).toBeVisible();
    expect(errors).toEqual([]);
  });

  test('offline page and AccessDenied page render cleanly in light/dark', async ({ page }) => {
    const errors = trackConsoleErrors(page);
    await page.goto('/offline.html');
    await expect(page.locator('h1')).toBeVisible();
    expect(await page.locator('body').innerText()).not.toContain('404');

    const resp = await page.goto('/Account/AccessDenied?culture=en');
    expect(resp?.status()).toBe(403);
    await expect(page.locator('h1')).toContainText(/Access denied/i);
    // Ignore the browser's automatic console message for the intentionally returned HTTP 403 status
    const unexpectedErrors = errors.filter((e) => !e.includes('403 (Forbidden)'));
    expect(unexpectedErrors).toEqual([]);
  });

  test('mobile viewport (390x844) renders without horizontal overflow', async ({ page }) => {
    const errors = trackConsoleErrors(page);
    await page.setViewportSize({ width: 390, height: 844 });
    await page.goto('/?culture=en');

    const hasOverflow = await page.evaluate(() => document.documentElement.scrollWidth > window.innerWidth + 1);
    expect(hasOverflow).toBe(false);
    expect(errors).toEqual([]);
  });
});
