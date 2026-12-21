# إدخال منتصف الليل في المرصد في استوديو OBSCURA

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-m02-category** والاسم **Observation Records / سجلات الرصد**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-M02** والرابط **obs-m02**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | An empty notebook stand beneath a telescope inside a dark indigo observatory | حامل دفتر فارغ تحت التلسكوب داخل قبة المرصد الزرقاء |
| images/opening.jpg | Story | PublicCase | An empty notebook stand beneath a telescope inside a dark indigo observatory | حامل دفتر فارغ تحت التلسكوب داخل قبة المرصد الزرقاء |
| images/main.jpg | Panorama | PublicCase | Circular observation chart and a vacant stand in the dome | مخطط رصد دائري وحامل خالٍ في القبة |
| images/side.jpg | Panorama | PublicCase | Gray sleeve beside a pale green bench receipt | غلاف رمادي إلى جانب إيصال ورشة أخضر فاتح |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Zara Flint | صورة زارا فلين |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Basil Quill | صورة باسل كويل |
| images/sheet.jpg | Evidence | PublicCase | Dome time chart | جدول توقيت القبة |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Repair sleeve | وجه غلاف الصيانة |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Repair sleeve | ظهر غلاف الصيانة |
| images/feature.jpg | Evidence | PublicCase | Notebook stand | حامل الدفتر |
| images/context.jpg | Evidence | PublicCase | Bench receipt | إيصال الورشة |
| images/ending.jpg | Ending | Solution | The notebook resting beside the telescope | دفتر الرصد بجوار التلسكوب |
| images/witness-1.jpg | Portrait | PublicCase | Portrait of Meri Rain | صورة ميري رين |
| images/guest-log.jpg | Evidence | LockedDetail | Authored case record: Visitor log | سجل مؤلف للقضية: سجل الزوار |
| images/humidity-slip.jpg | Evidence | LockedDetail | Authored case record: Humidity alert | سجل مؤلف للقضية: إنذار الرطوبة |
| images/clock-service.jpg | Evidence | LockedDetail | Authored case record: Clock service tag | سجل مؤلف للقضية: بطاقة صيانة الساعة |
| images/closure-note.jpg | Ending | Solution | Authored case record: Closure note | سجل مؤلف للقضية: مذكرة إغلاق |

## Metadata


### Case · case

- **Code** — OBS-M02
- **Slug** — obs-m02
- **Difficulty** — Medium
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — Midnight at the Observatory
- **TitleAr** — منتصف الليل في المرصد
- **SummaryEn** — When contact with a visiting observation team ends at midnight, the original notebook is missing from its stand at Oriole Ridge Observatory. The observation clock and workshop register appear to disagree.
- **SummaryAr** — عندما انتهى اتصال فريق الرصد الزائر عند منتصف الليل، اختفى دفتر الرصد الأصلي من حامله في مرصد حافة الصفارية. يبدو أن ساعة الرصد وسجل الورشة يتعارضان.
- **BriefingEn** — Convert the two time conventions and follow the notebook’s custody.
- **BriefingAr** — وحد صيغة التوقيت في السجلين وتتبع عهدة الدفتر.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — Two Clocks at Midnight
- **TitleAr** — ساعتان عند منتصف الليل
- **BodyEn** — The visiting team sent its last reading just before its overnight appointment ended at Oriole Ridge. After midnight, their duplicate values remained in hand. Beneath the telescope, the slanted stand was empty. The original lined notebook would have carried the timestamps and the working context the next shift needed.

Zara Flint had been working with the dome team. Basil Quill knew the instrument workshop, and Meri Rain was there with the visiting observers. From inside the dome, the workshop lamp was a pocket of warm light down the passage. It was close enough for instruments and paperwork to pass between the rooms, even though their clocks did not use the same convention.

