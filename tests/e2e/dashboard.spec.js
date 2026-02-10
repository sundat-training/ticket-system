const { test, expect } = require('@playwright/test');

test.describe('Dashboard', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
  });

  test('should load dashboard and show connection status', async ({ page }) => {
    await expect(page.locator('h1')).toContainText('Ticket Dashboard');
    await expect(page.locator('text=🟢 Live')).toBeVisible({ timeout: 10000 });
  });

  test('should display tickets table', async ({ page }) => {
    await expect(page.locator('table')).toBeVisible();
    await expect(page.locator('th')).toContainText(['Status', 'Ticket', 'Priorität']);
  });

  test('should have link to create ticket', async ({ page }) => {
    await expect(page.locator('a:has-text("+ Neues Ticket")')).toBeVisible();
  });
});

test.describe('Create Ticket', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/create');
  });

  test('should display create ticket form', async ({ page }) => {
    await expect(page.locator('h1')).toContainText('Neues Ticket erstellen');
  });

  test('should create ticket successfully', async ({ page }) => {
    const ticketTitle = 'E2E Test Ticket ' + Date.now();
    
    await page.fill('#title', ticketTitle);
    await page.selectOption('#category', 'Software');
    await page.selectOption('#severity', 'Medium');
    await page.fill('#description', 'Dies ist ein automatischer E2E-Test.');
    
    await page.click('button:has-text("Ticket absenden")');
    
    await expect(page).toHaveURL(/\//, { timeout: 10000 });
    await expect(page.locator(`text=${ticketTitle}`)).toBeVisible({ timeout: 10000 });
  });

  test('should show validation errors for empty fields', async ({ page }) => {
    await page.click('button:has-text("Ticket absenden")');
    await expect(page.locator('text=Bitte einen Titel')).toBeVisible();
  });
});
