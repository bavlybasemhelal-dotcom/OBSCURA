# إدخال الخريطة الناقصة في استوديو OBSCURA

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-m05-category** والاسم **Conservation Records / سجلات الترميم**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-M05** والرابط **obs-m05**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | An old open atlas with a pale foldout resting on a conservation cradle | أطلس قديم مفتوح بصفحة مطوية فاتحة على حامل الحفظ |
| images/opening.jpg | Story | PublicCase | An old open atlas with a pale foldout resting on a conservation cradle | أطلس قديم مفتوح بصفحة مطوية فاتحة على حامل الحفظ |
| images/main.jpg | Panorama | PublicCase | Blue stitching record near an open atlas | سجل غرز أزرق قرب أطلس مفتوح |
| images/side.jpg | Panorama | PublicCase | Tan sleeve and cream page register on the lab table | غلاف أسمر وسجل صفحات كريمي على طاولة المختبر |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Pia Harth | صورة بيا هارث |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Yun Calder | صورة يون كالدر |
| images/sheet.jpg | Evidence | PublicCase | Stitching record | سجل الغرز |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Mounting sleeve | وجه غلاف التركيب |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Mounting sleeve | ظهر غلاف التركيب |
| images/feature.jpg | Evidence | PublicCase | Open atlas | الأطلس المفتوح |
| images/context.jpg | Evidence | PublicCase | Page register | سجل الصفحات |
| images/ending.jpg | Ending | Solution | The restored atlas open at its foldout | الأطلس المرمم مفتوح عند طيته |
| images/witness-1.jpg | Portrait | PublicCase | Portrait of Rafi Dusk | صورة رافي دَسك |
| images/teaching-index.jpg | Evidence | LockedDetail | Authored case record: Teaching print index | سجل مؤلف للقضية: فهرس المطبوعات التعليمية |
| images/press-ticket.jpg | Evidence | LockedDetail | Authored case record: Flat storage ticket | سجل مؤلف للقضية: بطاقة الحفظ المسطح |
| images/damage-assessment.jpg | Evidence | LockedDetail | Authored case record: Fold assessment | سجل مؤلف للقضية: تقييم الطية |
| images/closure-note.jpg | Ending | Solution | Authored case record: Closure note | سجل مؤلف للقضية: مذكرة إغلاق |

## Metadata


### Case · case

- **Code** — OBS-M05
- **Slug** — obs-m05
- **Difficulty** — Medium
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — The Unfinished Map
- **TitleAr** — الخريطة الناقصة
- **SummaryEn** — A foldout disappears from the Drift Basin atlas a day before the library exhibition. Its substitute follows the coastline but omits a small tributary on the authenticated proof.
- **SummaryAr** — اختفت طيّة من أطلس حوض دريفت قبل معرض المكتبة بيوم. تحاكي النسخة البديلة الساحل لكنها تحذف رافداً صغيراً موجوداً في النسخة الموثقة.
- **BriefingEn** — Follow the page registration and establish why a substitute was fitted.
- **BriefingAr** — تتبع تسجيل الصفحة وحدد سبب تركيب بديل لها.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — The Day Before the Exhibition
- **TitleAr** — اليوم السابق للمعرض
- **BodyEn** — The library had printed the display labels for the Drift Basin atlas a day ahead of the exhibition. The volume lay open on its mount. At first the folded map looked ready for the case. An early visitor noticed that a small tributary shown on the authenticated proof did not appear on the sheet in the binding.

The coast still looked familiar. Something close enough to the original had been fitted in the place reserved for the foldout. Pia Harth worked from the map studio, Yun Calder knew the paper conservation bench, and Rafi Dusk kept the print library's records. Each can help place a piece of paper at the right desk.

From the display you can see the page and its mount. A paper worker might look first at the binding. A cartographer might start with the route of the ink. The paper team and the studio both kept records, so use those traces to connect the physical sheet with the work that was supposed to be carried out on it.

