# Project Map

## Purpose
Web auction portal for bidding on used items. Full requirements in CLAUDE.md.

## Requirements
MVP: registration/login with roles (User, Admin); create auctions; list with search/filter/paging; live bidding (SignalR) with correct concurrent-bid handling; auto-close auctions + winner notification; admin panel. Out of scope: payments, shipping, ratings, messaging, buy-now, watchlist, mobile.

## Components (implemented, verified in code)
- `src/Auctions.Api` — ASP.NET Core Web API (.NET 10), controllers enabled but **no controllers yet**.
  - `Program.cs` — registers controllers, `AppDbContext` (Npgsql, connection string `Default`), `AuctionSettings` (Options pattern, section `Auctions`), `TimeProvider.System` (singleton), `AuctionService` (scoped), OpenAPI + Scalar in Development.
  - `Domain/Auction.cs` — entity with factory `Create(...)` and `UpdateDetails(...)` returning `Result<Auction>`; `uint Version` `[Timestamp]` → `xmin`. TODO: block edit when bids exist.
  - `Domain/Result.cs` — `Result<T>` with `ErrorType` NotFound / Validation.
  - `Services/AuctionService.cs` — list (search by title, status filter, paging via Skip/Take), get by id, create, update; maps to DTO via `AuctionMappings.ToDto()`.
  - `Data/AppDbContext.cs` — `Auctions` DbSet, column config (lengths, numeric(12,2), status as string). One migration `InitialCreate`.
- `src/Auctions.Shared` — DTOs: `AuctionDto`, `AuctionQuery`, `CreateAuctionRequest`, `UpdateAuctionRequest`, `PagedResult<T>`.
- `src/Auctions.Web` — Blazor WASM template, sample pages removed; no API client yet.
- `tests/Auctions.Tests` — only template `UnitTest1.cs`.

## Main Flow
HTTP client → [AuctionsController — not built yet] → AuctionService → Auction (domain rules) + AppDbContext → PostgreSQL (Docker)
Result<T> → HTTP status mapping: planned in PROGRESS.md (NotFound→404, Validation→400 as ProblemDetails), not implemented.

## Data and Trust Boundaries
- PostgreSQL 18 in Docker Compose; password in `.env` (gitignored); connection string in User Secrets.
- No authentication yet (stage 3).

## Build and Deployment
See CLAUDE.md "Komendy". API ports: https://localhost:7210, http://localhost:5004; Scalar at `/scalar`.

## Unknowns
- Controller design and Result→HTTP mapping details (next step, learner to design).
- Unit test approach for domain methods (next-next step).
