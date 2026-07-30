# AGENTS.md — Oceano Symphony POS (Frontend)

## Stack
Angular 16. Swiss International Typographic Style (black/white/red, Inter, no border-radius). Component prefix: `os`.

## Running
```bash
ng serve --proxy-config proxy.conf.json
```
- `http://localhost:4200`, proxies `/api` to backend at `http://localhost:5001`
- `AuthInterceptor` attaches Bearer token from localStorage

## Key Gotchas
- JWT auth with PIN-based login, 7-day token expiry
- Tax: 6% on menu items, 10% displayed in order builder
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

## Restaurant Tables (106 total, fetched from backend API)

DB section names: `"Indoor Section"`, `"Terrace Section"`, `"Nature Section"`, `"Grill's Bar Section"`, `"Other Tables"`. Map via `sectionNameForId()`.

| Tab | DB Section | Tables | Areas |
|-----|-----------|--------|-------|
| `indoor` | Indoor Section | 11 | No |
| `nature` | Nature Section | 64 | Yes |
| `terrace` | Terrace Section | 18 | No |
| `grills-bar` | Grill's Bar Section | 11 | No |
| `other` | Other Tables | 2 | No |

## Kitchen Station Routing (Category → Station)
| Categories | Station |
|-----------|---------|
| 1, 9, 10, 11, 12 | Bar |
| 2 | JuiceBar |
| 5 | GrillStation |
| 8 | PastryStation |
| All others | MainKitchen |

## Structure
```
src/app/
  core/
    guards/          auth.guard.ts, role.guard.ts (unused)
    interceptors/    auth.interceptor.ts
    models/          user, menu, order, table, payment (+ index.ts barrel)
    services/        auth, menu, table, order, kitchen, payment, layout
  shared/
    components/      sidebar, header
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

## Design Tokens (`_design-system.scss`)
- `$swiss-red: #FF3000`, `$swiss-black: #000`, `$swiss-white: #FFF`, `$swiss-muted: #F2F2F2`, `$swiss-gray: #CCC`, `$swiss-gray-dark: #666`
- Inter font, sizes 10–48px, weights 400–900
- Spacing: `$space-1` (4px) through `$space-9` (96px)
- Mixins: `scroll-thin`, `swiss-card`, `swiss-btn-primary`, `swiss-btn-secondary`, `swiss-input`

## Known Issues
- SignalR client installed (`@microsoft/signalr`) but no hub implemented on backend
- Bundle size slightly over 500kB production budget (~512kB)
