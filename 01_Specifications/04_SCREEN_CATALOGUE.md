# Screen catalogue: preserves V5 (33 investigator/entry + 24 admin) and adds Admin Login
57 V5 screen concepts + one distinct Admin Login = 58 screen concepts. Several screens can be steps/routes in one coherent wizard; counts are not a mandate for 58 controllers or duplicated code. URLs below descriptive; actual routes documented by stage. No mock preview navigation.

| # | Entry/User screen | Stage |
|---|---|---|
| 1 | Landing Page | 05 |
| 2–5 | Onboarding 1 Welcome, 2 Evidence, 3 Question Everything, 4 Truth | 05 |
| 6 | How to Play | 05 |
| 7 | Login | 04 |
| 8 | Sign Up | 04 |
| 9 | Investigator Dashboard | 07 |
| 10 | Case Library | 07 |
| 11 | Case Story | 07 |
| 12 | Case Briefing | 07 |
| 13 | Investigation Room | 07 |
| 14 | Crime Scene Explorer | 08 |
| 15 | Evidence Board | 08 |
| 16 | Evidence Viewer | 08 |
| 17 | Suspect Profiles | 09 |
| 18 | Interrogation Room | 09 |
| 19 | Relationship Board | 09 |
| 20 | Case Map | 08 |
| 21 | Timeline | 09 |
| 22 | Detective Notebook | 09 |
| 23 | Hint Center | 09 |
| 24 | Evidence Comparison | 09 |
| 25 | Contradiction Detector | 09 |
| 26 | Puzzle Lab | 09 |
| 27 | Investigation Toolkit | 08–09 |
| 28 | Theory Builder | 09 |
| 29 | Case Objectives | 09 |
| 30 | Submit Deduction | 10 |
| 31 | Case Results | 10 |
| 32 | Case Reconstruction | 10 |
| 33 | Case Debrief | 10 |

| # | Admin screen | Stage |
|---|---|---|
| 34 | Admin Dashboard | 06 (role landing Stage 04) |
| 35 | Case Management | 06 |
| 36 | Category Management | 06 |
| 37 | Case Builder (wizard) | 06 |
| 38 | Evidence Management | 06 |
| 39 | Character Management | 06 |
| 40 | Interrogation Management | 06 |
| 41 | Timeline Management | 06 |
| 42 | Hint Management | 06 |
| 43 | Solution Management | 06 |
| 44 | Case Preview | 06 (playtest integrated 10) |
| 45 | Publishing | 06 (complete checks 10) |
| 46 | Story Builder | 06 |
| 47 | Crime Scene Editor | 06 |
| 48 | Case Map Editor | 06 |
| 49 | Relationship Manager | 06 |
| 50 | Media Library | 06 |
| 51 | Evaluation Settings | 06 |
| 52 | Ending Builder | 06 |
| 53 | Evidence Detail Editor | 06 |
| 54 | Puzzle Management | 06 |
| 55 | Contradiction Rules | 06 |
| 56 | Objective Management | 06 |
| 57 | Playtest & Validation | 06 (complete tests 10) |
| 58 | Admin Login (new approved addition) | 04 |

Flow: Landing → cinematic fixed intro → real Sign Up/Login → role-specific dashboard → library → story → briefing → room ↔ all investigation tools → deduction → results → (wrong retry or correct reconstruction) → debrief/library. Admin shortcut on auth logos → separate Admin Login → admin dashboard → cases / categories / media → case wizard → validation/playtest → publish. Playtest is Admin only; no public demo account. Persist progress locally only, no DB writes from User beyond required Identity.
