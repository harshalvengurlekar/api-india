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

Some tests need PostgreSQL. They use the connection string from [Database](#database) to create a temporary
`api_india_test_...` database, and delete it afterwards. Your `api_india` database is not touched.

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
| `/v1/categories` | Every category used by helplines |
| `/v1/categories/search?name=` | Categories whose name contains `name` |
| `/v1/helplines` | Every helpline, no filters |
| `/v1/helplines/national` | National helplines only |
| `/v1/helplines/search?name=&state=&category=&is24x7=&openFrom=&openTill=` | Helplines matching the filters given, all optional; `state` keeps national and that state's |
| `/v1/holidays` | Every holiday, no filters |
| `/v1/holidays/national?year=` | National holidays only |
| `/v1/holidays/date/{date}?state=` | Holidays on a date (`2027-01-26`), national plus the state's |
| `/v1/holidays/search?name=&state=&year=` | Holidays matching the filters given, all optional. `name` is part of the English, Hindi or local name; `state` keeps national and that state's |

`state` is the LGD state code (27 is Maharashtra); an unknown one gives 404. For national holidays, `year` defaults to the current year in India.
Helpline opening times are in Indian Standard Time. `openFrom` alone means open at that time, `openTill` alone means
still open until it, and both mean open for the whole period. 24x7 lines always match; lines with unknown hours never do. A national holiday is one on the central government's list.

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
