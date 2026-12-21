# إدخال المزاد الصامت في استوديو OBSCURA

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-m04-category** والاسم **Provenance Review / مراجعة الملكية**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-M04** والرابط **obs-m04**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | A porcelain vessel under a warm spotlight in a dark plum auction room | إناء خزفي تحت ضوء دافئ في قاعة مزاد داكنة بلون برقوقي |
| images/opening.jpg | Story | PublicCase | A porcelain vessel under a warm spotlight in a dark plum auction room | إناء خزفي تحت ضوء دافئ في قاعة مزاد داكنة بلون برقوقي |
| images/main.jpg | Panorama | PublicCase | A cream card at the edge of the auction floor, vessel in a spotlight | بطاقة كريمية على طرف الصالة وإناء تحت بقعة ضوئية |
| images/side.jpg | Panorama | PublicCase | A red packet and green slip in the records office | حافظة حمراء وقسيمة خضراء في مكتب السجلات |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Miro Alder | صورة ميرو ألدر |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Etta Bram | صورة إيتا برام |
| images/sheet.jpg | Evidence | PublicCase | Provenance card | بطاقة المصدر |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Catalogue change packet | وجه حافظة تعديل الكتالوج |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Catalogue change packet | ظهر حافظة تعديل الكتالوج |
| images/feature.jpg | Evidence | PublicCase | Display vessel | إناء العرض |
| images/context.jpg | Evidence | PublicCase | Consignment slip | قسيمة الإيداع |
| images/ending.jpg | Ending | Solution | The porcelain vessel returned to its store | الإناء الخزفي وقد أُعيد إلى المخزن |
| images/witness-1.jpg | Portrait | PublicCase | Portrait of Marek Cove | صورة ماريك كوف |
| images/minimum-notice.jpg | Evidence | LockedDetail | Authored case record: Minimum lot policy | سجل مؤلف للقضية: سياسة الحد الأدنى |
| images/changes-index.jpg | Evidence | LockedDetail | Authored case record: Catalogue amendment index | سجل مؤلف للقضية: فهرس تعديلات الكتالوج |
| images/bid-time.jpg | Evidence | LockedDetail | Authored case record: Bid closing notice | سجل مؤلف للقضية: موعد إغلاق العروض |
| images/closure-note.jpg | Ending | Solution | Authored case record: Closure note | سجل مؤلف للقضية: مذكرة إغلاق |

## Metadata


### Case · case

- **Code** — OBS-M04
- **Slug** — obs-m04
- **Difficulty** — Medium
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — The Silent Auction
- **TitleAr** — المزاد الصامت
- **SummaryEn** — The candlelit Crescent Bay auction is about to close its written bids. A lender calls to ask why a vessel on temporary loan appears in the sale catalogue.
- **SummaryAr** — يوشك مزاد خليج الهلال على إغلاق باب العروض المكتوبة على ضوء الشموع. يتصل معير ليستفسر عن إدراج إناء معار مؤقتاً في كتالوج البيع.
- **BriefingEn** — Identify the inventory designation and determine who changed the catalogue’s ownership claim.
- **BriefingAr** — حدد صفة القطعة في السجل ومن غيّر صفة ملكيتها في الكتالوج.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — Before the Envelopes Open
- **TitleAr** — قبل فتح المظاريف
- **BodyEn** — The last written bids at Crescent Bay were already in the desk box. Under a narrow light, the porcelain vessel on display looked like any of the auction lots. Soon the committee would open the envelopes. Then the lender called to ask why a vessel on temporary loan appeared in the sale catalogue.

Miro Alder had been running the auction floor, and Etta Bram handled consignment records. Marek Cove spoke for the lender. The committee called for the records from the auction and consignment desks before anyone opened the bids. The vessel remained visible across the room while the office tried to explain its listing.

The card at the edge of the floor has a place beside the display. The consignment slip has a different route through the office. Bring the documents together so you can follow how the vessel was assigned a label, how it came to be listed, and what evidence supports each step.

Begin at the display and its cream provenance card. Follow the paperwork into the records office and compare what each desk was responsible for. The audience is waiting to hear which envelopes can be opened and the lender is waiting to hear who had authority to offer the vessel.
- **BodyAr** — دخلت آخر عروض الأسعار المكتوبة في صندوق مكتب مزاد خليج الهلال. وتحت دائرة ضوء ضيقة بدا الإناء الخزفي المعروض كأي قطعة أخرى في المزاد. كانت اللجنة على وشك فتح المظاريف حين اتصل المُعير ليسأل لماذا ظهر إناء الإعارة المؤقتة في كتالوج البيع.

