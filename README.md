# ShopApi (repozytorium ShopApiV2)

Web API dla aplikacji sklepowej i inwentaryzacyjnej. Nowa wersja zastępująca legacy repozytorium `ShopApi`.

Stack: .NET 10, ASP.NET Core, EF Core + SQL Server, Clean Architecture.

> Solution i projekty nazywają się `ShopApi`. Sufiks V2 dotyczy tylko nazwy repozytorium i bazy danych (`ShopV2`).

## Status

Szkielet architektury gotowy, bez kodu aplikacji. Architektura: [docs/adr/0001-architecture.md](docs/adr/0001-architecture.md).

## Struktura

```
src/
  ShopApi.Domain          encje i reguły domenowe
  ShopApi.Application     przypadki użycia, porty, DTO
  ShopApi.Infrastructure  EF Core, Identity, integracje
  ShopApi.Api             host aplikacji (endpointy, DI)
tests/
  ShopApi.Domain.Tests
  ShopApi.Application.Tests
  ShopApi.Api.IntegrationTests
docs/                     decyzje architektoniczne (ADR)
```

## Uruchomienie lokalne

Wymagania: .NET SDK zgodny z `global.json`.

Pliki `appsettings.json` i `appsettings.Development.json` nie są w repozytorium (są w `.gitignore`). Przed pierwszym uruchomieniem skopiuj szablony:

```powershell
cd src\ShopApi.Api
Copy-Item appsettings.template.json appsettings.json
Copy-Item appsettings.Development.template.json appsettings.Development.json
```

Szablony zawierają tylko ustawienia niewrażliwe. Sekrety (hasło do bazy, klucze) ustawiamy w User Secrets, np. `dotnet user-secrets set "Klucz" "wartość" --project src\ShopApi.Api`, a na serwerze zmiennymi środowiskowymi. Na serwerze trzeba też ustawić `AllowedHosts` (bez pliku `appsettings.json` domyślnie dopuszczone są wszystkie hosty).

```powershell
dotnet restore
dotnet build
dotnet test
```

Sekretów (klucze, hasła) nigdy nie zapisujemy w repozytorium ani w plikach `appsettings`.

## Migracje bazy danych

Schemat bazy `ShopV2` zmieniamy wyłącznie migracjami EF Core, uruchamianymi ręcznie kontem z uprawnieniami do zmiany struktury (konto używane przez API ma tylko prawa do odczytu i zapisu danych).

```powershell
dotnet tool restore                      # jednorazowo: instaluje dotnet-ef z dotnet-tools.json
dotnet ef migrations list --project src\ShopApi.Infrastructure --startup-project src\ShopApi.Api
```

Connection stringi trzymamy w User Secrets: `ConnectionStrings:ShopDatabase` (API) i `ConnectionStrings:ShopDatabaseMigrator` (migracje). Migracje powstają w projekcie `ShopApi.Infrastructure`.

## Bezpieczeństwo

Zgłaszanie podatności: [SECURITY.md](SECURITY.md).
