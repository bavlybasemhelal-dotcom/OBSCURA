# Private playtest | The Last Letter / الرسالة الأخيرة

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-e03/Story/1`, then `/Cases/obs-e03/Briefing` and `/Cases/obs-e03/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-e03/Reconstruction/1` and `/Cases/obs-e03/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Deposit receipt / إيصال الإيداع | 0.55 | 0.83 |
| main | images/main.jpg | Empty lectern / المنصة الفارغة | 0.85 | 0.35 |
| side | images/side.jpg | Dispatch sleeve / غلاف الإرسال | 0.39 | 0.83 |
| side | images/side.jpg | Programme tally / ورقة ترتيب الفقرات | 0.74 | 0.82 |

- Open `/Cases/obs-e03/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at (0.51, 0.48). Scanner should show the authored text in the active language.
- Enter `/Cases/obs-e03/Scenes/side` after collecting Deposit receipt / إيصال الإيداع.
- On `/Cases/obs-e03/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at (0.5, 0.46). Check front and reverse are distinct.
- Ask **Was the envelope moved into holding? / هل نُقل الظرف إلى الحجز؟** at `/Cases/obs-e03/Interrogation/staff-a`. Check for **I checked the permission file and made no change to the display.**.
- In **Contradictions** choose that reply and **Dispatch sleeve / غلاف الإرسال** plus the inspected detail. A pairing with **Programme tally / ورقة ترتيب الفقرات** should not match.
- In **Compare**, select **Deposit receipt / إيصال الإيداع** and **Dispatch sleeve / غلاف الإرسال**. Check the case-specific finding in both languages. The Timeline lists 17:20 → 18:05 → 18:30.
- Open `/Cases/obs-e03/Puzzles`. Submit **B** first and check the puzzle remains unsolved. Submit **D**.
- In **Theories**, contrast **Nella Brook / نيلا بروك** and **Edan Linn / إيدان لين** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-e03/Deduction` and use this selection.

   - Suspect **Nella Brook / نيلا بروك**.
   - Motive **Respect the family’s publication consent / احترام إذن العائلة بالنشر**.
   - Mandatory evidence Deposit receipt / إيصال الإيداع, Dispatch sleeve / غلاف الإرسال.
   - Accepted optional evidence none.
5. First submit **Edan Linn / إيدان لين** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Empty lectern / المنصة الفارغة** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Nella used her withdrawal authority when the family’s permission had not arrived. The receipt defines who can withdraw L6 and the sleeve records where she put it. Edan’s programme explains his separate request for envelopes.

استخدمت نيلا حق السحب حين لم يصل إذن العائلة. يحدد الإيصال من يحق له سحب L6 ويسجل الغلاف مكان إيداعها. يوضح برنامج إيدان سبب طلبه المنفصل للأظرف.

The family signs permission on the following day. The letter is opened on the lectern at a small second reading.

توقع العائلة الإذن في اليوم التالي. تُفتح الرسالة على المنصة في قراءة ثانية مصغّرة.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
