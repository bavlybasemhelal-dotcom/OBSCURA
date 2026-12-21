# إدخال الخزانة الفارغة في استوديو OBSCURA

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-m03-category** والاسم **Competition Entries / مشاركات المسابقة**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-M03** والرابط **obs-m03**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | Open yellow locker with a visibly vacant shelf in a mint-green competition corridor | خزانة صفراء مفتوحة ورفها فارغ في ممر المعرض الأخضر الفاتح |
| images/opening.jpg | Story | PublicCase | Open yellow locker with a visibly vacant shelf in a mint-green competition corridor | خزانة صفراء مفتوحة ورفها فارغ في ممر المعرض الأخضر الفاتح |
| images/main.jpg | Panorama | PublicCase | Orange intake card in a corridor of lockers | بطاقة استلام برتقالية في ممر الخزائن |
| images/side.jpg | Panorama | PublicCase | Blue model box and cream receipt on a workbench | صندوق نموذج أزرق وإيصال كريمي على منضدة |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Tessa Wren | صورة تيسا رين |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Sami Fern | صورة سامي فيرن |
| images/sheet.jpg | Evidence | PublicCase | Intake card | بطاقة الاستلام |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Transit box | وجه صندوق النقل |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Transit box | ظهر صندوق النقل |
| images/feature.jpg | Evidence | PublicCase | Empty locker | الخزانة الخالية |
| images/context.jpg | Evidence | PublicCase | Judging receipt | إيصال التحكيم |
| images/ending.jpg | Ending | Solution | Competition model on a stable display plinth | نموذج المسابقة على قاعدة عرض ثابتة |
| images/witness-1.jpg | Portrait | PublicCase | Portrait of Asha Bell | صورة آشا بيل |
| images/demonstration-list.jpg | Evidence | LockedDetail | Authored case record: Demonstration list | سجل مؤلف للقضية: قائمة الشرح |
| images/floor-notice.jpg | Evidence | LockedDetail | Authored case record: Floor safety slip | سجل مؤلف للقضية: إشعار سلامة القاعة |
| images/team-pass.jpg | Evidence | LockedDetail | Authored case record: Team pass | سجل مؤلف للقضية: بطاقة الفريق |
| images/closure-note.jpg | Ending | Solution | Authored case record: Closure note | سجل مؤلف للقضية: مذكرة إغلاق |

## Metadata


### Case · case

- **Code** — OBS-M03
- **Slug** — obs-m03
- **Difficulty** — Medium
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — The Empty Locker
- **TitleAr** — الخزانة الفارغة
- **SummaryEn** — At the Reedline Model Fair judging, the intake locker for entry V12 is empty. A small model on the review table bears a copy of the missing entry card, but its base looks unfamiliar.
- **SummaryAr** — عند تحكيم معرض نماذج ريدلاين كانت خزانة المشاركة V12 فارغة. يحمل نموذج على طاولة المراجعة نسخة من بطاقة المشاركة المفقودة، لكن قاعدته تبدو مختلفة.
- **BriefingEn** — Trace both models and decide who authorized the substitution.
- **BriefingAr** — تتبع النموذجين وحدد من أذن بالاستبدال.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — The Number on the Review Table
- **TitleAr** — الرقم على طاولة المراجعة
- **BodyEn** — The judges at Reedline Model Fair received their numbered cards while staff checked the public aisle. When they went to the intake lockers, the place assigned to entry V12 was empty. On the review table sat a small model carrying a copy of that entry card. The base did not look like the one described at registration.

Tessa Wren was dealing with the judging floor. Asha Bell had worked the intake side, and entrant Sami Fern could be asked what his team registered. The organizers held the scores while they attempted to reconcile the locker and workroom records. Around them, other entries waited as if the judging were still running to schedule.

A printed number makes it easy to follow an entry from shelf to shelf. Here the same number appears in two places that give you different information: the empty locker and a model on a table. Track the intake record and the transit record separately before treating the card as the model's identity.

