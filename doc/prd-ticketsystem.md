# PRD: Internes Ticketsystem

**Date:** 2026-02-10

---

## Problem Statement

### What problem are we solving?
Mitarbeiter der Organisation haben derzeit keine strukturierte Möglichkeit, technische Probleme und Anfragen an die IT-Abteilung zu melden. Der informelle Austausch (E-Mails, persönliche Gespräche, Slack/Teams) führt zu unvollständigen Informationen, verloren gegangenen Anfragen, fehlender Übersicht über offene Tickets und keiner Nachverfolgbarkeit. Dies verursacht Frustration bei den Mitarbeitern, verlängert die Lösungszeit und erschwert der IT-Abteilung die Priorisierung und Kapazitätsplanung.

### Why now?
Mit ca. 100 Mitarbeitern und 200 Tickets pro Monat ist ein manuelles Management nicht mehr skalierbar. Die IT-Abteilung verbringt erhebliche Zeit damit, Informationen nachzufragen, den Status zu klären und Anfragen zu koordinieren. Die Mitarbeiter sind frustriert, wenn ihre Probleme nicht zeitnah gelöst werden oder sie keine Rückmeldung erhalten. Ein strukturiertes System ist notwendig, um die Servicequalität zu verbessern und die Effizienz beider Seiten zu steigern.

### Who is affected?
- **Primary users:** Alle ~100 Mitarbeiter der Organisation, die technische Probleme melden oder Statusupdates erhalten möchten
- **Secondary users:** IT-Support-Mitarbeiter, die Tickets bearbeiten, priorisieren und lösen
- **Tertiary users:** IT-Management zur Übersicht, Kapazitätsplanung und Reporting

---

## Proposed Solution

### Overview
Ein webbasiertes Ticketsystem, das Mitarbeitern ermöglicht, technische Probleme und Anfragen einfach zu erfassen, den Status ihrer Tickets zu verfolgen und automatische Updates zu erhalten. Das System bietet der IT-Abteilung ein Dashboard zur Priorisierung, Bearbeitung und Lösung von Tickets mit Echtzeit-Benachrichtigungen über Änderungen.

### User Experience

#### User Flow: Ticket erstellen (Endnutzer)
1. Mitarbeiter öffnet das Ticketsystem im Browser
2. Klickt auf "Neues Ticket"
3. Wählt Kategorie aus Dropdown (Hardware, Software, Netzwerk, Sonstiges)
4. Beschreibt Problem in Freitextfeld mit optionalem Dateianhang
5. Klickt auf "Absenden"
6. System zeigt Bestätigung mit Ticketnummer und erwarteter Bearbeitungszeit
7. Mitarbeiter sieht Ticket in seiner Ticketübersicht

#### User Flow: Ticket bearbeiten (IT-Support)
1. IT-Mitarbeiter sieht neue Tickets im Dashboard mit Prioritätsindikator
2. Klickt auf Ticket zur Detailansicht
3. Ändert Status (Offen → In Bearbeitung → Wartet auf Rückmeldung → Gelöst)
4. Fügt Kommentar oder Lösungsschritte hinzu
5. System zeigt Änderung in Echtzeit bei zugewiesenem Ticket an
6. Endnutzer sieht Statusänderung automatisch ohne Seitenreload

#### User Flow: Priorisierung (automatisch)
1. Mitarbeiter erstellt Ticket mit Schweregrad-Auswahl
2. System analysiert Kategorie und Schweregrad
3. Automatische Prioritätszuweisung (Niedrig/Mittel/Hoch/Kritisch)
4. IT-Support sieht Tickets nach Priorität sortiert

### Design Considerations
- **WCAG 2.1 Level AA:** Barrierefreie Navigation, ausreichende Kontraste, Tastaturnavigation
- **Responsive Design:** Funktioniert auf Desktop, Tablet und Mobile
- **Farbcodierung:** Prioritäten und Status durch Farben erkennbar (Rot=Kritisch, Grün=Gelöst)
- **Animationen:** Subtile Animationen bei Statusänderungen und neuen Tickets (SignalR-Update)
- **Feedback:** Toast-Benachrichtigungen bei Aktionen ohne Seitenneuladung
- **Einfachheit:** Wenige Felder, klare Beschriftungen, Hilfetexte für technisch unerfahrene Nutzer

---

## End State

When this PRD is complete, the following will be true:

