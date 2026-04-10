# Agroclimatic Integration System — Architecture Documentation

## System Overview

The Agroclimatic Integration System is a multi-layered .NET Framework application designed to collect, aggregate, and distribute agricultural weather data from multiple external APIs. The system follows a classic N-Tier architecture with clear separation of concerns across four main layers.

### Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                        External APIs                             │
│  FieldClimate  |  CleverFarm  |  WeatherLink  |  WiseConn       │
└────────────┬────────────────────────────────────────────────────┘
             │ HTTP/REST with HMAC-SHA256 / API Key Authentication
             │
┌────────────▼────────────────────────────────────────────────────┐
│            BUSINESS LOGIC LAYER (AgroclimaticoIntegracion.BL)   │
│                                                                  │
│  ┌──────────────────┐  ┌──────────────────┐  ┌──────────────┐  │
│  │ FieldClimate     │  │ CleverFarm       │  │ WeatherLink  │  │
│  │ (METOS API)      │  │ (Precision Agr.) │  │ (Weather)    │  │
│  └───────┬──────────┘  └────────┬─────────┘  └──────┬───────┘  │
│          │                      │                    │           │
│  ┌──────────────────┐  ┌──────────────────────────────────────┐ │
│  │ WiseConn         │  │ JSON Config Files                    │ │
│  │ (IoT Sensors)    │  │ ParAPI.json · ParRegion.json         │ │
│  └──────────────────┘  │ ParComuna.json · ParGeneral.json     │ │
│                        └──────────────────────────────────────┘ │
│                                                                  │
│  ┌──────────────────────────────────────────────────────────┐   │
│  │              Data Transformation Layer                    │   │
│  │  EMA (Weather Stations) | Farm.cs | FarmSensor.cs        │   │
│  │  Aggregation | Normalization | Validation                │   │
│  └────────────────────────┬─────────────────────────────────┘   │
│                           │                                      │
│  ┌────────────────────────▼─────────────────────────────────┐   │
│  │         Measurement Data Processing                      │   │
│  │  Measure.cs | Data.cs | Zone.cs                         │   │
│  └────────────────────────┬─────────────────────────────────┘   │
└────────────────────────────┼─────────────────────────────────────┘
                             │
               ┌─────────────┴──────────────┬──────────────┐
               │                            │              │
┌──────────────▼───────────┐  ┌─────────────▼──────┐  ┌───▼──────────────┐
│  SERVICE LAYER           │  │ UI LAYER            │  │ TASK SCHEDULER   │
│  Windows Service         │  │ WinForms            │  │ Worker           │
│  Scheduled Processing    │  │ Configuration       │  │ Daily Process    │
│  3 Timers: 15/30/60 min  │  │ Monitoring          │  │ .NET 6.0         │
└────────────┬─────────────┘  └─────────────┬───────┘  └───┬─────────────┘
             │                              │              │
             └──────────────┬───────────────┴──────────────┘
                            │
                  ┌─────────▼──────────┐
                  │  DATA ACCESS LAYER │
                  │  Inguz.Net         │
                  │  SQL Server        │
                  │  SQLite            │
                  │  MySQL             │
                  └────────────────────┘
