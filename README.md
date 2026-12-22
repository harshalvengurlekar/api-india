# api-india
An open source API for data related to India

See [PLAN.md](PLAN.md) for the roadmap. Code is MIT; data is CC BY 4.0 (see [ATTRIBUTION.md](ATTRIBUTION.md)).

## Run locally

Needs the .NET 10 SDK.

```
dotnet run --project src/ApiIndia.Api
```

The API listens on http://localhost:5163 (try `/v1/status`; OpenAPI at `/openapi/v1.json`).

```
dotnet test
```

## Endpoints

All are read-only and return approved records only. Lists take `?page=` and `?pageSize=` (max 200).
In development, browse and try them at http://localhost:5163/scalar or http://localhost:5163/swagger.

| Path | Returns |
|---|---|
| `/v1/states`, `/v1/states/{code}` | States and union territories |
| `/v1/states/{code}/districts`, `/v1/districts/{code}` | Districts |
| `/v1/districts/{code}/subdistricts`, `/v1/subdistricts/{code}` | Sub-districts (talukas) |
| `/v1/subdistricts/{code}/villages`, `/v1/villages/{code}` | Villages |
| `/v1/states/{code}/cities`, `/v1/cities/{code}` | Cities and towns |

## Database

Needs a local PostgreSQL database named `api_india`. Keep the password out of the repo by storing the full connection string in user secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:ApiIndia" "Host=localhost;Port=5432;Database=api_india;Username=postgres;Password=<your password>;Timeout=10" --project src/ApiIndia.Api
```

Then run the API and open `/v1/status/db`; it returns `ok` when the database is reachable.

Create or update the tables:

```powershell
dotnet tool restore
```

```powershell
dotnet ef database update --project src/ApiIndia.Api
```

The migrations create every table.
