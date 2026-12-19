# Private playtest | The Empty Locker / الخزانة الفارغة

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-m03/Story/1`, then `/Cases/obs-m03/Briefing` and `/Cases/obs-m03/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-m03/Reconstruction/1` and `/Cases/obs-m03/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Intake card / بطاقة الاستلام | 0.55 | 0.84 |
| main | images/main.jpg | Empty locker / الخزانة الخالية | 0.88 | 0.34 |
| side | images/side.jpg | Transit box / صندوق النقل | 0.44 | 0.83 |
| side | images/side.jpg | Judging receipt / إيصال التحكيم | 0.82 | 0.89 |

- Open `/Cases/obs-m03/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at (0.52, 0.53). Scanner should show the authored text in the active language.
- Enter `/Cases/obs-m03/Scenes/side` after collecting Intake card / بطاقة الاستلام.
- On `/Cases/obs-m03/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at (0.52, 0.48). Check front and reverse are distinct.
- Ask **Who changed the display model? / من غيّر النموذج المعروض؟** at `/Cases/obs-m03/Interrogation/staff-a`. Check for **I sent the large model for inspection. Its place on the table stayed empty.**.
- In **Contradictions** choose that reply and **Transit box / صندوق النقل** plus the inspected detail. A pairing with **Judging receipt / إيصال التحكيم** should not match.
- In **Compare**, select **Intake card / بطاقة الاستلام** and **Transit box / صندوق النقل**. Check the case-specific finding in both languages. The Timeline lists 14:15 → 14:35 → 15:00.
- Ask the first additional witness via `/Cases/obs-m03/Interrogation/witness-1`. These additional records should appear in Evidence:
  - **Demonstration list / قائمة الشرح** after answering Asha Bell / آشا بيل.
  - **Team pass / بطاقة الفريق** after matching the comparison.
  - **Floor safety slip / إشعار سلامة القاعة** after solving the puzzle.
- Open `/Cases/obs-m03/Puzzles`. Submit **V12** first and check the puzzle remains unsolved. Submit **D2**. Inspect newly released **Floor safety slip / إشعار سلامة القاعة** in Evidence.
- In **Theories**, contrast **Tessa Wren / تيسا رين** and **Sami Fern / سامي فيرن** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-m03/Deduction` and use this selection.

   - Suspect **Tessa Wren / تيسا رين**.
   - Motive **Keep a public display slot occupied while a stand is checked / إبقاء موضع العرض مشغولاً أثناء فحص الحامل**.
   - Mandatory evidence Intake card / بطاقة الاستلام, Transit box / صندوق النقل, Floor safety slip / إشعار سلامة القاعة, Judging receipt / إيصال التحكيم.
   - Accepted optional evidence Empty locker / الخزانة الخالية, Demonstration list / قائمة الشرح.
5. First submit **Sami Fern / سامي فيرن** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Team pass / بطاقة الفريق** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Tessa used the teaching model during an inspection pause and left the wrong entry card by it. The original intake distinguishes both bases, and the transit box records her instruction. The judging receipt excludes any awarded points during the swap.

استخدمت تيسا النموذج التعليمي أثناء توقف الفحص وأبقت بجواره بطاقة المشاركة الخطأ. يميز قيد الاستلام القاعدتين ويثبت الصندوق تعليماتها. يؤكد إيصال التحكيم عدم منح درجات خلال التبديل.

The crew levels the stand and restores V12. Number cards stay with the original models during future safety checks.

يسوّي الفريق الحامل ويعيد V12. تبقى البطاقات مع نماذجها الأصلية أثناء الفحوص المقبلة.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