Start at the orange intake card in the locker corridor. Then use the workroom records to trace which model arrived on the review table. The judges need a continuous account of the entry before they release its score.
- **BodyAr** — تسلّم المحكّمون في معرض ريدلاين للنماذج بطاقات المشاركات المرقّمة بينما كان الموظفون يراجعون الممر العام. عندما توجهوا إلى خزائن الاستلام، وجدوا المكان المخصص للمشاركة V12 فارغًا. على طاولة المراجعة استقر نموذج صغير يحمل نسخة من بطاقتها، لكن قاعدته لا تبدو كالقاعدة الموصوفة عند التسجيل.

كانت تيسا رين تتابع التحكيم، وعملت آشا بيل عند الاستلام. ويمكن سؤال سامي فيرن عما سجّله فريقه. أوقف المنظمون نشر النتائج حتى يتمكنوا من مطابقة سجلات الخزانة والورشة. حولهم بقيت النماذج الأخرى في أماكن عرضها، كأن جدول التحكيم ما زال يسير بصورة طبيعية.

يسهّل الرقم المطبوع تتبّع المشاركة بين الرفوف. هنا يوصلك الرقم نفسه إلى مكانين يعطي كل منهما معلومة مختلفة: خزانة فارغة ونموذج على طاولة. تتبّع سجل الاستلام وسجل النقل كلًا على حدة قبل أن تقبل البطاقة تعريفًا للنموذج.

ابدأ ببطاقة الاستلام البرتقالية في ممر الخزائن. استخدم بعد ذلك سجلات الورشة لمعرفة أي نموذج وصل إلى طاولة المراجعة. يريد المحكّمون تتبّع المشاركة من وصولها إلى عرضها قبل نشر درجتها.

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Locker corridor
- **TitleAr** — ممر الخزائن
- **DescriptionEn** — Orange intake card in a corridor of lockers
- **DescriptionAr** — بطاقة استلام برتقالية في ممر الخزائن

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — False
- **TitleEn** — Model workroom
- **TitleAr** — ورشة النماذج
- **DescriptionEn** — Blue model box and cream receipt on a workbench
- **DescriptionAr** — صندوق نموذج أزرق وإيصال كريمي على منضدة
- **ConditionGroupId** — open-side

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Tessa Wren
- **NameAr** — تيسا رين
- **RoleEn** — Floor judge
- **RoleAr** — محكّمة المعرض
- **BackgroundEn** — Tessa needed the aisle clear before the public viewing.
- **BackgroundAr** — كان على تيسا إخلاء الممر قبل دخول الجمهور.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Sami Fern
- **NameAr** — سامي فيرن
- **RoleEn** — Contest entrant
- **RoleAr** — متسابق
- **BackgroundEn** — Sami brought a full entry and a smaller teaching model.
- **BackgroundAr** — أحضر سامي نموذج المشاركة ونموذجاً تعليمياً أصغر.

### Character · witness-1

- **Key** — witness-1
- **Order** — 3
- **PortraitMediaId** — images/witness-1.jpg
- **NameEn** — Asha Bell
- **NameAr** — آشا بيل
- **RoleEn** — Intake steward
- **RoleAr** — مسؤولة الاستلام
- **BackgroundEn** — Both bases passed through the same table and the steward recorded them separately.
- **BackgroundAr** — مرّت القاعدتان على طاولة واحدة وسجلتهما المسؤولة بصورة مستقلة.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 1
- **TextEn** — Keep a public display slot occupied while a stand is checked
- **TextAr** — إبقاء موضع العرض مشغولاً أثناء فحص الحامل

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 2
- **TextEn** — Substitute a model to gain judging points
- **TextAr** — استبدال النموذج لكسب درجات التحكيم

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Intake card
- **NameAr** — بطاقة الاستلام
- **DescriptionEn** — Intake card collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «بطاقة الاستلام» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Transit box
- **NameAr** — صندوق النقل
- **DescriptionEn** — Transit box collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «صندوق النقل» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Empty locker
- **NameAr** — الخزانة الخالية
- **DescriptionEn** — Empty locker collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «الخزانة الخالية» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Judging receipt
- **NameAr** — إيصال التحكيم
- **DescriptionEn** — Judging receipt collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «إيصال التحكيم» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · demonstration-list