Begin with the atlas and its stitching record. Follow the mounting material and register when you can. The library needs to know why a substitute was fitted before it can present the volume with confidence.
- **BodyAr** — كانت المكتبة قد طبعت بطاقات عرض أطلس حوض دريفت قبل المعرض بيوم. استقر الأطلس مفتوحًا على حامله، وبدت الخريطة المطوية جاهزة للعرض. لاحظ زائر مبكر أن رافدًا صغيرًا يظهر في النسخة المرجعية المعتمدة غائب عن الورقة المثبّتة في التجليد.

بقي شكل الساحل مألوفًا. في موضع الخريطة الأصلية ثُبّتت ورقة تشبهها إلى حد بعيد. تعمل بيا هارث في استوديو الخرائط، ويعرف يون كالدر طاولة حفظ الورق، ويحتفظ رافي دَسك بسجلات مكتبة المطبوعات. قد يساعدك كل منهم على وضع ورقة بعينها في المكان الذي مرّت به.

من ناحية العرض ترى الصفحة وحاملها. قد يلتفت مختص حفظ الورق أولًا إلى التجليد، وقد يبدأ رسّام الخرائط من مسار الخطوط على الصفحة. احتفظ فريق الورق واستوديو الخرائط بسجلاتهما، فاستعن بها لربط الورقة الموجودة بالعمل الذي كان مطلوبًا عليها.

ابدأ بالأطلس وقيد التجليد. تتبّع مواد التثبيت وسجل الصفحات عندما تتمكن من ذلك. تحتاج المكتبة إلى معرفة سبب تركيب النسخة البديلة قبل أن تقدّم الأطلس للزوار على أنه جاهز للعرض.

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Cartography studio
- **TitleAr** — مرسم الخرائط
- **DescriptionEn** — Blue stitching record near an open atlas
- **DescriptionAr** — سجل غرز أزرق قرب أطلس مفتوح

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — False
- **TitleEn** — Paper conservation room
- **TitleAr** — غرفة ترميم الورق
- **DescriptionEn** — Tan sleeve and cream page register on the lab table
- **DescriptionAr** — غلاف أسمر وسجل صفحات كريمي على طاولة المختبر
- **ConditionGroupId** — open-side

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Pia Harth
- **NameAr** — بيا هارث
- **RoleEn** — Cartographer
- **RoleAr** — رسّامة الخرائط
- **BackgroundEn** — Pia had discussed redrawing a disputed waterway for a new edition.
- **BackgroundAr** — ناقشت بيا إعادة رسم مجرى مختلف عليه في طبعة جديدة.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Yun Calder
- **NameAr** — يون كالدر
- **RoleEn** — Paper conservator
- **RoleAr** — مرمم الورق
- **BackgroundEn** — Yun examined a weak fold before the exhibition.
- **BackgroundAr** — فحص يون طيّة ضعيفة قبل المعرض.

### Character · witness-1

- **Key** — witness-1
- **Order** — 3
- **PortraitMediaId** — images/witness-1.jpg
- **NameEn** — Rafi Dusk
- **NameAr** — رافي دَسك
- **RoleEn** — Print librarian
- **RoleAr** — أمين المطبوعات
- **BackgroundEn** — The print collection keeps a labelled impression of the earlier teaching sheet.
- **BackgroundAr** — تحفظ مجموعة المطبوعات طبعة معنونة من الورقة التعليمية القديمة.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 2
- **TextEn** — Protect a torn original fold during the exhibition
- **TextAr** — حماية طية أصلية ممزقة أثناء المعرض

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 1
- **TextEn** — Misrepresent a boundary using a new map
- **TextAr** — تحريف حدود باستخدام خريطة جديدة

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Stitching record
- **NameAr** — سجل الغرز
- **DescriptionEn** — Stitching record collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «سجل الغرز» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Mounting sleeve
- **NameAr** — غلاف التركيب
- **DescriptionEn** — Mounting sleeve collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «غلاف التركيب» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Open atlas
- **NameAr** — الأطلس المفتوح
- **DescriptionEn** — Open atlas collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «الأطلس المفتوح» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Page register
- **NameAr** — سجل الصفحات
- **DescriptionEn** — Page register collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «سجل الصفحات» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · teaching-index

