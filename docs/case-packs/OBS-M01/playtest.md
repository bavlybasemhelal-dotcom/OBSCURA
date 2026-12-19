# Private playtest | The Forged Signature / التوقيع المزور

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-m01/Story/1`, then `/Cases/obs-m01/Briefing` and `/Cases/obs-m01/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-m01/Reconstruction/1` and `/Cases/obs-m01/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Authorization docket / مذكرة الإذن | 0.50 | 0.80 |
| main | images/main.jpg | Transfer ledger / دفتر النقل | 0.79 | 0.60 |
| side | images/side.jpg | Dispatch carrier / حافظة الشحن | 0.42 | 0.83 |
| side | images/side.jpg | Authority reference card / بطاقة مرجع الصلاحيات | 0.81 | 0.84 |

- Open `/Cases/obs-m01/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at (0.52, 0.56). Scanner should show the authored text in the active language.
- Enter `/Cases/obs-m01/Scenes/side` after inspecting Recorded entry.
- On `/Cases/obs-m01/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at (0.52, 0.48). Check front and reverse are distinct.
- Ask **Who reactivated T18? / من أعاد تفعيل T18؟** at `/Cases/obs-m01/Interrogation/staff-b`. Check for **I reserved a lorry. The registry must have supplied a fresh approval.**.
- In **Contradictions** choose that reply and **Dispatch carrier / حافظة الشحن** plus the inspected detail. A pairing with **Authority reference card / بطاقة مرجع الصلاحيات** should not match.
- In **Compare**, select **Authorization docket / مذكرة الإذن** and **Transfer ledger / دفتر النقل**. Check the case-specific finding in both languages. The Timeline lists 13:40 → 13:58 → 13:59.
- Ask the first additional witness via `/Cases/obs-m01/Interrogation/witness-1`. These additional records should appear in Evidence:
  - **Insurance notice / إشعار التأمين** after answering Dima Ash / ديما آش.
  - **Copy counter entry / قيد النسخ** after matching the comparison.
  - **Vehicle list / قائمة المركبات** after solving the puzzle.
- Open `/Cases/obs-m01/Puzzles`. Submit **40** first and check the puzzle remains unsolved. Submit **58**. Inspect newly released **Vehicle list / قائمة المركبات** in Evidence.
- In **Theories**, contrast **Kian Birch / كيان بيرش** and **Amal Sedge / أمل سيدج** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-m01/Deduction` and use this selection.

   - Suspect **Kian Birch / كيان بيرش**.
   - Motive **Keep a freight reservation from expiring / تفادي انتهاء حجز الشحن**.
   - Mandatory evidence Authorization docket / مذكرة الإذن, Dispatch carrier / حافظة الشحن, Vehicle list / قائمة المركبات, Transfer ledger / دفتر النقل.
   - Accepted optional evidence Authority reference card / بطاقة مرجع الصلاحيات.
5. First submit **Amal Sedge / أمل سيدج** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Insurance notice / إشعار التأمين** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Kian passed the refusal image off as authorization to keep T18’s booking. The tear-shaped mark matches the original and the dispatch carrier records his reactivation at 13:58. Amal’s refusal exposed the valuation difference. It did not authorize shipping.

قدّم كيان صورة الرفض على أنها إذن للحفاظ على حجز T18. تطابق اللطخة الأصل وتثبت الحافظة أنه فعّل النقل عند 13:58. كشف رفض أمل فرق التقييم ولم يأذن بالشحن.

The model stays in the cabinet. The registry separates approvals and refusals in both its dispatch queue and its ledger index.

يبقى النموذج في الخزانة. يفصل السجل الموافقات عن حالات الرفض في طابور الشحن وفهرس الدفتر.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
