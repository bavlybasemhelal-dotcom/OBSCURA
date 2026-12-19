# Private playtest | The House of Mirrors / بيت المرايا

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-h03/Story/1`, then `/Cases/obs-h03/Briefing` and `/Cases/obs-h03/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-h03/Reconstruction/1` and `/Cases/obs-h03/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Display loan record / سجل إعارة العرض | 0.52 | 0.89 |
| main | images/main.jpg | Mirrored photo display / عرض الصور أمام المرايا | 0.83 | 0.29 |
| side | images/side.jpg | Photo wallet / حافظة الصور | 0.36 | 0.82 |
| side | images/side.jpg | Shared inventory page / صفحة الجرد المشترك | 0.76 | 0.81 |
| annex | images/annex.jpg | Mounted photograph / الصورة المركّبة | 0.65 | 0.41 |
| annex | images/annex.jpg | Trust expense receipt / إيصال نفقة الصندوق | 0.88 | 0.43 |

- Open `/Cases/obs-h03/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at [0.52, 0.48]. Scanner should show the authored text in the active language.
- Enter `/Cases/obs-h03/Scenes/side` after inspecting Recorded entry.
- On `/Cases/obs-h03/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at [0.5, 0.52]. Check front and reverse are distinct.
- Ask **Were there two prints? / هل وُجدت نسختان؟** at `/Cases/obs-h03/Interrogation/staff-a`. Check for **The salon image has a reflection. The archive has one print with inventory number P6.**.
- In **Contradictions** choose that reply and **Photo wallet / حافظة الصور** plus the inspected detail. A pairing with **Shared inventory page / صفحة الجرد المشترك** should not match.
- In **Compare**, select **Display loan record / سجل إعارة العرض** and **Shared inventory page / صفحة الجرد المشترك**. Check the case-specific finding in both languages. The Timeline lists 12:15 → 12:36 → 18:00.
- Enter **Conservation annex / ملحق الترميم** via `/Cases/obs-h03/Scenes/annex` after the successful comparison. Collect both objects listed for that scene.
- Ask the first additional witness via `/Cases/obs-h03/Interrogation/witness-1`. These additional records should appear in Evidence:
  - **Branch budget sheet / كشف ميزانية الفرع** after answering Bao Rush / باو رَش.
  - **Parlour floor plan / مخطط الصالة** after matching the comparison.
  - **Print accession line / قيد تسجيل المطبوعة** after confirming the contradiction.
  - **Return witness note / مذكرة شاهد الرد** after answering Bao Rush / باو رَش.
  - **Escrow note / مذكرة الضمان** after solving the puzzle.
- Open `/Cases/obs-h03/Puzzles`. Submit **Salon photograph** first and check the puzzle remains unsolved. Submit **Display loan**. Inspect newly released **Escrow note / مذكرة الضمان** in Evidence.
- In **Theories**, contrast **Irene Nook / آيرين نوك** and **Jonah Elm / جونا إلم** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-h03/Deduction` and use this selection.

   - Suspect **Irene Nook / آيرين نوك**.
   - Motive **Count borrowed property toward one branch’s restoration contribution / احتساب المعار ضمن مساهمة أحد الفروع في الترميم**.
   - Mandatory evidence Display loan record / سجل إعارة العرض, Photo wallet / حافظة الصور, Shared inventory page / صفحة الجرد المشترك, Escrow note / مذكرة الضمان.
   - Accepted optional evidence Mounted photograph / الصورة المركّبة, Parlour floor plan / مخطط الصالة.
5. First submit **Jonah Elm / جونا إلم** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Mirrored photo display / عرض الصور أمام المرايا** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Jonah scored a temporary loan as a branch contribution. The loan terms reserve title, and the return record traces the same P6 back to shared custody. Irene’s account of the mirror explains the apparent second print without positing missing property.

احتسب جونا إعارة مؤقتة ضمن مساهمة الفرع. تحتفظ شروط الإعارة بالملكية، ويتتبع سجل الرد عودة P6 إلى العهدة المشتركة. يفسر قول آيرين بشأن المرآة ظهور نسخة ثانية دون افتراض وجود ممتلكات مفقودة.

A neutral mediator restores P6 to the shared ledger and replaces the erroneous value with the actual paid conservation expense.

يعيد وسيط محايد P6 إلى السجل المشترك ويستبدل القيد الخاطئ بمبلغ الترميم المدفوع فعلاً.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