- **Key** — teaching-index
- **Order** — 5
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Teaching print index
- **NameAr** — فهرس المطبوعات التعليمية
- **DescriptionEn** — Teaching print index collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «فهرس المطبوعات التعليمية» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · press-ticket

- **Key** — press-ticket
- **Order** — 6
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Flat storage ticket
- **NameAr** — بطاقة الحفظ المسطح
- **DescriptionEn** — Flat storage ticket collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «بطاقة الحفظ المسطح» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · damage-assessment

- **Key** — damage-assessment
- **Order** — 7
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Fold assessment
- **NameAr** — تقييم الطية
- **DescriptionEn** — Fold assessment collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «تقييم الطية» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 15:42 — Original F8 has six sewing stations and a split upper fold. Conservation recommended flat storage.
- **TranscriptionAr** — 15:42 — F8 الأصلية لها ست نقاط خياطة وفي طيتها العليا شق. أوصى الترميم بحفظها مبسوطة.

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
- **TranscriptionEn** — 16:04 — Y. Calder fitted a four-station teaching facsimile. Original F8 set flat in press T3 until the fold is repaired.
- **TranscriptionAr** — 16:04 — ركّب ي. كالدر نسخة تعليمية بأربع نقاط خياطة. حُفظت F8 الأصلية مبسوطة في المكبس T3 حتى ترميم الطية.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The handling note counts four sewing stations on the installed sheet. Its omitted tributary matches the older teaching print.
- **TranscriptionAr** — تحصي مذكرة المناولة أربع نقاط خياطة في الورقة المركبة. يطابق الرافد المحذوف المطبوعة التعليمية القديمة.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Pia’s disputed redrawing is entered as F9 and adds a tributary upstream. It was never bound into the exhibit atlas.
- **TranscriptionAr** — سُجل رسم بيا المختلف عليه تحت F9 ويضيف رافداً أعلى المجرى. لم يُدرج في أطلس المعرض.

### EvidencePage · teaching-index-front

- **EvidenceId** — teaching-index
- **Order** — 1
- **Role** — Page
- **MediaId** — images/teaching-index.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Four sewing stations and omitted spur. Teaching issue TD2 never part of the historical edition.
- **TranscriptionAr** — أربع نقاط خياطة ورافد محذوف. لم تكن الطبعة التعليمية TD2 جزءاً من الإصدار التاريخي.

### EvidencePage · press-ticket-front

- **EvidenceId** — press-ticket
- **Order** — 1
- **Role** — Page
- **MediaId** — images/press-ticket.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 16:04 — T3 received a single six-station folio, tagged F8.
- **TranscriptionAr** — 16:04 — استلم T3 صفحة واحدة بست نقاط خياطة تحمل بطاقة F8.

### EvidencePage · damage-assessment-front

- **EvidenceId** — damage-assessment
- **Order** — 1
- **Role** — Page
- **MediaId** — images/damage-assessment.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The upper split will extend if opened on an unsupported mount. Exhibit only a copy until stabilized.
- **TranscriptionAr** — سيمتد الشق العلوي إن فُتحت على حامل لا يسندها. تُعرض نسخة فقط حتى تثبيت الأصل.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.22
- **Y** — 0.58
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — 15:42 — Original F8 has six sewing stations and a split upper fold. Conservation recommended flat storage.
- **DescriptionAr** — 15:42 — F8 الأصلية لها ست نقاط خياطة وفي طيتها العليا شق. أوصى الترميم بحفظها مبسوطة.
- **RequiredTool** — Magnifier
- **CropX** — 0.04
- **CropY** — 0.47
- **CropWidth** — 0.31
- **CropHeight** — 0.2

