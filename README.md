# SmartSlot Backend

SmartSlot is an AI-powered team resource allocation system. The Manager enters project requirements, the Backend scores and suggests teams, and the Manager decides. The LLM only explains why a team was suggested and the workload risk.

**Live API / Swagger:** [https://smartslot.runasp.net/swagger](https://smartslot.runasp.net/swagger)  
**Live app:** [https://smartslot-fe.vercel.app](https://smartslot-fe.vercel.app)  
**Frontend repo:** [https://github.com/AnduinSmartslot/SmartSlot_FE](https://github.com/AnduinSmartslot/SmartSlot_FE)

## Branches

- `main`: default GitHub branch
- `deploy`: live deployment branch. Pushes to `deploy` run GitHub Actions and publish the API to MonsterASP.

## Demo accounts

| Role | Email | Password |
|---|---|---|
| Manager | `manager@smartslot.local` | `test123` |
| Admin | `admin@smartslot.local` | `test123` |

Employees are HR records. They do not sign in.

Forgot password is not complete. The API can issue a reset token, but the live system does not send email and does not return the token.

The LLM explanation is written in English.

## Documentation

| File | Content |
|---|---|
| [docs/SmartSlot_Project_Specification_EN.md](docs/SmartSlot_Project_Specification_EN.md) | Product specification |
| [docs/SmartSlot_Project_Specification_VN.md](docs/SmartSlot_Project_Specification_VN.md) | Đặc tả sản phẩm |
| [docs/SmartSlot_Database_Design_EN.md](docs/SmartSlot_Database_Design_EN.md) | Database design |
| [docs/SmartSlot_Database_Design_VN.md](docs/SmartSlot_Database_Design_VN.md) | Thiết kế database |
| [docs/SmartSlot_API_By_Role_EN.md](docs/SmartSlot_API_By_Role_EN.md) | APIs by role |
| [docs/SmartSlot_API_By_Role_VN.md](docs/SmartSlot_API_By_Role_VN.md) | API theo role |

## Run locally

Requirements: .NET 10 SDK and SQL Server.

1. Copy `SmartSlot.API/appsettings.Development.json.example` to `SmartSlot.API/appsettings.Development.json`.
2. Set the local SQL Server connection string.
3. Optional: set `Llm:ApiKey` or the environment variable `GROQ_API_KEY` / `LLM_API_KEY`. If the key is missing, the explanation API still returns a Backend fallback.
4. Create the schema and load demo data:

```powershell
sqlcmd -S .\MSSQLSERVER01 -I -i Scripts\SmartSlotSchema.sql
sqlcmd -S .\MSSQLSERVER01 -d SmartSlotDB -I -i Scripts\SmartSlotData.sql
```

`SmartSlotSchema.sql` creates `SmartSlotDB` if needed and recreates the tables. `SmartSlotData.sql` replaces the current rows with the exported demo data.

These two scripts are only for local testing. Do not run them against the live MonsterASP database.

5. Start the API:

```powershell
dotnet run --project SmartSlot.API --launch-profile http
```

Swagger opens at [http://localhost:5265/swagger](http://localhost:5265/swagger).

## Health checks

- `GET /api/health`
- `GET /api/health/database`
