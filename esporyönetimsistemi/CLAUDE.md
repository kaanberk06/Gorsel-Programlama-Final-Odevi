# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

E-Spor Takım ve Turnuva Yönetim Sistemi — a Windows Forms desktop app (C#, .NET Framework 4.8) backed by SQL Server LocalDB. All code, identifiers, and UI strings are in **Turkish**; preserve this convention when adding new symbols (e.g. `TakimEkle`, not `AddTeam`).

## Build / Run

There is no CLI build script — this is a Visual Studio project.

- Open `ESporYonetimSistemi.sln` in Visual Studio 2019/2022 and press F5.
- Alternative CLI build (if MSBuild is on PATH):
  ```powershell
  msbuild ESporYonetimSistemi.sln /p:Configuration=Debug
  ```
- The built EXE is `ESporYonetimSistemi\bin\Debug\ESporYonetimSistemi.exe`.
- No test project exists.

### Database bootstrap (important)

On every startup, `Program.Main` calls `VeritabaniYardimcisi.VeritabaniniHazirla()` which:
1. Connects to LocalDB `master` and `CREATE DATABASE ESporYonetimDb` if missing.
2. Idempotently creates all tables (uses `IF NOT EXISTS` guards).
3. Inserts the default admin (`admin` / `admin123`, SHA-256 hashed).
4. Seeds sample teams/players/tournaments **only if `Takimlar` is empty**.

To force a clean state, drop `ESporYonetimDb` via SQL Server Object Explorer and rerun. The connection string lives in `App.config` under name `ESporDb`.

`Database\schema.sql` is a manual reference copy of the schema — the live schema comes from `VeritabaniYardimcisi.TabloOlustur`, so update both if you change tables.

## Architecture

### Layering
- **`Data\VeritabaniYardimcisi.cs`** — the *only* DB access layer. All queries go through `Sorgula` (returns `DataTable`), `Calistir` (non-query), or `TekDeger` (scalar). Always use the `P("@param", value)` helper for parameters — no string concatenation, ever (this is the SQL-injection guarantee the project relies on).
- **`Data\SifreYardimcisi.cs`** — SHA-256 hashing for passwords. Plain text passwords never touch the DB.
- **`Data\Oturum.cs`** — static singleton holding the logged-in `Kullanici`. `Oturum.AdminMi` is the role check used by UI to show/hide admin-only menus.
- **`Models\*.cs`** — POCOs mirroring table rows. Currently used sparingly; most forms work directly with `DataTable` bound to grids.
- **`Forms\*.cs`** — one form per domain entity (Takim/Oyuncu/Turnuva/Mac/Kullanici), plus `GirisForm` (login), `KayitForm` (register), `AnaForm` (shell). All UI is built **programmatically** — there are no `.Designer.cs` files, so add controls in code, not via the VS designer.
- **`Forms\Tema.cs`** — central dark-theme palette and control factories (`ModernButon`, `ModernTextBox`, `GridStyle`, ...). Use these instead of constructing styled controls inline; consistency across forms depends on it.

### Form lifecycle
`AnaForm` is the shell. Side-menu buttons swap the right-side content panel by instantiating a child form and hosting it (see `IcerikGetir`). Admin-only entries (`KullaniciForm`) are only added to the menu when `Oturum.AdminMi`.

### Domain rules baked into the schema
- `Oyuncular.TakimId` is `ON DELETE SET NULL` — deleting a team leaves players orphaned, not deleted.
- `TurnuvaKatilimlar` and `Maclar.TurnuvaId` are `ON DELETE CASCADE` from `Turnuvalar` — deleting a tournament wipes its participations and matches.
- `TurnuvaKatilimlar` has `UNIQUE (TurnuvaId, TakimId)` — a team can join a tournament only once; let the unique-constraint exception bubble or pre-check before insert.
- Match outcomes: `KazananTakimId` is nullable and set explicitly (see `MacForm` score-entry logic). Don't infer it from the schema.

## Conventions

- Turkish identifier names throughout (`Takim`, `Oyuncu`, `Turnuva`, `Mac`, `Kullanici`, `Yukle`, `Kaydet`, `Sil`). Match this when extending.
- All SQL parameters use `SqlParameter` via `VeritabaniYardimcisi.P(...)`. Never interpolate user input into SQL strings.
- Role check uses `Oturum.AdminMi` — don't compare role strings directly outside of `Kullanici.AdminMi`.
- Min design resolution is 1280×720; `AnaForm` opens maximized.