- [ ] Mitarbeiter können Tickets erstellen mit Kategorie, Beschreibung und optionalen Anhängen
- [ ] Tickets werden automatisch priorisiert basierend auf Kategorie und Schweregrad
- [ ] IT-Support kann Tickets ansehen, filtern, bearbeiten und den Status ändern
- [ ] Statusänderungen erscheinen in Echtzeit im UI ohne Seitenreload (SignalR)
- [ ] Mitarbeiter können den Status ihrer eigenen Tickets verfolgen
- [ ] Such- und Filterfunktionen für Tickets existieren
- [ ] Dashboard zeigt Übersicht über offene, in Bearbeitung und gelöste Tickets
- [ ] Alle Tickets werden in SQLite-Datenbank mit EF Core persistiert
- [ ] Animierte UI-Feedbacks bei wichtigen Ereignissen (neues Ticket, Statusänderung)
- [ ] RESTful API mit JSON für zukünftige Erweiterungen

---

## Success Metrics

### Quantitative
| Metric | Current | Target | Measurement Method |
|--------|---------|--------|-------------------|
| Durchschnittliche Bearbeitungszeit | Unbekannt | Reduktion um 30% | Tracking in Dashboard |
| Mitarbeiterzufriedenheit | Unbekannt | >4/5 in Umfrage | Feedback-Integration v2 |
| Vollständigkeit der Ticketinformationen | Niedrig | >90% ohne Nachfrage | Tracking der Nachfragen |
| Transparenz-Index | Niedrig | Mitarbeiter wissen immer Status | Selbstauskunft |

### Qualitative
- Mitarbeiter berichten von reduzierter Frustration bei der IT-Kommunikation
- IT-Support kann sich auf Problemlösung statt Koordination konzentrieren
- Klare Rollenverteilung und Verantwortlichkeiten erkennbar
- Weniger "Lost Tickets" und vergessene Anfragen

---

## Acceptance Criteria

### Feature: Ticket-Erstellung
- [ ] Mitarbeiter kann neues Ticket mit Titel, Kategorie, Schweregrad und Beschreibung erstellen
- [ ] Kategorien umfassen: Hardware, Software, Netzwerk, Zugriffsrechte, Sonstiges
- [ ] Schweregrad-Auslowing: Niedrig, Mittel, Hoch, Kritisch
- [ ] Optionale Dateianhänge bis 10MB pro Datei
- [ ] Automatische Ticketnummer-Generierung (Format: TICK-YYYY-XXXX)
- [ ] Automatische Prioritätsberechnung basierend auf Kategorie + Schweregrad
- [ ] Bestätigungs-Toast nach erfolgreicher Erstellung
- [ ] Neue Tickets erscheinen sofort im Dashboard (SignalR)

### Feature: Ticket-Dashboard (IT-Support)
- [ ] Übersicht aller offenen Tickets in tabellarischer Ansicht
- [ ] Filter nach Status, Kategorie, Priorität, Mitarbeiter
- [ ] Sortierung nach Priorität (höchste zuerst) oder Datum
- [ ] Suchfunktion für Textsuche in Titeln und Beschreibungen
- [ ] Detailansicht mit Kommentar-History
- [ ] Statusänderung mit vordefinierten Optionen (Offen, In Bearbeitung, Wartend, Gelöst, Geschlossen)
- [ ] Kommentarfunktion für Kommunikation zwischen IT und Mitarbeiter
- [ ] Zuweisung des Tickets an bestimmten IT-Mitarbeiter

### Feature: Mitarbeiter-Ticketübersicht
- [ ] Mitarbeiter sieht nur eigene Tickets
- [ ] Übersicht mit aktuellem Status und Letzte-Aktualisierung-Datum
- [ ] Filter nach Status (Alle, Offen, In Bearbeitung, Gelöst)
- [ ] Detailansicht mit Kommentaren und Statusänderungen
- [ ] Echtzeit-Updates ohne Seitenreload wenn Status sich ändert

### Feature: Echtzeit-Updates (SignalR)
- [ ] Neue Tickets erscheinen sofort im IT-Dashboard
- [ ] Statusänderungen aktualisieren das UI in Echtzeit für alle Beteiligten
- [ ] Toast-Benachrichtigung bei relevanten Änderungen
- [ ] Animierter Hinweis bei neuen Kommentaren
- [ ] Verbindung bleibt stabil bei Netzwerkunterbrechungen (Auto-Reconnect)

