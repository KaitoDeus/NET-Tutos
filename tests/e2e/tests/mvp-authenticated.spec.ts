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

test.describe('NET-Tutos Authenticated MVP & Observability E2E', () => {
  test('register, execute C# & SQL sandboxes, check leaderboard privacy & Prometheus histograms', async ({ page, request }) => {
    const errors = trackConsoleErrors(page);
    const uniqueEmail = `e2e_${Date.now()}_${Math.floor(Math.random() * 10000)}@example.com`;
    const password = 'E2ePassword@123';

    // 1. Register a fresh learner account (enforces >=8 char password policy)
    await page.goto('/Account/Register?culture=en');
    await page.fill('input[name="FullName"]', 'E2E Learner');
    await page.fill('input[name="Email"]', uniqueEmail);
    await page.fill('input[name="Password"]', password);
    await page.fill('input[name="ConfirmPassword"]', password);
    await page.locator('#registerForm button[type="submit"]').click();
    await page.waitForLoadState('networkidle');
    expect(page.url()).not.toContain('/Account/Register');

    // 2. Browse tutorials and open a real lesson
    await page.goto('/Tutorials?culture=en');
    const firstLessonLink = page.locator('a[href*="/Tutorials/Details"], a[href*="/bai-hoc/"]').first();
    if (await firstLessonLink.count()) {
      await firstLessonLink.click();
      await page.waitForLoadState('networkidle');
      await expect(page.locator('h1').first()).toBeVisible();
    }

    // 3. Execute real C# code via Playground API (Roslyn sandbox)
    const execResp = await request.post('/Playground/Execute', {
      data: { code: 'Console.WriteLine(21 * 2);' },
    });
    expect(execResp.status()).toBe(200);
    const execJson = await execResp.json();
    expect(execJson.isSuccess).toBe(true);
    expect(execJson.output).toContain('42');

    // 4. Execute read-only SQL query via SQL Sandbox API
    const sqlResp = await request.post('/api/sql/execute', {
      data: { query: 'SELECT 1 AS ok, 42 AS answer;' },
    });
    expect(sqlResp.status()).toBe(200);
    const sqlJson = await sqlResp.json();
    expect(sqlJson.isSuccess).toBe(true);
    expect(sqlJson.rows?.length ?? 0).toBeGreaterThanOrEqual(1);

    // 5. Verify public leaderboard API does NOT leak email addresses
    const lbResp = await request.get('/api/leaderboard?limit=5');
    expect(lbResp.status()).toBe(200);
    const lbText = await lbResp.text();
    expect(lbText).not.toContain('admin@nettutos.com');
    expect(lbText.toLowerCase()).not.toContain('"email"');

    // 6. Verify Prometheus /metrics emits real status classes and p50/p95/p99 histograms
    const metricsResp = await request.get('/metrics');
    expect(metricsResp.status()).toBe(200);
    const metricsText = await metricsResp.text();
    expect(metricsText).toContain('status="2xx"');
    expect(metricsText).toContain('status="5xx"');
    expect(metricsText).not.toContain('status="total"');
    expect(metricsText).toMatch(/nettutos_(web_http|service)_duration_ms_bucket/);

    // 7. Navigate Leaderboard page as authenticated user with zero runtime errors
    await page.goto('/Leaderboard?culture=en');
    await expect(page.locator('h1, h2').first()).toBeVisible();
    expect(errors).toEqual([]);
  });
});
