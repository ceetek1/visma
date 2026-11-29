# Handoff: Increment 2 (Visits and dashboard) and final integration

This is the team's **final integration note**: it records the state of the system for the report and the demo.
All three increments are merged. Section 6 still needs the demo video link once it is recorded.

**From:** Person 3 (`eh1nm3n`): `VisitService` and its DI registration ([PR #2](https://github.com/ceetek1/visma/pull/2)).
The remaining Increment 2 work (tests, screens, dashboard, docs, QA) was completed by Person 1 (`ceetek1`) on
`feature/p3-visits-completion`, following [P3-BRIEF.md](P3-BRIEF.md).
**Branch / PR:** `feature/p3-visits-dashboard` → [PR #2](https://github.com/ceetek1/visma/pull/2) (merged 27 Nov 2026);
`feature/p3-visits-completion` → [PR #3](https://github.com/ceetek1/visma/pull/3) (merged 27 Nov 2026);
final integration (this note, increments panel removed, D-06) → `chore/p3-final-integration` →
[PR #5](https://github.com/ceetek1/visma/pull/5) (merged 29 Nov 2026)
**Date merged:** 27 Nov 2026 (Increment 2); Increment 1 merged 28 Nov 2026 ([PR #4](https://github.com/ceetek1/visma/pull/4));
final integration merged 29 Nov 2026 (PR #5)
**Final `main` status (29 Nov 2026):** `dotnet build` 0 warnings, 0 errors · `dotnet test` 49 passed, 0 failed
(34 unit, 15 integration)

## 1. What was delivered

| Requirement | Delivered? | Where (controller action / service method) |
|---|---|---|
| FR-11 Check in (host, purpose, time) | Yes | `VisitsController.CheckIn` (GET step 1 and 2, POST), `VisitService.CheckInAsync` |
| FR-12 Active hosts only | Yes | Step 2 lists `IHostRepository.GetActiveAsync()` only; `CheckInAsync` also refuses inactive hosts |
| FR-13 No double check-in | Yes | `CheckInAsync` rule 5; step 1 shows "On site" instead of Select; step 2 offers Check out instead of the form |
| FR-14 Check out (no double check-out) | Yes | `VisitsController.CheckOut` (POST + antiforgery, local `returnUrl` only), `VisitService.CheckOutAsync` |
| FR-15 Who is on site | Yes | `HomeController.Index`: visitor passes (or a table above 4 people), each with Check out |
| FR-16 Dashboard figures | Yes | `VisitService.GetDashboardStatsAsync` ("today" = local day, converted to UTC) |
| FR-17 Visit history with filters | Yes | `VisitsController.History`: local date range (default last 7 days) + host, including inactive hosts |

## 2. Files added or changed

| File | Purpose |
|---|---|
| `src/Visma.Core/Services/VisitService.cs` | Check-in/out rules and dashboard figures (Person 3, PR #2) |
| `src/Visma.Web/Program.cs` | `IVisitService` → `VisitService` registered (Person 3, PR #2) |
| `src/Visma.Web/Controllers/VisitsController.cs` | Check-in wizard, pass, check-out, visit log |
| `src/Visma.Web/Controllers/HomeController.cs` | Dashboard now reads `IVisitService`; increments block and `NavigationHelper` dependency removed (PR #5) |
| `src/Visma.Web/Models/VisitViewModels.cs` | `CheckInFindViewModel`, `CheckInFormModel`, `CheckInDetailsViewModel`, `VisitHistoryViewModel`, `VisitorPickRow` |
| `src/Visma.Web/Models/ViewModels.cs` | `HomeIndexViewModel` gains `Stats`; `ActiveHosts` / `RegisteredVisitors` removed; `Increments` and the `IncrementStatus` record removed (PR #5) |
| `src/Visma.Web/Infrastructure/LocalDay.cs` | Local calendar day → UTC start instant (uses the injected `TimeProvider`) |
| `src/Visma.Web/Views/Visits/*.cshtml` | `CheckInFind`, `CheckInDetails`, `Pass`, `History`, partials `_CheckInSteps`, `_VisitorPickTable` |
| `src/Visma.Web/Views/Home/Index.cshtml` | Live dashboard; "Project increments" panel removed (PR #5) |
| `src/Visma.Web/Views/Hosts/Index.cshtml` | Person 2's file: Deactivate/Reactivate icons as real markup instead of an encoded string (D-06, PR #5) |
| `src/Visma.Web/wwwroot/css/visma.css` | "Person 3" section: wizard, pass page, dashboard, visit log, stacked tables on phones, secondary buttons; increments panel styles removed (PR #5) |
| `tests/Visma.Tests/Services/VisitServiceTests.cs` | TC-U40–U51 |
| `tests/Visma.Tests/Services/VisitFlowIntegrationTests.cs` | TC-I40–I41 |
| `docs/03-design.md` | §4 class diagram updated; §6 sequence and §7 activity diagrams final |
| `docs/04-test-plan.md` | §2.4–2.6 results; defects D-04 to D-08 |
| `docs/demo-script.md`, `docs/screenshots/p3-*.png` | Demo running order; 9 screenshots |
| `docs/screenshots/qa-d06-hosts-buttons-fixed.png` | Hosts buttons after the D-06 fix |

## 3. Differences from the brief

- **Branch:** the service landed on `feature/p3-visits-dashboard` (brief: same); the rest is on `feature/p3-visits-completion`.
- **Extra tests:** TC-U49 (unknown visit), TC-U50 (undefined purpose), TC-U51 ("today" in UTC+1) and TC-I41 (history range edges).
- **Unit tests use in-memory SQLite** for the repositories instead of hand-written fakes, so the open-visit query behind the
  double check-in rule is the real one. They are still tagged `Level=Unit` because the service is the unit under test.
- **Visit log date conversion** uses the time zone's rules for each date (`TimeZoneInfo.ConvertTimeToUtc`) rather than
  today's UTC offset, so a range that crosses a daylight-saving change would still be right.
- **Step 2 already-on-site view:** besides the message, it shows the visitor's current pass and a Check out button that
  returns to step 2, so the officer can check them out and straight back in.
- **The increments panel** stayed on the dashboard until Increment 1 was merged, then was removed (as the brief says).

## 4. Integration check (on merged `main`)

Run on 29 Nov 2026 on `main` with all three increments, fresh database.

| Check | Result |
|---|---|
| All sidebar links open real pages (no "soon" tags) | ✅ Dashboard, Check in, Visitors, Hosts, Visit log all open real pages |
| Visitor details "Check in" opens check-in with the visitor pre-selected | ✅ `/Visitors/Details/2` → *Check in* → step 2 for Ibrahim Musa |
| Check-in "Register them" opens registration with the phone pre-filled | ✅ `/Visitors/Create?phone=…`; the Phone field is filled in |
| Visit log visitor names link to visitor details | ✅ Names link to `/Visitors/Details/{id}` |
| Deactivating a host (Person 2) removes them from check-in (Person 3) but not from history | ✅ See TC-A04 |
| Fresh clone → `dotnet run` → demo data appears | ✅ Fresh database: Grace on site, 3 visitors, 6 active hosts |

The "Project increments" panel has been removed from the dashboard (`HomeIndexViewModel.Increments`,
`IncrementStatus`, the `Increments` block in `HomeController.Index`, the view section and its CSS).

Found during integration: **D-06** (raw `<i …>` markup on the Hosts buttons; fixed), **D-07** (first-time check-in
takes 4 screens; open, Person 2) and **D-08** (low-contrast Deactivate button; open, Person 2). See
[04-test-plan.md §3](../04-test-plan.md#3-defect-log).

## 5. Test summary (whole system)

| Stage | IDs | Passed / total |
|---|---|---|
| Unit | TC-U01–U08, TC-U20–U28, TC-U40–U51 | 29 / 29 IDs (34 test methods) |
| Integration | TC-I01–I12, TC-I40–I41 | 14 / 14 IDs (15 test methods) |
| System | TC-S01–S11 | 11 / 11 pass (S03–S05 run by Person 2) |
| Acceptance | TC-A01–A05 | 4 pass, 1 partly (A01: works, but 4 screens instead of 3, D-07); team walkthrough still to do |

Open defects: **D-07** and **D-08** (both Person 2, neither blocks a core feature). D-04, D-05 and D-06 are fixed.

## 6. Demo

- Script: [`docs/demo-script.md`](../demo-script.md), timed to 2:50 (limit: 3 minutes)
- Video link: _[unlisted YouTube / Drive link with view access]_
- Recorded on: _[date]_

## 7. Known issues / future work

- **No login** (risk R6): anyone who can open the site can check visitors in and out.
- **No badge printing** and **no host notifications** when a visitor arrives.
- **"0m" for very short visits:** durations under a minute show as "0m".
- **Dashboard figures don't auto-refresh:** the page shows the state when it was loaded; reload to update.
- **Visit log has no paging:** fine at front-desk scale; add paging if months of data are kept.

## 8. Documentation updated

- [x] 03-design.md: check-in sequence and activity diagram finalised, class diagram updated
- [x] 04-test-plan.md: §2.4–2.6 and defect log updated, including the final A01/A04 runs and D-06 to D-08
- [x] `docs/demo-script.md` written
- [x] Screenshots collected in `docs/screenshots/` (`p3-*`; Person 2 adds `p2-*`)
- [x] Integration check (§4) run on merged `main`
- [ ] 05-report-checklist.md: every item ticked (needs the demo video and the team's names)
