# TicketSystem

Ein webbasiertes Ticketsystem mit Echtzeit-Updates via SignalR.

---

## Schwierigkeiten bei der Projektumsetzung

### 1. Blazor Server Circuit-Probleme mit InputText

**Problem:** Die `InputText`-Komponenten von Blazor verursachten persistente `InvalidOperationException: ValueExpression` Fehler im Browser-Circuit. Diese Fehler führten dazu, dass die Seite abstürzte oder im fehlerhaften Zustand verblieb, selbst nach einem Neuladen der Seite.

**Symptome:**
```
Cannot provide a value for property 'ValueExpression' on type 'Microsoft.AspNetCore.Components.Forms.InputText`1'.
```

**Lösung:** Vollständiger Wechsel zu nativen HTML-Elementen mit `@bind`:
```razor
<input id="title" @bind="model.Title" class="..." />
<select id="category" @bind="model.Category">...</select>
<textarea id="description" @bind="model.Description">...</textarea>
```

---

### 2. ToastNotification DI-Problem

**Problem:** Blazor-Serverseitige Components können nicht per `@inject` injiziert werden, da Components keine Services sind.

**Fehlermeldung:**
```
System.InvalidOperationException: Cannot provide a value for property 'toast' on type 'TicketSystem.Pages.TicketDetail'. There is no registered service of type 'TicketSystem.Components.Shared.ToastNotification'.
```

**Ursache:** `@inject` funktioniert nur für DI-registrierte Services, nicht für Components. Die `ToastNotification` ist eine Component, die im Markup platziert werden muss.

**Lösung:**
```razor
<!-- Statt @inject ToastNotification toast -->
<ToastNotification @ref="toast" />
```
```csharp
// Im @code-Block
private ToastNotification toast = null!;
```

---

### 3. SignalR Echtzeit-Updates funktionierten nicht

**Problem:** Trotz korrekter Implementierung erschienen neue Tickets nicht in Echtzeit im zweiten Browser-Fenster.

**Ursachen:**
1. Kein Error-Handling bei `hubConnection.StartAsync()` - Fehler wurden stillschweigend ignoriert
2. Keine visuelle Anzeige des Verbindungsstatus
3. Keine Server-seitigen Logs zur Diagnose

**Symptome:**
- Browser-Fenster A zeigt keine neuen Tickets
- Keine Fehlermeldung sichtbar
- Unklar ob SignalR-Verbindung aufgebaut wurde

**Lösung:**
1. Error-Handling hinzugefügt:
```csharp
try
{
    await hubConnection.StartAsync();
    toast.Show("success", "Echtzeit-Verbindung aktiv");
}
catch (Exception ex)
{
    toast.Show("error", $"SignalR-Verbindung fehlgeschlagen: {ex.Message}");
}
```

2. Verbindungsstatus-UI implementiert:
```razor
<span class="text-sm @(GetConnectionStatusClass())">
    @(hubConnection?.State switch {
        HubConnectionState.Connected => "🟢 Live",
        HubConnectionState.Disconnected => "🔴 Getrennt",
        _ => "🟡 Verbinden..."
    })
