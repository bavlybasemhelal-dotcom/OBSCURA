# إدخال الرسالة الأخيرة في استوديو OBSCURA

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-e03-category** والاسم **Books and Papers / الكتب والأوراق**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-E03** والرابط **obs-e03**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | Vacant wooden reading lectern in a rainlit bookshop | منصة قراءة خشبية فارغة داخل مكتبة كتب ينعكس عليها ضوء المطر |
| images/opening.jpg | Story | PublicCase | Vacant wooden reading lectern in a rainlit bookshop | منصة قراءة خشبية فارغة داخل مكتبة كتب ينعكس عليها ضوء المطر |
| images/main.jpg | Panorama | PublicCase | Blue slip on the table with the lectern beyond | قسيمة زرقاء على طاولة وخلفها منصة |
| images/side.jpg | Panorama | PublicCase | Brown sleeve and tally on a wrapping table | غلاف بني وورقة حصر على طاولة التغليف |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Nella Brook | صورة نيلا بروك |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Edan Linn | صورة إيدان لين |
| images/sheet.jpg | Evidence | PublicCase | Deposit receipt | إيصال الإيداع |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Dispatch sleeve | وجه غلاف الإرسال |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Dispatch sleeve | ظهر غلاف الإرسال |
| images/feature.jpg | Evidence | PublicCase | Empty lectern | المنصة الفارغة |
| images/context.jpg | Evidence | PublicCase | Programme tally | ورقة ترتيب الفقرات |
| images/ending.jpg | Ending | Solution | The letter lies open on the reading lectern | الرسالة مفتوحة على منصة القراءة |
| images/closure-note.jpg | Ending | Solution | Authored case record: Closure note | سجل مؤلف للقضية: مذكرة إغلاق |

## Metadata


### Case · case

- **Code** — OBS-E03
- **Slug** — obs-e03
- **Difficulty** — Easy
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — The Last Letter
- **TitleAr** — الرسالة الأخيرة
- **SummaryEn** — A final letter from the late fictional writer Sal Dune should open tonight’s reading at Silt & Spine. The lectern stands empty as rain drives guests into the shop.
- **SummaryAr** — كان من المقرر أن تُفتتح أمسية مكتبة الطمي والكتاب برسالة أخيرة لكاتبها الراحل الخيالي سال ديون. المنصة فارغة فيما يدفع المطر الضيوف إلى الداخل.
- **BriefingEn** — Trace the envelope without opening another person’s correspondence.
- **BriefingAr** — تتبع الظرف مع احترام سرية مراسلات الآخرين.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — A Letter for the Reading
- **TitleAr** — رسالة كان يُفترض أن تُقرأ
- **BodyEn** — Rain was driving the guests into Silt & Spine when they learned that the reading would not begin as planned. Sal Dune's final letter had been promised as the opening piece. The family had a seat waiting near the lectern, and the guests had been told that the envelope would remain sealed before the reading. The lectern now held nothing.

A substitute reading was proposed while the seats filled. Nella Brook still had access to the bookshop's floor and deposit papers. Edan Linn, the evening's host, had been preparing the programme. Before either account settles what happened, check which part of the work each person could see as people came in from the rain.

On the reading floor there are papers connected to the deposit. The wrapping room is still open. It is close enough for an envelope to travel from one place to the other without ever crossing the audience's view. Examine the room for records about the envelope and respect the privacy of its contents.

Begin at the empty lectern and the blue deposit receipt. Find out whether the account of the envelope changes between the reading floor and the wrapping table. The family came to hear the writer's words. What you need first is a record of where the sealed envelope went.
- **BodyAr** — دفع المطر الضيوف إلى داخل مكتبة سِلت آند سباين قبل أن يعرفوا أن القراءة لن تبدأ كما خُطّط لها. كان من المفترض أن تُفتتح الأمسية برسالة الكاتب الراحل سال ديون. حُجز مقعد للعائلة قرب المنصة، وقيل للضيوف إن الظرف سيظل مختومًا حتى موعد القراءة. الآن سطح المنصة فارغ.

اقترح أحدهم نصًا بديلًا بينما كانت المقاعد تمتلئ. تستطيع نيلا بروك الرجوع إلى قاعة المكتبة وأوراق الإيداع، وكان إيدان لين، مقدّم الأمسية، يجهّز برنامجها. اسأل عمّا كان يراه كل منهما أثناء دخول الضيوف مبتلّين من المطر، قبل أن تعتمد على رواية واحدة عن مكان الظرف.

بعض أوراق الإيداع ما زالت في قاعة القراءة، وغرفة التغليف مفتوحة. المسافة بينهما قصيرة حتى إن ظرفًا يمكن أن ينتقل من دون أن يدخل مجال رؤية الجمهور. فتّش عن السجلات التي تخص حركة الظرف، واحترم خصوصية ما بداخله.

