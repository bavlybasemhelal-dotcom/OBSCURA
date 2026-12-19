# Private playtest | The Vanishing Portrait / اللوحة المختفية

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-e02/Story/1`, then `/Cases/obs-e02/Briefing` and `/Cases/obs-e02/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-e02/Reconstruction/1` and `/Cases/obs-e02/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Condition card / بطاقة حالة اللوحة | 0.56 | 0.89 |
| main | images/main.jpg | Empty gilded frame / الإطار المذهب الفارغ | 0.87 | 0.30 |
| side | images/side.jpg | Padded transit carrier / الحافظة المبطنة | 0.38 | 0.64 |
| side | images/side.jpg | Trolley hire card / بطاقة استعارة العربة | 0.82 | 0.84 |

- Open `/Cases/obs-e02/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at (0.5, 0.49). Scanner should show the authored text in the active language.
- Enter `/Cases/obs-e02/Scenes/side` after collecting Condition card / بطاقة حالة اللوحة.
- On `/Cases/obs-e02/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at (0.46, 0.49). Check front and reverse are distinct.
- Ask **Did you issue a relocation instruction? / هل أصدرتِ أمر نقل؟** at `/Cases/obs-e02/Interrogation/staff-a`. Check for **No. My signature appears only on the opening checklist.**.
- In **Contradictions** choose that reply and **Condition card / بطاقة حالة اللوحة** plus the inspected detail. A pairing with **Trolley hire card / بطاقة استعارة العربة** should not match.
- In **Compare**, select **Condition card / بطاقة حالة اللوحة** and **Padded transit carrier / الحافظة المبطنة**. Check the case-specific finding in both languages. The Timeline lists 07:10 → 07:16 → 08:00.
- Open `/Cases/obs-e02/Puzzles`. Submit **R7** first and check the puzzle remains unsolved. Submit **R4**.
- In **Theories**, contrast **Leda Moss / ليدا موس** and **Ivo Reed / إيفو ريد** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-e02/Deduction` and use this selection.

   - Suspect **Leda Moss / ليدا موس**.
   - Motive **Prevent damage from faulty hanging hardware / حماية اللوحة من حامل تثبيت معيب**.
   - Mandatory evidence Condition card / بطاقة حالة اللوحة, Padded transit carrier / الحافظة المبطنة.
   - Accepted optional evidence Empty gilded frame / الإطار المذهب الفارغ.
5. First submit **Ivo Reed / إيفو ريد** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Trolley hire card / بطاقة استعارة العربة** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Leda had the painted panel taken to R4 after finding the bracket was loose. The condition card records her instruction and the transit receipt independently confirms it. Ivo’s trolley was working a separate sculpture route.

أمرت ليدا بنقل اللوحة إلى R4 بعدما اكتشفت ارتخاء الحامل. تثبت بطاقة الحالة أمرها ويؤكده إيصال النقل المستقل. كانت عربة إيفو تعمل في مسار المنحوتات.

The bracket is replaced, a second registrar checks it and The Fig Reader is rehung before the afternoon viewing.

يُستبدل الحامل وتراجعه مسجلة أخرى ثم تعاد لوحة قارئ التين قبل العرض المسائي.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