At first, the dome's observation clock and the workshop register appear to disagree. The round chart belongs to the work under the telescope. The record in the workshop comes from a different routine. Before putting the entries in order, find out what time each desk meant when it wrote an hour and a minute.

Begin with the empty stand and the dome's chart. Follow the notebook's custody toward the workshop only as the records allow. The observations survived the night. The question is how their context went missing from the stand.
- **BodyAr** — أرسل فريق الرصد الزائر قراءته الأخيرة قبل قليل من نهاية موعده الليلي في مرصد حافة الصفارية. عند منتصف الليل بقيت معه نسخة القيم، لكن حامل الدفتر تحت التلسكوب كان فارغًا. كان الدفتر الأصلي المسطَّر يحمل الأوقات وتفاصيل العمل التي تحتاج إليها الوردية التالية.

عملت زارا فلين مع طاقم القبة، بينما يعرف باسل كويل ورشة الأجهزة، وكانت ميري رين مع فريق الرصد الزائر. من داخل القبة ترى ضوء الورشة الدافئ في آخر الممر. المسافة قصيرة بما يكفي لانتقال جهاز أو ورقة بين المكانين، رغم أن الساعتين فيهما لا تتبعان الصيغة الزمنية نفسها.

في البداية يبدو أن ساعة الرصد وسجل الورشة يتعارضان. المخطط الدائري جزء من العمل تحت التلسكوب، أما قيد الورشة فقد نشأ من إجراءات مختلفة. قبل أن ترتب القيود، تأكد مما كانت تعنيه الساعة والدقيقة لدى من سجّل كل واحد منها.

ابدأ بالحامل الفارغ ومخطط القبة، ثم تتبّع عهدة الدفتر باتجاه الورشة بقدر ما تسمح به السجلات. القراءات بقيت لدى الفريق، والمطلوب أن تعرف كيف غاب سياقها عن الحامل.

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Telescope dome
- **TitleAr** — قبة التلسكوب
- **DescriptionEn** — Circular observation chart and a vacant stand in the dome
- **DescriptionAr** — مخطط رصد دائري وحامل خالٍ في القبة

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — False
- **TitleEn** — Instrument workshop
- **TitleAr** — ورشة الأجهزة
- **DescriptionEn** — Gray sleeve beside a pale green bench receipt
- **DescriptionAr** — غلاف رمادي إلى جانب إيصال ورشة أخضر فاتح
- **ConditionGroupId** — open-side

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Zara Flint
- **NameAr** — زارا فلين
- **RoleEn** — Night observer
- **RoleAr** — مراقبة الليل
- **BackgroundEn** — Zara corrected her first reading while the team was still online.
- **BackgroundAr** — صححت زارا قراءتها الأولى قبل انقطاع اتصال الفريق.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Basil Quill
- **NameAr** — باسل كويل
- **RoleEn** — Calibration technician
- **RoleAr** — فنّي المعايرة
- **BackgroundEn** — Basil received a humidity warning from the dome after observing ended.
- **BackgroundAr** — تلقى باسل إنذار رطوبة من القبة بعد انتهاء الرصد.

### Character · witness-1

- **Key** — witness-1
- **Order** — 3
- **PortraitMediaId** — images/witness-1.jpg
- **NameEn** — Meri Rain
- **NameAr** — ميري رين
- **RoleEn** — Visiting observer
- **RoleAr** — مراقبة زائرة
- **BackgroundEn** — The observing team records local time independently on its own log.
- **BackgroundAr** — يسجل فريق الرصد الوقت المحلي بصورة مستقلة في دفتره.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 2
- **TextEn** — Protect the notebook from condensation
- **TextAr** — حماية الدفتر من التكاثف

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 1
- **TextEn** — Remove a notebook to hide a corrected reading
- **TextAr** — إخفاء تصحيح قراءة بسحب الدفتر

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Dome time chart
- **NameAr** — جدول توقيت القبة
- **DescriptionEn** — Dome time chart collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «جدول توقيت القبة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Repair sleeve
- **NameAr** — غلاف الصيانة
- **DescriptionEn** — Repair sleeve collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «غلاف الصيانة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Notebook stand
- **NameAr** — حامل الدفتر
- **DescriptionEn** — Notebook stand collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «حامل الدفتر» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Bench receipt
- **NameAr** — إيصال الورشة
- **DescriptionEn** — Bench receipt collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «إيصال الورشة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · guest-log