ابدأ بالمنصة الفارغة وإيصال الإيداع الأزرق. راجع ما إذا كان وصف حركة الظرف يختلف بين قاعة القراءة وطاولة التغليف. العائلة جاءت لسماع كلام الكاتب. أول ما تحتاجه أنت هو أن تعرف إلى أين ذهب الظرف المختوم.

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Reading floor
- **TitleAr** — قاعة القراءات
- **DescriptionEn** — Blue slip on the table with the lectern beyond
- **DescriptionAr** — قسيمة زرقاء على طاولة وخلفها منصة

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — False
- **TitleEn** — Wrapping nook
- **TitleAr** — ركن التغليف
- **DescriptionEn** — Brown sleeve and tally on a wrapping table
- **DescriptionAr** — غلاف بني وورقة حصر على طاولة التغليف
- **ConditionGroupId** — open-side

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Nella Brook
- **NameAr** — نيلا بروك
- **RoleEn** — Bookseller
- **RoleAr** — بائعة الكتب
- **BackgroundEn** — Nella manages the writer’s deposit agreement.
- **BackgroundAr** — تدير نيلا اتفاق إيداع أوراق الكاتب.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Edan Linn
- **NameAr** — إيدان لين
- **RoleEn** — Reading host
- **RoleAr** — مقدم الأمسية
- **BackgroundEn** — Edan had planned a substitute reading if the event ran late.
- **BackgroundAr** — أعدّ إيدان قراءة بديلة إن تأخرت الأمسية.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 1
- **TextEn** — Respect the family’s publication consent
- **TextAr** — احترام إذن العائلة بالنشر

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 2
- **TextEn** — Replace the letter to claim stage time
- **TextAr** — استبدال الرسالة للاستحواذ على وقت الأمسية

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Deposit receipt
- **NameAr** — إيصال الإيداع
- **DescriptionEn** — Deposit receipt collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «إيصال الإيداع» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Dispatch sleeve
- **NameAr** — غلاف الإرسال
- **DescriptionEn** — Dispatch sleeve collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «غلاف الإرسال» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Empty lectern
- **NameAr** — المنصة الفارغة
- **DescriptionEn** — Empty lectern collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «المنصة الفارغة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Programme tally
- **NameAr** — ورقة ترتيب الفقرات
- **DescriptionEn** — Programme tally collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «ورقة ترتيب الفقرات» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 17:20 — Envelope L6 withdrawable by N. Brook until publication permission is received.
- **TranscriptionAr** — 17:20 — يجوز لن. بروك سحب الظرف L6 حتى وصول إذن النشر.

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
- **TranscriptionEn** — Rear counterfoil 18:05 — N. Brook placed L6 in hold shelf D. Family permission still pending.
- **TranscriptionAr** — قسيمة الظهر 18:05 — وضعت ن. بروك الظرف L6 على رف الحجز D. لا يزال إذن العائلة معلقاً.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The ribbon on the stand marks where the envelope was meant to be displayed.
- **TranscriptionAr** — تحدد علامة الشريط موضع العرض المقترح للظرف.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Edan’s substitute text was a printed poem. His envelope request concerned book vouchers.
- **TranscriptionAr** — نص إيدان البديل قصيدة مطبوعة. وطلبه للأظرف يخص قسائم كتب.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.51
- **Y** — 0.48
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — 17:20 — Envelope L6 withdrawable by N. Brook until publication permission is received.
- **DescriptionAr** — 17:20 — يجوز لن. بروك سحب الظرف L6 حتى وصول إذن النشر.
- **RequiredTool** — Magnifier
- **CropX** — 0.33
- **CropY** — 0.37
- **CropWidth** — 0.31
- **CropHeight** — 0.2

### EvidenceDetail · carrier-entry

- **Key** — carrier-entry
- **EvidenceId** — carrier
- **EvidencePageId** — carrier-back
- **X** — 0.5
- **Y** — 0.46
- **LabelEn** — Reverse entry
- **LabelAr** — قيد الظهر
- **DescriptionEn** — Rear counterfoil 18:05 — N. Brook placed L6 in hold shelf D. Family permission still pending.
- **DescriptionAr** — قسيمة الظهر 18:05 — وضعت ن. بروك الظرف L6 على رف الحجز D. لا يزال إذن العائلة معلقاً.
- **RequiredTool** — Magnifier
- **CropX** — 0.32
- **CropY** — 0.35
- **CropWidth** — 0.31
- **CropHeight** — 0.2

## Locations — Hotspots


### SceneHotspot · find-sheet

