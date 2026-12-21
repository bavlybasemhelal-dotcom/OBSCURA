# إدخال اللوحة المختفية في استوديو OBSCURA

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-e02-category** والاسم **Gallery Incidents / حوادث المعارض**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-E02** والرابط **obs-e02**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | Empty gilt frame on the pale green gallery wall with a yellow exhibition card below | إطار مذهّب فارغ على جدار القاعة الأخضر الفاتح وتحته بطاقة عرض صفراء |
| images/opening.jpg | Story | PublicCase | Empty gilt frame on the pale green gallery wall with a yellow exhibition card below | إطار مذهّب فارغ على جدار القاعة الأخضر الفاتح وتحته بطاقة عرض صفراء |
| images/main.jpg | Panorama | PublicCase | Yellow card beside the empty gilt frame | بطاقة صفراء قرب إطار مذهب فارغ |
| images/side.jpg | Panorama | PublicCase | Padded red carrier with a card on a side table | حافظة حمراء مبطنة وبطاقة على طاولة جانبية |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Leda Moss | صورة ليدا موس |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Ivo Reed | صورة إيفو ريد |
| images/sheet.jpg | Evidence | PublicCase | Condition card | بطاقة حالة اللوحة |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Padded transit carrier | وجه الحافظة المبطنة |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Padded transit carrier | ظهر الحافظة المبطنة |
| images/feature.jpg | Evidence | PublicCase | Empty gilded frame | الإطار المذهب الفارغ |
| images/context.jpg | Evidence | PublicCase | Trolley hire card | بطاقة استعارة العربة |
| images/ending.jpg | Ending | Solution | The painted portrait rehung in the gallery | اللوحة وقد أعيد تعليقها في قاعة العرض |
| images/closure-note.jpg | Ending | Solution | Authored case record: Closure note | سجل مؤلف للقضية: مذكرة إغلاق |

## Metadata


### Case · case

- **Code** — OBS-E02
- **Slug** — obs-e02
- **Difficulty** — Easy
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — The Vanishing Portrait
- **TitleAr** — اللوحة المختفية
- **SummaryEn** — At opening time at Juniper Steps Gallery, the frame reserved for The Fig Reader is empty. The exhibition card remains on its stand. The gallery owes the lender an explanation before the doors open.
- **SummaryAr** — عند افتتاح معرض درجات العرعر كان الإطار المخصص للوحة قارئ التين فارغاً. بقيت بطاقة العرض في موضعها، وعلى المعرض أن يفسر الأمر للمعير قبل فتح الأبواب.
- **BriefingEn** — Establish who ordered the panel removed and where it went.
- **BriefingAr** — أثبت من أمر برفع اللوحة وإلى أين نُقلت.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — The First Thing the Visitors Would See
- **TitleAr** — أول ما سيراه الزوار
- **BodyEn** — Opening light reached the floor of Juniper Steps Gallery before any visitor did. Through the entrance you could see the gilt frame reserved for The Fig Reader. The frame hung straight. Its exhibition card still stood beneath it. Within the gold border there was only a patch of wall.

The crew had set the exhibition cards out before taking down the ropes. Leda Moss, the registrar, still had the condition paperwork. Ivo Reed, the installer, had yet to sign out. The lender asked the gallery to trace the panel before deciding whether to call off the viewing. The first guests were due to walk straight toward that wall.

The display area opens into a much narrower staff space. From the gallery, a marker on a stand can make an empty spot look ready for display. In the staff area, the padded carrier and the records beside it may tell you what was prepared to move. Keep track of where you saw each item and what work the surrounding room was used for.

Start at the frame and the yellow condition card. Then trace the route into the side area. The question the lender wants answered is practical: what instruction moved the panel, and where did it go?
- **BodyAr** — وصل ضوء الصباح إلى أرض قاعة جونيبر ستيبس قبل وصول أي زائر. من المدخل تستطيع رؤية الإطار المذهّب المخصص للوحة «قارئ التين». الإطار معلّق في مستوى مستقيم وبطاقة العرض في مكانها تحته. داخل حدوده الذهبية لم يبقَ سوى بقعة من الجدار.

كان فريق القاعة قد وضع بطاقات العرض قبل رفع حبال الدخول. ليدا موس، مسؤولة السجلات، ما زالت تحتفظ بأوراق فحص الحالة، وإيفو ريد، مسؤول التركيب، لم يسجّل انصرافه بعد. طلب المُعير تتبّع اللوحة قبل اتخاذ قرار بإلغاء العرض. بعد قليل سيتجه الزوار الأوائل مباشرة إلى ذلك الحائط.

تتصل قاعة العرض بمساحة أضيق يعمل فيها الطاقم. قد توحي بطاقة على حامل بأن مكان العرض جاهز حتى لو بدا فارغًا. في الغرفة الجانبية، يمكن أن تساعدك الحافظة المبطنة والأوراق القريبة منها على فهم ما جرى تجهيزه للنقل. تذكّر أين رأيت كل غرض، وما الذي كان يُستخدم له المكان المحيط به.

