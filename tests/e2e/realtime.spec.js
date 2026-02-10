const { test, expect } = require('@playwright/test');

test.describe('Real-time Updates (SignalR)', () => {
  test('new ticket should appear instantly in dashboard', async ({ browser }) => {
    const context = await browser.newContext();
    
    // Fenster A: Dashboard (Empfänger)
    const pageA = await context.newPage();
    await pageA.goto('/');
    await expect(pageA.locator('text=🟢 Live')).toBeVisible({ timeout: 10000 });
    
    const initialCount = await pageA.locator('table tbody tr').count();
    
    // Fenster B: Ticket erstellen
    const pageB = await context.newPage();
    await pageB.goto('/create');
    
    const ticketTitle = 'Real-time Test ' + Date.now();
    await pageB.fill('#title', ticketTitle);
    await pageB.selectOption('#category', 'Software');
    await pageB.selectOption('#severity', 'Medium');
    await pageB.fill('#description', 'Test für Echtzeit-Updates via SignalR');
    
    // Ticket absenden
    await pageB.click('button:has-text("Ticket absenden")');
    await expect(pageB).toHaveURL(/\//, { timeout: 10000 });
    
    // Prüfen ob Ticket in Fenster A erscheint (ohne Refresh!)
    await pageA.waitForTimeout(3000);
    
    const finalCount = await pageA.locator('table tbody tr').count();
    expect(finalCount).toBeGreaterThan(initialCount);
    await expect(pageA.locator(`text=${ticketTitle}`)).toBeVisible({ timeout: 5000 });
    
    await context.close();
  });

  test('connection status should show Live', async ({ page }) => {
    await page.goto('/');
    await expect(page.locator('text=🟢 Live')).toBeVisible({ timeout: 10000 });
  });
});

test.describe('Ticket Detail', () => {
  test('should display ticket details', async ({ page }) => {
    // Zuerst ein Ticket erstellen und dann die Details öffnen
    await page.goto('/create');
    const ticketTitle = 'Detail Test ' + Date.now();
    await page.fill('#title', ticketTitle);
    await page.selectOption('#category', 'Hardware');
    await page.selectOption('#severity', 'High');
    await page.fill('#description', 'Test für Ticket-Detailansicht');
    await page.click('button:has-text("Ticket absenden")');
    
    // Auf Dashboard warten
    await page.waitForURL(/\//, { timeout: 10000 });
    
    // Zum ersten Ticket navigieren
    const firstTicketLink = page.locator('text=Ansehen').first();
    await expect(firstTicketLink).toBeVisible();
    await firstTicketLink.click();
    
    await expect(page).toHaveURL(/\/ticket\//, { timeout: 10000 });
    await expect(page.locator('h1')).toBeVisible();
  });
});
