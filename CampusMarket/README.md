# Campus Market

Campus Market is an ASP.NET Core .NET 10 application using Razor Pages, MVC controllers, ASP.NET Core Identity, Entity Framework Core, and PostgreSQL.

## Run with Docker

Prerequisites:

- Docker Desktop with Docker Compose
- .NET SDK 10 (to create the local development certificate)

From this directory (the directory containing `docker-compose.yml`), start the application and database:

```powershell
docker compose up --build
```

Open the application at <http://localhost:8080>.

### HTTPS setup

Create the certificate directory and export a development certificate once from PowerShell:

```powershell
New-Item -ItemType Directory -Force "$env:USERPROFILE\.aspnet\https" | Out-Null
dotnet dev-certs https -ep "$env:USERPROFILE\.aspnet\https\campusmarket.pfx" -p "campusmarket-dev-cert"
dotnet dev-certs https --trust
```

Start the Compose stack after creating the certificate:

```powershell
docker compose up --build
```

Open the HTTPS endpoint at <https://localhost:8443>. Port `8080` remains available for HTTP. The certificate is mounted into the web container from `%USERPROFILE%\.aspnet\https` and is intended for local development only.

The Compose stack contains:

- `web`: the Campus Market application built from the multi-stage `Dockerfile`
- `postgres`: PostgreSQL 17 with a persistent `postgres-data` volume

The web container waits for PostgreSQL to become healthy. On startup, the application applies pending Entity Framework Core migrations automatically.

Stop the containers while keeping the database data:

```powershell
docker compose down
```

Stop the containers and delete the PostgreSQL data volume:

```powershell
docker compose down -v
```

## PostgreSQL configuration

The default development credentials are:

| Setting | Default value |
| --- | --- |
| Database | `campusmarket` |
| Username | `campusmarket` |
| Password | `campusmarket` |
| PostgreSQL service | `postgres` in Docker, `localhost` outside Docker |
| PostgreSQL port | `5432` |
| Application HTTP port | `8080` |
| Application HTTPS port | `8443` |

For Docker Compose, override the defaults with environment variables or a `.env` file in this directory:

```dotenv
POSTGRES_DB=campusmarket
POSTGRES_USER=campusmarket
POSTGRES_PASSWORD=use-a-local-development-password
HTTPS_CERT_PASSWORD=campusmarket-dev-cert
```

Do not commit real passwords or production secrets. PostgreSQL is published on `localhost:5432` for local database tools only.

## Start and inspect the database

Start only the PostgreSQL service:

```powershell
docker compose up -d postgres
```

To start PostgreSQL and the web application together, use:

```powershell
docker compose up -d
```

Starting the web service also applies the EF Core migrations, creating the application tables. Check the service status with:

```powershell
docker compose ps
```

Open a PostgreSQL command-line session with:

```powershell
docker compose exec postgres psql -U campusmarket -d campusmarket
```

Inside `psql`, list tables and query data:

```sql
\dt
SELECT "Id", "Email", "UserName" FROM "AspNetUsers";
SELECT * FROM "Listings";
```

Exit with `\q`.

### Connect with DBeaver, DbVisualizer, or pgAdmin

The database can also be opened from any PostgreSQL-compatible SQL client while the `postgres` container is running. Use these connection values:

| Field | Value |
| --- | --- |
| Host | `localhost` |
| Port | `5432` |
| Database | `campusmarket` |
| Username | `campusmarket` |
| Password | `campusmarket` |

For DbVisualizer, create a **PostgreSQL** database connection and enter the values above. For DBeaver, choose **PostgreSQL** as the database type. For pgAdmin, register a new server and use `localhost` as the host.

If you changed `POSTGRES_DB`, `POSTGRES_USER`, or `POSTGRES_PASSWORD` in a `.env` file, use those values in the SQL client instead. The PostgreSQL port is published for local development and should not be exposed publicly in production.

## Run from Visual Studio

To run the application outside Docker, start a PostgreSQL instance listening on `localhost:5432` and make sure it has the credentials from `CampusMarket/appsettings.json`, or override the `ConnectionStrings:DefaultConnection` setting using user secrets or environment variables.

For example, the connection string format is:

```text
Host=localhost;Port=5432;Database=campusmarket;Username=campusmarket;Password=campusmarket
```

The application applies migrations during startup in this mode as well.

## Database migrations

The migration files in `CampusMarket/Data/Migrations` are generated for PostgreSQL with the Npgsql EF Core provider. The previous SQL Server migration files were replaced because EF Core migrations are database-provider-specific.

To create a new migration after changing the entity model, run this from the solution directory:

```powershell
dotnet ef migrations add DescribeYourChange `
  --project .\CampusMarket\CampusMarket.csproj `
  --startup-project .\CampusMarket\CampusMarket.csproj `
  --output-dir Data\Migrations
```

Apply migrations manually when needed:

```powershell
dotnet ef database update `
  --project .\CampusMarket\CampusMarket.csproj `
  --startup-project .\CampusMarket\CampusMarket.csproj
```

Replacing the migrations is suitable for a new PostgreSQL database. Existing data in a SQL Server database is not automatically transferred; it requires a separate data export and import process.

## Project layout

- `CampusMarket/` - ASP.NET Core application
- `CampusMarket/Data/Migrations/` - PostgreSQL EF Core migrations
- `Dockerfile` - application image definition
- `docker-compose.yml` - application and PostgreSQL orchestration
