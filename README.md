# SyncVault

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](#technology-stack)
[![React 18](https://img.shields.io/badge/React-18-087EA4?logo=react&logoColor=white)](#technology-stack)
[![Vite 8](https://img.shields.io/badge/Vite-8-646CFF?logo=vite&logoColor=white)](#technology-stack)
[![SQLite](https://img.shields.io/badge/SQLite-003B57?logo=sqlite&logoColor=white)](#technology-stack)

SyncVault is a file synchronization prototype for keeping folders in sync across devices through a central server. It combines an ASP.NET Core API, a browser dashboard for managing devices and folders, and a .NET console agent that watches the local file system.

[Quick start](#quick-start) · [Architecture](#architecture) · [API reference](#api-reference) · [Project status](#project-status)

> [!IMPORTANT]
> SyncVault is intended for local development. File-content transfer is incomplete, and JWT issuance is implemented ahead of bearer-token enforcement. Keep the API on localhost and use disposable data.

## ✨ Features

- **Accounts and sessions** — Register and sign in with email and password. The server hashes passwords with PBKDF2 and issues JWT access tokens and refresh tokens.
- **Devices and folders** — Register, rename, and deactivate devices. Create sync folders and associate each subscribed device with a local path.
- **File metadata and sync jobs** — Track relative paths, sizes, content hashes, and file versions. The sync engine records conflicts and queues download jobs for other subscribed devices when it accepts a change.
- **Conflict resolution** — The sync engine supports keeping the client version, keeping the server version, or keeping both as copies.
- **Background monitoring** — The console agent watches a local folder, hashes changed files with SHA-256, and polls the API for pending jobs every 10 seconds.

## Quick start

### Prerequisites

- .NET 10 SDK
- Node.js **20.19+ on the 20.x line** or **22.12+**, with npm

Run the API and web dashboard in separate terminals from the repository root.

### 1. Initialize SQLite and start the API

The API uses Entity Framework Core migrations. Install the EF CLI once, then apply the checked-in migrations:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.10
Set-Location src/Server/Api
dotnet ef database update
```

In the same terminal, generate a development signing key and start the HTTP launch profile:

```powershell
$env:JwtSettings__Secret = [Convert]::ToBase64String([Guid]::NewGuid().ToByteArray() + [Guid]::NewGuid().ToByteArray())
dotnet run --launch-profile http
```

The API listens at `http://localhost:5186`. Run migrations and start the API from the same directory so both resolve the default relative database path to the same file.

### 2. Start the web dashboard

```powershell
Set-Location src/Client/Web
npm ci
npm run dev
```

Open [localhost:4173](http://localhost:4173). Register an account, sign in, then use the dashboard to register a device, create a sync folder, and subscribe the device to that folder. Vite proxies requests under `/api` to the local API.

### 3. Explore the experimental console agent

From the repository root, with the API running:

```powershell
$env:API_BASE_URL = 'http://localhost:5186'
dotnet run --project src/Client/App
```

Sign in with the account created in step 2. On first run, the client saves its session and a placeholder folder mapping in its own SQLite database. See [Project status](#project-status) for the remaining integration work.

## Architecture

```mermaid
flowchart LR
    Web["React web dashboard"] -->|"/api via Vite proxy"| API["ASP.NET Core API"]
    Agent[".NET console agent"] -->|"HTTP API and job polling"| API
    Agent --> Local["File watcher and local SQLite state"]
    API --> Application["Application services and sync engine"]
    Application --> Domain["Domain entities and repository interfaces"]
    API --> ServerDB["EF Core and server SQLite"]
```

| Directory | Responsibility |
| --- | --- |
| [`src/Server/Api`](src/Server/Api) | HTTP controllers, EF Core repositories, SQLite migrations, and server startup |
| [`src/Server/Application`](src/Server/Application) | Authentication and token issuance, device and folder operations, file metadata, and sync orchestration |
| [`src/Server/Domain`](src/Server/Domain) | Accounts, devices, folders, subscriptions, file records, jobs, and conflicts |
| [`src/Client/App`](src/Client/App) | Console entry point and background service registration |
| [`src/Client/Core`](src/Client/Core) | First-run setup, API calls, local metadata, file watching, hashing, and job polling |
| [`src/Client/Web`](src/Client/Web) | Browser dashboard, routes, and development proxy |

### Technology stack

| Area | Technologies |
| --- | --- |
| Server | C#, .NET 10, ASP.NET Core controllers, EF Core 10, SQLite |
| Console agent | .NET Generic Host, background services, `FileSystemWatcher`, SQLite |
| Web dashboard | React 18, React Router 6, Vite 8, Framer Motion, React Icons |
| Authentication primitives | PBKDF2-SHA256 password hashing, HS256 JWT access tokens, random refresh tokens |

## ⚙️ Configuration

| Setting | Component | Purpose |
| --- | --- | --- |
| `ConnectionStrings__DefaultConnection` | API | SQLite connection string. Defaults to `Data Source=syncvault.db`. |
| `JwtSettings__Secret` | API | HS256 signing secret. Set a development value in the API terminal. |
| `JwtSettings__Issuer`, `JwtSettings__Audience` | API | Issuer and audience claims for access tokens. Defaults come from the API settings files. |
| `API_BASE_URL` | Console agent | API base address. Defaults to `http://localhost:5186`. |
| [`vite.config.js`](src/Client/Web/vite.config.js) | Web dashboard | Sets the development port to `4173` and the API proxy target to `http://localhost:5186`. |

The console agent uses `local_syncvault.db` in its working directory for local session and folder state.

## API reference

All routes below are relative to `/api`. Linked controllers define the JSON request fields and response behavior.

| Controller | Method and route | Purpose |
| --- | --- | --- |
| [Auth](src/Server/Api/Controllers/AuthController.cs) | `POST /auth/register`, `POST /auth/login`, `POST /auth/refresh` | Create an account, sign in, or refresh tokens |
| [Devices](src/Server/Api/Controllers/DevicesController.cs) | `POST /devices`, `GET /devices/user/{userId}` | Register a device or list a user's devices |
| Devices | `PUT /devices/{deviceId}/rename`, `DELETE /devices/{deviceId}?userId={userId}` | Rename or deactivate a device |
| [Sync folders](src/Server/Api/Controllers/SyncFoldersController.cs) | `POST /syncfolders`, `GET /syncfolders/user/{userId}` | Create or list sync folders |
| Sync folders | `POST /syncfolders/{syncFolderId}/subscribe`, `GET /syncfolders/device/{deviceId}/subscriptions`, `DELETE /syncfolders/subscriptions/{subscriptionId}?userId={userId}` | Manage device subscriptions |
| [Files](src/Server/Api/Controllers/FilesController.cs) | `POST /files`, `GET /files/folder/{syncFolderId}?userId={userId}`, `DELETE /files/{fileRecordId}?userId={userId}` | Register, list, or delete file metadata |
| [Sync](src/Server/Api/Controllers/SyncController.cs) | `POST /sync/process-change`, `GET /sync/pending?deviceId={deviceId}`, `POST /sync/conflicts/{conflictId}/resolve` | Process a file change, poll pending jobs, or apply a conflict decision |

## Project status

| Area | Current implementation |
| --- | --- |
| File transfer | File endpoints handle metadata. Pending jobs reference a placeholder download route. |
| Console agent | First-run setup creates a placeholder server folder ID. The outgoing worker still uses empty user and folder IDs. End-to-end sync remains in development. |
| Web activity | The activity page displays sample events. |
| API access control | The API issues tokens during sign-in and refresh. Bearer authentication and authorization enforcement remain to be wired into the request pipeline. |

## 🛠️ Build

Build the .NET solution from the repository root:

```powershell
dotnet build SyncVault.slnx
```

Build the browser bundle from the repository root after installing the web dependencies:

```powershell
Set-Location src/Client/Web
npm run build
```

Vite writes the bundle to `src/Client/Web/dist`. Run `npm run serve` from the web directory to preview it locally.