### Feature: UI/UX und Animationen
- [ ] TailwindCSS für konsistentes Styling
- [ ] Subtile Animationen bei Statusänderungen (Fade, Slide)
- [ ] Loading-States bei API-Aufrufen
- [ ] Erfolgs-/Fehler-Toasts nach Aktionen
- [ ] Leere Zustände mit hilfreichen Hinweisen
- [ ] Responsive Design für Mobile und Desktop

---

## Technical Context

### Tech Stack
- **Framework:** .NET 8 (neueste stabile Version)
- **Frontend:** Blazor Hybrid (Server-Hosting mit Razor Components)
- **Real-time:** ASP.NET Core SignalR
- **Datenbank:** SQLite
- **ORM:** Entity Framework Core 8
- **Serialisierung:** System.Text.Json
- **Styling:** TailwindCSS
- **Animationen:** CSS Transitions + Blazor Transitions

### Architektur

```
┌─────────────────────────────────────────────────────────────┐
│                    Blazor Hybrid App                          │
│  ┌─────────────────┐    ┌─────────────────────────────────┐  │
│  │   Pages/Views    │    │   Components (Razor)           │  │
│  │  - Dashboard     │    │  - TicketList                  │  │
│  │  - CreateTicket  │    │  - TicketDetail                │  │
│  │  - MyTickets     │    │  - StatusBadge                 │  │
│  │  - Admin         │    │  - ToastNotification           │  │
│  └────────┬────────┘    └──────────────┬──────────────────┘  │
│           │                            │                      │
│  ┌────────▼────────────────────────────▼──────────────────┐   │
│  │              Blazor Server (SignalR)                   │   │
│  │  - Hub für Echtzeit-Kommunikation                      │   │
│  │  - Authentication/Authorization                       │   │
│  └────────┬──────────────────────────────────────────────┘   │
│           │                                                   │
│  ┌────────▼──────────────────────────────────────────────┐   │
│  │              ASP.NET Core Web API                      │   │
│  │  - Controllers: TicketsController, UsersController    │   │
│  │  - Services: TicketService, UserService, PriorityCalc  │   │
│  └────────┬──────────────────────────────────────────────┘   │
│           │                                                   │
│  ┌────────▼──────────────────────────────────────────────┐   │
│  │              Entity Framework Core                     │   │
│  │  - DbContext: TicketDbContext                         │   │
│  │  - Migrations für Schema-Änderungen                   │   │
│  └────────┬──────────────────────────────────────────────┘   │
│           │                                                   │
│  ┌────────▼──────────────────────────────────────────────┐   │
│  │                    SQLite                              │   │
│  │  - tickets.db (lokal oder Netzwerk)                   │   │
│  └───────────────────────────────────────────────────────┘   │
```

### Datenbank-Schema

```sql
-- Users (später erweiterbar für AD)
CREATE TABLE Users (
    Id INTEGER PRIMARY KEY,
    Username TEXT NOT NULL,
    Email TEXT NOT NULL,
    FullName TEXT NOT NULL,
    Role TEXT NOT NULL CHECK (Role IN ('User', 'Support', 'Admin')),
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Tickets
CREATE TABLE Tickets (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TicketNumber TEXT NOT NULL UNIQUE,
    Title TEXT NOT NULL,
    Description TEXT NOT NULL,
    Category TEXT NOT NULL CHECK (Category IN ('Hardware', 'Software', 'Network', 'Access', 'Other')),
    Severity TEXT NOT NULL CHECK (Severity IN ('Low', 'Medium', 'High', 'Critical')),
    Priority INTEGER NOT NULL DEFAULT 3,
    Status TEXT NOT NULL DEFAULT 'Open' CHECK (Status IN ('Open', 'InProgress', 'WaitingOnUser', 'Resolved', 'Closed')),
    CreatedByUserId INTEGER NOT NULL,
    AssignedToUserId INTEGER,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ResolvedAt DATETIME,
    FOREIGN KEY (CreatedByUserId) REFERENCES Users(Id),
    FOREIGN KEY (AssignedToUserId) REFERENCES Users(Id)
);

-- Comments
CREATE TABLE Comments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TicketId INTEGER NOT NULL,
    UserId INTEGER NOT NULL,
    Content TEXT NOT NULL,
    IsInternal BOOLEAN NOT NULL DEFAULT FALSE,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (TicketId) REFERENCES Tickets(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- Attachments
CREATE TABLE Attachments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TicketId INTEGER NOT NULL,
    FileName TEXT NOT NULL,
    FilePath TEXT NOT NULL,
    FileSize INTEGER NOT NULL,
    ContentType TEXT NOT NULL,
    UploadedByUserId INTEGER NOT NULL,
    UploadedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (TicketId) REFERENCES Tickets(Id),
    FOREIGN KEY (UploadedByUserId) REFERENCES Users(Id)
);
```