```

---

## Layer Architecture

### 1. Business Logic Layer (AgroclimaticoIntegracion.BL)

**Location:** `src/AgroclimaticoIntegracion.BL/`

Handles all external API communication, data transformation, and domain logic.

#### Weather Provider Integrations

| Provider | File | Authentication | Key Classes |
|----------|------|----------------|-------------|
| FieldClimate/METOS | `FieldClimate.cs` | HMAC-SHA256 | `MetosHttpHandler` |
| CleverFarm | `CleverFarm.cs` | API Key (URL) | `HttpClient` |
| WeatherLink | `WeatherLink.cs` | API Key (header) | `HttpClient` |
| WiseConn | `WiseConn.cs` | API Key (header) | `HttpClient` |

##### FieldClimate Integration — HMAC-SHA256

```csharp
// Async data consumption with HMAC signature via MetosHttpHandler
private static async Task<string> consumirServicio(
    string publicKey, string privateKey, string pathService)
{
    // 1. Initialize handler with HMAC credentials
    var handler = new MetosHttpHandler(new HttpClientHandler());
    handler.PublicKey  = publicKey;
    handler.PrivateKey = privateKey;

    // 2. Retrieve API endpoint configuration from ParAPI.json
    var apiConfig  = ParAPI.txTraer("FIELDCLIMATE");
    handler.ApiUri = new Uri(apiConfig[0].IPoURL);

    // 3. Execute request — HMAC signing happens automatically in the pipeline
    var client   = new HttpClient(handler);
    var response = await client.GetAsync(pathService);

    return await response.Content.ReadAsStringAsync();
}
```

**HMAC-SHA256 signature scheme:**
- Public Key: station identifier
- Private Key: authentication secret
- Signed string: `{method}{path}{timestamp}`
- Header: `Authorization: hmac {publicKey}:{timestamp}:{signature}`

#### Domain Model Classes

| Class | Purpose | Storage |
|-------|---------|---------|
| `EMA` | Automatic Weather Station definition | `EMA.json` |
| `Farm` | Agricultural operation / farm | `FARM_SENSOR.json` |
| `FarmSensor` | Farm-to-sensor relationship | `FARM_SENSOR.json` |
| `Zone` | Geographic / climate zone | `ParRegion.json` |
| `Measure` | Individual measurement reading | Indexed by time/date |
| `Account` | Organization account | `ParGeneral.json` |

#### Configuration Classes

| Class | Purpose | File |
|-------|---------|------|
| `ParGeneral` | System-wide parameters | `ParGeneral.json` |
| `ParAPI` | API endpoint configurations | `ParAPI.json` |
| `ParRegion` | Regional definitions | `ParRegion.json` |
| `ParComuna` | District / municipal data | `ParComuna.json` |

#### Supporting Classes

- `Data.cs` — JSON file I/O and serialization
- `Log.cs` — Application logging utility (Mutex-protected)
- `General.cs` — Common utility functions and timezone helpers
- `ControlArchivoHorario.cs` — File processing state tracking
- `TareaProgramada.cs` — Scheduled task orchestration
- `ConfiguracionEMA.cs` — Weather station configuration management

---

### 2. Data Access Layer (Inguz.Net)

**Location:** `src/Inguz.Net/`

Shared infrastructure library used by all projects. Implements a **Facade pattern** over ADO.NET, exposing a single `DB` class regardless of the underlying database engine.

```
Inguz.Net/
├── DB.cs            # Facade entry point — multi-DB abstraction
├── Exception.cs     # Custom exception types
├── Operacion.cs     # Operation / transaction management
├── Pagina.cs        # UI pagination utilities
└── Properties/
    └── AssemblyInfo.cs
```

```csharp
public class DB
{
    private static string connString =
        ConfigurationManager.AppSettings.Get("CONNECTIONSTRING");
    private static string baseDatos =
        ConfigurationManager.AppSettings.Get("BBDD");

    // All database operations exposed as static methods
    // Internally routes to SqlServer / SQLite / MySQL adapter
}
```

> **Note:** The database layer is optional. The system can operate entirely with JSON file storage — the connection string is only required if database persistence is enabled.

---

### 3. Service Layer (Windows Service)

**Location:** `src/AgroclimaticoIntegracion.Service/`

```
AgroclimaticoIntegracion.Service/
├── ServiceAgroclimaticoIntegracion.cs          # Service implementation
├── ServiceAgroclimaticoIntegracion.Designer.cs # Designer-generated code
├── ProjectInstaller.cs                          # Windows Service installer
├── Program.cs                                   # Service host bootstrap
└── App.config                                   # Service configuration
```

#### Service Lifecycle

```
OnStart()
  ├─ Load configuration from App.config
  ├─ Initialize logging
  ├─ Verify API credentials in EMA.json
  └─ Start 3 independent timer threads (15 / 30 / 60 min)

OnStop()
  ├─ Signal all timers to stop
  ├─ Flush pending log entries
  └─ Release resources

Per-Timer Loop
  ├─ Check if interval has elapsed
  ├─ Invoke TareaProgramada for that interval
  ├─ Process data from all enabled providers
  ├─ Handle errors + retry logic
  └─ Write normalized CSV to output directory
