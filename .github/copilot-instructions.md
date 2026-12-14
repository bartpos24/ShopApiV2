# Instrukcje dla GitHub Copilot – ShopApi

API REST dla aplikacji sklepowej i inwentaryzacyjnej. .NET 10, ASP.NET Core, EF Core + SQL Server, Clean Architecture.

## Architektura

- Projekty: `ShopApi.Domain` ← `ShopApi.Application` ← `ShopApi.Infrastructure` i `ShopApi.Api` (patrz `docs/adr/0001-architecture.md`).
- Kierunek zależności: `Api → Application, Infrastructure`; `Infrastructure → Application`; `Application → Domain`. Domain i Application nie znają EF Core, ASP.NET ani konkretnych usług.
- Zależności wstrzykujemy przez konstruktor i interfejsy (porty w Application). Żadnego `new` serwisów ani statycznych singletonów.
- Małe, wyspecjalizowane interfejsy (ISP). Jedna klasa = jedna odpowiedzialność.
- W API nigdy nie zwracamy ani nie przyjmujemy encji. Zawsze DTO (ochrona przed over-posting).

## Kod

- Każda metoda asynchroniczna przyjmuje `CancellationToken` i go przekazuje dalej.
- Błędy HTTP zwracamy jako `ProblemDetails` (RFC 9457). Nigdy `ex.Message` ani stack trace w odpowiedzi.
- Logowanie wyłącznie przez `ILogger` z szablonami (`"User {UserId} ..."`), bez interpolacji. Zakaz `Console.WriteLine`.
- Zakaz: `EnableSensitiveDataLogging`, surowego SQL sklejanego z danych wejściowych, `AllowAnyOrigin` z poświadczeniami.
- Każde zapytanie sprawdza własność zasobu (BOLA/IDOR), nie tylko rolę.

## Bezpieczeństwo i konfiguracja

- Zero sekretów w kodzie i w plikach `appsettings*.json`. Development: User Secrets. Produkcja: zmienne środowiskowe lub Key Vault.
- Opcje jako silnie typowane klasy (`IOptions<T>` + `ValidateOnStart`).
- Domyślnie wszystko wymaga autoryzacji; `AllowAnonymous` tylko jawnie i wyjątkowo.

## Testy

- xUnit, styl Arrange / Act / Assert, nazwy `Metoda_Scenariusz_OczekiwanyWynik`.
- Domena i aplikacja: testy jednostkowe bez bazy. API: testy integracyjne na prawdziwym SQL Server (nie `InMemory`).

## Baza danych

- Schemat zmieniamy wyłącznie migracjami EF Core.
- Nazewnictwo: tabele w liczbie mnogiej (`Products`, `InventoryPositions`), klasy encji w liczbie pojedynczej, PascalCase, `decimal(18,4)` dla kwot, `datetime2` dla czasu UTC, `NOT NULL` domyślnie.