### EvidenceDetail · carrier-entry

- **Key** — carrier-entry
- **EvidenceId** — carrier
- **EvidencePageId** — carrier-back
- **X** — 0.53
- **Y** — 0.5
- **LabelEn** — Reverse entry
- **LabelAr** — قيد الظهر
- **DescriptionEn** — 16:04 — Y. Calder fitted a four-station teaching facsimile. Original F8 set flat in press T3 until the fold is repaired.
- **DescriptionAr** — 16:04 — ركّب ي. كالدر نسخة تعليمية بأربع نقاط خياطة. حُفظت F8 الأصلية مبسوطة في المكبس T3 حتى ترميم الطية.
- **RequiredTool** — Magnifier
- **CropX** — 0.35
- **CropY** — 0.39
- **CropWidth** — 0.31
- **CropHeight** — 0.2

## Locations — Hotspots


### SceneHotspot · find-sheet

- **Key** — find-sheet
- **LocationId** — main
- **X** — 0.35
- **Y** — 0.81
- **EvidenceId** — sheet
- **LabelEn** — Stitching record
- **LabelAr** — سجل الغرز
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.74
- **Y** — 0.3
- **EvidenceId** — feature
- **LabelEn** — Open atlas
- **LabelAr** — الأطلس المفتوح
- **ObservationEn** — The handling note counts four sewing stations on the installed sheet. Its omitted tributary matches the older teaching print.
- **ObservationAr** — تحصي مذكرة المناولة أربع نقاط خياطة في الورقة المركبة. يطابق الرافد المحذوف المطبوعة التعليمية القديمة.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.22
- **Y** — 0.65
- **EvidenceId** — carrier
- **LabelEn** — Mounting sleeve
- **LabelAr** — غلاف التركيب
- **ObservationEn** — The front is visible here. The custody note is filed on the reverse.
- **ObservationAr** — يظهر الوجه هنا. تدوين العهدة محفوظ على الظهر.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.74
- **Y** — 0.65
- **EvidenceId** — context
- **LabelEn** — Page register
- **LabelAr** — سجل الصفحات
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Did your revision leave the studio?
- **QuestionAr** — هل خرجت مراجعتك من المرسم؟
- **AnswerEn** — F9 stays in the proofs drawer. It is a different sheet.
- **AnswerAr** — تظل F9 في درج التجارب. إنها ورقة مختلفة.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — What did you do at the press?
- **QuestionAr** — ماذا فعلت عند المكبس؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — I measured the fold. The next person must have installed the substitute.
- **AnswerAr** — قست الطية. لا بد أن الشخص التالي هو من ركّب البديل.

### InterviewQuestion · witness-1-question

- **Key** — witness-1-question
- **CharacterId** — witness-1
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The print collection keeps a labelled impression of the earlier teaching sheet.
- **AnswerAr** — تحفظ مجموعة المطبوعات طبعة معنونة من الورقة التعليمية القديمة.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 15:42
- **DisplayTimeAr** — 15:42
- **TitleEn** — Condition review
- **TitleAr** — مراجعة الحالة
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 16:04
- **DisplayTimeAr** — 16:04
- **TitleEn** — Conservation entry
- **TitleAr** — قيد الترميم
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

### TimelineEvent · closing

