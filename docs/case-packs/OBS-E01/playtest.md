# Private playtest | The Missing Key / المفتاح المفقود

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-e01/Story/1`, then `/Cases/obs-e01/Briefing` and `/Cases/obs-e01/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-e01/Reconstruction/1` and `/Cases/obs-e01/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Key checkout sheet / سجل استعارة المفتاح | 0.47 | 0.75 |
| main | images/main.jpg | Empty wall hook / الخطاف الفارغ | 0.94 | 0.16 |
| side | images/side.jpg | Lavender quarantine envelope / ظرف العزل البنفسجي | 0.47 | 0.73 |
| side | images/side.jpg | Linen ribbon in tray / شريط كتاني في الصينية | 0.91 | 0.65 |

- Open `/Cases/obs-e01/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at (0.48, 0.42). Scanner should show the authored text in the active language.
- Enter `/Cases/obs-e01/Scenes/side` after inspecting Recorded entry.
- On `/Cases/obs-e01/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at (0.5, 0.54). Check front and reverse are distinct.
- Ask **Did you take K2 off its hook? / هل أخذتِ المفتاح K2 عن خطافه؟** at `/Cases/obs-e01/Interrogation/staff-a`. Check for **I left it on its hook the whole morning.**.
- In **Contradictions** choose that reply and **Key checkout sheet / سجل استعارة المفتاح** plus the inspected detail. A pairing with **Linen ribbon in tray / شريط كتاني في الصينية** should not match.
- In **Compare**, select **Key checkout sheet / سجل استعارة المفتاح** and **Lavender quarantine envelope / ظرف العزل البنفسجي**. Check the case-specific finding in both languages. The Timeline lists 08:18 → 08:24 → 08:40.
- Open `/Cases/obs-e01/Puzzles`. Submit **K7** first and check the puzzle remains unsolved. Submit **K2**.
- In **Theories**, contrast **Mara Fen / مارا فين** and **Oren Vale / أورين فيل** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-e01/Deduction` and use this selection.

   - Suspect **Mara Fen / مارا فين**.
   - Motive **Avoid opening a damp cabinet before inspection / منع فتح خزانة رطبة قبل فحصها**.
   - Mandatory evidence Key checkout sheet / سجل استعارة المفتاح, Lavender quarantine envelope / ظرف العزل البنفسجي.
   - Accepted optional evidence Empty wall hook / الخطاف الفارغ.
5. First submit **Oren Vale / أورين فيل** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Linen ribbon in tray / شريط كتاني في الصينية** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Mara moved K2 to quarantine after spotting moisture on the cabinet. The checkout and the envelope both carry her initials and the same unique key code. Oren’s offcut is real, but his book never required archive access.

نقلت مارا المفتاح K2 إلى العزل حين لاحظت رطوبة على الخزانة. يحمل السجل والظرف أحرف اسمها ورمز المفتاح ذاته. قصاصة أورين حقيقية، لكن كتابه لم يتطلب دخول الأرشيف.

The inspection is moved to the reading room. Once the cabinet is dry, the key goes back on its hook and the temporary hold is entered in the public log.

يُنقل التفتيش إلى قاعة القراءة. وبعد جفاف الخزانة يُعاد المفتاح إلى خطافه ويُدوّن الحجز المؤقت في السجل العام.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