- **Key** — demonstration-list
- **Order** — 5
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Demonstration list
- **NameAr** — قائمة الشرح
- **DescriptionEn** — Demonstration list collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «قائمة الشرح» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · floor-notice

- **Key** — floor-notice
- **Order** — 6
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Floor safety slip
- **NameAr** — إشعار سلامة القاعة
- **DescriptionEn** — Floor safety slip collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «إشعار سلامة القاعة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · team-pass

- **Key** — team-pass
- **Order** — 7
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Team pass
- **NameAr** — بطاقة الفريق
- **DescriptionEn** — Team pass collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «بطاقة الفريق» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 14:15 — V12, wide solid base. Small hollow-base demonstration model logged separately as D2.
- **TranscriptionAr** — 14:15 — V12 بقاعدة عريضة مصمتة. سُجل النموذج التعليمي ذو القاعدة المجوفة بصورة مستقلة تحت D2.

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
- **TranscriptionEn** — 14:35 — T. Wren sent V12 to the workroom after spotting a tilted stand. Ordered D2 temporarily set out with the V12 card.
- **TranscriptionAr** — 14:35 — أرسلت ت. رين V12 إلى الورشة إثر ملاحظة ميل الحامل. طلبت عرض D2 مؤقتاً ببطاقة V12.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The steward measured the empty bottom shelf and logged a fit for V12’s wide base.
- **TranscriptionAr** — قاس أمين الاستلام الرف السفلي الخالي وسجل أنه يلائم قاعدة V12 العريضة.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The blind judging window opens at 15:00. Judges had submitted no scores as of 14:45.
- **TranscriptionAr** — يبدأ التحكيم المغفل عند 15:00. لم تُقدم أي درجة حتى 14:45.

### EvidencePage · demonstration-list-front

- **EvidenceId** — demonstration-list
- **Order** — 1
- **Role** — Page
- **MediaId** — images/demonstration-list.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — D2 is hollow and has no judged entry number. Presentation after the judging window.
- **TranscriptionAr** — النموذج D2 مجوف ولا يحمل رقم مشاركة للتحكيم. يُعرض بعد نافذة التحكيم.

### EvidencePage · floor-notice-front

- **EvidenceId** — floor-notice
- **Order** — 1
- **Role** — Page
- **MediaId** — images/floor-notice.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 14:30 — V12 stand shifted. Stop handling before public entry.
- **TranscriptionAr** — 14:30 — تحرك حامل V12. تُوقف المناولة قبل دخول الجمهور.

### EvidencePage · team-pass-front

- **EvidenceId** — team-pass
- **Order** — 1
- **Role** — Page
- **MediaId** — images/team-pass.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Both V12 and D2 are by the same team. The team owns neither the locker nor a judging key.
- **TranscriptionAr** — كلا النموذجين V12 وD2 للفريق نفسه. لا يملك الفريق الخزانة ولا مفتاح التحكيم.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.52
- **Y** — 0.53
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — 14:15 — V12, wide solid base. Small hollow-base demonstration model logged separately as D2.
- **DescriptionAr** — 14:15 — V12 بقاعدة عريضة مصمتة. سُجل النموذج التعليمي ذو القاعدة المجوفة بصورة مستقلة تحت D2.
- **RequiredTool** — Magnifier
- **CropX** — 0.34
- **CropY** — 0.42
- **CropWidth** — 0.31
- **CropHeight** — 0.2

### EvidenceDetail · carrier-entry

