# 05: Final report checklist

The submission is **one PDF**. This table maps every component the brief asks for to where its content already lives in the repo, and who is responsible for it. Tick items off as they're ready.

| ✓ | Report component (from the brief) | Source in this repo | Owner |
|---|---|---|---|
| [ ] | Project overview: project number and title, methodology | [01-project-plan.md](01-project-plan.md) §1–3 (project number still to fill in) | Person 1 |
| [x] | Feasibility study (technical, operational, schedule) | [01-project-plan.md](01-project-plan.md) §4 | Person 1 |
| [x] | Risk management summary | [01-project-plan.md](01-project-plan.md) §7 | Person 1 |
| [x] | SRS: functional and non-functional requirements, scenarios | [02-srs.md](02-srs.md) | Person 2 (validated by all) |
| [x] | Use case diagram | [03-design.md](03-design.md) §1 | Person 1 |
| [x] | Class diagram | [03-design.md](03-design.md) §4 | Person 1 + updates from P2 and P3 |
| [x] | Sequence diagram(s) | [03-design.md](03-design.md) §5 (P2), §6 (P3) | Persons 2 and 3 |
| [x] | Activity diagram | [03-design.md](03-design.md) §7 | Person 3 |
| [x] | System architecture diagram (layers + data storage) | [03-design.md](03-design.md) §2, §3 | Person 1 |
| [x] | Testing and validation log: test plan + test-case table | [04-test-plan.md](04-test-plan.md) (team acceptance walkthrough still to do) | Person 3 (QA lead), rows by all |
| [x] | GitHub repository link (public or view access) | `https://github.com/ceetek1/visma` (public) | Person 1 |
| [ ] | Video demonstration link | [HANDOFF-P3.md](handoff/HANDOFF-P3.md) §6 | Person 3 |
| [ ] | Application screenshots | `docs/screenshots/` (`p3-*` and `qa-*` done; Person 2's `p2-*` missing) | All (collected by Person 3) |
| [ ] | Group members, matriculation numbers and roles | [01-project-plan.md](01-project-plan.md) §6 (names and numbers still to fill in) | Person 1 |

## Turning the docs into the PDF

1. **Diagrams:** paste each Mermaid block from `03-design.md` into <https://mermaid.live>, then use *Actions → PNG*. Save the files as `docs/diagrams/*.png`.
2. **Text:** the Markdown files can be pasted into Word or Google Docs (headings and tables survive), or exported directly. In VS Code, the "Markdown PDF" extension does this.
3. **Order:** cover page → overview and feasibility → SRS → diagrams → architecture and design notes → testing log → screenshots → links (GitHub, video) → members and roles.
4. **Before submitting:**
   - [x] Fresh clone of `main` builds and runs with no errors (the brief requires it): checked 29 Nov 2026 at `648ee24`,
     0 warnings, 49 tests passed, every page loads
   - [ ] GitHub repo and video links open in a private/incognito window
   - [x] Every **Must** requirement has a passing test in the log (checked 29 Nov 2026)
