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
  test('should display ticket details via link navigation', async ({ page }) => {
    await page.goto('/create');
    const ticketTitle = 'Detail Test ' + Date.now();
    await page.fill('#title', ticketTitle);
    await page.selectOption('#category', 'Hardware');
    await page.selectOption('#severity', 'High');
    await page.fill('#description', 'Test für Ticket-Detailansicht');
    await page.click('button:has-text("Ticket absenden")');
    
    await page.waitForURL(/\//, { timeout: 10000 });
    
    const firstTicketLink = page.locator('text=Ansehen').first();
    await expect(firstTicketLink).toBeVisible();
    await firstTicketLink.click();
    
    await expect(page).toHaveURL(/\/ticket\//, { timeout: 10000 });
    await expect(page.locator('h1')).toBeVisible();
  });

  test('should display ticket details at /ticket/{id}', async ({ page }) => {
    await page.goto('/ticket/5');
    await page.waitForLoadState('networkidle');
    
    await expect(page.locator('h1').first()).toBeVisible();
    await expect(page.locator('text=TICK-2026-0005')).toBeVisible();
    await expect(page.locator('text=dddd dsdfa')).toBeVisible();
    await expect(page.locator('text=Network')).toBeVisible();
    await expect(page.locator('text=High')).toBeVisible();
    await expect(page.locator('text=🔴 Offen')).toBeVisible();
  });

  test('should create ticket and view via direct route navigation', async ({ page }) => {
    // 1. Ticket erstellen
    await page.goto('/create');
    const ticketTitle = 'Direct Route Test ' + Date.now();
    await page.fill('#title', ticketTitle);
    await page.selectOption('#category', 'Software');
    await page.selectOption('#severity', 'Medium');
    await page.fill('#description', 'Test für direkte Navigation zur Ticket-Detailseite');
    await page.click('button:has-text("Ticket absenden")');
    
    // 2. Auf Dashboard warten
    await page.waitForURL(/\//, { timeout: 10000 });
    
    // 3. Ticket-Nummer aus der Tabelle extrahieren
    const ticketRow = page.locator('table tbody tr').first();
    const ticketLink = ticketRow.locator('a:text("Ansehen")');
    await ticketLink.click();
    
    // 4. Prüfen ob Ticket-Details angezeigt werden
    await expect(page).toHaveURL(/\/ticket\//, { timeout: 10000 });
    await expect(page.locator('h1').first()).toBeVisible();
    // Ticket-Titel sollte in der Seite sichtbar sein (in Description oder Title)
    await expect(page.locator(`text=${ticketTitle}`).first()).toBeVisible({ timeout: 5000 });
  });
});