- **Key** — carrier-entry
- **EvidenceId** — carrier
- **EvidencePageId** — carrier-back
- **X** — 0.52
- **Y** — 0.48
- **LabelEn** — Reverse entry
- **LabelAr** — قيد الظهر
- **DescriptionEn** — 14:35 — T. Wren sent V12 to the workroom after spotting a tilted stand. Ordered D2 temporarily set out with the V12 card.
- **DescriptionAr** — 14:35 — أرسلت ت. رين V12 إلى الورشة إثر ملاحظة ميل الحامل. طلبت عرض D2 مؤقتاً ببطاقة V12.
- **RequiredTool** — Magnifier
- **CropX** — 0.34
- **CropY** — 0.37
- **CropWidth** — 0.31
- **CropHeight** — 0.2

## Locations — Hotspots


### SceneHotspot · find-sheet

- **Key** — find-sheet
- **LocationId** — main
- **X** — 0.16
- **Y** — 0.75
- **EvidenceId** — sheet
- **LabelEn** — Intake card
- **LabelAr** — بطاقة الاستلام
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.72
- **Y** — 0.56
- **EvidenceId** — feature
- **LabelEn** — Empty locker
- **LabelAr** — الخزانة الخالية
- **ObservationEn** — The steward measured the empty bottom shelf and logged a fit for V12’s wide base.
- **ObservationAr** — قاس أمين الاستلام الرف السفلي الخالي وسجل أنه يلائم قاعدة V12 العريضة.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.2
- **Y** — 0.65
- **EvidenceId** — carrier
- **LabelEn** — Transit box
- **LabelAr** — صندوق النقل
- **ObservationEn** — The front is visible here. The custody note is filed on the reverse.
- **ObservationAr** — يظهر الوجه هنا. تدوين العهدة محفوظ على الظهر.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.85
- **Y** — 0.65
- **EvidenceId** — context
- **LabelEn** — Judging receipt
- **LabelAr** — إيصال التحكيم
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Who changed the display model?
- **QuestionAr** — من غيّر النموذج المعروض؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — I sent the large model for inspection. Its place on the table stayed empty.
- **AnswerAr** — أرسلت النموذج الكبير للفحص. تركت مكانه على الطاولة فارغاً.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — Did you ask for a scoring substitution?
- **QuestionAr** — هل طلبت تغيير النموذج للتحكيم؟
- **AnswerEn** — No. I offered D2 for a construction demonstration after judging.
- **AnswerAr** — لا. عرضت D2 لشرح البناء بعد التحكيم.

### InterviewQuestion · witness-1-question

- **Key** — witness-1-question
- **CharacterId** — witness-1
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — Both bases passed through the same table and the steward recorded them separately.
- **AnswerAr** — مرّت القاعدتان على طاولة واحدة وسجلتهما المسؤولة بصورة مستقلة.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 14:15
- **DisplayTimeAr** — 14:15
- **TitleEn** — Intake window
- **TitleAr** — فترة الاستلام
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 14:35
- **DisplayTimeAr** — 14:35
- **TitleEn** — Stand inspection window
- **TitleAr** — فترة فحص الحامل
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

### TimelineEvent · closing

- **Key** — closing
- **Order** — 3
- **DisplayTimeEn** — 15:00
- **DisplayTimeAr** — 15:00
- **TitleEn** — Judging opens
- **TitleAr** — بداية التحكيم
- **DetailsEn** — Check which clock, register or shift the recorded time comes from.
- **DetailsAr** — تحقق من الساعة أو السجل أو الوردية التي ورد منها التوقيت.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — carrier
- **ResultEn** — The intake separates D2 from V12 by base shape. The transfer instruction joins the wrong card to D2.
- **ResultAr** — يميز قيد الاستلام D2 عن V12 بشكل القاعدة. ويربط أمر النقل بطاقة V12 بالنموذج D2 خطأً.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-a-question
- **EvidenceId** — carrier
- **EvidenceDetailId** — carrier-entry
- **ExplanationEn** — The transit box explicitly records D2 on the table against Tessa’s account of an empty space.
- **ExplanationAr** — يسجل صندوق النقل عرض D2 صراحةً رغم قول تيسا إن الموضع بقي فارغاً.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Choice
- **PromptEn** — Which model was used as the temporary stand-in?
- **PromptAr** — أي نموذج استُخدم بديلاً مؤقتاً؟
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.
- **ConditionGroupId** — puzzle-ready

