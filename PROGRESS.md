# PROGRESS.md — stan projektu i postęp nauki

Stan na: 2026-12-06. Plik dla agentów AI (Claude Code + wtyczka vibe-wise). **Czytaj go na początku każdej sesji, zaraz po CLAUDE.md**, i aktualizuj po każdym zakończonym kroku (sekcje „Gdzie jestem”, „Następne kroki”, „Tematy omówione”).

CLAUDE.md opisuje *co* budujemy. Ten plik opisuje *gdzie jesteśmy* i *jak mi pomagać*.

## Jak ze mną pracować od teraz

- Do tej pory (2026-12-01 – 12-06) Claude w czacie pisał gotowy kod w tutorialu, a ja go przepisywałem. Wniosek: za mało się przy tym uczę.
- **Teraz chcę być nakierowywany**: pytania, podpowiedzi, wskazówki, gdzie szukać i co sprawdzić. Gotowy kod tylko wtedy, gdy wyraźnie poproszę albo utknę.
- **Na początku pierwszej sesji sprawdź (pytaniami), ile rozumiem** z dotychczasowej pracy — lista tematów w sekcji „Tematy omówione”. O trzy tematy dopytywałem kilka razy (AuctionQuery i paginacja, architektura warstw, domena i klasa `Auction`), więc tam spodziewaj się luk.
- Pracuję w **Visual Studio 2026 w polskiej wersji**: nazwy menu i opcji podawaj po polsku, z angielską nazwą w nawiasie, np. **Zapisz wszystko** (*Save All*).
- Środowisko: Windows 11 w maszynie wirtualnej, terminal PowerShell w Visual Studio, Docker Desktop (backend WSL 2).
- Język rozmowy: polski. Kod, nazwy, komentarze, commity: angielski (Conventional Commits).

## Etapy (z CLAUDE.md)

| # | Etap | Stan |
| --- | --- | --- |
| 1 | Szkielet rozwiązania, Docker Compose z PostgreSQL, DbContext, pierwsza migracja, UI OpenAPI | zrobione |
| 2 | CRUD aukcji (bez logowania) + lista z wyszukiwaniem i paginacją | **w trakcie** (krok 2 z 5) |
| 3 | Identity: rejestracja, logowanie, role | — |
| 4 | Składanie ofert + reguły + testy jednostkowe | — |
| 5 | Współbieżność ofert + test integracyjny z Testcontainers | — |
| 6 | SignalR | — |
| 7 | BackgroundService: zamykanie aukcji + powiadomienia | — |
| 8 | Upload zdjęć | — |
| 9 | Frontend Blazor | — |
| 10 | Panel admina, README, deploy na Azure | — |

## Historia commitów

- `aa91a22` chore: scaffold solution with Api, Web, Shared, and Tests projects
- `4a6e220` chore: add docker compose with postgres
- `093d748` chore: added initial migration and scalar (EF Core + Npgsql, `AppDbContext`, encja `Auction`, migracja `InitialCreate`, Scalar)
- `b223912` feat: add auction DTOs to shared project

## Gdzie jestem teraz

**Etap 2, krok 2 (AuctionService i reguły w domenie) — kod napisany, jeszcze NIE zacommitowany.**

Zmiany w working tree:
- `Configuration/AuctionSettings.cs` + sekcja `"Auctions"` (`MinDurationDays` 1, `MaxDurationDays` 30) w `appsettings.json` — Options pattern.
- `Domain/Result.cs` — `Result<T>` (`Success` / `NotFound` / `Invalid`) i enum `ErrorType`.
- `Domain/Auction.cs` — metody `static Create(...)` i `UpdateDetails(...)` z regułami (cena > 0, czas trwania w limicie, edycja tylko aktywnej i niezakończonej aukcji, `TODO` na blokadę edycji przy ofertach).
- `Services/AuctionMappings.cs` (`ToDto()`), `Services/AuctionService.cs` (`GetAuctionsAsync`, `GetByIdAsync`, `CreateAsync`, `UpdateAsync`).
- `Program.cs` — `Configure<AuctionSettings>`, `AddSingleton(TimeProvider.System)`, `AddScoped<AuctionService>()`.

Przed commitem: usunąć zbędny `using Microsoft.AspNetCore.Mvc.RazorPages;` z `AuctionService.cs`. `Auctions.Api.csproj` jest zmieniony tylko w końcach linii (można dołączyć albo odrzucić).
Proponowany commit: `feat: add auction service with domain rules`.

Możliwe, że w międzyczasie usunąłem przykład WeatherForecast (krok 5 niżej) — sprawdź `git status`.

## Następne kroki (Etap 2)

3. **`AuctionsController`** (`api/auctions`): `GET` lista (`[FromQuery] AuctionQuery`), `GET {id:int}`, `POST` (zwraca `201 CreatedAtAction`), `PUT {id:int}`. Bez `DELETE` — decyzja: aukcje będą później anulowane (`Status = Cancelled`), nie usuwane. Zamiana `Result` → HTTP: `NotFound` → 404, `Validation` → 400, w formacie `ProblemDetails` (`Problem(...)`), plus `builder.Services.AddProblemDetails()`. Test ręczny w Scalarze (poprawne dane, 90 dni → 400, pusty tytuł → 400, nieistniejące id → 404, `status=banana` → 400) i podgląd w `psql`.
   W dokumencie-tutorialu jest gotowa wersja tego kroku, ale w trybie nakierowywania traktuj ją tylko jako punkt odniesienia dla siebie.
