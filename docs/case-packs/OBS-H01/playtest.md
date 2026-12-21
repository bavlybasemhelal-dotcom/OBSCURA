# Private playtest | The Clockmaker's Secret / سر صانع الساعات

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-h01/Story/1`, then `/Cases/obs-h01/Briefing` and `/Cases/obs-h01/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-h01/Reconstruction/1` and `/Cases/obs-h01/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Repair ledger / دفتر الإصلاح | 0.34 | 0.72 |
| main | images/main.jpg | Donated clock / الساعة المتبرع بها | 0.82 | 0.36 |
| side | images/side.jpg | Caption receipt sleeve / غلاف إيصال بطاقة العرض | 0.26 | 0.71 |
| side | images/side.jpg | Museum custody register / سجل عهدة المتحف | 0.76 | 0.63 |
| annex | images/annex.jpg | Calibration chart / جدول المعايرة | 0.38 | 0.59 |
| annex | images/annex.jpg | Cabinet receipt / إيصال الخزانة | 0.84 | 0.56 |

- Open `/Cases/obs-h01/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at (0.5, 0.51). Scanner should show the authored text in the active language.
- Enter `/Cases/obs-h01/Scenes/side` after inspecting Recorded entry.
- On `/Cases/obs-h01/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at (0.5, 0.45). Check front and reverse are distinct.
- Ask **What information did you omit from the caption? / أي معلومة حذفتها من بطاقة العرض؟** at `/Cases/obs-h01/Interrogation/staff-b`. Check for **I used the cabinet number for space, but requested no changes to the provenance wording.**.
- In **Contradictions** choose that reply and **Caption receipt sleeve / غلاف إيصال بطاقة العرض** plus the inspected detail. A pairing with **Museum custody register / سجل عهدة المتحف** should not match.
- In **Compare**, select **Repair ledger / دفتر الإصلاح** and **Museum custody register / سجل عهدة المتحف**. Check the case-specific finding in both languages. The Timeline lists 11:10 → 11:50 → 12:05.
- Enter **Chronometry bench / منضدة قياس الساعات** via `/Cases/obs-h01/Scenes/annex` after confirming the contradiction. Collect both objects listed for that scene.
- Ask the first additional witness via `/Cases/obs-h01/Interrogation/witness-1`. These additional records should appear in Evidence:
  - **Memorial prospectus / نشرة التخليد** after confirming the contradiction.
  - **Repair work order / أمر الإصلاح** after answering Tomas Sable / توماس سيبل.
  - **Print job receipt / إيصال الطباعة** after confirming the contradiction.
  - **Separate inventory tags / بطاقات جرد منفصلة** after answering Tomas Sable / توماس سيبل.
  - **Draft label proof / مسودة بطاقة العرض** after solving the puzzle.
- Open `/Cases/obs-h01/Puzzles`. Submit **M2** first and check the puzzle remains unsolved. Submit **M7**. Inspect newly released **Draft label proof / مسودة بطاقة العرض** in Evidence.
- In **Theories**, contrast **Darin Holt / دارين هولت** and **Helma Pine / هيلما باين** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-h01/Deduction` and use this selection.

   - Suspect **Darin Holt / دارين هولت**.
   - Motive **Keep the donor’s continuity claim eligible for the memorial sponsorship / إبقاء ادعاء أصالة المتبرع مؤهلاً لرعاية فعالية التخليد**.
   - Mandatory evidence Repair ledger / دفتر الإصلاح, Caption receipt sleeve / غلاف إيصال بطاقة العرض, Museum custody register / سجل عهدة المتحف, Draft label proof / مسودة بطاقة العرض, Memorial prospectus / نشرة التخليد.
   - Accepted optional evidence Calibration chart / جدول المعايرة, Separate inventory tags / بطاقات جرد منفصلة.
5. First submit **Helma Pine / هيلما باين** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Donated clock / الساعة المتبرع بها** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Darin used C4’s stable case number to present two mechanisms as one unbroken original. The ledger records the exchange, the museum independently acknowledges both movements, and Darin’s caption request deliberately omits the serial to protect the sponsorship claim.

استغل دارين ثبات رقم الهيكل C4 ليقدّم آليتين على أنهما أصل واحد لم يتغير. يثبت سجل الورشة الاستبدال ويقر المتحف بالآليتين بصورة مستقلة، ويثبت طلب دارين حذف الرقم لحماية ادعاء الرعاية.

The museum keeps the story of C4 on display and names each movement and the date of the exchange. Its old parts stay indexed to the clock.

يبقي المتحف قصة C4 في العرض، ويذكر كل آلية وتاريخ الاستبدال. تظل القطع القديمة مفهرسة تحت رقم الساعة.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
