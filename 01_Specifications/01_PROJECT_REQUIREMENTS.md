# OBSCURA approved functional baseline

## Purpose and roles
An immersive fictional investigation platform. A real user creates an Identity account or logs in, reads a story before the briefing, explores authored locations and evidence, investigates contradictions, tests theories and submits a deduction. Admin creates and publishes complete cases through one dynamic case studio. No public demo mode. No online dependency at runtime. Course project completed by two students.

## Source-of-truth distinctions
The assignment requires: ASP.NET Core MVC, Identity for login/register/logout/password security, Admin & User roles, seed one Admin and default User registration, role-tailored homepage, cohesive CSS, >=2 JavaScript interactions, admin full CRUD, user view only, server authorization, two-person contribution and understandable original code. This is authoritative. V5 sample contains a design navigator/preview, training controls and fake admin data; those do not become end-user product requirements. Actual implementation must have working DB, real accounts and CRUD. New decisions: OBSCURA branding, PostgreSQL, fully bilingual, local browser progress (not DB), no audio, separate admin entrance, 13 case content packs/6 seed.

## Identity and public entry
- Landing explains premise; four fixed onboarding scenes: Welcome / every clue tells a story / question every account / discover the truth, with generated original cinematic stills, animated layers/transition, Back/Next/Skip and replay from help. No admin-editable onboarding. Remember completion per browser; first-time user can see intro before signup/login.
- How to Play; login, signup and logout with Identity (validation, CSRF). No bypass/sample user. New signup always User; no role selector; Admin seed via secure setup. Logo on Login and Signup opens separate Admin Login after double click or touch double-tap, with keyboard equivalent (documented helper; not authentication). On admin login only Admin accounts allowed, user login only User. Direct admin URLs always protected.
- Role-specific dashboards. User library displays published cases only. Admin dashboard case studio.

## Investigation content and interaction (V5 baseline)
| ID | Requirement / workflow | Acceptance |
|---|---|---|
| F01 | Case Library search, category and Easy/Medium/Hard filters | Published rows from DB in both languages; meaningful empty state |
| F02 | Case Story and Briefing | Ordered illustrated narrative chapters before briefing; no solution reveal; skip/review behavior clear |
| F03 | Investigation Room | Case overview, navigable tools, objective/progress summary, resume/restart |
| F04 | Multi-Location Crime Scene Explorer | Panorama/illustration per location; pan/drag mouse/touch, zoom wheel/pinch/buttons, keyboard arrows, reset/fit and expand. Bounded motion, optional subtle parallax off with reduced-motion. Anchored normalized hotspot positions. Click reveals observation and collect linked evidence. Locations selectable via tabs and map; scene transition |
| F05 | Evidence Discovery | Initially only configured starting items; discover via location hotspot/question/puzzle/rule. Evidence inventory updates; coverage status; undiscovered content not listed as available. All case-specific discovery data-driven |
| F06 | Evidence Viewer | Multi-page/face local images or documents; pan, zoom, rotate, reset/fit, expand, touch/keyboard controls; evidence-detail hotspots anchored to image under transform. Detail click focuses/crops actual image and returns label and authored text. Different front/back or pages. Tool state and meaningful action. Do not represent generated handwriting as verified OCR |
| F07 | Investigation Toolkit | Magnifier/zoom, flashlight mask moves with pointer/touch, simulated UV-authored detail reveal, scanner shows authored transcription, compare tool. Tools scoped to supported evidence; no actual forensic capability |
| F08 | Evidence Board | Collected cards with preview and mark important; drag/reposition (keyboard alternative or accessible order control), select two, link/unlink and annotate; visual line follows position, save state locally |
| F09 | Suspect Profiles & Relationships | Authored portraits, role, known background, potential motive; relationship edges labeled, avoid spoiler; navigate interview |
| F10 | Interrogation | Preauthored multilingual Q&A; character selection/transcript; some questions unlock by discovered evidence or objective. Confront contradictions through rule, no AI/chatbot |
| F11 | Timeline | Ordered time/events, select details, compare statement/evidence and highlight conflicts (fictional scenario) |
| F12 | Detective Notebook | User notes by observations/questions/theories, optional marked clues; edit locally; autosave per case/user |
| F13 | Hints | Ordered unlock, progressive, optional configured cost; no spoilers by default |
| F14 | Evidence Comparison | Select two different discovered items, images/details side by side and authored comparison notes if defined; no arbitrary inference |
| F15 | Contradiction Detector | Select statement and discovered evidence; match admin-authored rule, display conflict/explanation, optional unlocked questions/evidence; no AI |
| F16 | Puzzle Lab | Authored puzzles (choice/text/number/order as supported); validate answer server-side; optional unlock; meaningful feedback/non-spoiler; no executable custom scripts |
| F17 | Theory Builder | Multiple hypotheses: suspect, motive, supporting and opposing clues/reasoning, compare/edit/delete locally; transfer relevant selection to deduction, not truth label |
| F18 | Dynamic Case Objectives | Criteria linked to discovery, details, questions, comparison, contradiction, puzzle, theory and deduction; configured target/optional; tracks live progress |
| F19 | Final Deduction | Select suspect/motive and discovered supporting evidence; server validates relationship and evaluates according to case official solution, configured weights totaling 100; no answer leakage on wrong attempt |
| F20 | Evaluation and Results | Score breakdown, feedback/retry, hints and attempts; correct deduction unlocks ending. Report does not assert tamper-proof personal score |
| F21 | Case Reconstruction | Ordered illustrated ending chapters after correct conclusion. Admin-only spoiler preview; public user cannot directly retrieve solution media |
| F22 | Debrief Report | Local session duration, discoveries/details, questions, hints, attempts, score, objectives and next action; no DB gameplay mutations |
| F23 | Browser persistence | Account/case/revision-scoped Local Storage; autosave, resume, reset, fall back when unavailable. No account credentials, duplicate leakage between accounts, or sync claim |

