# SportSphere — Campus Sports & Tournament Management

A standalone .NET 10 C# / Blazor WebAssembly college demonstration, inspired by the supplied SportSphere MVC and UI specifications. No server, API key, or database account required.

## Important architecture difference
Cloudflare Pages serves static assets, not ASP.NET Core MVC server processes. This edition uses C# models, a C# service, Razor components and browser local storage. The student/admin role switch and login are simulations, NOT ASP.NET Identity or a security boundary. All data is visible and editable in the browser. Accounts, registrations and scores are NOT shared across browsers/devices. Do not use real personal information, real passwords, or this site for real tournament administration. Demo credentials are intentionally public. Sample student names and IDs are fictional. Bootstrap, icons and fonts load from public CDNs; core application logic and CSS are local. The design follows the written spec rather than copying a live site. Navigation is single-page component state, not individual MVC routes.

## Cloudflare Pages (free)
1. Extract the ZIP. Create a **new** GitHub repository (e.g. `sportsphere-csharp`).
2. Open the extracted `sportsphere` folder, then upload its **contents** to the repo root. Drag the folders `Models`, `Services`, and `wwwroot` as folders; do not flatten them or upload duplicate root copies. The root should contain `SportSphere.csproj`, `build.sh`, `App.razor`, `App.razor.cs`, `Program.cs`, `_Imports.razor` and the four component `.razor` files.
3. Cloudflare → Workers & Pages → Create application → Pages → Connect Git repository. Do not choose Workers.
4. Framework preset: None; branch: main; build command: `bash build.sh`; build output directory: `output/wwwroot`; root directory: empty.
5. Deploy and use the production `.pages.dev` URL. No environment variables needed. Subsequent commits deploy automatically.

## Run locally with .NET 10 SDK
```sh
dotnet run --project SportSphere.csproj --urls http://localhost:5050
```
Open http://localhost:5050. To publish, run `bash build.sh`. Serve `output/wwwroot` with a static HTTP server. The build script downloads the .NET SDK if needed; requires outbound network access and NuGet.

## Demo sign-in
| Role | Email | Password |
| --- | --- | --- |
| Student | student@sportsphere.local | Student123! |
| Admin | admin@sportsphere.local | Admin123! |
Use quick-fill buttons on sign-in. Newly created local student profiles use the same public student demo password. No passwords are persisted. The second seeded student is player2@sportsphere.local, also using the demo student password.

## Review workflow
1. Explore events, search `football`, filter open events; open badminton.
2. Sign in as student; register for badminton with optional team name; check dashboard and My registrations. Reload and confirm persisted. Withdraw before event date.
3. Sign out; sign in as admin. Create a tournament; check deadline/capacity validation, edit it, open participants, toggle check-in and print roster. Add a fixture and edit its status/scores, including a completed match with scores.
4. Sign out; inspect public fixtures; check admin links disappear. Reset all sample data via Admin if needed.

Seed includes 5 tournaments, 2 registrations, 4 fixtures and 3 fictional accounts. Upcoming dates are relative to first launch. All changes stay in one browser storage origin. Capacity counts registrations, not individual members of a squad.

## Source files
- `Models/CampusModels.cs`: profiles, tournaments, registrations, fixtures and typed JSON context.
- `Services/CampusStore.cs`: seed data, persistence and availability calculations.
- `App.razor` / `App.razor.cs`: UI and C# page logic, local role checks and actions.
- `EventCard.razor`, `FixtureCard.razor`, `PageHeader.razor`, `Metric.razor`, `FixtureForm.razor`: reusable components.
- `wwwroot/site.css`: navy/lime visual system and responsive/print styles.
- `wwwroot/index.html`: static shell and Blazor bootstrap.

## Verification status
Source and package layout reviewed; shell script syntax checked. A .NET SDK and outbound package network were not available in the generation environment. Actual compilation, browser rendering, and interaction tests remain to be verified by the first Cloudflare build and the demo workflow above.