</span>
```

3. Server-seitige Console-Logs:
```csharp
Console.WriteLine($"[SignalR] Sende NewTicket an alle Clients: {dto.TicketNumber}");
await _hubContext.Clients.All.SendAsync("NewTicket", dto);
Console.WriteLine($"[SignalR] NewTicket gesendet für Ticket {dto.TicketNumber}");
```

---

## Build, Start und Test

### Voraussetzungen

- .NET 8.0
- Node.js (für Playwright)

### Build

```bash
cd <PROJEKT_VERZEICHNIS>
dotnet build
```

### Start

```bash
dotnet run --urls "http://localhost:5001"
```

Server läuft auf: **http://localhost:5001**

---

## E2E-Tests mit Playwright

### Voraussetzungen

```bash
npm install @playwright/test
npx playwright install chromium
```

### Warum E2E-Tests?

| Aspekt | Nutzen |
|--------|--------|
| **Realitätsnah** | Testet die komplette Anwendung wie ein echter Benutzer |
| **SignalR-Tests** | Echtzeit-Updates können nur im Browser getestet werden |
| **Regression** | Verhindert das Brechen bestehender Funktionalität |
| **Klick-Pfade** | Testet komplette User-Flows (Create → Dashboard → Detail) |

### Test-Browser: Nur Chromium

Die Tests sind auf **Chromium** beschränkt:

```javascript
// playwright.config.js
projects: [
  {
    name: 'chromium',
    use: { ...devices['Desktop Chrome'] },
  },
],
```

**Gründe:**
- Vollständige Kompatibilität mit Blazor Server und SignalR
- Stabilste Implementierung für Blazor-Anwendungen
- Einfachere CI/CD-Integration

### Test-Dateien

| Datei | Beschreibung |
|-------|-------------|
| `tests/e2e/dashboard.spec.js` | Dashboard, Ticket-Erstellung, Validierung |
| `tests/e2e/realtime.spec.js` | SignalR Echtzeit-Updates, Ticket-Detail |

### Tests ausführen

```bash
# Server muss auf Port 5001 laufen
dotnet run --urls "http://localhost:5001"

# Alle Tests ausführen
npm test

# Mit Debug-UI
npm run test:ui

# Report anzeigen
npm run test:report
```

### Testergebnisse

```
11 passed (5.5s)
```

| Test-Coverage | Status |
|--------------|--------|
| Dashboard laden | ✅ |
| Ticket-Erstellung | ✅ |
| Formular-Validierung | ✅ |
| SignalR Echtzeit-Updates (2 Browser-Fenster) | ✅ |
| `/ticket/{id}` Route | ✅ |
| Create → Link-Navigation → Detail | ✅ |

---

## Architektur

```
┌─────────────────────────────────────────────────┐
│           TicketSystem (.NET 8 Blazor)          │
├─────────────────────────────────────────────────┤
│  Pages:                                          │
│  ├── /          Dashboard mit Ticket-Liste       │
│  ├── /create    Neues Ticket erstellen          │
│  ├── /my-tickets Meine Tickets                  │
│  └── /ticket/{id} Ticket-Detailansicht          │
├─────────────────────────────────────────────────┤
│  SignalR Hub:                                    │
│  ├── NewTicket       Neues Ticket broadcasten   │
│  ├── TicketUpdated   Ticket-Änderung            │
│  └── StatusChanged   Status-Änderung            │
├─────────────────────────────────────────────────┤
│  API:                                            │
│  ├── GET    /api/tickets         Alle Tickets   │
│  ├── POST   /api/tickets         Ticket erstellen│
│  ├── GET    /api/tickets/{id}    Ticketdetails   │
│  └── PATCH  /api/tickets/{id}/status            │
├─────────────────────────────────────────────────┤
│  Datenbank: SQLite                               │
└─────────────────────────────────────────────────┘
```

---

## Projektstruktur

```
<TICKET_SYSTEM>/
├── Pages/
│   ├── Index.razor           Dashboard
│   ├── CreateTicket.razor    Ticket erstellen
│   ├── MyTickets.razor       Meine Tickets
│   └── TicketDetail.razor    Ticket-Detail
├── Components/
│   ├── Shared/
│   │   ├── StatusBadge.razor
│   │   ├── PriorityBadge.razor
│   │   └── ToastNotification.razor
│   └── Layout/
│       ├── MainLayout.razor
│       └── NavMenu.razor
├── Controllers/              REST API
├── Hubs/                     SignalR Hub
├── Services/                 Business Logic
├── Data/                     EF Core DbContext
├── Models/
│   ├── Entities/             Datenbank-Entitäten
│   └── DTOs/                Data Transfer Objects
├── tests/e2e/               Playwright Tests
├── playwright.config.js
├── package.json
└── TicketSystem.csproj
```

---

## Nächste Schritte

- Benutzer-Authentifizierung
- File-Upload für Anhänge
- Benutzer-Rollen (Admin, Support, User)
- E-Mail-Benachrichtigungen
- SLA-Tracking und Eskalationsregeln