- **Key** — guest-log
- **Order** — 5
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Visitor log
- **NameAr** — سجل الزوار
- **DescriptionEn** — Visitor log collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «سجل الزوار» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · humidity-slip

- **Key** — humidity-slip
- **Order** — 6
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Humidity alert
- **NameAr** — إنذار الرطوبة
- **DescriptionEn** — Humidity alert collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «إنذار الرطوبة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · clock-service

- **Key** — clock-service
- **Order** — 7
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Clock service tag
- **NameAr** — بطاقة صيانة الساعة
- **DescriptionEn** — Clock service tag collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «بطاقة صيانة الساعة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Dome clock is six minutes fast. Reading completed 00:04 dome time. Notebook N9 still on stand.
- **TranscriptionAr** — ساعة القبة متقدمة ست دقائق. اكتملت القراءة عند 00:04 بتوقيت القبة وكان الدفتر N9 على الحامل.

### EvidencePage · carrier-front

- **EvidenceId** — carrier
- **Order** — 1
- **Role** — Front
- **MediaId** — images/carrier-front.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Custody sleeve. Turn it over to inspect the recorded entry.
- **TranscriptionAr** — حافظة عهدة. اقلبها لقراءة التدوين.

### EvidencePage · carrier-back

- **EvidenceId** — carrier
- **Order** — 2
- **Role** — Back
- **MediaId** — images/carrier-back.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Rear entry 00:03 local — B. Quill received N9 for dry storage after condensation warning.
- **TranscriptionAr** — تدوين الظهر 00:03 محلياً — استلم ب. كويل الدفتر N9 للحفظ الجاف بعد إنذار التكاثف.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The observer reported moisture on the stand lining after the final reading. The photo records the vacant stand.
- **TranscriptionAr** — أبلغت المراقبة عن رطوبة في بطانة الحامل بعد القراءة الأخيرة. توثق الصورة الحامل الخالي.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 23:50 local — Z. Flint returned a borrowed eyepiece. No notebook or document listed.
- **TranscriptionAr** — 23:50 محلياً — أعادت ز. فلين عدسة مستعارة. لا دفتر أو مستند في القيد.

### EvidencePage · guest-log-front

- **EvidenceId** — guest-log
- **Order** — 1
- **Role** — Page
- **MediaId** — images/guest-log.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 23:58 local — Final reading repeated aloud. N9 visible at the stand.
- **TranscriptionAr** — 23:58 محلياً — أُعيدت القراءة الأخيرة جهراً. شوهد N9 على الحامل.

### EvidencePage · humidity-slip-front

- **EvidenceId** — humidity-slip
- **Order** — 1
- **Role** — Page
- **MediaId** — images/humidity-slip.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 00:01 local — Dome condensation warning routed to calibration duty.
- **TranscriptionAr** — 00:01 محلياً — وُجّه إنذار تكاثف القبة إلى مسؤول المعايرة.

### EvidencePage · clock-service-front

- **EvidenceId** — clock-service
- **Order** — 1
- **Role** — Page
- **MediaId** — images/clock-service.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Dome clock: +6 min. Local time source in the workshop checked on the same date.
- **TranscriptionAr** — ساعة القبة: متقدمة 6 دقائق. فُحص مرجع التوقيت المحلي في الورشة في التاريخ نفسه.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.49
- **Y** — 0.48
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — Dome clock is six minutes fast. Reading completed 00:04 dome time. Notebook N9 still on stand.
- **DescriptionAr** — ساعة القبة متقدمة ست دقائق. اكتملت القراءة عند 00:04 بتوقيت القبة وكان الدفتر N9 على الحامل.
- **RequiredTool** — Magnifier
- **CropX** — 0.31
- **CropY** — 0.37
- **CropWidth** — 0.31
- **CropHeight** — 0.2

