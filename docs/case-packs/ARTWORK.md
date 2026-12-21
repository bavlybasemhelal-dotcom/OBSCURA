# Case artwork

The JPEGs are saved under the individual case folders in `docs/case-packs/OBS-*/images/`. Each `assets-manifest.json` records the role, dimensions, localized alt text, source, checksum and visual pins. The manifest entries starting with `OBSCURA case redesign /` identify the new work. The application uses the existing media roles and access rules for the replacement files.

## Redesign prompts and exports

- Case artwork. The built-in ImageGen prompt calls for a single original cinematic photograph of the inciting location, with the focal prop in the central area, warm practical lighting and navy shadows. The per-case setting and prop are listed below. The library cover and story opening are separate crops of that shot. Covers are 1200 × 900. Story openings are 1536 × 864 or 1440 × 810, according to the source.
- Investigation rooms. The built-in ImageGen prompt asks for a single sharp interior with the corresponding record and object on separated visible surfaces, natural lighting and no readable lettering or on-image labels. The file uses the full composition. Each accepted prop sets its own normalized pin in the manifest, case data, author guide and playtest.
- Character and evidence photography. The built-in ImageGen prompts specify the individual character's age range, role, outfit and a neutral expression, or the physical clue and relevant side. Photos use a centered subject and a discreet background. The prompts avoid extra clues and lettering.
- Document images. Typeset facsimiles use case colors, existing labels and the authored text where the original illustrated record carried it. Neutral public records and front-facing media use marks instead of exposing protected inscriptions. The evidence tool retains the full original bilingual transcription.
- Closure art. Use a single warm, quiet shot of the resolved case and a typeset author record where present. These files remain in the case packs with Solution access.

## Source subject guide

The prompt requested a full-bleed 4 × 3 grid of individual cinematic photographic assets with uniform tile boundaries and no gutters or watermarks. Tile order was cover, exterior opening, first scene, second scene, first portrait, second portrait, first evidence close-up, carrier front, carrier reverse, incident close-up, independent contextual record and private ending. Each scene prompt placed a record and a second prop on visible surfaces. Actual visual positions came from inspection of the cropped outputs.

| Case | Setting and palette | Cover and incident | Record, carrier and context | Portrait briefs | Ending |
|---|---|---|---|---|---|
| OBS-E01 | Sepia library archive and blue-gray bindery | Brass hook on archive wall | Cream clipboard, lavender envelope, wooden key tray with linen ribbon | Librarian in maroon, young binder in denim | Brass key returned at dawn |
| OBS-E02 | celadon art gallery | empty gilt frame | yellow condition card, red padded cart, aubergine inventory card | curly-haired Black woman registrar and clean-shaven older installer | portrait rehung in gallery |
| OBS-E03 | rainy bookshop and paper wrapping nook | vacant reading lectern | blue receipt, brown dispatch sleeve, linen tally slip | young woman bookseller and older man event host | opened letter on lectern |
| OBS-E04 | small exhibition office and inspection alcove | blue crate with visibly split ochre seal | white signed inspection sheet, red seal fragment, green inventory card | short-haired woman clerk and male conservator with black glasses | crate sealed with new blue paper seal |
| OBS-M01 | terracotta registry office and lilac dispatch bay | open transfer ledger | cream signature docket, blue dispatch label, scarlet authority card | older woman registrar and young man dispatcher | artifact back in its walnut cabinet |
| OBS-M02 | indigo observatory and copper instrument workshop | vacant notebook stand under telescope | ivory time chart, gray repair sleeve, green bench receipt | young woman observer and middle-aged man technician | notebook resting next to telescope |
| OBS-M03 | mint competition corridor and vermilion model workroom | empty locker with yellow numberless face | orange intake card, blue model transit box, cream judging receipt | older woman judge and young man contestant | competition model on a display plinth |
| OBS-M04 | black-tie plum auction saloon and brass records office | porcelain vessel under auction spotlight | cream provenance card, scarlet box, green consignment slip | bald male auctioneer and silver-haired woman consignment clerk | porcelain vessel returned to storage |
| OBS-M05 | umber cartography studio and sage conservation lab | large atlas open to pale sheet | blue stitching record, tan mounting sleeve, cream page register | female cartographer in linen and older male paper conservator | atlas with matching restored foldout |
| OBS-H01 | sepia clock shop and teal community museum | ornate brass table clock | tan repair ledger sheet, ruby receipt sleeve, blue custody register | gray-haired woman horologist and bearded man donor liaison | table clock on a correctly labeled museum display |
| OBS-H02 | blue museum office and ochre dry study room | vacant curator's desk | ivory appointment sheet, navy catalog packet, orange reception register | gray-haired woman curator and young woman reception lead | curator reading safely in a quiet study |
| OBS-H03 | pale green mirrored reception parlor and mauve family archive | mirror reflecting wall of framed pictures | ivory loan record, blue photo wallet, peach inventory sheet | elderly woman family archivist and middle-aged male estate secretary | family photograph returned to a shared cabinet |
| OBS-H04 | slate municipal archive and mustard registry annex | vacant thirteenth dossier slot in filing cabinet | silver circulation slip, teal dossier sleeve, cream intake register | bald man archive officer and younger woman registry manager | correctly filed thick red dossier |

## Supplemental sheets

- For H01, the prompt requested a brass clock calibration bench, paper rate chart, cabinet receipt and portraits of the mechanical examiner, acquisitions chair and volunteer.
- For H02, it requested the museum reception desk, visitor register, internal mail tray and portraits of the trustee, runner and examiner.
- For H03, it requested a conservation annex with a mounted family photo, trust receipt and portraits of the photographer, conservator and mediator.
- For H04, it requested the accession workbench, return tray, intake register and portraits of the cataloguer, courier and auditor. A second sheet requested the council anteroom, audit office, hearing slip and printer status card.
- For the Medium cases, the portrait sheet requested a distinct insurance clerk, visiting astronomer, competition steward, art lender and print librarian in the corresponding case setting.
- Contact sheets contained original fictional settings and characters. Images used for the front and reverse are separate crops of separately generated views. The gallery carrier, model box and seal fragment show opposite sides of physical objects rather than document pages.

## Coordinate and text conventions

X and Y are fractions of the cropped image from its top-left. Arabic pages retain those physical positions. The panorama editor uses these scene images, which are approximately square. Readable English text appears in locally authored record art. The bilingual transcription and detail text are the authoritative in-world record for both authored and illustrative images. Generated marks and writing are illustrative. Private closure notes and ending stills are listed in the author manifest and stored as Solution media when seeded.

Visual placement and the bilingual UI remain **PENDING_OWNER_TEST** in the application.
