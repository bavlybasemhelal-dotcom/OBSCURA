# Private playtest | The Disappearing Curator / اختفاء القيّم

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-h02/Story/1`, then `/Cases/obs-h02/Briefing` and `/Cases/obs-h02/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-h02/Reconstruction/1` and `/Cases/obs-h02/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Appointment sheet / استمارة المواعيد | 0.44 | 0.83 |
| main | images/main.jpg | Vacant work desk / مكتب العمل الخالي | 0.73 | 0.42 |
| side | images/side.jpg | Catalogue packet / حافظة الفهرس | 0.38 | 0.82 |
| side | images/side.jpg | Reception register / سجل الاستقبال | 0.76 | 0.80 |
| annex | images/annex.jpg | Reception duplicate / نسخة سجل الاستقبال | 0.59 | 0.53 |
| annex | images/annex.jpg | Internal mail tray / صينية البريد الداخلي | 0.89 | 0.50 |

- Open `/Cases/obs-h02/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at (0.49, 0.55). Scanner should show the authored text in the active language.
- Enter `/Cases/obs-h02/Scenes/side` after collecting Appointment sheet / استمارة المواعيد.
- On `/Cases/obs-h02/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at (0.5, 0.55). Check front and reverse are distinct.
- Ask **Did you see the curator collect a key? / هل رأيتِ القيّمة تستلم مفتاحاً؟** at `/Cases/obs-h02/Interrogation/staff-b`. Check for **I stayed at the counter that morning. I did not give the curator a key.**.
- In **Contradictions** choose that reply and **Reception register / سجل الاستقبال**. A pairing with **Vacant work desk / مكتب العمل الخالي** should not match.
- In **Compare**, select **Appointment sheet / استمارة المواعيد** and **Reception register / سجل الاستقبال**. Check the case-specific finding in both languages. The Timeline lists 09:40 → 09:55 → 09:57.
- Enter **Visitor reception / استقبال الزوار** via `/Cases/obs-h02/Scenes/annex` after confirming the contradiction. Collect both objects listed for that scene.
- Ask the first additional witness via `/Cases/obs-h02/Interrogation/witness-1`. These additional records should appear in Evidence:
  - **Switchboard routing record / سجل تحويل المقسم** after answering Ovan Cliff / أوفان كليف.
  - **Runner’s receipt / إيصال المساعد** after matching the comparison.
  - **Daily room access list / قائمة دخول الغرف اليومية** after confirming the contradiction.
  - **Catalogue review note / مذكرة مراجعة الفهرس** after answering Ovan Cliff / أوفان كليف.
  - **Quiet room policy / سياسة الغرفة الهادئة** after solving the puzzle.
- Open `/Cases/obs-h02/Puzzles`. Submit **D1** first and check the puzzle remains unsolved. Submit **D5**. Inspect newly released **Quiet room policy / سياسة الغرفة الهادئة** in Evidence.
- In **Theories**, contrast **Neve Sol / نيف سول** and **Mina Kest / مينا كيست** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-h02/Deduction` and use this selection.

   - Suspect **Neve Sol / نيف سول**.
   - Motive **Review disputed originals in a reserved quiet room / مراجعة الأصول المختلف عليها في غرفة هادئة محجوزة**.
   - Mandatory evidence Appointment sheet / استمارة المواعيد, Catalogue packet / حافظة الفهرس, Reception register / سجل الاستقبال, Reception duplicate / نسخة سجل الاستقبال.
   - Accepted optional evidence Runner’s receipt / إيصال المساعد, Internal mail tray / صينية البريد الداخلي.
5. First submit **Mina Kest / مينا كيست** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Vacant work desk / مكتب العمل الخالي** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Neve voluntarily reserved D5, sent the originals there and collected the key herself. Her quiet review instruction pre-dates the reception diversion. Mina handled her calls, while the separate trustee request concerned another line.

حجزت نيف الغرفة D5 طوعاً، وأرسلت الأصول إليها واستلمت مفتاحها بنفسها. سبق طلب الهدوء تحويل الاستقبال. تعاملت مينا مع مكالماتها، أما طلب الأمناء فكان يخص خطاً آخر.

At 11:15, Neve returns with a checked catalogue. Reception adds a public callback window to future quiet-room bookings.

عند 11:15 تعود نيف بالفهرس المراجع. يضيف الاستقبال موعداً معلناً للرد على المكالمات في حجوزات غرفة المراجعة المقبلة.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