### EvidenceDetail · carrier-entry

- **Key** — carrier-entry
- **EvidenceId** — carrier
- **EvidencePageId** — carrier-back
- **X** — 0.5
- **Y** — 0.55
- **LabelEn** — Reverse entry
- **LabelAr** — قيد الظهر
- **DescriptionEn** — Rear entry 00:03 local — B. Quill received N9 for dry storage after condensation warning.
- **DescriptionAr** — تدوين الظهر 00:03 محلياً — استلم ب. كويل الدفتر N9 للحفظ الجاف بعد إنذار التكاثف.
- **RequiredTool** — Magnifier
- **CropX** — 0.32
- **CropY** — 0.44
- **CropWidth** — 0.31
- **CropHeight** — 0.2

## Locations — Hotspots


### SceneHotspot · find-sheet

- **Key** — find-sheet
- **LocationId** — main
- **X** — 0.29
- **Y** — 0.74
- **EvidenceId** — sheet
- **LabelEn** — Dome time chart
- **LabelAr** — جدول توقيت القبة
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.85
- **Y** — 0.37
- **EvidenceId** — feature
- **LabelEn** — Notebook stand
- **LabelAr** — حامل الدفتر
- **ObservationEn** — The observer reported moisture on the stand lining after the final reading. The photo records the vacant stand.
- **ObservationAr** — أبلغت المراقبة عن رطوبة في بطانة الحامل بعد القراءة الأخيرة. توثق الصورة الحامل الخالي.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.37
- **Y** — 0.74
- **EvidenceId** — carrier
- **LabelEn** — Repair sleeve
- **LabelAr** — غلاف الصيانة
- **ObservationEn** — The front is visible here. The custody note is filed on the reverse.
- **ObservationAr** — يظهر الوجه هنا. تدوين العهدة محفوظ على الظهر.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.79
- **Y** — 0.75
- **EvidenceId** — context
- **LabelEn** — Bench receipt
- **LabelAr** — إيصال الورشة
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Did the eyepiece return include N9?
- **QuestionAr** — هل شمل رد العدسة الدفتر N9؟
- **AnswerEn** — No. I still needed N9 for the final reading.
- **AnswerAr** — لا. كنت لا أزال أحتاج N9 للقراءة الأخيرة.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — Did you receive anything after midnight?
- **QuestionAr** — هل استلمت شيئاً بعد منتصف الليل؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — No. I closed the register before midnight.
- **AnswerAr** — لا. أغلقت السجل قبل منتصف الليل.

### InterviewQuestion · witness-1-question

- **Key** — witness-1-question
- **CharacterId** — witness-1
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The observing team records local time independently on its own log.
- **AnswerAr** — يسجل فريق الرصد الوقت المحلي بصورة مستقلة في دفتره.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 23:50
- **DisplayTimeAr** — 23:50
- **TitleEn** — Borrowed instrument return
- **TitleAr** — رد الجهاز المستعار
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 23:58
- **DisplayTimeAr** — 23:58
- **TitleEn** — Final reading, local time
- **TitleAr** — القراءة الأخيرة بالتوقيت المحلي
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

### TimelineEvent · closing