كان ميرو ألدر يدير القاعة وتتولى إيتا برام سجلات الإيداع، ويتحدث ماريك كوف باسم المُعير. طلبت اللجنة أوراق مكتب المزاد ومكتب الإيداع قبل فتح أي عرض. بقي الإناء ظاهرًا في الطرف المقابل من القاعة بينما حاول المكتب تفسير إدراجه.

لبطاقة العرض مكان إلى جوار الإناء داخل القاعة، ولقيد الإيداع مسار آخر بين موظفي المكتب. اجمع الورقتين وتتبّع كيف حصل الإناء على وصفه، وكيف ظهر في قائمة البيع، وما الذي يسند كل خطوة.

ابدأ عند الإناء وبطاقة المصدر الكريمية. اتبع المعاملة إلى مكتب السجلات وقارن مسؤوليات كل مكتب. الجمهور ينتظر معرفة أي المظاريف يمكن فتحه، والمُعير ينتظر معرفة من كان يملك سلطة عرض الإناء أصلًا.

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Auction saloon
- **TitleAr** — صالة المزاد
- **DescriptionEn** — A cream card at the edge of the auction floor, vessel in a spotlight
- **DescriptionAr** — بطاقة كريمية على طرف الصالة وإناء تحت بقعة ضوئية

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — False
- **TitleEn** — Consignment office
- **TitleAr** — مكتب الإيداع
- **DescriptionEn** — A red packet and green slip in the records office
- **DescriptionAr** — حافظة حمراء وقسيمة خضراء في مكتب السجلات
- **ConditionGroupId** — open-side

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Miro Alder
- **NameAr** — ميرو ألدر
- **RoleEn** — Auctioneer
- **RoleAr** — منادي المزاد
- **BackgroundEn** — Miro’s guarantee depends on the number of lots offered.
- **BackgroundAr** — يرتبط ضمان ميرو بعدد القطع المعروضة.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Etta Bram
- **NameAr** — إيتا برام
- **RoleEn** — Consignment clerk
- **RoleAr** — موظفة الإيداع
- **BackgroundEn** — Etta controls the signed consignment forms and temporary loans.
- **BackgroundAr** — تتولى إيتا نماذج الإيداع الموقعة والإعارات المؤقتة.

### Character · witness-1

- **Key** — witness-1
- **Order** — 3
- **PortraitMediaId** — images/witness-1.jpg
- **NameEn** — Marek Cove
- **NameAr** — ماريك كوف
- **RoleEn** — Lender representative
- **RoleAr** — ممثل المعير
- **BackgroundEn** — The representative identifies the vessel by its distinctive lip in the reference photograph.
- **BackgroundAr** — يتعرف ممثل المعير على الإناء من حافته المميزة في الصورة المرجعية.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 2
- **TextEn** — Preserve the auction’s minimum lot count
- **TextAr** — الحفاظ على الحد الأدنى لعدد قطع المزاد

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 1
- **TextEn** — Hide a mix-up between two similar vessels
- **TextAr** — إخفاء خلط بين إناءين متشابهين

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Provenance card
- **NameAr** — بطاقة المصدر
- **DescriptionEn** — Provenance card collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «بطاقة المصدر» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Catalogue change packet
- **NameAr** — حافظة تعديل الكتالوج
- **DescriptionEn** — Catalogue change packet collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «حافظة تعديل الكتالوج» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Display vessel
- **NameAr** — إناء العرض
- **DescriptionEn** — Display vessel collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «إناء العرض» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Consignment slip
- **NameAr** — قسيمة الإيداع
- **DescriptionEn** — Consignment slip collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «قسيمة الإيداع» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · minimum-notice

- **Key** — minimum-notice
- **Order** — 5
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Minimum lot policy
- **NameAr** — سياسة الحد الأدنى
- **DescriptionEn** — Minimum lot policy collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «سياسة الحد الأدنى» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · changes-index

- **Key** — changes-index
- **Order** — 6
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Catalogue amendment index
- **NameAr** — فهرس تعديلات الكتالوج
- **DescriptionEn** — Catalogue amendment index collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «فهرس تعديلات الكتالوج» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · bid-time

- **Key** — bid-time
- **Order** — 7
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Bid closing notice
- **NameAr** — موعد إغلاق العروض
- **DescriptionEn** — Bid closing notice collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «موعد إغلاق العروض» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Lot A17 is cross-referenced to inventory L-17. L means display loan under this consignment system.
- **TranscriptionAr** — تحيل بطاقة القطعة A17 إلى القيد L-17. يعني الحرف L إعارة للعرض في هذا النظام.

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
- **TranscriptionEn** — 19:05 — M. Alder changed A17 from Display to Sale. Reason entered: retain minimum lot count.
- **TranscriptionAr** — 19:05 — غيّر م. ألدر صفة A17 من عرض إلى بيع. السبب المدون هو الحفاظ على الحد الأدنى للقطع.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The photographed vessel has a flour-blue lip matching the temporary loan reference photo.
- **TranscriptionAr** — للإناء حافة زرقاء فاتحة تطابق صورة الإعارة المؤقتة.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 18:30 — E. Bram approved a photograph and display only. Sale checkbox left empty as required by lender.
- **TranscriptionAr** — 18:30 — أجازت إ. برام التصوير والعرض وحدهما. تُرك مربع البيع فارغاً بناءً على شرط المعير.

