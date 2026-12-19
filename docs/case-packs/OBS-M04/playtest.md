# Private playtest | The Silent Auction / المزاد الصامت

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-m04/Story/1`, then `/Cases/obs-m04/Briefing` and `/Cases/obs-m04/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-m04/Reconstruction/1` and `/Cases/obs-m04/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Provenance card / بطاقة المصدر | 0.51 | 0.88 |
| main | images/main.jpg | Display vessel / إناء العرض | 0.82 | 0.31 |
| side | images/side.jpg | Catalogue change packet / حافظة تعديل الكتالوج | 0.39 | 0.80 |
| side | images/side.jpg | Consignment slip / قسيمة الإيداع | 0.79 | 0.86 |

- Open `/Cases/obs-m04/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at (0.53, 0.54). Scanner should show the authored text in the active language.
- Enter `/Cases/obs-m04/Scenes/side` after collecting Provenance card / بطاقة المصدر.
- On `/Cases/obs-m04/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at (0.5, 0.5). Check front and reverse are distinct.
- Ask **Did you change the A17 listing? / هل عدلت قيد A17؟** at `/Cases/obs-m04/Interrogation/staff-a`. Check for **I changed its display order. The Sale label came from the consignment office.**.
- In **Contradictions** choose that reply and **Catalogue change packet / حافظة تعديل الكتالوج** plus the inspected detail. A pairing with **Consignment slip / قسيمة الإيداع** should not match.
- In **Compare**, select **Provenance card / بطاقة المصدر** and **Consignment slip / قسيمة الإيداع**. Check the case-specific finding in both languages. The Timeline lists 18:30 → 19:05 → 19:30.
- Ask the first additional witness via `/Cases/obs-m04/Interrogation/witness-1`. These additional records should appear in Evidence:
  - **Minimum lot policy / سياسة الحد الأدنى** after answering Marek Cove / ماريك كوف.
  - **Bid closing notice / موعد إغلاق العروض** after matching the comparison.
  - **Catalogue amendment index / فهرس تعديلات الكتالوج** after solving the puzzle.
- Open `/Cases/obs-m04/Puzzles`. Submit **Sale lot** first and check the puzzle remains unsolved. Submit **Display loan**. Inspect newly released **Catalogue amendment index / فهرس تعديلات الكتالوج** in Evidence.
- In **Theories**, contrast **Miro Alder / ميرو ألدر** and **Etta Bram / إيتا برام** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-m04/Deduction` and use this selection.

   - Suspect **Miro Alder / ميرو ألدر**.
   - Motive **Preserve the auction’s minimum lot count / الحفاظ على الحد الأدنى لعدد قطع المزاد**.
   - Mandatory evidence Provenance card / بطاقة المصدر, Catalogue change packet / حافظة تعديل الكتالوج, Catalogue amendment index / فهرس تعديلات الكتالوج, Consignment slip / قسيمة الإيداع.
   - Accepted optional evidence Minimum lot policy / سياسة الحد الأدنى.
5. First submit **Etta Bram / إيتا برام** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Display vessel / إناء العرض** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Miro changed the listing to preserve the lot count. The change packet gives his reason, and the provenance card attaches the photographed vessel to a display-only loan. Etta’s signed slip confirms the limit.

غيّر ميرو القيد للحفاظ على عدد القطع. تبين الحافظة سببه، وتربط بطاقة المصدر الإناء المصوّر بإعارة للعرض فقط. تؤكد قسيمة إيتا الموقعة حدود الإذن.

Bids for A17 are cancelled before the envelopes open. The vessel returns to storage for the lender.

تُلغى عروض A17 قبل فتح الظروف. يعود الإناء إلى المخزن تمهيداً لتسليمه إلى معيره.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