- **Key** — closing
- **Order** — 3
- **DisplayTimeEn** — 00:03
- **DisplayTimeAr** — 00:03
- **TitleEn** — Workshop entry, local time
- **TitleAr** — قيد الورشة بالتوقيت المحلي
- **DetailsEn** — Check which clock, register or shift the recorded time comes from.
- **DetailsAr** — تحقق من الساعة أو السجل أو الوردية التي ورد منها التوقيت.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — carrier
- **ResultEn** — Subtract six minutes from 00:04 dome to get 23:58 local. The workshop receipt comes later.
- **ResultAr** — اطرح ست دقائق من 00:04 بتوقيت القبة لتحصل على 23:58 محلياً. إيصال الورشة لاحق.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-b-question
- **EvidenceId** — carrier
- **EvidenceDetailId** — carrier-entry
- **ExplanationEn** — The sleeve places Basil’s receipt at 00:03 local, after his stated closing time.
- **ExplanationAr** — يثبت الغلاف استلام باسل عند 00:03 محلياً بعد وقت الإغلاق الذي ذكره.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Number
- **PromptEn** — How many minutes elapsed from the final reading to the workshop receipt?
- **PromptAr** — كم دقيقة مضت بين القراءة الأخيرة والاستلام في الورشة؟
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.
- **ConditionGroupId** — puzzle-ready

### PuzzleAnswer · match

- **PuzzleId** — reconcile
- **Order** — 1
- **Number** — 5

### ConditionGroup · open-side

- **Key** — open-side
- **Mode** — All

### ConditionGroup · ask-record

- **Key** — ask-record
- **Mode** — All

### ConditionGroup · puzzle-ready

- **Key** — puzzle-ready
- **Mode** — All

### ConditionGroup · proof-in-hand

- **Key** — proof-in-hand
- **Mode** — All

### ConditionGroup · resolved

- **Key** — resolved
- **Mode** — All

### CaseCondition · open-side-1

- **ConditionGroupId** — open-side
- **Order** — 1
- **Kind** — InspectedDetail
- **EvidenceDetailId** — sheet-entry

### CaseCondition · ask-record-1

- **ConditionGroupId** — ask-record
- **Order** — 1
- **Kind** — DiscoveredEvidence
- **EvidenceId** — sheet

### CaseCondition · puzzle-ready-1

- **ConditionGroupId** — puzzle-ready
- **Order** — 1
- **Kind** — InspectedDetail
- **EvidenceDetailId** — carrier-entry

### CaseCondition · puzzle-ready-2

- **ConditionGroupId** — puzzle-ready
- **Order** — 2
- **Kind** — DiscoveredEvidence
- **EvidenceId** — sheet

### CaseCondition · puzzle-ready-3

- **ConditionGroupId** — puzzle-ready
- **Order** — 3
- **Kind** — MadeComparison
- **ComparisonRuleId** — compare-records

### CaseCondition · proof-in-hand-1

- **ConditionGroupId** — proof-in-hand
- **Order** — 1
- **Kind** — DiscoveredEvidence
- **EvidenceId** — sheet

### CaseCondition · proof-in-hand-2

- **ConditionGroupId** — proof-in-hand
- **Order** — 2
- **Kind** — DiscoveredEvidence
- **EvidenceId** — carrier

### CaseCondition · proof-in-hand-3

- **ConditionGroupId** — proof-in-hand
- **Order** — 3
- **Kind** — DiscoveredEvidence
- **EvidenceId** — humidity-slip

### CaseCondition · resolved-1

- **ConditionGroupId** — resolved
- **Order** — 1
- **Kind** — CorrectDeduction

### CaseEffect · receive-guest-log

- **Trigger** — InterviewQuestion
- **Target** — Evidence
- **EvidenceId** — guest-log
- **SourceQuestionId** — witness-1-question

### CaseEffect · receive-clock-service

- **Trigger** — Comparison
- **Target** — Evidence
- **EvidenceId** — clock-service
- **ComparisonRuleId** — compare-records

### CaseEffect · puzzle-reward

- **Trigger** — Puzzle
- **Target** — Evidence
- **EvidenceId** — humidity-slip
- **PuzzleId** — reconcile

### Objective · collect-proof