```

#### Installation

```powershell
# Install (elevated prompt required)
InstallUtil.exe AgroclimaticoIntegracion.Service.exe

net start ServiceIntegracionAgroclimatico
net stop  ServiceIntegracionAgroclimatico

# Uninstall
InstallUtil.exe /u AgroclimaticoIntegracion.Service.exe
```

---

### 4. User Interface Layer (WinForms)

**Location:** `src/AgroclimaticoIntegracion.UI/`

Desktop application for configuration, monitoring, and manual data operations.

```
AgroclimaticoIntegracion.UI/
├── mdiPrincipal.cs              # Main MDI container
├── fConsultarServicio.cs        # Service status monitor
├── fParametrosGenerales.cs      # System configuration
├── fParametrosAPI.cs            # API endpoint management
├── fConfiguracionEMA.cs         # Weather station setup
├── fAsignarSensorToFarm.cs      # Sensor-to-farm assignment
├── fGenerarArchivosManual.cs    # Manual file generation / export
└── UI/
    ├── ComboboxItem.cs
    └── ListItem.cs
```

**Key forms:**

- **fParametrosGenerales** — update frequency, data retention, regional settings
- **fParametrosAPI** — add/edit API endpoints, provider selection, timeout config
- **fConfiguracionEMA** — create/edit weather stations, configure API credentials, test connectivity
- **fAsignarSensorToFarm** — link sensors to farms, define measurement zones
- **fGenerarArchivosManual** — trigger immediate data collection and CSV export

---

### 5. Task Scheduler Worker

**Location:** `src/AgroclimaticoIntegracion.TaskSch/`

Lightweight .NET 6.0 console application run daily by Windows Task Scheduler. Processes the previous day's data — handles corrections and any records missed by the Windows Service.

```
AgroclimaticoIntegracion.TaskSch/
├── Program.cs     # Entry point
└── App.config     # Worker configuration
```

#### Execution Flow

```
Scheduled Trigger (Daily at 02:00)
  ├─ Load configuration from App.config
  ├─ Verify API connectivity
  ├─ For each enabled weather provider:
  │   ├─ Retrieve EMA list and credentials
  │   ├─ Call provider-specific integration
  │   ├─ Normalize response to internal Measure format
  │   ├─ Validate measurements (range, timestamp, required fields)
  │   └─ Write to JSON state files
  ├─ Update ControlArchivoHorario.json
  ├─ Log execution summary
  └─ Exit (no persistent process)
```

---

## Data Flow

### Configuration Loading

```
App.config
  ↓ file paths, GMT offset, service settings
Load JSON configuration files:
  └─ ParGeneral.json     ← system-wide parameters
  └─ ParAPI.json         ← API endpoints per provider
  └─ EMA.json            ← weather station list + credentials
  └─ FARM_SENSOR.json    ← station-to-farm relationships
```

### Data Collection Cycle (TareaProgramada)

```
Start collection
  ├─ Query ParAPI.json for enabled providers
  ├─ FieldClimate:
  │   ├─ GET /user/stations  →  station list
  │   ├─ GET /data/{station} →  measurements per station
  │   └─ Transform to internal Measure format
  ├─ CleverFarm:
  │   ├─ Authenticate with API key
  │   └─ Retrieve farm-level metrics
  ├─ WeatherLink / WiseConn:
  │   └─ Similar pattern — API key auth, normalize response
  ├─ Aggregate all Measure records
  ├─ Update ControlArchivoHorario.json (processing state)
  └─ Write normalized CSV files to output directory
```

### JSON Storage Schema

```
EMA.json
├─ StationId
├─ Name
├─ Coordinates (lat/lon)
├─ ProviderType
├─ ApiCredentials   ← placeholders in portfolio version
└─ LastUpdateTimestamp

FARM_SENSOR.json
├─ FarmId
├─ SensorId
├─ MeasurementType
└─ StartDate

