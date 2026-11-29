# Handoff: Increment 1 (Registration and hosts)

**From:** Andre Amakiri
**Branch / PR:** `feature/p2-registration-hosts` → [PR #4](https://github.com/ceetek1/visma/pull/4)
**Date merged:** 2026-11-28
**Status:** builds with 0 warnings, 49/49 tests pass

## 1. What was delivered

| Requirement | Delivered? | Where (controller action / service method) |
|---|---|---|
| FR-01 Register visitor | Yes | VisitorsController.Create (GET/POST), VisitorService.RegisterAsync |
| FR-02 Validation | Yes | Data annotations on Visitor entity + ModelState in controller |
| FR-03 No duplicate phone | Yes | VisitorService.RegisterAsync / UpdateAsync with PhoneExistsAsync |
| FR-04 Returning-visitor lookup | Yes | VisitorsController.Find (GET/POST), VisitorService.FindReturningVisitorAsync |
| FR-05 List and search | Yes | VisitorsController.Index, VisitorService.SearchAsync |
| FR-06 Edit visitor | Yes | VisitorsController.Edit (GET/POST), VisitorService.UpdateAsync |
| FR-07 Visitor details + history | Yes | VisitorsController.Details, VisitorService.GetDetailsAsync |
| FR-08 Host directory | Yes | HostsController.Index, HostService.GetAllAsync |
| FR-09 Add/edit host | Yes | HostsController.Create/Edit (GET/POST), HostService.CreateAsync/UpdateAsync |
| FR-10 Deactivate/reactivate host | Yes | HostsController.ToggleActive (POST), HostService.SetActiveAsync |

## 2. Files added or changed

| File | Purpose |
|---|---|
| src/Visma.Core/Services/VisitorService.cs | Visitor registration, update, search, lookup, details |
| src/Visma.Core/Services/HostService.cs | Host CRUD, activate/deactivate |
| src/Visma.Web/Controllers/VisitorsController.cs | All visitor UI actions (Index, Find, Create, Edit, Details) |
| src/Visma.Web/Controllers/HostsController.cs | All host UI actions (Index, Create, Edit, ToggleActive) |
| src/Visma.Web/Models/VisitorViewModels.cs | View models for visitor screens |
| src/Visma.Web/Models/HostViewModels.cs | View models for host screens |
| src/Visma.Web/Views/Visitors/*.cshtml | 5 Razor views (Index, Find, Create, Edit, Details) |
| src/Visma.Web/Views/Hosts/*.cshtml | 3 Razor views (Index, Create, Edit) |
| tests/Visma.Tests/Services/VisitorServiceTests.cs | TC-U20–U24 |
| tests/Visma.Tests/Services/HostServiceTests.cs | TC-U25–U28 |
| src/Visma.Web/Program.cs | Registered IVisitorService and IHostService |
| docs/03-design.md | Class diagram (added VisitorService, HostService, controllers), finalised registration sequence diagram |
| docs/02-srs.md | Added "Validated by Person 2 on 2026-11-28" for FR-01–FR-10 |
| docs/04-test-plan.md | Filled actual results for TC-U20–U28 and TC-S03–S05 |

## 3. Differences from the brief

None. All rules from P2-BRIEF §2 implemented with exact messages; all screens from §3 built with empty/error states; cross-links from §4 use `Nav.Exists` guards.

## 4. How to check it (2-minute walkthrough)

1. **Visitors list & search**: Go to `/Visitors` → see 3 seeded visitors (Ada, Ibrahim, Grace). Type "0803" in search → filters to Ada. Click "Returning visitor?" → `/Visitors/Find` → type "08031234567" → redirects to Ada's Details with "Welcome back, Ada Okafor."
2. **Register new visitor**: Click "Register a visitor" → `/Visitors/Create` → fill name "John Doe", phone "0805 123 4567", email "JOHN@EXAMPLE.COM" → click "Register visitor" → redirected to Details showing "Registered John Doe.", phone normalised to "08051234567", email lower-cased.
3. **Duplicate phone error**: Try to register another visitor with phone "0805-123-4567" → form re-shown with error "A visitor with this phone number is already registered." + link "Open John Doe's record" → click link → goes to John's Details.
4. **Edit visitor**: From Details, click "Edit" → change name → "Save changes" → "Saved changes to John Doe."
5. **Visitor details with history**: Go to `/Visitors/Details/3` (Grace Olaniyan) → see visit history table with Grace's current visit (CheckedIn), purpose, host, dates, status badge.
6. **Host directory**: Go to `/Hosts` → table with 7 hosts. Click "Add host" → create "Dr. Test Host" in "Test Dept" → appears in list with green "Active" pill.
7. **Deactivate/Reactivate host**: In Hosts list, click "Deactivate" on Dr. Test Host → pill changes to "Inactive" (muted); host no longer appears in check-in dropdown (guarded by Nav.Exists). Click "Reactivate" → back to Active.

## 5. Tests

| IDs | Count | Result |
|---|---|---|
| TC-U20–U24 | 5 | ✅ Pass |
| TC-U25–U28 | 4 | ✅ Pass |
| TC-S03–S05 (system) | 3 | ✅ Pass |

All 49 automated tests pass (`dotnet test`).

## 6. Known issues / not done

Found during the final integration check (29 Nov 2026; see [04-test-plan.md §3](../04-test-plan.md#3-defect-log)):

- **D-06 (fixed in PR #5):** the Deactivate/Reactivate buttons showed raw `<i …>` markup; `Views/Hosts/Index.cshtml`
  now writes the icon as markup.
- **D-07 (open):** after registering from check-in's *Register them*, `VisitorsController.Create` goes to visitor
  details, so a first-time visitor needs 4 screens before the pass (TC-A01). Suggested fix: redirect to
  `/Visits/CheckIn?visitorId={id}` when registration was opened from check-in.
- **D-08 (open):** the yellow `btn-outline-warning` Deactivate button is below 4.5:1 contrast.
- No `p2-*` screenshots in `docs/screenshots/` yet (§8).

## 7. Notes for Person 3

- **Check-in cross-links** (Visitors list and Details): button shown only if `Nav.Exists("Visits", "CheckIn")`. URL: `/Visits/CheckIn?visitorId={id}`.
- **Your check-in "Register them" link** should point to `/Visitors/Create?phone={term}` (exact parameter name `phone`). We use `Nav.Exists("Visitors", "Create")` to guard visibility.
- **Visitor Details link** from your visit log: `/Visitors/Details/{id}` (guarded by `Nav.Exists("Visitors", "Details")`).
- All POST actions use `[ValidateAntiForgeryToken]`; forms include antiforgery tokens.
- Error/success messages use TempData (flash) with Post/Redirect/Get pattern.

## 8. Documentation updated

- [x] 03-design.md: registration sequence finalised, class diagram updated
- [x] 02-srs.md: FR-01–FR-10 validated
- [x] 04-test-plan.md: rows filled in
- [ ] Screenshots in `docs/screenshots/p2-*`