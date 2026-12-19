# Private playtest | The Thirteenth File / الملف الثالث عشر

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-h04/Story/1`, then `/Cases/obs-h04/Briefing` and `/Cases/obs-h04/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-h04/Reconstruction/1` and `/Cases/obs-h04/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Circulation slip / قسيمة التداول | 0.46 | 0.86 |
| main | images/main.jpg | Empty file slot / موضع الملف الفارغ | 0.90 | 0.31 |
| side | images/side.jpg | Dossier sleeve / غلاف الملف | 0.33 | 0.82 |
| side | images/side.jpg | Annex intake register / سجل استلام الملحق | 0.77 | 0.82 |
| annex | images/annex.jpg | Sealed returns tray / صينية الرد المختوم | 0.43 | 0.69 |
| annex | images/annex.jpg | Intake duplicate / نسخة قيد الاستلام | 0.86 | 0.73 |
| hearing-room | images/hearing-room.jpg | Hearing reschedule slip / قسيمة إعادة الجدولة | 0.74 | 0.84 |
| audit-room | images/audit-room.jpg | Status-card tray log / سجل طباعة بطاقات الحالة | 0.31 | 0.57 |
| audit-room | images/audit-room.jpg | Council reporting cutoff / موعد تقرير المجلس | 0.77 | 0.80 |

- Open `/Cases/obs-h04/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at [0.5, 0.52]. Scanner should show the authored text in the active language.
- Enter `/Cases/obs-h04/Scenes/side` after inspecting Recorded entry.
- On `/Cases/obs-h04/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at [0.5, 0.48]. Check front and reverse are distinct.
- Ask **Why did D13 vanish from the overdue report? / لماذا اختفى D13 من تقرير التأخير؟** at `/Cases/obs-h04/Interrogation/staff-b`. Check for **A withdrawal order must have come down before the transfer. My report followed the feed.**.
- In **Contradictions** choose that reply and **Dossier sleeve / غلاف الملف** plus the inspected detail. A pairing with **Annex intake register / سجل استلام الملحق** should not match.
- In **Compare**, select **Circulation slip / قسيمة التداول** and **Annex intake register / سجل استلام الملحق**. Check the case-specific finding in both languages. The Timeline lists 08:45 → 08:53 → 09:06.
- Enter **Accession workstation / محطة تسجيل العهدة** via `/Cases/obs-h04/Scenes/annex` after confirming the contradiction. Collect both objects listed for that scene.
- The yellow intake opens the council anteroom. Collect the hearing slip before the puzzle. After the correct puzzle, enter the audit office and collect the printed card and memo.
- Ask the first additional witness via `/Cases/obs-h04/Interrogation/witness-1`. These additional records should appear in Evidence:
  - **Withdrawal authority index / فهرس صيَغ السحب** after answering Rhea Brine / ريا براين.
  - **Due-items filter printout / مطبوعة مرشح المتأخرات** after solving the puzzle.
- Open `/Cases/obs-h04/Puzzles`. Submit **False withdrawal card → Central transfer → Annex intake** first and check the puzzle remains unsolved. Submit **Central transfer → Annex intake → False withdrawal card**. Inspect newly released **Due-items filter printout / مطبوعة مرشح المتأخرات** in Evidence.
- In **Theories**, contrast **Sana Alder / سانا ألدر** and **Arlo Bracken / آرلو براكن** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-h04/Deduction` and use this selection.

   - Suspect **Sana Alder / سانا ألدر**.
   - Motive **Omit an overdue hearing from the council report / حذف جلسة متأخرة من تقرير المجلس**.
   - Mandatory evidence Circulation slip / قسيمة التداول, Dossier sleeve / غلاف الملف, Annex intake register / سجل استلام الملحق, Hearing reschedule slip / قسيمة إعادة الجدولة, Status-card tray log / سجل طباعة بطاقات الحالة, Due-items filter printout / مطبوعة مرشح المتأخرات.
   - Accepted optional evidence Intake duplicate / نسخة قيد الاستلام, Council reporting cutoff / موعد تقرير المجلس.
5. First submit **Arlo Bracken / آرلو براكن** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Empty file slot / موضع الملف الفارغ** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Sana assigned a withdrawal card after the annex accepted D13 so the overdue report would omit the hearing. The circulation slip and intake establish legitimate custody, whereas the sleeve records the later false status. The physical file was retained throughout.

ألحقت سانا بطاقة سحب بعد استلام الملحق D13 حتى يسقط موعد الجلسة من تقرير التأخير. تثبت القسيمة وسجل الاستلام عهدة مشروعة بينما يوثق الغلاف الصفة الكاذبة اللاحقة. ظل الملف الفعلي محفوظاً طوال الوقت.

The clerk restores D13 to the calendar with its original dates. The council receives a corrected report and the reason for each status change.

يعيد الموظف D13 إلى الجدول بتواريخه الأصلية. يتسلم المجلس تقريراً مصححاً وسبب كل تغيير في حالته.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