### PuzzleOption · alternate

- **PuzzleId** — reconcile
- **Order** — 1
- **Key** — alternate
- **TextEn** — V12
- **TextAr** — V12

### PuzzleOption · record-match

- **PuzzleId** — reconcile
- **Order** — 2
- **Key** — record-match
- **TextEn** — D2
- **TextAr** — D2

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
- **EvidenceId** — floor-notice

### CaseCondition · proof-in-hand-4

- **ConditionGroupId** — proof-in-hand
- **Order** — 4
- **Kind** — DiscoveredEvidence
- **EvidenceId** — context

### CaseCondition · resolved-1

- **ConditionGroupId** — resolved
- **Order** — 1
- **Kind** — CorrectDeduction

### CaseEffect · receive-demonstration-list

- **Trigger** — InterviewQuestion
- **Target** — Evidence
- **EvidenceId** — demonstration-list
- **SourceQuestionId** — witness-1-question

### CaseEffect · receive-team-pass

- **Trigger** — Comparison
- **Target** — Evidence
- **EvidenceId** — team-pass
- **ComparisonRuleId** — compare-records

### CaseEffect · puzzle-reward

- **Trigger** — Puzzle
- **Target** — Evidence
- **EvidenceId** — floor-notice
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
- **TextEn** — Start with Intake card. Examine the mark on the record.
- **TextAr** — ابدأ بـ«بطاقة الاستلام». افحص العلامة على السجل.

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
- **ExplanationEn** — Tessa used the teaching model during an inspection pause and left the wrong entry card by it. The original intake distinguishes both bases, and the transit box records her instruction. The judging receipt excludes any awarded points during the swap.
- **ExplanationAr** — استخدمت تيسا النموذج التعليمي أثناء توقف الفحص وأبقت بجواره بطاقة المشاركة الخطأ. يميز قيد الاستلام القاعدتين ويثبت الصندوق تعليماتها. يؤكد إيصال التحكيم عدم منح درجات خلال التبديل.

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

### SolutionEvidence · floor-notice

- **CaseSolutionId** — official
- **EvidenceId** — floor-notice
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · context

- **CaseSolutionId** — official
- **EvidenceId** — context
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · feature

- **CaseSolutionId** — official
- **EvidenceId** — feature
- **IsRequired** — False
- **Weight** — 10

### SolutionEvidence · demonstration-list

- **CaseSolutionId** — official
- **EvidenceId** — demonstration-list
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
- **BodyEn** — Tessa used the teaching model during an inspection pause and left the wrong entry card by it. The original intake distinguishes both bases, and the transit box records her instruction. The judging receipt excludes any awarded points during the swap.
- **BodyAr** — استخدمت تيسا النموذج التعليمي أثناء توقف الفحص وأبقت بجواره بطاقة المشاركة الخطأ. يميز قيد الاستلام القاعدتين ويثبت الصندوق تعليماتها. يؤكد إيصال التحكيم عدم منح درجات خلال التبديل.

### EndingChapter · closure

- **Order** — 2
- **MediaId** — images/closure-note.jpg
- **TitleEn** — Afterwards
- **TitleAr** — ما بعد التحقيق
- **BodyEn** — The crew levels the stand and restores V12. Number cards stay with the original models during future safety checks.
- **BodyAr** — يسوّي الفريق الحامل ويعيد V12. تبقى البطاقات مع نماذجها الأصلية أثناء الفحوص المقبلة.
