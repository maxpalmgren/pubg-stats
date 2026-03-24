# PUBG Stats Solution

A two-project ASP.NET Core solution for PUBG player lookup:

- `PubgStatsApp`: backend API that talks to the official PUBG Developer API
- `PubgStats.Web`: frontend MVC dashboard for player stats and recent matches

## Prerequisites

- .NET SDK
- A PUBG Developer API key

## Configuration

Set the PUBG API key for the backend with user secrets, environment variables, or `appsettings.Development.json`.

Recommended for local development: .NET user secrets.

```powershell
dotnet user-secrets set "PUBG:ApiKey" "your-real-key" --project .\src\PubgStatsApp\PubgStatsApp.csproj
```

Alternative environment variable:

```powershell
$env:PUBG__ApiKey="your-api-key"
```

For GitHub or deployment, keep the repo value empty and provide the real key through your host's secret store or environment variables.

## Run

```powershell
dotnet restore .\PubgStats.sln --configfile .\NuGet.Config
dotnet run --project .\src\PubgStatsApp\PubgStatsApp.csproj
dotnet run --project .\src\PubgStats.Web\PubgStats.Web.csproj
```

The default local URLs are:

- API: `http://localhost:5072`
- Web UI: `http://localhost:5073`

## Visual Studio startup

If you're using Visual Studio 2022 17.11 or later, this repo includes a shared multi-project launch profile:

- `Run API + Web` in [PubgStats.slnLaunch](C:\Users\maxpa\Documents\Codex\PUBG-Stats\PubgStats.slnLaunch)

If it doesn't appear automatically, enable it in Visual Studio:

1. `Tools` -> `Options`
2. `Environment` -> `Preview Features`
3. Enable `Multi-project Launch Profiles`
4. Reopen the solution and choose `Run API + Web` from the startup profile dropdown

## API endpoints

- `GET /api/players/{platform}/{playerName}/stats`
- `GET /api/players/{platform}/{playerName}/matches?count=5`

## Notes

- Valid shard/platform values depend on PUBG support, for example `steam`, `xbox`, `psn`, or `kakao`.
- The frontend calls the backend API, so both projects should be running during local development.
