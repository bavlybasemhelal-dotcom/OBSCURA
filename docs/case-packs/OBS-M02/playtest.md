# Private playtest | Midnight at the Observatory / منتصف الليل في المرصد

**PENDING_OWNER_TEST** · Admin playtest or correctly published User case.

1. As User, open `/Cases/obs-m02/Story/1`, then `/Cases/obs-m02/Briefing` and `/Cases/obs-m02/Scenes/main`. The opening gives the incident and immediate stakes. Switch EN/AR and check the scene image stays in place.
2. Before solving, direct `/Cases/obs-m02/Reconstruction/1` and `/Cases/obs-m02/Debrief` should return 403. Check in page source or Network that the official explanation and ending images are absent.
3. Open each scene and collect the indicated evidence. Coordinates are fractions of the original image, from its top-left. Use the visual pin or corresponding accessible list control.

| Scene key | Image | Evidence | X | Y |
|---|---|---|---:|---:|
| main | images/main.jpg | Dome time chart / جدول توقيت القبة | 0.43 | 0.76 |
| main | images/main.jpg | Notebook stand / حامل الدفتر | 0.77 | 0.32 |
| side | images/side.jpg | Repair sleeve / غلاف الصيانة | 0.53 | 0.81 |
| side | images/side.jpg | Bench receipt / إيصال الورشة | 0.83 | 0.79 |

- Open `/Cases/obs-m02/Evidence/sheet`. Use Magnifier and press **Recorded entry / القيد المدوّن** at (0.49, 0.48). Scanner should show the authored text in the active language.
- Enter `/Cases/obs-m02/Scenes/side` after inspecting Recorded entry.
- On `/Cases/obs-m02/Evidence/carrier`, select **Back** and press **Reverse entry / قيد الظهر** with Magnifier at (0.5, 0.55). Check front and reverse are distinct.
- Ask **Did you receive anything after midnight? / هل استلمت شيئاً بعد منتصف الليل؟** at `/Cases/obs-m02/Interrogation/staff-b`. Check for **No. I closed the register before midnight.**.
- In **Contradictions** choose that reply and **Repair sleeve / غلاف الصيانة** plus the inspected detail. A pairing with **Bench receipt / إيصال الورشة** should not match.
- In **Compare**, select **Dome time chart / جدول توقيت القبة** and **Repair sleeve / غلاف الصيانة**. Check the case-specific finding in both languages. The Timeline lists 23:50 → 23:58 → 00:03.
- Ask the first additional witness via `/Cases/obs-m02/Interrogation/witness-1`. These additional records should appear in Evidence:
  - **Visitor log / سجل الزوار** after answering Meri Rain / ميري رين.
  - **Clock service tag / بطاقة صيانة الساعة** after matching the comparison.
  - **Humidity alert / إنذار الرطوبة** after solving the puzzle.
- Open `/Cases/obs-m02/Puzzles`. Submit **1** first and check the puzzle remains unsolved. Submit **5**. Inspect newly released **Humidity alert / إنذار الرطوبة** in Evidence.
- In **Theories**, contrast **Basil Quill / باسل كويل** and **Zara Flint / زارا فلين** using the records you collected. The theory tool should store both theories locally.

4. Go to `/Cases/obs-m02/Deduction` and use this selection.

   - Suspect **Basil Quill / باسل كويل**.
   - Motive **Protect the notebook from condensation / حماية الدفتر من التكاثف**.
   - Mandatory evidence Dome time chart / جدول توقيت القبة, Repair sleeve / غلاف الصيانة, Humidity alert / إنذار الرطوبة.
   - Accepted optional evidence Notebook stand / حامل الدفتر, Visitor log / سجل الزوار, Clock service tag / بطاقة صيانة الساعة.
5. First submit **Zara Flint / زارا فلين** with the correct motive and mandatory clues. Expect **60/100** without hints, with reconstruction still locked. Select the correct suspect and add **Bench receipt / إيصال الورشة** as a non-probative selection. Expect a penalty and no ending. Remove that item and submit again for **100/100**. On a separate run one hint costs 3 points.
6. Follow **Reconstruction** and **Debrief** from the successful result. Check the closing image and explanation, then switch languages. Copy the actual EndingMedia URL and remove its ticket, or use it as a different User. Expect rejection.
7. Close external connectivity while retaining localhost, reload and repeat an image view. Check the browser uses only local requests. Reset the case in Room and verify the initially locked content is restored to its initial state.

## Continuity | اتساق القضية

Basil moved N9 after the humidity alert. The chart places Zara’s final reading at 23:58 local, five minutes before the workshop received the notebook. Zara’s earlier receipt is for an eyepiece and cannot establish custody of N9.

نقل باسل N9 بعد إنذار الرطوبة. يضع الجدول قراءة زارا الأخيرة عند 23:58 محلياً، قبل استلام الورشة الدفتر بخمس دقائق. أما إيصال زارا الأسبق فيخص عدسة ولا يثبت عهدتها للدفتر.

The team returns the notebook to a dry stand and adds local time beside every dome timestamp.

يعيد الفريق الدفتر إلى حامل جاف ويكتب الوقت المحلي بجوار كل توقيت للقبة.

The first scene is accessible at entry. The second scene depends at most on the first record available there. The main interview also depends at most on that record. The case comparison and contradiction use the listed accessible evidence. Any later scenes and the puzzle reward follow those checkpoints. The required deduction evidence is available without hints.

المشهد الأول مفتوح من البداية. يكفي دليل المشهد الأول لفتح المشهد الثاني والاستجواب التابع له. تستخدم المقارنة والمواجهة الأدلة الموضحة أعلاه. تليها المشاهد المُقفلة ومكافأة اللغز حيث توجد. يمكن جمع أدلة الاستنتاج الإلزامية دون أي تلميح.
