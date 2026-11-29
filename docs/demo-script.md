# Demo video script (under 3 minutes)

**Hard limit: 3:00.** The running order below is timed to **2:50**, leaving 10 seconds of slack.
**Owner:** Person 3 (QA lead). **Presenters:** all three members, one section each.
**Follows:** the SRS scenarios S1 → S5 ([02-srs.md §4](02-srs.md)). Edge cases are shown inside the scenarios, not as
a separate section.

## Before recording

1. Stop the app, delete `src/Visma.Web/visma.db`, then `dotnet run --project src/Visma.Web`. A fresh database means
   the seeded data is predictable: **Grace Olaniyan is on site** (seeing Dr. Chinedu Eze), Ada and Ibrahim are not,
   Ibrahim had an interview with **Ms. Amina Bello** (Human Resources) 3 days ago, and **Mr. Segun Afolabi** (Security)
   is an inactive host.
2. Browser at about 1280 × 800, light mode, zoom 100%. Close other tabs.
3. Have a second window ready at phone width (Chrome DevTools → device toolbar → iPhone SE) for the last section.
4. Run `dotnet test` in a terminal **before** recording and leave the result on screen; don't wait for it on camera.
5. Record the screen with audio. Speak to the **front-desk officer's job**, not the code. One sentence per step.

## Running order (2:50)

| Time | Length | Presenter | On screen | Say (in your own words) |
|---|---|---|---|---|
| 0:00–0:15 | 15 s | Person 1 | Dashboard, then point along the sidebar | "VISMA replaces the paper visitor book: it registers visitors, records who they're seeing and why, and tracks check-in and check-out. We built it in three increments, one each." |
| 0:15–0:50 | 35 s | Person 2 | **S1: first-time visitor.** Check in → type **0807 555 1212** → no match → *Register them* (phone already filled) → clear the phone and save once to show the error → name **Chiamaka Obi**, phone back in → save → visitor details → **Check in** | "A new visitor is registered once, and the form says exactly what's missing. Phone numbers are stored in one format, so nobody is registered twice." |
| 0:50–1:10 | 20 s | Person 3 | Step 2: **Dr. Chinedu Eze** (ICT), purpose **Meeting** → **Check in** → the visitor pass | "Only staff who are still here appear, grouped by department. The pass shows who, whom, why and since when." |
| 1:10–1:35 | 25 s | Person 3 | **S2: returning visitor.** Check in → type **0812-987-6543** → straight to step 2 for Ibrahim Musa → **Delivery** → Check in. Then check in **0812-987-6543** again → refused, with Check out offered | "Dashes and spaces don't matter. And VISMA won't check the same person in twice." |
| 1:35–1:50 | 15 s | Person 3 | **S3: visitor leaves.** Dashboard → **Check out** on Grace's pass → "Checked out Grace Olaniyan after …" | "Check-out records the time and duration, and she leaves the on-site list." |
| 1:50–2:15 | 25 s | Person 2 | **S4: staff member leaves.** Hosts → **Deactivate** Mr. Tunde Bakare → Check in → **0803 123 4567** (Ada) → he's missing from the host list. Visit log → host filter: "Mr. Tunde Bakare (no longer here)" | "We never delete staff: they disappear from check-in, but their visit history stays." |
| 2:15–2:30 | 15 s | Person 3 | **S5: question about the past.** Visit log (last 7 days) → Host = **Ms. Amina Bello** → **Show visits** → Ibrahim's interview | "Security asks who visited HR this week. Filter by date and host." |
| 2:30–2:45 | 15 s | Person 1 | Phone-width window: dashboard, open the menu; toggle **Dark mode** | "It works on a phone at the gate, and in dark mode." |
| 2:45–2:50 | 5 s | Person 1 | Terminal with the earlier `dotnet test` result: **49 passed** | "Every rule is covered by automated tests." Close. |

## Keeping it under 3 minutes

- Rehearse once with a stopwatch. If a section runs long, shorten what you **say**, not the clicks.
- Record each presenter's section as its own clip, then join them: a mistake only costs that section.
- Over time after editing? Cut in this order: the phone/dark-mode shot (saves 15 s), then the blank-phone error in S1
  (about 10 s). Never cut a scenario: S1–S5 are the acceptance tests.

## If something goes wrong while recording

- Wrong data on screen: stop, delete `visma.db`, restart, and record that section again.
- Registration or deactivation goes wrong mid-take: the seeded visitors Ada and Ibrahim can stand in for the new
  visitor, and Mr. Afolabi is already inactive, so S4's check-in half still works.

## Screenshots for the report

Already in [`docs/screenshots/`](screenshots/):

| File | Shows |
|---|---|
| `p3-checkin-step1.png` | Check-in step 1: search plus recently registered visitors (Grace marked On site) |
| `p3-checkin-step2.png` | Step 2: host grouped by department, purpose, notes |
| `p3-pass.png` | Visitor pass after a successful check-in |
| `p3-double-checkin.png` | Double check-in refused, with the current pass and Check out |
| `p3-dashboard.png` | Dashboard: today's figures and on-site passes |
| `p3-checkout-message.png` | Check-out confirmation |
| `p3-visit-log.png` | Visit log filtered by date range and host |
| `p3-dashboard-phone-dark.png`, `p3-visit-log-phone-dark.png` | Phone width (375 px), dark mode |

Person 2 adds `p2-*.png` for registration and the host directory.
