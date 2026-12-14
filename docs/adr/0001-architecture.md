# ADR 0001: Architektura rozwiązania ShopApi

Status: przyjęta (szkielet). Data: 2026-12-13.

## Kontekst

Nowa wersja API sklepu i inwentaryzacji zastępuje stary projekt `ShopApi` (repozytorium `ShopApi`, oznaczone jako legacy). Nowy kod żyje w repozytorium `ShopApiV2`, ale **solution i projekty nazywają się `ShopApi`** (bez sufiksu V2). Rozróżnienie wersji odbywa się na poziomie repozytorium, a nie nazw projektów. Stare i nowe repozytorium nigdy nie trafiają do jednego solution, więc zgodność nazw nie powoduje konfliktów.

## Decyzja

Clean Architecture w czterech projektach `src` i trzech projektach testowych `tests`.

```
src/
  ShopApi.Domain          encje, value objects, reguły domenowe        (brak zależności)
  ShopApi.Application     przypadki użycia, porty, DTO, walidacja      → Domain
  ShopApi.Infrastructure  EF Core, Identity, OpenFoodFacts, zegar      → Application
  ShopApi.Api             endpointy, middleware, DI, konfiguracja      → Application, Infrastructure
tests/
  ShopApi.Domain.Tests              → Domain
  ShopApi.Application.Tests         → Application
  ShopApi.Api.IntegrationTests      → Api (WebApplicationFactory + prawdziwy SQL Server)
```

Zasady:

1. Zależności wskazują do środka. Domain i Application nie znają EF Core, ASP.NET Core ani konkretnych usług.
2. Application definiuje porty (interfejsy), Infrastructure je implementuje, Api składa całość w DI (composition root).
3. Encje nie wychodzą poza Application. API operuje wyłącznie na DTO.
4. Wspólne ustawienia (TFM, analizatory, `TreatWarningsAsErrors`, lock files, audyt NuGet) są w `Directory.Build.props`, a wersje pakietów w `Directory.Packages.props` (Central Package Management).
5. Wersja SDK jest przypięta w `global.json`. Docelowy framework: `net10.0`.

## Konsekwencje

- Więcej projektów i interfejsów, ale testowalność i wymienność implementacji (SOLID/DIP).
- Schemat bazy zmieniany wyłącznie migracjami EF Core (projekt Infrastructure).
- Decyzje odłożone na kolejne kroki (każda dostanie osobny ADR): typ kluczy głównych, schemat bazy `ShopV2`, szczegóły uwierzytelniania (JWT + refresh tokeny), wybór bibliotek (walidacja, logowanie, odporność HTTP).