4. **Testy jednostkowe** w `Auctions.Tests` dla `Auction.Create` i `Auction.UpdateDetails` (bez bazy; czas podawany jako parametr `now`). Usunąć `UnitTest1.cs`. Jeśli potrzebny `FakeTimeProvider` (pakiet `Microsoft.Extensions.TimeProvider.Testing`) — zapytaj, bo nie ma go w stosie z CLAUDE.md.
5. **Sprzątanie**: usunięcie przykładu WeatherForecast z API i z Blazora (jeśli jeszcze nie zrobione).

Potem Etap 3 (Identity). Przed nim przedstaw plan i poczekaj na akceptację (zasada z CLAUDE.md).

## Decyzje podjęte do tej pory (skrót)

- Web API z kontrolerami + osobny Blazor WebAssembly (nie MVC z widokami).
- Format rozwiązania `.slnx` (domyślny w .NET 10), foldery rozwiązania `src` i `tests`.
- PostgreSQL 18 w Docker Compose (nie SQL Server LocalDB) — darmowy, działa wszędzie, potrzebny i tak Docker do Testcontainers.
- Hasło do bazy w `.env` (ignorowany przez Git), w repo tylko `.env.example`. Connection string w User Secrets (`ConnectionStrings:Default`).
- Pakiety `Microsoft.EntityFrameworkCore.*` / `Microsoft.AspNetCore.*` / Npgsql w wersjach **10.x** (nie 11 — projekt celuje w .NET 10 LTS).
- `dotnet ef` w terminalu (nie konsola menedżera pakietów).
- Encja `Auction` na start bez sprzedawcy, zwycięzcy, zdjęć i ofert — dojdą w kolejnych migracjach. `Id` jako `int`. `Status` zapisywany jako tekst. Token współbieżności `uint Version` z `[Timestamp]` → kolumna systemowa `xmin`.
- Scalar (nie Swashbuckle) jako UI do OpenAPI, tylko w Development, otwierany automatycznie (`launchUrl: "scalar"`).
- DTO w `Auctions.Shared` jako `record`; `Status` w DTO jako `string`; `CreateAuctionRequest` ma `DurationDays` (nie daty).
- Reguły w metodach domenowych `Auction`, serwis tylko łączy domenę z bazą i konfiguracją. Bez interfejsu `IAuctionService` (niepotrzebny „na zapas”).
- Bez endpointu `DELETE`.

## Tematy omówione (do sprawdzenia, ile zrozumiałem)

- MVC (`Controller` + `View()` → HTML) vs Web API (`ControllerBase` + `Ok()` → JSON); co się dzieje z warstwą „View”.
- Rozwiązanie vs projekt, foldery rozwiązania (wirtualne), referencje między projektami, `.csproj` (pakiety najwyższego poziomu vs pośrednie).
- Pliki szablonu Web API: `Program.cs` (rejestracja usług vs potok żądań), `appsettings*.json`, `launchSettings.json`, plik `.http`, przykład WeatherForecast.
- Docker: obraz, kontener, wolumen, `docker-compose.yml` linia po linii, `.env`, healthcheck, `0.0.0.0` vs `127.0.0.1`.
- Dlaczego PostgreSQL i Docker, a nie SQL Server LocalDB.
- EF Core: `DbContext`, migracje (`Up`/`Down`, snapshot, `__EFMigrationsHistory`), User Secrets, numeracja wersji pakietów.
- DTO: po co, `record`, `init`, atrybuty walidacji i `[ApiController]`; `AuctionQuery` i paginacja (`Skip`/`Take`, `PagedResult`).
- Architektura warstw (kontroler → serwis → domena + `DbContext` → baza), analogia z restauracją.
- Domena i klasa `Auction`, metody `Create`/`UpdateDetails`, `Result<T>`, Options pattern, `TimeProvider`, czasy życia usług (`Singleton`/`Scoped`), `AsNoTracking`.

## Środowisko i pułapki (już przerobione)

- Visual Studio nie zapisuje od razu `.csproj` i `.slnx` → **Plik → Zapisz wszystko** (`Ctrl+Shift+S`) przed `dotnet ef` i commitem.
- PowerShell gubi cudzysłowy w argumentach przekazywanych do `docker` → do `psql` wchodzić interaktywnie: `docker compose exec db psql -U auctions -d auctions`, potem np. `\d "Auctions"`.
- PostgreSQL: nazwy bez cudzysłowów zamieniane na małe litery (tabela to `"Auctions"`).
- `POSTGRES_PASSWORD` działa tylko przy pierwszym starcie z pustym wolumenem.
- Pierwsze `dotnet ef database update` loguje „Failed executing DbCommand” (brak tabeli historii) — to nie błąd.
- Migracje: `dotnet ef migrations add <Name> --project src/Auctions.Api` z katalogu repozytorium.
- Porty API: `https://localhost:7210`, `http://localhost:5004`; Scalar pod `/scalar`.

## Otwarte sprawy

- Zmienić hasło bazy (obecne `dev_password_change_me` jest „publicznie znane”) — w bazie (`ALTER USER`), w `.env` i w User Secrets.
- Rozważyć `ports: "127.0.0.1:5432:5432"` w `docker-compose.yml`, żeby baza nie była dostępna z sieci lokalnej.
- `CLAUDE.md` jest w `.gitignore` (moja decyzja).

## Dokumentacja poza repo

Dziennik projektu (wpisy per etap: co zrobione, decyzje, problemy, czego się nauczyłem) i tutorial krok po kroku są w dokumencie Claude: https://claude.ai/artifact/5MC7mgQQTbGErQd9zzLfNi