- **Key** — collect-proof
- **Order** — 1
- **ConditionGroupId** — proof-in-hand
- **IsRequired** — True
- **LabelEn** — Assemble the records needed to support your account
- **LabelAr** — اجمع السجلات التي تدعم روايتك

### Objective · close-case

- **Key** — close-case
- **Order** — 2
- **ConditionGroupId** — resolved
- **IsRequired** — False
- **LabelEn** — Reach a verified conclusion
- **LabelAr** — توصل إلى استنتاج متحقق منه

### Hint · first

- **Order** — 1
- **Cost** — 3
- **TextEn** — Start with Dome time chart. Examine the mark on the record.
- **TextAr** — ابدأ بـ«جدول توقيت القبة». افحص العلامة على السجل.

### Hint · second

- **Order** — 2
- **Cost** — 5
- **ConditionGroupId** — proof-in-hand
- **TextEn** — Separate the person who made the entry from whoever handled the unrelated item.
- **TextAr** — ميّز بين صاحب القيد وبين من تعامل مع القطعة غير ذات الصلة.

## Solution


### CaseSolution · official

- **CorrectCharacterId** — staff-b
- **CorrectMotiveOptionId** — motive-x
- **ExplanationEn** — Basil moved N9 after the humidity alert. The chart places Zara’s final reading at 23:58 local, five minutes before the workshop received the notebook. Zara’s earlier receipt is for an eyepiece and cannot establish custody of N9.
- **ExplanationAr** — نقل باسل N9 بعد إنذار الرطوبة. يضع الجدول قراءة زارا الأخيرة عند 23:58 محلياً، قبل استلام الورشة الدفتر بخمس دقائق. أما إيصال زارا الأسبق فيخص عدسة ولا يثبت عهدتها للدفتر.

### SolutionEvidence · sheet

- **CaseSolutionId** — official
- **EvidenceId** — sheet
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · carrier

- **CaseSolutionId** — official
- **EvidenceId** — carrier
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · humidity-slip

- **CaseSolutionId** — official
- **EvidenceId** — humidity-slip
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · feature

- **CaseSolutionId** — official
- **EvidenceId** — feature
- **IsRequired** — False
- **Weight** — 10

### SolutionEvidence · guest-log

- **CaseSolutionId** — official
- **EvidenceId** — guest-log
- **IsRequired** — False
- **Weight** — 10

### SolutionEvidence · clock-service

- **CaseSolutionId** — official
- **EvidenceId** — clock-service
- **IsRequired** — False
- **Weight** — 10

### EvaluationSettings · standard

- **SuspectWeight** — 40
- **MotiveWeight** — 20
- **EvidenceWeight** — 30
- **HintsWeight** — 10

### EndingChapter · reconstruction

- **Order** — 1
- **MediaId** — images/ending.jpg
- **TitleEn** — Reconstruction
- **TitleAr** — إعادة بناء القضية
- **BodyEn** — Basil moved N9 after the humidity alert. The chart places Zara’s final reading at 23:58 local, five minutes before the workshop received the notebook. Zara’s earlier receipt is for an eyepiece and cannot establish custody of N9.
- **BodyAr** — نقل باسل N9 بعد إنذار الرطوبة. يضع الجدول قراءة زارا الأخيرة عند 23:58 محلياً، قبل استلام الورشة الدفتر بخمس دقائق. أما إيصال زارا الأسبق فيخص عدسة ولا يثبت عهدتها للدفتر.

### EndingChapter · closure

- **Order** — 2
- **MediaId** — images/closure-note.jpg
- **TitleEn** — Afterwards
- **TitleAr** — ما بعد التحقيق
- **BodyEn** — The team returns the notebook to a dry stand and adds local time beside every dome timestamp.
- **BodyAr** — يعيد الفريق الدفتر إلى حامل جاف ويكتب الوقت المحلي بجوار كل توقيت للقبة.
