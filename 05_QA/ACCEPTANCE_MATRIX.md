# End-to-end acceptance matrix
OWNER-ONLY RUNTIME ACCEPTANCE. Codex may inspect implementation and run compile-only dotnet build; it must not run the website, browser, automated tests, live DB queries, migrations, seed, HTTP requests or test runners. Every runtime/UI/DB row starts PENDING_OWNER_TEST. The owner manually performs the verification steps on a local test environment and supplies results; only then document owner PASS/FAIL/BLOCKED and evidence. Never pre-mark or confuse compilation with runtime success. The owner may optionally execute provided automated test commands. Do not test against actual course data destructively.

| ID | Goal | Verification |
|---|---|---|
| Q01 | MVC/PG local | Actual MVC app builds and runs; EF migrations apply on clean PostgreSQL; restart retains case/Identity data; no database fallback |
| Q02 | Identity | Signup valid User; duplicate/invalid fails; login/logout password handling; no demo button; seed one configured Admin idempotently; no secrets committed |
| Q03 | Role access | Guest denied protected routes; User denied every admin GET/POST including direct route, forged role, delete, publish, uploads; Admin only on Admin Login; safe redirects; CSRF |
| Q04 | User read-only | Compare content DB counts/checksums before/after view, progress, answer checks, correct/wrong deduction; no DB gameplay mutations; account creation is explicitly required |
| Q05 | Local progress | Collect evidence/hint/link/note/theory, reload/login same account resume; other account different data; signout clears UI; revision/reset/corrupt storage handled |
| Q06 | EN/AR | Entire journey and wizard both languages, RTL/LTR, switch retains current page, no broken long labels, content bilingual |
| Q07 | Fixed onboarding | 4 animated chapters; skip/replay; not in admin/media editor; local imagery; reduced-motion |
| Q08 | Dynamic admin CRUD | Create category/case and related records from UI, edit/delete sample draft; validate all; uploaded image local; keep changes after restart; no hardcoded case title/IDs |
| Q09 | Publish/access | Invalid draft can't publish; user cannot see unpublished or cross-case child/media; valid full case publishes; revision updated; safe delete |
| Q10 | Scene & discovery | Multi room, mouse drag/touch pinch/wheel/buttons/keyboard, fit/reset/expand; marker anchored during transform/resize; collect appropriate evidence only; no image-only dead interactions |
| Q11 | Viewer | Different evidence pages/flip, rotating, zoom/pan, focus/crop with actual authored detail, magnifier/flashlight/UV/scanner supported; keyboard/reduced motion; details trigger progress |
| Q12 | Board & notes | Drag/link/select/unlink, lines follow, mark, connection note, notebook categories, persisted after refresh; accessible alternatives |
| Q13 | Question/rules/timeline | Genuine gate based on discovery, actual Q&A, compare records, contradiction, authored timeline/relationships, correct/incorrect pair; non-spoiler |
| Q14 | Puzzle/theory/objectives | Correct/incorrect each supported puzzle type; actual unlock; two hypotheses supporting/opposing; dynamic objective criteria optional/required |
| Q15 | Deduction / result | Reject foreign IDs, duplicate evidence and invalid revision; weights sum 100; wrong clue/motive/suspect returns feedback no secret; correct unlocks report/ending; expired/wrong user/locked direct media denied; report accurate |
| Q16 | Case playtest/validation | From admin wizard add brand-new non-seed case, add each entity and condition, invalid links/coords/translation/assets/cyclic gate rejected, publish and complete as newly registered user; remove test fixture from test environment only |
| Q17 | 13 content packs | 4/5/4; 6 seed only 2/2/2; manual packs absent; complete assets/EN/AR, exact images/markers; run documented correct path + wrong attempt per seeded case; E04 wizard ready; no placeholders/copy of existing stories |
| Q18 | UI & interactions | Brand, link routes, no dead buttons, responsive at desktop 1440, tablet 768, mobile 390; keyboard focus; reduced motion; contrast; visibly interactive JS form validation and dynamic content updates; no hidden text/overlap |
| Q19 | Offline runtime | After dependencies/media installed, disable external network; run localhost+PG, login, load assets, play and admin edit; no CDN/network fonts/calls, sound absent; dev setup documented |
| Q20 | Defense | Source code builds; every custom source file inventoried and explained in final docs with real line refs; test files and generated scaffolding summarized; 2-student split and one live case rehearsal |
