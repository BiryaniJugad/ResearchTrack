# ACT ResearchTrack: Progress Notes

Last updated: November 23, 2026
Stack: ASP.NET Core Razor Pages, EF Core (SQL Server). Namespace `ResearchTrack`. Scaffolded pages in `Pages/ResearchGroupPages`.

---

## 1. Done so far

### Model (`Models/Masterfile.cs`)
- `ResearchGroup`: TrackingNo (unique), Status, AiScore, Similarity, Remarks, Title, CourseCode, Section, Adviser, Members.
- `GroupMember`: Name, IsLeader.
- `GroupStatus`: 7 statuses with uppercase display names.
- Helpers: `Leader` (not stored), `DefaultMemberCount = 3`, `CreateWithDefaultSlots()`.
- Removed along the way: group numbers, attempts, receipt no., Similarity Before, student ID/email, `SubmittedAt`/`IsSubmitted`.

### Pages
| Page | Purpose | State |
|---|---|---|
| `Index` | Masterfile list (Tracking & Section, Leader & Members, Title, Scores & Status, Inspect), plain search box, "+ Add Group" button | Code written |
| `Details` (Inspect) | Group info and read-only members; staff edit Status, Similarity, AI Score, Remarks and save | Code written |
| `Create` | Add a group: title, course code dropdown, section, adviser, leader, preset member rows with add/remove | Code written |
| `Edit`, `Delete` | Still the default scaffold | Not changed yet |

### Supporting files
- `wwwroot/css/masterfile.css` (separate from `site.css`, no animations). Create-page styles were given as an extra snippet to append.
- `wwwroot/js/create-group.js` (add/remove member rows).
- `StatusUi` helper class (inside `Index.cshtml.cs`) for status text and badge color.

### Rules in place
- A group appears on the masterfile only once created. After that, **no user can change its members**.
- Before creation, the form starts with the leader plus 2 member rows, and rows can be added or removed. Empty rows are ignored.
- The tracking number is automatic (next number after the highest). Status starts as Pending.
- Staff encode AI Score, Similarity, and Remarks later from Inspect, not on Create.

---

## 2. Issues solved
| Problem | Fix |
|---|---|
| `Data` namespace not found, `TEntity` errors | I had guessed the context name and namespace. Take them from `Program.cs` / your scaffolded files and match the `DbSet` property name. |
| `GroupMembers` missing from context | Add `DbSet<GroupMember>`, or count with `SelectMany` as the Index page does. |
| Inline JS warnings (TS2339/TS2683) | Moved scripts into `.js` files. No Razor code in `.js`. |
| SqlClient error after model changes | Delete `Migrations/`, `Drop-Database`, then `Add-Migration` and `Update-Database`. |
| "localhost not found" | Fix build errors first, then run and open the exact `localhost:PORT` URL with `/ResearchGroupPages`. |
| Create page: two GET handlers | Delete the scaffolded `OnGet()`, keep `OnGetAsync()`. Also remove the scaffolded `OnPostAsync` and `ResearchGroup` property. |

---

## 3. Checklist before testing
- [ ] Project builds with 0 errors
- [ ] Context class name and `using` match in `Index`, `Details`, and `Create` page models
- [ ] `DbSet` property name matches (`_context.ResearchGroups` in Index and Details)
- [ ] Migration applied, database updated
- [ ] `masterfile.css` and `create-group.js` are in `wwwroot`
- [ ] Layout has `RenderSectionAsync("Scripts", required: false)`
- [ ] Create page has no leftover scaffolded methods or properties

Note: none of the pages have been compiled or run on my side. Expect small fixes.

---

## 4. Next steps
1. Test the full flow: Create a group, see it on Index, Inspect it, update status and scores.
2. Trim `Edit` to Title, Course Code, Section, Adviser, and Status. Show members as read-only.
3. `Delete`: admin only, with a link from Details.
4. Seed the demo data (12 groups, 48 students) for testing.
5. Later: filters (Course Code, Status), Export CSV, Groups/Roster tabs, login and roles, sidebar and Overview, requirements/attempts/revisions, score limits with red highlight.

## 5. Open questions
- Does "preset 3" mean 3 people in total (current) or the leader plus 3?
- Can staff correct group details after creation, apart from members?
- Who can delete a group, and should it remove the members too?
