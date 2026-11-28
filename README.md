# ReMindHealth  
Eine KI‑gestützte Webanwendung zur automatischen Extraktion, Strukturierung und verständlichen Darstellung medizinischer Informationen aus Arztgesprächen.

**Status:** Hochschulprojekt, 2024/2025. Der Fokus lag auf dem End-to-End-Flow (Aufnahme → Transkription → KI-Extraktion → Darstellung) in einer Blazor-Server-Anwendung mit Integration externer KI-Dienste (AssemblyAI, Gemini). Unit Tests (xUnit, 44 Tests) decken die Domain-Services ab, inklusive Prüfung, dass Nutzer nur auf eigene Datensätze zugreifen.

---

##  Projektüberblick

ReMindHealth wurde im Rahmen eines Hochschulprojekts entwickelt und unterstützt Patientinnen und Patienten dabei, medizinische Inhalte aus Arztgesprächen besser zu verstehen und langfristig zu organisieren.  
Die Anwendung ermöglicht:

- das Aufnehmen von Arztgesprächen  
- die automatische Transkription  
- die KI‑gestützte Extraktion von Diagnosen, Symptomen und Terminen  
- die strukturierte Darstellung der Ergebnisse  
- die Verwaltung aller extrahierten und manuellen Termine  

Die Web‑App basiert auf **Blazor Server** und ist in mehreren Schichten (UI, Application, Domain, Infrastructure, Tests) organisiert.

---

##  Hauptfunktionen

###  Aufnahme & Transkription
- Sprachaufnahme direkt im Browser  
- Visuelle Aufnahme‑Animationen  
- Live‑Statusanzeige (bereit / Aufnahme läuft)  
- KI‑gestützte Transkription (AssemblyAI)  
- Möglichkeit zur manuellen Nachbearbeitung  

###  Automatische Zusammenfassungen
- KI‑Analyse der Transkription (Gemini)  
- Extraktion von:
  - Diagnosen  
  - Symptomen  
  - Empfehlungen  
  - Terminen  
- Medizinische Erklärungen in verständlicher Sprache  
- Favoriten‑Markierung  

###  Terminverwaltung
- Übersicht aller extrahierten und manuellen Termine  
- Farblogik für Fälligkeiten:
  - Rot = überfällig  
  - Orange = heute  
  - Blau = bald  
  - Grün = Zukunft  
- Detailansicht mit Uhrzeit, Ort, Beschreibung, Dauer, Teilnehmern  
- Modale für:
  - Termin hinzufügen  
  - Termin bearbeiten  
  - Termin löschen  

###  Krankheitensuche
- Suchfeld mit Animation  
- Lade‑Spinner  
- Medizinische Erklärungen in Abschnitten  
- Symptome, Diagnoseverfahren, Behandlung  
- Warnhinweise und wichtige Hinweise  

###  Zusammenfassungsübersicht
- Kartenlayout aller bisherigen Arztgespräche  
- Filter (alle, abgeschlossen, fehlgeschlagen, in Bearbeitung)  
- Detailansicht mit:
  - Transkript  
  - extrahierten Krankheiten  
  - extrahierten Terminen  
  - Notizen  

---

##  Architekturüberblick

Das Projekt ist in mehrere Schichten unterteilt:

```
ReMindHealth.sln
│
├── ReMindHealth (Blazor Web / UI)
├── ReMindHealth.Application (Business-Logik, Interfaces, Services, KI-Anbindung)
├── ReMindHealth.Domain (Modelle)
├── ReMindHealth.Infrastructure (Datenbankzugriff mit EF Core)
└── ReMindHealth.Tests (Unit Tests)
```

### **Application Layer**
Enthält die Interfaces **und** ihre Implementierungen, einschließlich der externen KI‑Dienste
(`ReMindHealth.Application/Services/Implementation/External`):

- `IAppointmentService`
- `IConversationService`
- `IUserService`
- `INoteService`
- `ITaskService`
- `IExtractionService`
- `IDiseaseSearchService`
- `ITranscriptionService`

Externe KI‑Dienste:
- `GeminiExtractionService`
- `GeminiDiseaseSearchService`
- `AssemblyAITranscriptionService`

### **Domain Layer**
Modelle (`ReMindHealth.Domain/Models`):
- `ApplicationUser`
- `Conversation`
- `ExtractedAppointment`
- `ExtractedNote`
- `ExtractedTask`

### **Infrastructure Layer**
Datenbankzugriff mit EF Core:
- `ApplicationDbContext`
- `UnitOfWork`
- Repositories
- EF‑Core‑Migrationen

### **Web Layer (Blazor Server)**
- UI‑Komponenten  
- Navigation  
- Authentifizierung  
- State‑Management  

---

##  Tech‑Stack

| Bereich  | Technologien                                   |
|--------  |------------------------------------------------|
| Frontend | Blazor Server, Razor Components, CSS‑Isolation |
| Backend  | ASP.NET Core, C#, EF Core, Identity            |
| KI       | Gemini API, AssemblyAI                         |
| DB       | PostgreSQL (EF Core, Npgsql)                   |
| Tools    | Figma, Trello, Discord, GitHub, Docker         |

---

##  Installation & Start

```bash
git clone https://github.com/mo-ayoubi/ReMindHealth.git
cd ReMindHealth
```

###  Lokal starten
Zugangsdaten nicht in `appsettings.Development.json` eintragen, sondern als User Secrets setzen:
```bash
cd ReMindHealth
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=remindhealth;Username=postgres;Password=<dein-passwort>"
dotnet user-secrets set "AssemblyAI:ApiKey" "<key>"
dotnet user-secrets set "Gemini:ApiKey" "<key>"
dotnet run
```

### Mit Docker starten
`.env.example` nach `.env` kopieren und die Werte eintragen (Postgres‑Passwort, AssemblyAI‑ und Gemini‑API‑Keys). Die Datei `.env` ist in `.gitignore` ausgeschlossen.
```bash
cp .env.example .env
docker-compose up --build
```
Die App ist danach unter http://localhost:5000 erreichbar.

### Deployment
Konfiguration für Deployment auf Render (`render.yaml`) vorhanden.

---

##  Team & Rollen

- **Jakob Gauch** – Projektorganisation, Figma‑Design, Logo, Value Proposition  
- **Fatih Aydin** – User Stories, User Tests, Frontend‑Unterstützung, Unit Tests  
- **Rama AlAboud** – Idee, Name, User Stories, KI‑Evaluierung, Unit Tests  
- **Rabie Aalilou** –  UI‑Entwicklung (Frontend)
- **Mohammad Ayoubi** – Architektur und technische Umsetzung: Backend, Datenbank, Services, KI‑Anbindung (Gemini, AssemblyAI), Docker, Deployment

---

## Lizenz
Dieses Projekt wurde im Rahmen eines Hochschulprojekts entwickelt.
Keine kommerzielle Nutzung ohne Genehmigung.
