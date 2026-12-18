# UI/UX and bilingual visual direction
**Brand:** OBSCURA / Every detail holds a clue. The Case File emblem (approved PNG); not a new logo needed. See reference brand guide/theme. Use dark cinematic editorial UI: navy shadows, warm ivory text, antique gold accents, original museum/archive-inspired imagery, restrained serif headings and readable body fonts. Avoid generic dashboard-template appearance.

| Token | Hex | Usage |
|---|---|---|
| background | #09111D | Main canvas |
| surface | #111D2B | Panels, navigation |
| surface-raised | #1B2B37 | Raised cards |
| border | #344454 | Boundaries |
| accent | #D6AC66 | Primary actions/focus selection |
| accent-hover | #E7C383 | Active/hover |
| text | #F5E8CF | Main text |
| muted | #A5B1BE | Secondary text |
| success | #79CBA8 | Discovered/success |
| danger | #E77C80 | Contradiction/error |
| warning | #F1C47B | Hint/warning |
| info | #7CB9DE | Info/selection |

Use brand guide CSS tokens as reference, extend in local wwwroot CSS. Suggested Georgia and Segoe UI system fallbacks; for Arabic choose installed legible Arabic sans/serif with local licensed font when necessary. Verify Arabic shaping with long strings; no external font CDN. Status uses icon + label + color.

## Desired page experience
- Landing/onboarding/story/endings: beautiful original image-led compositions, negative space, chapter/story controls, legible text contrast overlays, subtle parallax (optional) and cinematic fades. Avoid fake film overlays that obstruct controls. Onboarding fixed content assets, not part of admin Media CRUD. No audio.
- Entry: language switch clearly accessible; form labels, errors, keyboard operation and password reveal as genuine JS interaction; distinct admin login but coherent branding. No role choosing for signup or sample-account hints.
- Library: visually diverse case art, difficulty/category, search/filter, continue indicators from local state, meaningful empty/error states.
- Investigation: persistent case navigation (overview, objectives, story/briefing), compact useful toolbar. Crime Scene real photo pan/zoom with accurately placed markers, selectable rooms, focus and collect. Evidence viewer visually immersive with functional controls, full image/front/back, actual hotspot/crop and tools; show instruction only if helpful.
- Board: connected cards readable, responsive. Provide fallback list/link editing, don't require drag to complete. Dynamic lines track cards. Interrogation: character portrait, transcript, gated questions and contradiction crosslink. Timeline and relationships labeled and selectable. Notes/puzzles/comparison/theory/objects: consistent visual treatment and useful validation.
- Deduction, report, reconstruction: clear incorrect/correct states; no official answer before correct; report metrics and retry. Cinematic reveal only when authorized.
- Admin: real role homepage, efficient sidebar, consistent CSS, accessible wizard, visible draft vs published, CRUD and validation. Drag/drop image selection or file input, visual hotspot placement and numeric input, server validates coordinates. Admin use case authoring must be straightforward during defense.

## Motion contract
Use CSS transforms/opacity and small JS state, avoid blocking long animations. Page entrance ~150–350ms; story scenes/tabs may use slower 300–600ms; no forced wait. Respect prefers-reduced-motion with visible static state. Disable automatic parallax/animations for reduced motion, no autoplay/flash. Keyboard focus preserved after dynamic update. Pointer capture, touch-action only in panning area. Rotation/zoom must keep anchored detail pins in correct image coordinates; fit/zoom clamps adapt on resize. No control that looks clickable but is inert.

## Responsive & localization
EN LTR / AR RTL, set html lang/dir per request; use logical CSS properties, RTL-aware nav arrows, preserve left/right spatial positions on scene assets (do not mirror the picture or coordinates). UI localization through a maintained resource/key approach, not client-side translation service. Both locale content fields validated by admin before publishing. Numbers/times formatted intentionally; rules use IDs/typed values not localized labels. Use responsive desktop-first cinematic layout with mobile/tablet stacking and touch targets, no horizontally clipped controls. Revisit language on same page with auth preserved.

## Reference caveat
V5 prototype is an interactive design preview; use every V5 screen/function as reference, with real MVC data and updated brand. Never expose the preview's route sidebar or fake demo controls in the final public site. Brand assets as copied from approved files; old name DetectiveLab appears only in reference material. Use user-provided logo locally. Generate new matching case imagery during content production, not stock placeholders.