### EvidencePage · minimum-notice-front

- **EvidenceId** — minimum-notice
- **Order** — 1
- **Role** — Page
- **MediaId** — images/minimum-notice.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The auction guarantees its sponsor six sale lots. Display-only entries are excluded from the count.
- **TranscriptionAr** — يضمن المزاد للراعي ست قطع للبيع. تُستبعد قطع العرض وحده من العدد.

### EvidencePage · changes-index-front

- **EvidenceId** — changes-index
- **Order** — 1
- **Role** — Page
- **MediaId** — images/changes-index.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — A17 moved to sale column as lot six at 19:05. No signature under lender authorization.
- **TranscriptionAr** — نُقلت A17 إلى عمود البيع بوصفها القطعة السادسة عند 19:05. لا توقيع تحت إذن المعير.

### EvidencePage · bid-time-front

- **EvidenceId** — bid-time
- **Order** — 1
- **Role** — Page
- **MediaId** — images/bid-time.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Bid envelopes stay sealed until 19:30 and a desk audit has been completed.
- **TranscriptionAr** — تبقى ظروف العروض مختومة إلى 19:30 واكتمال تدقيق المكتب.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.53
- **Y** — 0.54
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — Lot A17 is cross-referenced to inventory L-17. L means display loan under this consignment system.
- **DescriptionAr** — تحيل بطاقة القطعة A17 إلى القيد L-17. يعني الحرف L إعارة للعرض في هذا النظام.
- **RequiredTool** — Magnifier
- **CropX** — 0.35
- **CropY** — 0.43
- **CropWidth** — 0.31
- **CropHeight** — 0.2

### EvidenceDetail · carrier-entry

- **Key** — carrier-entry
- **EvidenceId** — carrier
- **EvidencePageId** — carrier-back
- **X** — 0.5
- **Y** — 0.5
- **LabelEn** — Reverse entry
- **LabelAr** — قيد الظهر
- **DescriptionEn** — 19:05 — M. Alder changed A17 from Display to Sale. Reason entered: retain minimum lot count.
- **DescriptionAr** — 19:05 — غيّر م. ألدر صفة A17 من عرض إلى بيع. السبب المدون هو الحفاظ على الحد الأدنى للقطع.
- **RequiredTool** — Magnifier
- **CropX** — 0.32
- **CropY** — 0.39
- **CropWidth** — 0.31
- **CropHeight** — 0.2

## Locations — Hotspots


### SceneHotspot · find-sheet

- **Key** — find-sheet
- **LocationId** — main
- **X** — 0.25
- **Y** — 0.75
- **EvidenceId** — sheet
- **LabelEn** — Provenance card
- **LabelAr** — بطاقة المصدر
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.89
- **Y** — 0.27
- **EvidenceId** — feature
- **LabelEn** — Display vessel
- **LabelAr** — إناء العرض
- **ObservationEn** — The photographed vessel has a flour-blue lip matching the temporary loan reference photo.
- **ObservationAr** — للإناء حافة زرقاء فاتحة تطابق صورة الإعارة المؤقتة.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.24
- **Y** — 0.69
- **EvidenceId** — carrier
- **LabelEn** — Catalogue change packet
- **LabelAr** — حافظة تعديل الكتالوج
- **ObservationEn** — The front is visible here. The custody note is filed on the reverse.
- **ObservationAr** — يظهر الوجه هنا. تدوين العهدة محفوظ على الظهر.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.73
- **Y** — 0.71
- **EvidenceId** — context
- **LabelEn** — Consignment slip
- **LabelAr** — قسيمة الإيداع
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Did you change the A17 listing?
- **QuestionAr** — هل عدلت قيد A17؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — I changed its display order. The Sale label came from the consignment office.
- **AnswerAr** — عدلت ترتيبه فقط. جاء وصف البيع من مكتب الإيداع.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — What did the lender authorize?
- **QuestionAr** — بماذا أذن المعير؟
- **AnswerEn** — Display and a catalogue photograph. We never discussed sale.
- **AnswerAr** — العرض وصورة للكتالوج. لم نناقش البيع قط.

### InterviewQuestion · witness-1-question