- **Key** — closing
- **Order** — 3
- **DisplayTimeEn** — 16:10
- **DisplayTimeAr** — 16:10
- **TitleEn** — Display prepared
- **TitleAr** — تجهيز العرض
- **DetailsEn** — Check which clock, register or shift the recorded time comes from.
- **DetailsAr** — تحقق من الساعة أو السجل أو الوردية التي ورد منها التوقيت.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — feature
- **ResultEn** — The installed sheet has four sewing stations versus six on the documented F8 original.
- **ResultAr** — للورقة المركبة أربع نقاط خياطة مقابل ست موثقة في F8 الأصلية.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-b-question
- **EvidenceId** — carrier
- **EvidenceDetailId** — carrier-entry
- **ExplanationEn** — The sleeve records both the fitting and the press deposit under Yun’s name.
- **ExplanationAr** — يثبت الغلاف التركيب والإيداع في المكبس باسم يون.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Text
- **PromptEn** — In which press was the original laid flat?
- **PromptAr** — في أي مكبس حُفظ الأصل مبسوطاً؟
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.
- **ConditionGroupId** — puzzle-ready

### PuzzleAnswer · match

- **PuzzleId** — reconcile
- **Order** — 1
- **TextEn** — T3
- **TextAr** — T3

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
- **EvidenceId** — press-ticket

### CaseCondition · proof-in-hand-4

- **ConditionGroupId** — proof-in-hand
- **Order** — 4
- **Kind** — DiscoveredEvidence
- **EvidenceId** — feature

### CaseCondition · resolved-1

- **ConditionGroupId** — resolved
- **Order** — 1
- **Kind** — CorrectDeduction

### CaseEffect · receive-teaching-index

- **Trigger** — InterviewQuestion
- **Target** — Evidence
- **EvidenceId** — teaching-index
- **SourceQuestionId** — witness-1-question

### CaseEffect · receive-damage-assessment

- **Trigger** — Comparison
- **Target** — Evidence
- **EvidenceId** — damage-assessment
- **ComparisonRuleId** — compare-records

### CaseEffect · puzzle-reward

- **Trigger** — Puzzle
- **Target** — Evidence
- **EvidenceId** — press-ticket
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
- **TextEn** — Start with Stitching record. Examine the mark on the record.
- **TextAr** — ابدأ بـ«سجل الغرز». افحص العلامة على السجل.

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
- **ExplanationEn** — Yun fitted a teaching facsimile so the exhibition could open while the fragile original stayed flat. The stitch counts distinguish the sheets, and the signed sleeve names Yun and locates F8. Pia’s F9 cannot account for the older four-hole page.
- **ExplanationAr** — ركب يون نسخة تعليمية ليقام المعرض فيما تبقى الطية الهشة مبسوطة. يميز عدد نقاط الخياطة الورقتين ويسمي الغلاف الموقع يون ويحدد مكان F8. لا تفسر ورقة بيا F9 وجود الصفحة القديمة ذات النقاط الأربع.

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

### SolutionEvidence · press-ticket

- **CaseSolutionId** — official
- **EvidenceId** — press-ticket
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · feature

- **CaseSolutionId** — official
- **EvidenceId** — feature
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · teaching-index

- **CaseSolutionId** — official
- **EvidenceId** — teaching-index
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
- **BodyEn** — Yun fitted a teaching facsimile so the exhibition could open while the fragile original stayed flat. The stitch counts distinguish the sheets, and the signed sleeve names Yun and locates F8. Pia’s F9 cannot account for the older four-hole page.
- **BodyAr** — ركب يون نسخة تعليمية ليقام المعرض فيما تبقى الطية الهشة مبسوطة. يميز عدد نقاط الخياطة الورقتين ويسمي الغلاف الموقع يون ويحدد مكان F8. لا تفسر ورقة بيا F9 وجود الصفحة القديمة ذات النقاط الأربع.

### EndingChapter · closure

- **Order** — 2
- **MediaId** — images/closure-note.jpg
- **TitleEn** — Afterwards
- **TitleAr** — ما بعد التحقيق
- **BodyEn** — The exhibit is labelled as a facsimile until the original is stabilised. The atlas and its teaching copy receive separate register numbers.
- **BodyAr** — يُذكر في العرض أنها نسخة بديلة حتى تثبيت الأصل. يُخصص رقم تسجيل للأطلس وآخر للنسخة التعليمية.
