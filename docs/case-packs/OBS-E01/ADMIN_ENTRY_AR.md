# إدخال المفتاح المفقود في استوديو OBSCURA

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-e01-category** والاسم **Library Records / سجلات المكتبة**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-E01** والرابط **obs-e01**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | Empty brass key hook inside the library archive beside a rainlit walnut door | خطاف نحاسي فارغ داخل أرشيف المكتبة بجوار باب خشبي وضوء المطر |
| images/opening.jpg | Story | PublicCase | Empty brass key hook inside the library archive beside a rainlit walnut door | خطاف نحاسي فارغ داخل أرشيف المكتبة بجوار باب خشبي وضوء المطر |
| images/main.jpg | Panorama | PublicCase | A clipboard and brass wall hook in the archive | لوح كتابة وخطاف نحاسي في الأرشيف |
| images/side.jpg | Panorama | PublicCase | Lavender envelope and wooden tray on the bindery bench | ظرف بنفسجي وصينية خشبية على منضدة التجليد |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Mara Fen | صورة مارا فين |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Oren Vale | صورة أورين فيل |
| images/sheet.jpg | Evidence | PublicCase | Key checkout sheet | سجل استعارة المفتاح |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Lavender quarantine envelope | وجه ظرف العزل البنفسجي |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Lavender quarantine envelope | ظهر ظرف العزل البنفسجي |
| images/feature.jpg | Evidence | PublicCase | Empty wall hook | الخطاف الفارغ |
| images/context.jpg | Evidence | PublicCase | Linen ribbon in tray | شريط كتاني في الصينية |
| images/ending.jpg | Ending | Solution | A brass key returned to its archive hook | مفتاح نحاسي عاد إلى خطاف الأرشيف |
| images/closure-note.jpg | Ending | Solution | Authored case record: Closure note | سجل مؤلف للقضية: مذكرة إغلاق |

## Metadata


### Case · case

- **Code** — OBS-E01
- **Slug** — obs-e01
- **Difficulty** — Easy
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — The Missing Key
- **TitleAr** — المفتاح المفقود
- **SummaryEn** — The inspection at Larkstep Library is due at nine. At eight forty, its only archive key is gone. The loan ledger still shows the cabinet as ready, and a queue is forming in the rain.
- **SummaryAr** — يبدأ التفتيش في مكتبة لاركستيب عند التاسعة. في الثامنة وأربعين دقيقة اختفى مفتاح الأرشيف الوحيد. لا يزال سجل الإعارة يصف الخزانة بأنها جاهزة، فيما يتشكل طابور تحت المطر.
- **BriefingEn** — Find who moved the brass key and why before the inspection party reaches the archive.
- **BriefingAr** — حدد من نقل المفتاح النحاسي ولماذا قبل وصول لجنة التفتيش إلى الأرشيف.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — Twenty Minutes to Inspection
- **TitleAr** — عشرون دقيقة قبل التفتيش
- **BodyEn** — At eight forty, the first reader stepped into Larkstep Library and began folding a wet umbrella. Behind the lending desk, the archive door was still shut. Water pattered into the umbrella stand. The wall clock had twenty minutes to go before the inspectors arrived, but the only brass archive key was gone.

Mara Fen, the archive librarian, had clipped the morning inventory to the desk before the public rooms opened. The checkout sheet still described the cabinet as ready. She stood beside the empty hook, keeping visitors in the reading room while the inspection chair asked for an account of the key's custody. The chair wanted a record before anybody tried the cabinet.

A narrow passage connected the reading room to the bindery, where Oren Vale was on duty. From the lending desk it was easy to see who entered the library and difficult to see who passed between the two workrooms. A key could be carried across that space in seconds. A line on a checkout sheet could sit there all morning.

You begin in the archive reading room. Look at the empty hook and the checkout sheet before following the passage to the bindery. Try to work out which details tell you what someone actually handled, and which merely describe what they expected to find.
- **BodyAr** — عند الثامنة وأربعين دقيقة دخل أول قارئ إلى مكتبة لاركستيب وراح يطوي مظلته المبللة. خلف مكتب الإعارة ظل باب الأرشيف مغلقًا، وقطرات الماء تنزل في حامل المظلات. بقي على موعد التفتيش عشرون دقيقة، واختفى مفتاح الأرشيف النحاسي الوحيد.

كانت مارا فين، أمينة الأرشيف، قد ثبّتت جرد الصباح على المكتب قبل فتح قاعات القراءة. بقيت الخزانة مسجّلة على أنها جاهزة في استمارة الإعارة. وقفت مارا إلى جوار الخطاف الفارغ وطلبت من الزوار الانتظار في القاعة. أما رئيسة لجنة التفتيش فأرادت معرفة عهدة المفتاح من السجلات قبل أن يحاول أحد فتح الخزانة.

يوصل ممر ضيق قاعة القراءة بورشة التجليد، حيث كان أورين فيل في مناوبته. من مكتب الإعارة يسهل رؤية الداخل إلى المكتبة، ويصعب متابعة من يعبر بين الغرفتين. لا يستغرق حمل مفتاح عبر الممر أكثر من لحظات، بينما قد يبقى قيد الإعارة على حاله طوال الصباح.