## Admin Case Studio
- Dashboard/category management and CRUD for Case plus related entities. Draft/Published status, delete confirmation and safe dependent handling. Bilingual authoring with server validation. Wizard: metadata -> story -> locations/map/media -> characters/relationships -> evidence & detail pages/hotspots -> Q&A/timeline -> puzzles/rules/objectives/hints -> solution/evaluation/ending -> playtest/validation -> publish. Save drafts at each step and revisit. Admin may upload validated local images, with original display name and generated safe filename; verify dimensions/size and content type; never execute uploaded content.
- Admin scene editor visually selects/adjusts normalized X/Y coordinates on generated panorama; supports multiple locations. Add/remove hotspots and link valid same-case evidence. Evidence detail editor page/side coordinates normalized and authored description, tool requirements, optional unlock. No fixed IDs/positions from sample.
- Map editor and relations, story/ending editor, local media library case-scoped; onboarding is bundle-fixed outside admin.
- Interrogation, timeline, hints, puzzles, rules, objectives, evaluation weights and solution UI; no hardcoded cases or arbitrary admin scripts.
- Preview and validation: check both locales, media presence, references, valid coordinates, all required clues reachable from starting nodes, questions/puzzle/rules reachable, clue requirements noncircular, complete story/briefing/ending, valid motive/suspect, weights 100 and unique keys; test known correct/incorrect solution. Draft not public; publishing requires server check. For changes to published case content, increment revision; prompt user to restart outdated local game or migrate safely. Authoring time saving: allow reasonable editor defaults but no public blank/invalid case.
- Playtest mode for authenticated admin only uses same investigation UI/logic with non-production temporary local state; no public demo button. This is distinct from investigator account registration.

## Other cross-cutting requirements
- EN/AR content, UI validation messages, locale switch, RTL/LTR, no reliance on text matching for IDs/rules. Questions/answers accept normalized alternatives authored per language. See UX spec.
- Local DB and local assets only. No audio and no cloud. Security and user read-only in 03_DATA_AND_SECURITY.
- At least 2 real JS interactions explicit for professor: required field validation + dynamic case builder hotspot/editor or library filtering; in addition to evidence pan/zoom and other UI.
- All 13 cases original with 6 seed and 7 manual packs. User adds three (one per difficulty), one selected Easy live, 3 reserves. Story authoring should prioritize intrigue, variety and fair clue chains. No real crime reenactment or graphic material.
