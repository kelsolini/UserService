# UserService

Innlogging i ASP.NET Core med JWT, refresh tokens og Postgres.

## Nytt prosjekt

1. Bytt `UserSecretsId` i `user-service.csproj` (lag en ny med `uuidgen`)
2. Bytt `Issuer` og `AllowedOrigins` i `appsettings.json`
3. Kjør dette én gang:

```bash
bash setup.sh
```

## Kjøre

```bash
docker compose up -d
dotnet run
```

## Teste

```bash
dotnet test tests/UserService.Tests
```

## Endepunkter

| Metode | Adresse | Krever token |
|---|---|---|
| POST | /auth/register | Nei |
| POST | /auth/login | Nei |
| POST | /auth/refresh | Nei |
| POST | /auth/logout | Nei |
| GET | /profile/me | Ja |
| PATCH | /profile/me | Ja |