تبدأ في قاعة قراءة الأرشيف. افحص الخطاف واستمارة الإعارة قبل أن تتبع الممر إلى ورشة التجليد. ابحث عن تفصيلة تثبت ما تعامل معه الموظفون بالفعل، ثم قارنها بما توقعوا أن يجدوه في مكانه.

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Archive reading room
- **TitleAr** — قاعة قراءة الأرشيف
- **DescriptionEn** — A clipboard and brass wall hook in the archive
- **DescriptionAr** — لوح كتابة وخطاف نحاسي في الأرشيف

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — False
- **TitleEn** — Bindery
- **TitleAr** — ورشة التجليد
- **DescriptionEn** — Lavender envelope and wooden tray on the bindery bench
- **DescriptionAr** — ظرف بنفسجي وصينية خشبية على منضدة التجليد
- **ConditionGroupId** — open-side

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Mara Fen
- **NameAr** — مارا فين
- **RoleEn** — Archive librarian
- **RoleAr** — أمينة الأرشيف
- **BackgroundEn** — Mara signed off preparation for a public inspection.
- **BackgroundAr** — وقّعت مارا على جاهزية الأرشيف للتفتيش العام.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Oren Vale
- **NameAr** — أورين فيل
- **RoleEn** — Bookbinder
- **RoleAr** — مجلّد الكتب
- **BackgroundEn** — Oren had asked for extra time to repair a collector’s binding.
- **BackgroundAr** — طلب أورين وقتاً إضافياً لإصلاح تجليد كتاب خاص.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 1
- **TextEn** — Avoid opening a damp cabinet before inspection
- **TextAr** — منع فتح خزانة رطبة قبل فحصها

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 2
- **TextEn** — Delay the inspection to finish a private binding
- **TextAr** — تأخير التفتيش لإتمام تجليد خاص

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Key checkout sheet
- **NameAr** — سجل استعارة المفتاح
- **DescriptionEn** — Key checkout sheet collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «سجل استعارة المفتاح» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Lavender quarantine envelope
- **NameAr** — ظرف العزل البنفسجي
- **DescriptionEn** — Lavender quarantine envelope collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «ظرف العزل البنفسجي» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Empty wall hook
- **NameAr** — الخطاف الفارغ
- **DescriptionEn** — Empty wall hook collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «الخطاف الفارغ» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Linen ribbon in tray
- **NameAr** — شريط كتاني في الصينية
- **DescriptionEn** — Linen ribbon in tray collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «شريط كتاني في الصينية» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 08:18 — Brass archive key K2 signed out to M. Fen. No return recorded.
- **TranscriptionAr** — 08:18 — سُلّم مفتاح الأرشيف النحاسي K2 إلى م. فين. لم يُسجل إرجاعه.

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
- **TranscriptionEn** — Rear entry 08:24 — K2 delivered by M. Fen. Hold until the damp cabinet has been checked.
- **TranscriptionAr** — تدوين الظهر 08:24 — أودعت م. فين المفتاح K2. يُحجز حتى فحص الخزانة الرطبة.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The bracket and its screws are intact. The key was lifted off its hook.
- **TranscriptionAr** — الحامل وبراغيه سليمة. رُفع المفتاح عن الخطاف.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Oren’s ribbon belongs to a binding job. Its work ticket specifies a book on the public shelves.
- **TranscriptionAr** — شريط أورين خاص بعمل تجليد. تحدد بطاقته كتاباً على الرفوف العامة.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.48
- **Y** — 0.42
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — 08:18 — Brass archive key K2 signed out to M. Fen. No return recorded.
- **DescriptionAr** — 08:18 — سُلّم مفتاح الأرشيف النحاسي K2 إلى م. فين. لم يُسجل إرجاعه.
- **RequiredTool** — Magnifier
- **CropX** — 0.3
- **CropY** — 0.31
- **CropWidth** — 0.31
- **CropHeight** — 0.2

### EvidenceDetail · carrier-entry

- **Key** — carrier-entry
- **EvidenceId** — carrier
- **EvidencePageId** — carrier-back
- **X** — 0.5
- **Y** — 0.54
- **LabelEn** — Reverse entry
- **LabelAr** — قيد الظهر
- **DescriptionEn** — Rear entry 08:24 — K2 delivered by M. Fen. Hold until the damp cabinet has been checked.
- **DescriptionAr** — تدوين الظهر 08:24 — أودعت م. فين المفتاح K2. يُحجز حتى فحص الخزانة الرطبة.
- **RequiredTool** — Magnifier
- **CropX** — 0.32
- **CropY** — 0.43
- **CropWidth** — 0.31
- **CropHeight** — 0.2

## Locations — Hotspots


### SceneHotspot · find-sheet

