# Agroclimatic Integration Platform

> **Multi-provider agroclimatic data integration system** — collects, normalizes, and distributes weather station data from heterogeneous APIs across agricultural operations in South America.

[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.5.2-512BD4?logo=dotnet)](https://dotnet.microsoft.com)
[![.NET](https://img.shields.io/badge/.NET-6.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows-blue)](https://www.microsoft.com/windows)

---

## Overview

Built for an agricultural services company operating **Automatic Weather Stations (EMA — Estaciones Meteorológicas Automáticas)** across vineyard and crop production zones in Chile. The business need: consolidate meteorological data from four incompatible third-party APIs into a single normalized output format, delivered reliably on 15, 30, and 60-minute intervals — 24/7, unattended.

**Core flow:**

```
[Field Weather Stations]
        │
        ▼
[4 External APIs] ─────── FieldClimate · CleverFarm · WeatherLink · WiseConn
        │
        ▼
[Integration Layer] ────── Normalize → Aggregate → Schedule
        │
        ▼
[CSV Output Files] ──────── EMA001-20240315.csv        (hourly)
                             EMA001h20240315.csv        (sub-hourly: 15/30 min)
        │
        ▼
[Downstream Systems] ────── Irrigation models · agronomic advisory · ETo calculation
```

---

## Architecture

Five components organized as a mono-repo, following a classic **N-Tier architecture**:

```
┌─────────────────────────────────────────────────────────────┐
│  PRESENTATION LAYER                                         │
│  AgroclimaticoIntegracion.UI  (WinForms, .NET 4.5.2)        │
│  → Station / sensor / API configuration                     │
│  → Manual operations: generate files, monitor service       │
└──────────────────────────┬──────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────────┐
│  BUSINESS LOGIC LAYER                                       │
│  AgroclimaticoIntegracion.BL  (Class Library, .NET 4.5.2)   │
│  → Provider integrations: FieldClimate, CleverFarm,         │
│    WeatherLink, WiseConn                                    │
│  → Domain entities: EMA, FarmSensor, Measure, Zone, Log     │
└──────────┬─────────────────────────┬────────────────────────┘
           │                         │
           ▼                         ▼
┌──────────────────────┐   ┌────────────────────────────────┐
│  Windows Service     │   │  Task Scheduler Runner          │
│  .NET 4.5.2          │   │  .NET 6.0                      │
│  → 3 concurrent      │   │  → Daily batch job              │
│    timers:           │   │  → Processes previous day's     │
│    15 / 30 / 60 min  │   │    missing or corrected data    │
└──────────────────────┘   └────────────────────────────────┘
           │                         │
           └─────────────┬───────────┘
                         ▼
┌─────────────────────────────────────────────────────────────┐
│  DATA ACCESS LAYER                                          │
│  Inguz.Net  (Class Library, .NET 4.6.1)                     │
│  → Multi-database abstraction: SQL Server / SQLite / MySQL  │
│  → Facade pattern — single DB.cs entry point                │
└─────────────────────────────────────────────────────────────┘
```

### Design Patterns

| Pattern | Where applied |
|---|---|
| **Facade** | `Inguz.Net/DB.cs` — hides multi-database complexity behind a single class |
| **Strategy** | Each provider class (FieldClimate, CleverFarm, WeatherLink, WiseConn) encapsulates its own auth and parsing protocol, interchangeable |
| **Template Method** | CSV generation follows the same flow across all providers: fetch → parse → aggregate by station/interval → write file |
| **Repository-like** | `EMA`, `FarmSensor` entities own their load/persist operations against JSON files |

---

## External Integrations

| Provider | Auth Method | Data Collected | Interval |
|---|---|---|---|
| **FieldClimate (METOS)** | HMAC-SHA256 via custom `DelegatingHandler` | Full meteorological suite + ETo | Hourly |
| **CleverFarm** | API Key in URL | Rainfall, humidity, temperature | 15 / 30 min |
| **WeatherLink** | API Key header | Sensor type 11 — meteo variables | 15 min |
| **WiseConn** | `api_key` header | Wind, solar radiation, rain, RH, temperature by zone | 15 / 30 / 60 min |

### HMAC-SHA256 Authentication — FieldClimate

The FieldClimate integration signs every HTTP request using HMAC-SHA256 through a custom `DelegatingHandler` injected into the `HttpClient` pipeline — no third-party auth library required:

```csharp
// MetosHttpHandler — simplified illustration
protected override async Task<HttpResponseMessage> SendAsync(
    HttpRequestMessage request, CancellationToken cancellationToken)
{
    var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
    var method    = request.Method.Method;
    var path      = request.RequestUri.AbsolutePath;

    var dataToSign = method + path + timestamp;
    using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(PrivateKey));
    var signature  = Convert.ToHexString(
                         hmac.ComputeHash(Encoding.UTF8.GetBytes(dataToSign)));

    request.Headers.Add("Authorization", $"hmac {PublicKey}:{timestamp}:{signature}");
    return await base.SendAsync(request, cancellationToken);
}
```

---

## Project Structure

```
agroclimatic-integration-portfolio/
├── README.md
├── LICENSE
├── .gitignore
├── config/
│   └── appsettings.sample.json             ← Template — fill in your values
├── docs/
│   └── architecture.md                     ← Detailed technical documentation
└── src/
    ├── Inguz.Net/                           ← Multi-DB abstraction library
    ├── AgroclimaticoIntegracion.BL/         ← Business logic + provider integrations
    ├── AgroclimaticoIntegracion.Service/    ← Windows Service (.NET 4.5.2)
    ├── AgroclimaticoIntegracion.TaskSch/    ← Daily batch runner (.NET 6.0)
    └── AgroclimaticoIntegracion.UI/         ← WinForms configuration UI
```

---

## Output Format

Files deposited in configurable output folders, named by station and date:

```
EMA001-20240315.csv        ← hourly
EMA001h20240315.csv        ← sub-hourly (15 or 30 min)
```

CSV columns normalized across all providers:

```
station_id, timestamp, temp_avg, temp_min, temp_max,
humidity_avg, precipitation, wind_speed, wind_direction,
solar_radiation, eto
```

Empty fields represent absent readings — distinct from zero — an important agronomic distinction for irrigation and crop models.

---

## Getting Started

### Prerequisites

- Windows (Windows Service + Task Scheduler requirements)
- .NET Framework 4.5.2+ (BL, Service, UI)
- .NET 6.0 Runtime (TaskSch)
- Visual Studio 2019+ recommended
- API credentials for each weather provider you intend to use

### Configuration

```bash
# 1. Copy the config template
cp config/appsettings.sample.json config/appsettings.json

# 2. Edit appsettings.json with your values:
#    - API keys per provider
#    - Database connection string (optional — system runs JSON-only)
#    - Output folder paths
#    - GMT offset for your timezone
```

> ⚠️ `config/appsettings.json` is excluded by `.gitignore`. Never commit it.

### Install & Run the Windows Service

```powershell
# Build first, then from an elevated prompt:
InstallUtil.exe .\src\AgroclimaticoIntegracion.Service\bin\Release\AgroclimaticoIntegracion.Service.exe

net start ServiceIntegracionAgroclimatico

# To uninstall:
net stop ServiceIntegracionAgroclimatico
InstallUtil.exe /u .\src\AgroclimaticoIntegracion.Service\bin\Release\AgroclimaticoIntegracion.Service.exe
```

### Register the Daily Batch (Task Scheduler)

```powershell
schtasks /Create `
  /TN "AgroclimaticDailyBatch" `
  /TR "C:\Services\AgroclimaticoIntegracion.TaskSch.exe" `
  /SC DAILY /ST 02:00 `
  /RU SYSTEM
```

---

## Tech Stack

| Component | Technology |
|---|---|
| Business Logic / Windows Service | .NET Framework 4.5.2, C# |
| Task Scheduler Runner | .NET 6.0, C# |
| Data Access Library | .NET Framework 4.6.1, ADO.NET |
| Supported Databases | SQL Server, SQLite, MySQL |
| HTTP Client | `System.Net.Http.HttpClient` + custom `DelegatingHandler` |
| JSON Serialization | Newtonsoft.Json |
| Scheduling | `System.Timers.Timer` + `Microsoft.Win32.TaskScheduler` |
| UI | Windows Forms (MDI layout) |
| Configuration | External JSON files — no hardcoded credentials |
| Concurrency | Mutex-protected logging, parallel independent timers |

---

## Key Engineering Decisions

**Why ADO.NET instead of an ORM?**
The client's environment included three different databases across deployment sites (SQL Server at the main office, SQLite for standalone field laptops, MySQL at a secondary location). Building `Inguz.Net` as a thin abstraction layer gave full control over query execution without ORM overhead — a deliberate tradeoff for operational flexibility across heterogeneous environments.

**Why .NET 4.5.2 for the Windows Service?**
The original target ran on Windows Server 2008 R2. The `TaskSch` component was introduced later on a newer server using .NET 6.0 — demonstrating incremental modernization without disrupting the stable production service.

**Why external JSON configuration?**
Credentials and paths vary per deployment site. Externalizing everything into JSON files allows deploying the same binaries across multiple client environments by swapping a single config file — no recompilation needed.

**Why custom `DelegatingHandler` for HMAC auth?**
Keeping authentication logic in the HTTP pipeline ensures every request is signed transparently, without cluttering business logic classes with auth concerns. It also makes the handler unit-testable in isolation.

---

## About

Built as a freelance project for an agricultural services company in Chile. The system ran in production processing data from 30+ automatic weather stations across vineyard and crop zones.

> **Portfolio note:** this repository is a sanitized re-implementation written for portfolio purposes. It is based on my own original work, including the `Inguz.Net` helper library I created for the consultancy Inguz, and contains no client code, credentials or data.

**Author:** [Pedro Huaiquilaf](https://github.com/pedrohuaiquilaf-tech) — Senior API & Web Services Developer

---

## License

MIT — see [LICENSE](LICENSE)