### API-Endpunkte

```
# Tickets
GET    /api/tickets                    # Liste aller Tickets (Filter möglich)
GET    /api/tickets/{id}               # Einzelnes Ticket mit Details
POST   /api/tickets                    # Neues Ticket erstellen
PUT    /api/tickets/{id}               # Ticket aktualisieren
PATCH  /api/tickets/{id}/status        # Status ändern
DELETE /api/tickets/{id}               # Ticket löschen (nur Admin)

# Comments
GET    /api/tickets/{id}/comments      # Alle Kommentare zu einem Ticket
POST   /api/tickets/{id}/comments      # Neuen Kommentar hinzufügen

# Attachments
POST   /api/tickets/{id}/attachments   # Datei anhängen
GET    /api/attachments/{id}/download   # Datei herunterladen

# Users
GET    /api/users                      # Liste aller Benutzer
GET    /api/users/me                   # Aktueller Benutzer
```

### SignalR Hubs

```csharp
// TicketHub für Echtzeit-Updates
public class TicketHub : Hub
{
    // Methoden für Client
    public async Task SubscribeToTicket(int ticketId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"ticket-{ticketId}");
    }
    
    public async Task UnsubscribeFromTicket(int ticketId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"ticket-{ticketId}");
    }
    
    // Methoden für Server (von Services aufgerufen)
    public async Task NotifyNewTicket(TicketDto ticket)
    {
        await Clients.All.SendAsync("NewTicket", ticket);
    }
    
    public async Task NotifyTicketUpdated(TicketDto ticket)
    {
        await Clients.Group($"ticket-{ticket.Id}").SendAsync("TicketUpdated", ticket);
    }
    
    public async Task NotifyNewComment(int ticketId, CommentDto comment)
    {
        await Clients.Group($"ticket-{ticketId}").SendAsync("NewComment", comment);
    }
}
```

### Prioritätsberechnung

```csharp
public class PriorityCalculator
{
    public int CalculatePriority(string category, string severity)
    {
        var basePriority = severity switch
        {
            "Critical" => 4,
            "High" => 3,
            "Medium" => 2,
            "Low" => 1,
            _ => 2
        };
        
        var categoryBoost = category switch
        {
            "Network" => 1,  // Netzwerkprobleme betreffen alle
            "Access" => 1,   // Zugriffsprobleme blockieren Arbeit
            "Hardware" => 0,
            "Software" => 0,
            "Other" => -1,
            _ => 0
        };
        
        return Math.Min(4, Math.Max(1, basePriority + categoryBoost));
    }
}
```

### Projektstruktur

```
src/
├── TicketSystem/
│   ├── Program.cs                    # App Entry Point
│   ├── TicketSystem.csproj
│   ├── appsettings.json
│   ├── Components/
│   │   ├── Layout/
│   │   │   ├── MainLayout.razor
│   │   │   └── NavMenu.razor
│   │   ├── Pages/
│   │   │   ├── Index.razor           # Dashboard
│   │   │   ├── CreateTicket.razor
│   │   │   ├── MyTickets.razor
│   │   │   ├── TicketDetail.razor
│   │   │   └── Admin.razor
│   │   └── Shared/
│   │       ├── TicketList.razor
│   │       ├── StatusBadge.razor
│   │       ├── PriorityBadge.razor
│   │       ├── ToastNotification.razor
│   │       └── LoadingSpinner.razor
│   ├── Data/
│   │   ├── ApplicationDbContext.cs
│   │   └── ApplicationDbContextFactory.cs
│   ├── Models/
│   │   ├── Entities/
│   │   │   ├── User.cs
│   │   │   ├── Ticket.cs
│   │   │   ├── Comment.cs
│   │   │   └── Attachment.cs
│   │   └── DTOs/
│   │       ├── TicketDto.cs
│   │       ├── CreateTicketRequest.cs
│   │       ├── CommentDto.cs
│   │       └── UserDto.cs
│   ├── Services/
│   │   ├── ITicketService.cs
│   │   ├── TicketService.cs
│   │   ├── IUserService.cs
│   │   ├── UserService.cs
│   │   ├── IPriorityCalculator.cs
│   │   └── PriorityCalculator.cs
│   ├── Hubs/
│   │   └── TicketHub.cs
│   ├── Controllers/
│   │   ├── TicketsController.cs
│   │   ├── CommentsController.cs
│   │   └── UsersController.cs
│   └── wwwroot/
│       ├── css/
│       │   └── app.css               # TailwindCSS
│       └── lib/
│           └── (Client-Libraries)
├── TicketSystem.Tests/
│   ├── TicketSystem.Tests.csproj
│   ├── Services/
│   │   └── PriorityCalculatorTests.cs
│   └── Usings.cs
└── doc/
    └── prd-ticketsystem.md
```

