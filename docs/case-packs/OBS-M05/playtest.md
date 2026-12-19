# Private playtest | The Unfinished Map / الخريطة الناقصة

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-m05/Story/1`, then `/Cases/obs-m05/Briefing` and `/Cases/obs-m05/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-m05/Reconstruction/1` and `/Cases/obs-m05/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Stitching record / سجل الغرز | 0.48 | 0.76 |
| main | images/main.jpg | Open atlas / الأطلس المفتوح | 0.81 | 0.39 |
| side | images/side.jpg | Mounting sleeve / غلاف التركيب | 0.32 | 0.80 |
| side | images/side.jpg | Page register / سجل الصفحات | 0.78 | 0.75 |

- Open `/Cases/obs-m05/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at (0.22, 0.58). Scanner should show the authored text in the active language.
- Enter `/Cases/obs-m05/Scenes/side` after inspecting Recorded entry.
- On `/Cases/obs-m05/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at (0.53, 0.5). Check front and reverse are distinct.
- Ask **What did you do at the press? / ماذا فعلت عند المكبس؟** at `/Cases/obs-m05/Interrogation/staff-b`. Check for **I measured the fold. The next person must have installed the substitute.**.
- In **Contradictions** choose that reply and **Mounting sleeve / غلاف التركيب** plus the inspected detail. A pairing with **Page register / سجل الصفحات** should not match.
- In **Compare**, select **Stitching record / سجل الغرز** and **Open atlas / الأطلس المفتوح**. Check the case-specific finding in both languages. The Timeline lists 15:42 → 16:04 → 16:10.
- Ask the first additional witness via `/Cases/obs-m05/Interrogation/witness-1`. These additional records should appear in Evidence:
  - **Teaching print index / فهرس المطبوعات التعليمية** after answering Rafi Dusk / رافي دَسك.
  - **Fold assessment / تقييم الطية** after matching the comparison.
  - **Flat storage ticket / بطاقة الحفظ المسطح** after solving the puzzle.
- Open `/Cases/obs-m05/Puzzles`. Submit **F9** first and check the puzzle remains unsolved. Submit **T3**. Inspect newly released **Flat storage ticket / بطاقة الحفظ المسطح** in Evidence.
- In **Theories**, contrast **Yun Calder / يون كالدر** and **Pia Harth / بيا هارث** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-m05/Deduction` and use this selection.

   - Suspect **Yun Calder / يون كالدر**.
   - Motive **Protect a torn original fold during the exhibition / حماية طية أصلية ممزقة أثناء المعرض**.
   - Mandatory evidence Stitching record / سجل الغرز, Mounting sleeve / غلاف التركيب, Flat storage ticket / بطاقة الحفظ المسطح, Open atlas / الأطلس المفتوح.
   - Accepted optional evidence Teaching print index / فهرس المطبوعات التعليمية.
5. First submit **Pia Harth / بيا هارث** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Page register / سجل الصفحات** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Yun fitted a teaching facsimile so the exhibition could open while the fragile original stayed flat. The stitch counts distinguish the sheets, and the signed sleeve names Yun and locates F8. Pia’s F9 cannot account for the older four-hole page.

ركب يون نسخة تعليمية ليقام المعرض فيما تبقى الطية الهشة مبسوطة. يميز عدد نقاط الخياطة الورقتين ويسمي الغلاف الموقع يون ويحدد مكان F8. لا تفسر ورقة بيا F9 وجود الصفحة القديمة ذات النقاط الأربع.

The exhibit is labelled as a facsimile until the original is stabilised. The atlas and its teaching copy receive separate register numbers.

يُذكر في العرض أنها نسخة بديلة حتى تثبيت الأصل. يُخصص رقم تسجيل للأطلس وآخر للنسخة التعليمية.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