- **Key** — find-sheet
- **LocationId** — main
- **X** — 0.23
- **Y** — 0.73
- **EvidenceId** — sheet
- **LabelEn** — Deposit receipt
- **LabelAr** — إيصال الإيداع
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.85
- **Y** — 0.29
- **EvidenceId** — feature
- **LabelEn** — Empty lectern
- **LabelAr** — المنصة الفارغة
- **ObservationEn** — The ribbon on the stand marks where the envelope was meant to be displayed.
- **ObservationAr** — تحدد علامة الشريط موضع العرض المقترح للظرف.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.37
- **Y** — 0.66
- **EvidenceId** — carrier
- **LabelEn** — Dispatch sleeve
- **LabelAr** — غلاف الإرسال
- **ObservationEn** — The front is visible here. The custody note is filed on the reverse.
- **ObservationAr** — يظهر الوجه هنا. تدوين العهدة محفوظ على الظهر.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.82
- **Y** — 0.69
- **EvidenceId** — context
- **LabelEn** — Programme tally
- **LabelAr** — ورقة ترتيب الفقرات
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Was the envelope moved into holding?
- **QuestionAr** — هل نُقل الظرف إلى الحجز؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — I checked the permission file and made no change to the display.
- **AnswerAr** — راجعت ملف الإذن وتركت العرض كما هو.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — What was your backup plan?
- **QuestionAr** — ما خطتك البديلة؟
- **AnswerEn** — I would read a printed poem, then distribute the book vouchers.
- **AnswerAr** — كنت سأقرأ قصيدة مطبوعة ثم أوزع قسائم الكتب.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 17:20
- **DisplayTimeAr** — 17:20
- **TitleEn** — Deposit entry
- **TitleAr** — قيد الإيداع
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 18:05
- **DisplayTimeAr** — 18:05
- **TitleEn** — Wrapping room entry
- **TitleAr** — قيد ركن التغليف
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

### TimelineEvent · closing

- **Key** — closing
- **Order** — 3
- **DisplayTimeEn** — 18:30
- **DisplayTimeAr** — 18:30
- **TitleEn** — Reading scheduled
- **TitleAr** — موعد القراءة
- **DetailsEn** — Check which clock, register or shift the recorded time comes from.
- **DetailsAr** — تحقق من الساعة أو السجل أو الوردية التي ورد منها التوقيت.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — carrier
- **ResultEn** — The deposit receipt and the sleeve refer to the same sealed correspondence, L6.
- **ResultAr** — يشير الإيصال والغلاف إلى المراسلة المختومة نفسها L6.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-a-question
- **EvidenceId** — carrier
- **EvidenceDetailId** — carrier-entry
- **ExplanationEn** — The receiving counterfoil records Nella’s move to the hold shelf after her claimed check.
- **ExplanationAr** — تثبت قسيمة الاستلام أن نيلا نقلت الظرف بعد مراجعتها التي تحدثت عنها.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Choice
- **PromptEn** — Which shelf held L6?
- **PromptAr** — أي رف استُخدم لحجز L6؟
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.
- **ConditionGroupId** — puzzle-ready

### PuzzleOption · alternate

- **PuzzleId** — reconcile
- **Order** — 1
- **Key** — alternate
- **TextEn** — B
- **TextAr** — B

### PuzzleOption · record-match

- **PuzzleId** — reconcile
- **Order** — 2
- **Key** — record-match
- **TextEn** — D
- **TextAr** — D

### PuzzleAnswer · match

- **PuzzleId** — reconcile
- **Order** — 1
- **PuzzleOptionId** — record-match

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
- **Kind** — DiscoveredEvidence
- **EvidenceId** — sheet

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

### CaseCondition · resolved-1

- **ConditionGroupId** — resolved
- **Order** — 1
- **Kind** — CorrectDeduction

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
- **TextEn** — Start with Deposit receipt. Examine the mark on the record.
- **TextAr** — ابدأ بـ«إيصال الإيداع». افحص العلامة على السجل.

### Hint · second

- **Order** — 2
- **Cost** — 5
- **ConditionGroupId** — proof-in-hand
- **TextEn** — Separate the person who made the entry from whoever handled the unrelated item.
- **TextAr** — ميّز بين صاحب القيد وبين من تعامل مع القطعة غير ذات الصلة.

## Solution


### CaseSolution · official

- **CorrectCharacterId** — staff-a
- **CorrectMotiveOptionId** — motive-x
- **ExplanationEn** — Nella used her withdrawal authority when the family’s permission had not arrived. The receipt defines who can withdraw L6 and the sleeve records where she put it. Edan’s programme explains his separate request for envelopes.
- **ExplanationAr** — استخدمت نيلا حق السحب حين لم يصل إذن العائلة. يحدد الإيصال من يحق له سحب L6 ويسجل الغلاف مكان إيداعها. يوضح برنامج إيدان سبب طلبه المنفصل للأظرف.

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
- **BodyEn** — Nella used her withdrawal authority when the family’s permission had not arrived. The receipt defines who can withdraw L6 and the sleeve records where she put it. Edan’s programme explains his separate request for envelopes.
- **BodyAr** — استخدمت نيلا حق السحب حين لم يصل إذن العائلة. يحدد الإيصال من يحق له سحب L6 ويسجل الغلاف مكان إيداعها. يوضح برنامج إيدان سبب طلبه المنفصل للأظرف.

### EndingChapter · closure

- **Order** — 2
- **MediaId** — images/closure-note.jpg
- **TitleEn** — Afterwards
- **TitleAr** — ما بعد التحقيق
- **BodyEn** — The family signs permission on the following day. The letter is opened on the lectern at a small second reading.
- **BodyAr** — توقع العائلة الإذن في اليوم التالي. تُفتح الرسالة على المنصة في قراءة ثانية مصغّرة.