ControlArchivoHorario.json
├─ LastProcessedDate
├─ LastSuccessfulRun
├─ FailureCount
└─ NextScheduledRun
```

---

## Security Architecture

### Authentication per Provider

**FieldClimate — HMAC-SHA256 (`DelegatingHandler`)**
```csharp
var dataToSign = method + path + timestamp;
var signature  = HMAC-SHA256(dataToSign, privateKey);
// Request header: Authorization: hmac {publicKey}:{timestamp}:{signature}
```

**CleverFarm / WeatherLink / WiseConn — API Key**
```
Authorization: Bearer {API_KEY}
// or
X-API-Key: {API_KEY}
```

### Credential Management

- API keys stored in `EMA.json` — excluded from version control via `.gitignore`
- Connection strings in `App.config` — protectable via Windows DPAPI
- Credentials never written to log files
- File permissions: SYSTEM and Administrators accounts only

---

## Configuration Management

### Configuration Hierarchy

```
1. Default values (code)
   ↓
2. App.config / appsettings.json  (project level)
   ↓
3. Environment variables          (deployment level)
   ↓
4. JSON config files              (runtime: EMA.json, ParAPI.json, ...)
   ↓
5. Database settings              (optional)
```

### Timezone Handling

Chile operates on CLT (UTC-4) / CLST (UTC-3) depending on the season. All timestamps are adjusted using the configured GMT offset before file naming and data aggregation:

```xml
<add key="GMT" value="-4"/>  <!-- CLT  — standard time -->
<add key="GMT" value="-3"/>  <!-- CLST — daylight saving -->
```

---

## Error Handling & Resilience

### Retry Strategy

```
Failed API Request
  ├─ Log error with provider and station context
  ├─ Wait 300 seconds
  ├─ Retry (max 3 attempts)
  └─ If still failed:
      ├─ Record failure in ControlArchivoHorario.json
      └─ Continue with next provider (no crash)
```

### Concurrency Safety

Three timers run in parallel inside the Windows Service. All log write operations are protected by a `Mutex` to prevent race conditions in the shared log file.

### Logging Format

```
[2024-04-09 14:30:45.123] [INFO]  [FieldClimate] Retrieved 150 measurements — Station EMA001
[2024-04-09 14:30:46.887] [WARN]  [CleverFarm]  Retry 1/3 — timeout on farm CF-042
[2024-04-09 14:30:52.001] [ERROR] [WeatherLink]  Max retries exceeded — station WL-007
```

---

## Extension Points

### Adding a New Weather Provider

**1. Create provider class in `AgroclimaticoIntegracion.BL/`**

```csharp
public class NewProvider
{
    public async Task<List<Measure>> GetMeasurementsAsync(EMA station)
    {
        // Implement API integration
        // Return normalized List<Measure>
    }
}
```

**2. Register in `ParAPI.json`**

```json
{
  "ProviderId": "NEW_PROVIDER",
  "IPoURL": "https://api.newprovider.com",
  "AuthType": "API_KEY",
  "Enabled": true
}
```

**3. Add dispatch in `TareaProgramada.cs`**

```csharp
case "NEW_PROVIDER":
    var provider = new NewProvider();
    measures = await provider.GetMeasurementsAsync(station);
    break;
```

---

## Deployment

### Development

- Windows machine with Visual Studio 2019+
- JSON config files in `config/` (excluded from git)
- API credentials per provider in `EMA.json` (excluded from git)
- SQL Server LocalDB optional

### Production

- Windows Server with .NET Framework 4.5.2+ and .NET 6.0 Runtime
- Windows Service running as Network Service account
- Protected `App.config` (Windows DPAPI)
- Centralized logging to a file share
- Scheduled Task backup worker registered via `schtasks`

### Deployment Checklist

- [ ] Configure production API keys in `EMA.json`
- [ ] Update connection string in `App.config` (if database enabled)
- [ ] Set folder permissions (read/write for service account)
- [ ] Register Windows Service via `InstallUtil`
- [ ] Register daily Task Scheduler job via `schtasks`
- [ ] Test API connectivity from production server before go-live
- [ ] Configure log rotation (max 10 MB, 30-day retention)
- [ ] Set correct `GMT` offset for deployment region
- [ ] Document backup strategy for `Data/` folder

---

*Last updated: April 2026*