- **Key** — find-sheet
- **LocationId** — main
- **X** — 0.43
- **Y** — 0.77
- **EvidenceId** — sheet
- **LabelEn** — Key checkout sheet
- **LabelAr** — سجل استعارة المفتاح
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.85
- **Y** — 0.21
- **EvidenceId** — feature
- **LabelEn** — Empty wall hook
- **LabelAr** — الخطاف الفارغ
- **ObservationEn** — The bracket and its screws are intact. The key was lifted off its hook.
- **ObservationAr** — الحامل وبراغيه سليمة. رُفع المفتاح عن الخطاف.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.41
- **Y** — 0.54
- **EvidenceId** — carrier
- **LabelEn** — Lavender quarantine envelope
- **LabelAr** — ظرف العزل البنفسجي
- **ObservationEn** — The front is visible here. The custody note is filed on the reverse.
- **ObservationAr** — يظهر الوجه هنا. تدوين العهدة محفوظ على الظهر.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.76
- **Y** — 0.45
- **EvidenceId** — context
- **LabelEn** — Linen ribbon in tray
- **LabelAr** — شريط كتاني في الصينية
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Did you take K2 off its hook?
- **QuestionAr** — هل أخذتِ المفتاح K2 عن خطافه؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — I left it on its hook the whole morning.
- **AnswerAr** — تركته على خطافه طوال الصباح.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — Why is your ribbon in the tray?
- **QuestionAr** — لماذا شريطك في الصينية؟
- **AnswerEn** — I cut it for the public-shelf repair and left the offcut there.
- **AnswerAr** — قصصته لإصلاح كتاب من الرفوف العامة وتركت الفضلة هناك.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 08:18
- **DisplayTimeAr** — 08:18
- **TitleEn** — Checkout signature
- **TitleAr** — توقيع استعارة
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 08:24
- **DisplayTimeAr** — 08:24
- **TitleEn** — Custody handoff
- **TitleAr** — تسليم العهدة
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

### TimelineEvent · closing

- **Key** — closing
- **Order** — 3
- **DisplayTimeEn** — 08:40
- **DisplayTimeAr** — 08:40
- **TitleEn** — Empty hook reported
- **TitleAr** — بلاغ الخطاف الفارغ
- **DetailsEn** — Check which clock, register or shift the recorded time comes from.
- **DetailsAr** — تحقق من الساعة أو السجل أو الوردية التي ورد منها التوقيت.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — carrier
- **ResultEn** — Sign-out and intake identify K2 across two separate records. The later intake gives the reason for holding it.
- **ResultAr** — يثبت التسليم والاستلام هوية K2 في سجلين مستقلين. ويبين الاستلام اللاحق سبب حجزه.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-a-question
- **EvidenceId** — sheet
- **EvidenceDetailId** — sheet-entry
- **ExplanationEn** — The signed time entry directly contradicts the claim that K2 stayed on the hook.
- **ExplanationAr** — يناقض قيد التسليم الموقّع قولها إن K2 بقي على الخطاف.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Choice
- **PromptEn** — Which identifier links both custody records?
- **PromptAr** — أي رمز يربط سجلي العهدة؟
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.
- **ConditionGroupId** — puzzle-ready

### PuzzleOption · alternate

- **PuzzleId** — reconcile
- **Order** — 1
- **Key** — alternate
- **TextEn** — K7
- **TextAr** — K7

### PuzzleOption · record-match

- **PuzzleId** — reconcile
- **Order** — 2
- **Key** — record-match
- **TextEn** — K2
- **TextAr** — K2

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
- **TextEn** — Start with Key checkout sheet. Examine the mark on the record.
- **TextAr** — ابدأ بـ«سجل استعارة المفتاح». افحص العلامة على السجل.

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
- **ExplanationEn** — Mara moved K2 to quarantine after spotting moisture on the cabinet. The checkout and the envelope both carry her initials and the same unique key code. Oren’s offcut is real, but his book never required archive access.
- **ExplanationAr** — نقلت مارا المفتاح K2 إلى العزل حين لاحظت رطوبة على الخزانة. يحمل السجل والظرف أحرف اسمها ورمز المفتاح ذاته. قصاصة أورين حقيقية، لكن كتابه لم يتطلب دخول الأرشيف.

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

### SolutionEvidence · feature

- **CaseSolutionId** — official
- **EvidenceId** — feature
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
- **BodyEn** — Mara moved K2 to quarantine after spotting moisture on the cabinet. The checkout and the envelope both carry her initials and the same unique key code. Oren’s offcut is real, but his book never required archive access.
- **BodyAr** — نقلت مارا المفتاح K2 إلى العزل حين لاحظت رطوبة على الخزانة. يحمل السجل والظرف أحرف اسمها ورمز المفتاح ذاته. قصاصة أورين حقيقية، لكن كتابه لم يتطلب دخول الأرشيف.

### EndingChapter · closure

- **Order** — 2
- **MediaId** — images/closure-note.jpg
- **TitleEn** — Afterwards
- **TitleAr** — ما بعد التحقيق
- **BodyEn** — The inspection is moved to the reading room. Once the cabinet is dry, the key goes back on its hook and the temporary hold is entered in the public log.
- **BodyAr** — يُنقل التفتيش إلى قاعة القراءة. وبعد جفاف الخزانة يُعاد المفتاح إلى خطافه ويُدوّن الحجز المؤقت في السجل العام.