---

## Risks & Mitigations

| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| SignalR-Verbindungsprobleme bei instabilem Netzwerk | Medium | Medium | Auto-Reconnect-Logik, Connection-State-Handling, Graceful Degradation |
| SQLite Performance bei vielen gleichzeitigen Nutzern | Low | Medium | Read/Write Separation, Connection Pooling, Index-Optimierung |
| Mitarbeiter finden das System nicht intuitiv | Medium | High | UX-Testing mit Endnutzern, Onboarding-Dokumentation, Inline-Hilfetexte |
| Zugriffsrechte nicht korrekt implementiert | Low | High | Role-Based Access Control (RBAC), Security-Review, Integrationstests |
| Datenverlust bei Absturz | Low | High | Automatische Backups, Transaction-Safety, regelmäßige Integritätsprüfungen |

---

## Alternatives Considered

### Alternative 1: Bestehende Open-Source-Lösung (z.B. OSTicket, Zammad)
- **Pros:** Fertige Lösung, viele Features, Community-Support
- **Cons:** Eigenständige Installation und Wartung, nicht .NET-basiert, hoher Anpassungsaufwand
- **Decision:** Abgelehnt. Eigenentwicklung bietet bessere Integration, volle Kontrolle und Lernertrag für Team.

### Alternative 2: Cloud-basiertes Ticketsystem (z.B. Jira, Zendesk)
- **Pros:** Professionelle Lösung, viele Features, wartungsfrei
- **Cons:** Laufende Kosten, Daten außerhalb der Organisation, eingeschränkte Anpassung
- **Decision:** Abgelehnt. Cloud-Lösungen sind für internen Use-Case überdimensioniert und datenschutzrechtlich problematisch.

### Alternative 3: Blazor WebAssembly (Client-seitig)
- **Pros:** Offline-fähig, schneller nach erstem Laden
- **Cons:** Höhere initiale Download-Größe, komplexerer Auth-Flow, keine echte Realtime-Kommunikation
- **Decision:** Abgelehnt. Server-seitiges Blazor mit SignalR bietet bessere Echtzeit-Fähigkeiten und einfachere Architektur.

---

## Non-Goals (v1)

Explicitly out of scope for this PRD:
- Active-Directory-Anbindung für SSO (geplant für v2)
- E-Mail-Benachrichtigungen (Mitarbeiter nutzen UI für Statusupdates)
- Knowledge Base / FAQ-System (kann später ergänzt werden)
- SLA-Tracking und Eskalationsregeln (vorerst manuell durch IT)
- Mobile App (Responsive Web-App reicht für v1)
- Reporting-Dashboard mit Charts (einfache Listen-Views genügen)
- Ticket-Vorlagen / Wiederverwendbare Antworten (manuelles Copy-Paste vorerst ok)
- Automatische Ticket-Zuweisung basierend auf Skills (manuelle Zuweisung)

---

## Interface Specifications

### UI States

#### Ticket-Liste (Dashboard)
- **Leere Liste:** "Keine offenen Tickets. Klicken Sie auf 'Neues Ticket', um eine Anfrage zu stellen."
- **Laden:** Skeleton-Loader mit animierten Platzhaltern
- **Fehler:** "Tickets konnten nicht geladen werden. Bitte versuchen Sie es erneut."
- **Erfolg:** Liste der Tickets mit Prioritätsfarben, Sortierbaren Spalten

