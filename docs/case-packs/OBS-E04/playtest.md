# Private playtest | The Broken Seal / الختم المكسور

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-e04/Story/1`, then `/Cases/obs-e04/Briefing` and `/Cases/obs-e04/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-e04/Reconstruction/1` and `/Cases/obs-e04/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Signed inspection sheet / استمارة الفحص الموقعة | 0.40 | 0.80 |
| main | images/main.jpg | Broken seal on crate / الختم المكسور على الصندوق | 0.76 | 0.45 |
| side | images/side.jpg | Seal fragment / شظية الختم | 0.41 | 0.86 |
| side | images/side.jpg | Morning inventory / جرد الصباح | 0.71 | 0.85 |

- Open `/Cases/obs-e04/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at (0.45, 0.82). Scanner should show the authored text in the active language.
- Enter `/Cases/obs-e04/Scenes/side` immediately.
- On `/Cases/obs-e04/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at (0.48, 0.52). Check front and reverse are distinct.
- Ask **Did you open S8 after the alert? / هل فتحت S8 بعد الإنذار؟** at `/Cases/obs-e04/Interrogation/staff-b`. Check for **I responded to the alert. I only checked the outside of the crate.**.
- In **Contradictions** choose that reply and **Signed inspection sheet / استمارة الفحص الموقعة**. A pairing with **Morning inventory / جرد الصباح** should not match.
- In **Compare**, select **Signed inspection sheet / استمارة الفحص الموقعة** and **Morning inventory / جرد الصباح**. Check the case-specific finding in both languages. The Timeline lists 09:00 → 10:20.
- Open `/Cases/obs-e04/Puzzles`. Submit **10:20 inspection** first and check the puzzle remains unsolved. Submit **09:00 count**.
- In **Theories**, contrast **Nabil Aspen / نبيل أسبن** and **Rima Rowan / ريما روان** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-e04/Deduction` and use this selection.

   - Suspect **Nabil Aspen / نبيل أسبن**.
   - Motive **Check the contents after a humidity alert / فحص المحتويات بعد إنذار الرطوبة**.
   - Mandatory evidence Signed inspection sheet / استمارة الفحص الموقعة, Seal fragment / شظية الختم.
   - Accepted optional evidence Broken seal on crate / الختم المكسور على الصندوق.
5. First submit **Rima Rowan / ريما روان** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Morning inventory / جرد الصباح** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Nabil opened S8 in response to humidity and left its object in place. The signed inspection and the matching fragment establish when and why the seal broke. The earlier inventory and the later inspection can both be accurate.

فتح نبيل S8 إثر إنذار الرطوبة وترك القطعة في مكانها. يثبت الفحص الموقّع والشظية المطابقة متى انكسر الختم ولماذا. قد يكون الجرد السابق والفحص اللاحق صحيحين معاً.

A new seal goes on the crate. The clerk adds both times to the same inventory entry so the next shift can see the sequence.

يُركب ختم جديد على الصندوق. تضيف كاتبة الجرد وقت العمليتين إلى القيد ذاته ليطلع المناوب التالي على التسلسل.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