ابدأ بالإطار وبطاقة الحالة الصفراء، ثم تتبّع الطريق إلى الغرفة الجانبية. المُعير يريد إجابة محددة: ما التعليمات التي حرّكت اللوحة، وإلى أين ذهبت؟

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Celadon gallery
- **TitleAr** — قاعة المعرض الخضراء
- **DescriptionEn** — Yellow card beside the empty gilt frame
- **DescriptionAr** — بطاقة صفراء قرب إطار مذهب فارغ

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — False
- **TitleEn** — Packing bay
- **TitleAr** — حجرة التغليف
- **DescriptionEn** — Padded red carrier with a card on a side table
- **DescriptionAr** — حافظة حمراء مبطنة وبطاقة على طاولة جانبية
- **ConditionGroupId** — open-side

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Leda Moss
- **NameAr** — ليدا موس
- **RoleEn** — Gallery registrar
- **RoleAr** — مسجلة المعرض
- **BackgroundEn** — Leda signed the opening checklist before inspecting the hanging hardware.
- **BackgroundAr** — وقّعت ليدا قائمة الافتتاح قبل تفقد حوامل التعليق.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Ivo Reed
- **NameAr** — إيفو ريد
- **RoleEn** — Mount installer
- **RoleAr** — فنّي التركيب
- **BackgroundEn** — Ivo had been warned about a noisy wheel on his equipment trolley.
- **BackgroundAr** — تلقى إيفو تنبيهاً بشأن عجلة عربة معداته المزعجة.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 2
- **TextEn** — Prevent damage from faulty hanging hardware
- **TextAr** — حماية اللوحة من حامل تثبيت معيب

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 1
- **TextEn** — Clear the wall for a competing work
- **TextAr** — إخلاء الجدار لعمل منافس

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Condition card
- **NameAr** — بطاقة حالة اللوحة
- **DescriptionEn** — Condition card collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «بطاقة حالة اللوحة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Padded transit carrier
- **NameAr** — الحافظة المبطنة
- **DescriptionEn** — Padded transit carrier collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «الحافظة المبطنة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Empty gilded frame
- **NameAr** — الإطار المذهب الفارغ
- **DescriptionEn** — Empty gilded frame collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «الإطار المذهب الفارغ» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Trolley hire card
- **NameAr** — بطاقة استعارة العربة
- **DescriptionEn** — Trolley hire card collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «بطاقة استعارة العربة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 07:10 — Hanging brass bracket loose. L. Moss assigned panel FR to padded transit, bay R4.
- **TranscriptionAr** — 07:10 — حامل التعليق النحاسي مرتخٍ. خصصت ل. موس عربة مبطنة للوحة FR إلى حجرة R4.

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
- **TranscriptionEn** — Receipt flap 07:16 — FR received in bay R4. Relocation instruction approved by L. Moss.
- **TranscriptionAr** — إيصال الطية 07:16 — استُلِمت FR في الحجرة R4. اعتمدت ل. موس أمر النقل.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The frame is still attached. Only the removable painted panel was lifted out.
- **TranscriptionAr** — الإطار ما زال مثبتاً. رُفعت اللوحة القابلة للفصل وحدها.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Ivo hired a trolley for pedestal bases. Its route ends at the sculpture store.
- **TranscriptionAr** — استعار إيفو عربة لقواعد المنحوتات. ينتهي مسارها في مخزن المنحوتات.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.5
- **Y** — 0.49
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — 07:10 — Hanging brass bracket loose. L. Moss assigned panel FR to padded transit, bay R4.
- **DescriptionAr** — 07:10 — حامل التعليق النحاسي مرتخٍ. خصصت ل. موس عربة مبطنة للوحة FR إلى حجرة R4.
- **RequiredTool** — Magnifier
- **CropX** — 0.32
- **CropY** — 0.38
- **CropWidth** — 0.31
- **CropHeight** — 0.2

### EvidenceDetail · carrier-entry

- **Key** — carrier-entry
- **EvidenceId** — carrier
- **EvidencePageId** — carrier-back
- **X** — 0.46
- **Y** — 0.49
- **LabelEn** — Reverse entry
- **LabelAr** — قيد الظهر
- **DescriptionEn** — Receipt flap 07:16 — FR received in bay R4. Relocation instruction approved by L. Moss.
- **DescriptionAr** — إيصال الطية 07:16 — استُلِمت FR في الحجرة R4. اعتمدت ل. موس أمر النقل.
- **RequiredTool** — Magnifier
- **CropX** — 0.28
- **CropY** — 0.38
- **CropWidth** — 0.31
- **CropHeight** — 0.2

## Locations — Hotspots


### SceneHotspot · find-sheet