#### Ticket-Detail
- **Geladen:** Vollständige Info mit Kommentar-History, Timeline
- **Wartet auf Daten:** "Lädt Details..."
- **Nicht gefunden:** "Ticket nicht gefunden. Es wurde möglicherweise gelöscht."
- **Keine Berechtigung:** "Sie haben keine Berechtigung, dieses Ticket zu sehen."

#### Toast-Benachrichtigungen
- **Erfolg:** "Ticket erstellt: TICK-2026-0001"
- **Info:** "Status geändert zu 'In Bearbeitung'"
- **Warning:** "Maximale Dateigröße überschritten"
- **Error:** "Ticket konnte nicht gespeichert werden. Bitte versuchen Sie es erneut."

### Accessibility (WCAG 2.1 AA)
- Alle interaktiven Elemente sind per Tastatur erreichbar (Tab, Enter, Space)
- Ausreichende Farbkontraste (min. 4.5:1 für Text)
- ARIA-Labels für dynamische Inhalte
- Screenreader-kompatible Struktur ( Überschriften, Listen, Tabellen)
- Fokus-Indikator sichtbar in allen Farbmodi
- Animationen können via `prefers-reduced-motion` deaktiviert werden

### Animationen
```css
/* Statusänderung */
.ticket-card {
    transition: all 0.3s ease;
    border-left: 4px solid transparent;
}

.ticket-card.status-changed {
    animation: highlight 1s ease-out;
}

@keyframes highlight {
    0% { background-color: rgba(59, 130, 246, 0.1); }
    100% { background-color: transparent; }
}

/* Toast */
.toast-enter {
    animation: slideIn 0.3s ease-out;
}

@keyframes slideIn {
    from { transform: translateX(100%); opacity: 0; }
    to { transform: translateX(0); opacity: 1; }
}
```

---

## Documentation Requirements

- [ ] Benutzerhandbuch für Endnutzer (PDF/HTML)
- [ ] Admin-Dokumentation für IT-Support
- [ ] API-Dokumentation (OpenAPI/Swagger)
- [ ] Deployment-Anleitung (Docker Compose für Entwicklung)
- [ ] Backup- und Restore-Prozedur
- [ ] Technische Architekturübersicht
- [ ] Lizenzübersicht der verwendeten Libraries

---

## Open Questions

| Question | Owner | Due Date | Status |
|----------|-------|----------|--------|
| Welche konkreten Kategorien werden benötigt? | Product Owner | Vor Entwicklungsstart | Offen |
| Maximalgröße für Dateianhänge festlegen | Product Owner | Vor Entwicklungsstart | Offen |
| Wie werden Benutzer initial erstellt? (CSV-Import, Manuell, AD-Sync später) | Tech Lead | Vor Entwicklungsstart | Offen |
| Hosting-Umgebung确定 (On-Prem Server, Cloud, Docker)? | DevOps | Vor Deployment | Offen |

---

## Appendix

### Glossar
- **Blazor Hybrid:** Kombination aus Blazor Server und ggf. Blazor WebAssembly
- **SignalR:** Microsoft-Bibliothek für Echtzeit-Web-Kommunikation
- **EF Core:** Entity Framework Core, ORM für .NET
- **TailwindCSS:** Utility-First CSS Framework
- **Priority:** Berechnete Priorität (1-4) für Sortierung
- **Severity:** Vom Benutzer gewählter Schweregrad
- **Status:** Aktueller Bearbeitungsstatus des Tickets

### Referenzen
- [Blazor Dokumentation](https://docs.microsoft.com/aspnet/core/blazor)
- [SignalR Dokumentation](https://docs.microsoft.com/aspnet/core/signalr)
- [EF Core Dokumentation](https://docs.microsoft.com/ef/core)
- [TailwindCSS Dokumentation](https://tailwindcss.com/docs)
- [WCAG 2.1 Guidelines](https://www.w3.org/WAI/WCAG21/quickref/)

### Todo nach PRD-Freigabe
- [ ] Architecture Decision Records (ADRs) schreiben
- [ ] Swagger/OpenAPI-Spezifikation erstellen
- [ ] Wireframes/Prototypen erstellen
- [ ] Entwicklungsumgebung einrichten
- [ ] CI/CD-Pipeline konfigurieren
- [ ] Erste Iteration planen