- **Key** — witness-1-question
- **CharacterId** — witness-1
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The representative identifies the vessel by its distinctive lip in the reference photograph.
- **AnswerAr** — يتعرف ممثل المعير على الإناء من حافته المميزة في الصورة المرجعية.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 18:30
- **DisplayTimeAr** — 18:30
- **TitleEn** — Consignment check
- **TitleAr** — فحص الإيداع
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 19:05
- **DisplayTimeAr** — 19:05
- **TitleEn** — Catalogue update
- **TitleAr** — تحديث الكتالوج
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

### TimelineEvent · closing

- **Key** — closing
- **Order** — 3
- **DisplayTimeEn** — 19:30
- **DisplayTimeAr** — 19:30
- **TitleEn** — Bid closing
- **TitleAr** — إغلاق العروض
- **DetailsEn** — Check which clock, register or shift the recorded time comes from.
- **DetailsAr** — تحقق من الساعة أو السجل أو الوردية التي ورد منها التوقيت.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — context
- **ResultEn** — The provenance code and the signed slip agree that permission covered display only.
- **ResultAr** — يتفق رمز المصدر والقسيمة الموقعة على أن الإذن اقتصر على العرض.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-a-question
- **EvidenceId** — carrier
- **EvidenceDetailId** — carrier-entry
- **ExplanationEn** — The packet identifies who actually changed the sale designation at 19:05.
- **ExplanationAr** — تحدد الحافظة من بدّل صفة البيع فعلياً عند 19:05.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Choice
- **PromptEn** — What does inventory prefix L mean here?
- **PromptAr** — ماذا تعني بادئة الجرد L هنا؟
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.
- **ConditionGroupId** — puzzle-ready

### PuzzleOption · alternate

- **PuzzleId** — reconcile
- **Order** — 1
- **Key** — alternate
- **TextEn** — Sale lot
- **TextAr** — قطعة للبيع

### PuzzleOption · record-match

- **PuzzleId** — reconcile
- **Order** — 2
- **Key** — record-match
- **TextEn** — Display loan
- **TextAr** — إعارة للعرض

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
- **EvidenceId** — changes-index

### CaseCondition · proof-in-hand-4

- **ConditionGroupId** — proof-in-hand
- **Order** — 4
- **Kind** — DiscoveredEvidence
- **EvidenceId** — context

### CaseCondition · resolved-1

- **ConditionGroupId** — resolved
- **Order** — 1
- **Kind** — CorrectDeduction

### CaseEffect · receive-minimum-notice

- **Trigger** — InterviewQuestion
- **Target** — Evidence
- **EvidenceId** — minimum-notice
- **SourceQuestionId** — witness-1-question

### CaseEffect · receive-bid-time

- **Trigger** — Comparison
- **Target** — Evidence
- **EvidenceId** — bid-time
- **ComparisonRuleId** — compare-records

### CaseEffect · puzzle-reward

- **Trigger** — Puzzle
- **Target** — Evidence
- **EvidenceId** — changes-index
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
- **TextEn** — Start with Provenance card. Examine the mark on the record.
- **TextAr** — ابدأ بـ«بطاقة المصدر». افحص العلامة على السجل.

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
- **ExplanationEn** — Miro changed the listing to preserve the lot count. The change packet gives his reason, and the provenance card attaches the photographed vessel to a display-only loan. Etta’s signed slip confirms the limit.
- **ExplanationAr** — غيّر ميرو القيد للحفاظ على عدد القطع. تبين الحافظة سببه، وتربط بطاقة المصدر الإناء المصوّر بإعارة للعرض فقط. تؤكد قسيمة إيتا الموقعة حدود الإذن.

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

### SolutionEvidence · changes-index

- **CaseSolutionId** — official
- **EvidenceId** — changes-index
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · context

- **CaseSolutionId** — official
- **EvidenceId** — context
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · minimum-notice

- **CaseSolutionId** — official
- **EvidenceId** — minimum-notice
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
- **BodyEn** — Miro changed the listing to preserve the lot count. The change packet gives his reason, and the provenance card attaches the photographed vessel to a display-only loan. Etta’s signed slip confirms the limit.
- **BodyAr** — غيّر ميرو القيد للحفاظ على عدد القطع. تبين الحافظة سببه، وتربط بطاقة المصدر الإناء المصوّر بإعارة للعرض فقط. تؤكد قسيمة إيتا الموقعة حدود الإذن.

### EndingChapter · closure

- **Order** — 2
- **MediaId** — images/closure-note.jpg
- **TitleEn** — Afterwards
- **TitleAr** — ما بعد التحقيق
- **BodyEn** — Bids for A17 are cancelled before the envelopes open. The vessel returns to storage for the lender.
- **BodyAr** — تُلغى عروض A17 قبل فتح الظروف. يعود الإناء إلى المخزن تمهيداً لتسليمه إلى معيره.