- **Key** — find-sheet
- **LocationId** — main
- **X** — 0.49
- **Y** — 0.7
- **EvidenceId** — sheet
- **LabelEn** — Condition card
- **LabelAr** — بطاقة حالة اللوحة
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.69
- **Y** — 0.35
- **EvidenceId** — feature
- **LabelEn** — Empty gilded frame
- **LabelAr** — الإطار المذهب الفارغ
- **ObservationEn** — The frame is still attached. Only the removable painted panel was lifted out.
- **ObservationAr** — الإطار ما زال مثبتاً. رُفعت اللوحة القابلة للفصل وحدها.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.35
- **Y** — 0.59
- **EvidenceId** — carrier
- **LabelEn** — Padded transit carrier
- **LabelAr** — الحافظة المبطنة
- **ObservationEn** — The front is visible here. The custody note is filed on the reverse.
- **ObservationAr** — يظهر الوجه هنا. تدوين العهدة محفوظ على الظهر.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.83
- **Y** — 0.74
- **EvidenceId** — context
- **LabelEn** — Trolley hire card
- **LabelAr** — بطاقة استعارة العربة
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Did you issue a relocation instruction?
- **QuestionAr** — هل أصدرتِ أمر نقل؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — No. My signature appears only on the opening checklist.
- **AnswerAr** — لا. توقيعي موجود على قائمة الافتتاح فقط.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — What was on your trolley?
- **QuestionAr** — ماذا حملت عربتك؟
- **AnswerEn** — Two stone pedestal bases for the sculpture store.
- **AnswerAr** — قاعدتان حجريتان لمخزن المنحوتات.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 07:10
- **DisplayTimeAr** — 07:10
- **TitleEn** — Condition check
- **TitleAr** — فحص الحالة
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 07:16
- **DisplayTimeAr** — 07:16
- **TitleEn** — Packing receipt
- **TitleAr** — إيصال التغليف
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

### TimelineEvent · closing

- **Key** — closing
- **Order** — 3
- **DisplayTimeEn** — 08:00
- **DisplayTimeAr** — 08:00
- **TitleEn** — Gallery opening
- **TitleAr** — افتتاح المعرض
- **DetailsEn** — Check which clock, register or shift the recorded time comes from.
- **DetailsAr** — تحقق من الساعة أو السجل أو الوردية التي ورد منها التوقيت.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — carrier
- **ResultEn** — The same panel and bay codes appear on the instruction and the receiving flap.
- **ResultAr** — يتكرر رمز اللوحة ورمز الحجرة في أمر النقل وإيصال الاستلام.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-a-question
- **EvidenceId** — sheet
- **EvidenceDetailId** — sheet-entry
- **ExplanationEn** — The condition card contains a signed relocation order, not just an opening check.
- **ExplanationAr** — تحمل بطاقة الحالة أمر نقل موقّعاً مستقلاً عن قائمة الافتتاح.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Choice
- **PromptEn** — Which bay received panel FR?
- **PromptAr** — أي حجرة استلمت اللوحة FR؟
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.
- **ConditionGroupId** — puzzle-ready

### PuzzleOption · alternate

- **PuzzleId** — reconcile
- **Order** — 1
- **Key** — alternate
- **TextEn** — R7
- **TextAr** — R7

### PuzzleOption · record-match

- **PuzzleId** — reconcile
- **Order** — 2
- **Key** — record-match
- **TextEn** — R4
- **TextAr** — R4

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
- **TextEn** — Start with Condition card. Examine the mark on the record.
- **TextAr** — ابدأ بـ«بطاقة حالة اللوحة». افحص العلامة على السجل.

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
- **ExplanationEn** — Leda had the painted panel taken to R4 after finding the bracket was loose. The condition card records her instruction and the transit receipt independently confirms it. Ivo’s trolley was working a separate sculpture route.
- **ExplanationAr** — أمرت ليدا بنقل اللوحة إلى R4 بعدما اكتشفت ارتخاء الحامل. تثبت بطاقة الحالة أمرها ويؤكده إيصال النقل المستقل. كانت عربة إيفو تعمل في مسار المنحوتات.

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
- **BodyEn** — Leda had the painted panel taken to R4 after finding the bracket was loose. The condition card records her instruction and the transit receipt independently confirms it. Ivo’s trolley was working a separate sculpture route.
- **BodyAr** — أمرت ليدا بنقل اللوحة إلى R4 بعدما اكتشفت ارتخاء الحامل. تثبت بطاقة الحالة أمرها ويؤكده إيصال النقل المستقل. كانت عربة إيفو تعمل في مسار المنحوتات.

### EndingChapter · closure

- **Order** — 2
- **MediaId** — images/closure-note.jpg
- **TitleEn** — Afterwards
- **TitleAr** — ما بعد التحقيق
- **BodyEn** — The bracket is replaced, a second registrar checks it and The Fig Reader is rehung before the afternoon viewing.
- **BodyAr** — يُستبدل الحامل وتراجعه مسجلة أخرى ثم تعاد لوحة قارئ التين قبل العرض المسائي.
