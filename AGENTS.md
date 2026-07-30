# AGENTS.md — Oceano Symphony POS

## Stack
Angular 16 frontend + .NET 8 Web API backend + SQLite. Swiss International Typographic Style (black/white/red, Inter, no border-radius). Component prefix: `os`.

## Running the App

### Backend
```bash
cd backend && ASPNETCORE_ENVIRONMENT=Development dotnet watch run
```
- `http://localhost:5001` — Swagger at `/swagger`
- **Must set `ASPNETCORE_ENVIRONMENT=Development`** — Production fails (null JWT key)
- DB: SQLite `OceanoSymphonyPOS.db`, auto-created via `EnsureCreated()`. To reseed: delete the `.db` file.
- **`EnsureCreated()` not `Migrate()`** — EF migrations exist in `backend/Migrations/` but are unused at runtime.

### Frontend
```bash
ng serve --proxy-config proxy.conf.json
```
- `http://localhost:4200`, proxies `/api` to backend
- Environment `apiUrl` is `http://localhost:5001/api` (direct, not through proxy)
- `AuthInterceptor` attaches Bearer token from localStorage to all HTTP requests

### Kill stuck port
```bash
lsof -ti :5001 | xargs kill -9
```

## Key Gotchas
- `JsonStringEnumConverter` — API returns enums as strings, not integers
- JWT auth with PIN-based login, 7-day token expiry
- Tax: 6% on menu items, 10% displayed in order builder
- Order auto-creates kitchen tickets per station based on category routing
- `role.guard.ts` and `environment.prod.ts` exist but are unused

## Seed Users (PIN login)
| Name | PIN | Role |
|------|-----|------|
| Admin | 1234 | Admin |
| Manager | 1234 | Manager |
| Cashier | 1234 | Cashier |
| Farhan Islam Shafin | 2003 | Waiter |
| Kitchen | 1234 | Kitchen |
| Bartender | 1234 | Bartender |
| Juice Bar | 1234 | JuiceBar |

## Restaurant Tables (106 total)

DB section names: `"Indoor Section"`, `"Terrace Section"`, `"Nature Section"`, `"Grill's Bar Section"`, `"Other Tables"`. Frontend maps these to tab IDs via `sectionNameForId()`.

| Tab | DB Section | Tables | Areas |
|-----|-----------|--------|-------|
| `indoor` | Indoor Section | 11 | No |
| `nature` | Nature Section | 64 | Yes |
| `terrace` | Terrace Section | 18 | No |
| `grills-bar` | Grill's Bar Section | 11 | No |
| `other` | Other Tables | 2 | No |

### Nature Section Areas (10 areas)
General (10), Ship Area (4), Tree Area (13), Canopy Area (6), Relax Area (3), Seaview Area (3), Grill Area (1), Platform Area (6), Rock (9), Yard Area (9)

## Table Model
- **Backend**: `RestaurantTable` has `string Section` + `string? Area` (not enums)
- **Frontend**: `RestaurantTable` has `section: string` + `area?: string`
- `GuestCount` field — displayed as "X PAX" on occupied tables
- `POST /api/table/{id}/occupy` accepts `{ "guestCount": N }`

## Tables Component
- Section tabs: 5 buttons, ordered `indoor → nature → terrace → grills-bar → other`
- Area tabs: only shown when section has areas (Nature); computed from ALL section tables so all tabs stay visible when one is selected
- `recompute()` method pre-calculates `filteredTables`, `groupedByArea`, `ungroupedTables`, `hasSectionAreas`, `sectionAreas` as plain properties (no circular getters)
- Area tabs use pill design, no count numbers

## Kitchen Station Routing (Category → Station)
| Categories | Station |
|-----------|---------|
| 1, 9, 10, 11, 12 | Bar |
| 2 | JuiceBar |
| 5 | GrillStation |
| 8 | PastryStation |
| All others | MainKitchen |

On order creation, all 5 stations are attempted; `CreateKitchenTicketAsync` skips stations with no matching items.

## Frontend Structure
```
src/app/
  core/
    guards/          auth.guard.ts, role.guard.ts (unused)
    interceptors/    auth.interceptor.ts
    models/          user, menu, order, table, payment (+ index.ts barrel)
    services/        auth, menu, table, order, kitchen, payment, layout
  shared/
    components/      sidebar, header, swiss-patterns
    _design-system.scss
  pages/
    login/           PIN pad
    dashboard/       Stats, recent orders, top items
    tables/          Floor plan, section/area tabs, PAX, order builder
    order-builder/   Full-screen order creation overlay
    menu/            Menu management with 86 toggle
    orders/          Order management with status progression
    kitchen/         Kitchen display with station tabs
    payment/         Payment processing
    reports/         Analytics and sales reports
    settings/        Admin settings
```

## Backend Structure
```
backend/
  Models/        User, Menu, Order, Table, Payment, Kitchen, Audit, Report
  Controllers/   Auth, Menu, Order, Table, Payment, Audit (6 total)
  Services/      Auth, Menu, Order, Table, Payment, Audit (6 total)
  DTOs/          DTOs.cs (record types)
  Data/          AppDbContext.cs (24 DbSets + seed data: 7 users, 202 menu items, 106 tables)
  Program.cs     EnsureCreated(), JWT, CORS, Swagger, JsonStringEnumConverter
```

## Design Tokens (`_design-system.scss`)
- `$swiss-red: #FF3000`, `$swiss-black: #000`, `$swiss-white: #FFF`, `$swiss-muted: #F2F2F2`, `$swiss-gray: #CCC`, `$swiss-gray-dark: #666`
- Inter font, sizes 10–48px, weights 400–900
- Spacing: `$space-1` (4px) through `$space-9` (96px)
- Mixins: `scroll-thin`, `swiss-card`, `swiss-btn-primary`, `swiss-btn-secondary`, `swiss-input`

## Known Issues
- SignalR client installed (`@microsoft/signalr`) but no hub implemented on backend
- Bundle size slightly over 500kB production budget (~512kB)
- Area tab counts removed per user preference
