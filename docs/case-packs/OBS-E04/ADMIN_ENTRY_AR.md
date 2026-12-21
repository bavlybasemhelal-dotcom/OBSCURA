# إدخال الختم المكسور في استوديو OBSCURA

## عرض مباشر مختصر

يستخدم العرض المختصر المشهد الأول ودليلين، وتكمل الجداول أدناه النسخة الكاملة. حضّر مجلد الصور وهذا الملف بجانب الاستوديو.

1. أنشئ التصنيف والمسودة كما هو موضح في الخطوتين التاليتين.
2. ارفع **cover.jpg، opening.jpg، main.jpg، staff-a.jpg، staff-b.jpg، sheet.jpg، feature.jpg، ending.jpg** من المجلد images حسب الجدول.
3. عيّن الغلاف في Metadata ثم احفظ فصل Arrival في Story والمشهد main في Locations. أضف الشخصيتين والدافعين كما في Characters.
4. أضف sheet وfeature وصفحتيهما. افتح المكان main واضبط find-sheet عند **0.40, 0.80** وfind-feature عند **0.76, 0.45** مع ربط الدليل المناظر.
5. احفظ نفس Solution وEvaluation وEndingChapter. في عناصر الإثبات اجعل sheet وfeature إلزاميين بوزن **10** لكل منهما. يحمل قيد الفحص الموقّع سبب الفتح وتثبت صورة الشق حالة الختم.
6. تحقق وانشر. بحساب User افتح /Cases/obs-e04/Scenes/main واجمع الدليلين. جرّب ريما أولاً مع الدافع الصحيح ثم اختر **نبيل أسبن** و**فحص المحتويات بعد إنذار الرطوبة** وحدد **استمارة الفحص الموقعة** و**الختم المكسور على الصندوق**. عند عدم طلب تلميح المتوقع 60 ثم 100.

## الحزمة الكاملة وحقول النسخ

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-e04-category** والاسم **Exhibition Handling / مناولة المعروضات**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-E04** والرابط **obs-e04**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | Closed blue exhibition crate with a torn ochre seal on the lid | صندوق عرض أزرق مغلق وعلى خط غطائه ختم مغرة ممزق |
| images/opening.jpg | Story | PublicCase | Closed blue exhibition crate with a torn ochre seal on the lid | صندوق عرض أزرق مغلق وعلى خط غطائه ختم مغرة ممزق |
| images/main.jpg | Panorama | PublicCase | Signed sheet and blue crate with a split yellow seal | ورقة موقعة وصندوق أزرق بختم أصفر مشقوق |
| images/side.jpg | Panorama | PublicCase | Red seal fragment next to a green inventory sheet | شظية ختم حمراء إلى جانب ورقة جرد خضراء |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Rima Rowan | صورة ريما روان |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Nabil Aspen | صورة نبيل أسبن |
| images/sheet.jpg | Evidence | PublicCase | Signed inspection sheet | استمارة الفحص الموقعة |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Seal fragment | وجه شظية الختم |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Seal fragment | ظهر شظية الختم |
| images/feature.jpg | Evidence | PublicCase | Broken seal on crate | الختم المكسور على الصندوق |
| images/context.jpg | Evidence | PublicCase | Morning inventory | جرد الصباح |
| images/ending.jpg | Ending | Solution | The crate with a replacement blue seal | الصندوق بختم بديل أزرق |

## Metadata


### Case · case

- **Code** — OBS-E04
- **Slug** — obs-e04
- **Difficulty** — Easy
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — The Broken Seal
- **TitleAr** — الختم المكسور
- **SummaryEn** — The Blue Bay exhibition crate has a broken seal. The inventory still reads intact. The object stays in place until the office explains the discrepancy.
- **SummaryAr** — ختم صندوق معرض الخليج الأزرق مكسور، فيما يصفه الجرد بالسليم. يبقى الصندوق في مكانه حتى يوضح المكتب سبب التعارض.
- **BriefingEn** — Check who opened the crate and whether the object was removed.
- **BriefingAr** — تحقق ممن فتح الصندوق وما إذا كانت القطعة قد أُخرجت.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — The Morning Count
- **TitleAr** — جرد الصباح
- **BodyEn** — The Blue Bay exhibition crate was waiting on the inspection table when the shift changed. Morning inventory had been signed. By the time the new staff stood over the lid, there was a split in the yellow paper seal where it crossed the seam. The inventory still described the crate as intact.

The office stopped the transfer and left the crate where it stood. Rima Rowan could account for the inventory desk, and Nabil Aspen had been working with the conservation team. They were available to explain their work. Start with what the signed papers establish about the count and what you can see on the outside of the crate.

From the exhibition office you can reach an inspection alcove. Work was handled at both surfaces, so record which paper you examine at each one. A split wax or paper surface may show that something happened to a seal. The contents of a closed crate are a separate question, and a careful investigator avoids guessing at them.

Examine the inspection sheet and the paper at the lid seam. Then follow the work through the two rooms. The office needs to decide whether the object moved before it can resume the transfer.
- **BodyAr** — كان صندوق عرض بلو باي ينتظر على طاولة الفحص حين تبدّلت الوردية. وُقّع جرد الصباح بالفعل. عندما وقف الموظفون الجدد فوق الغطاء لاحظوا شقًا في ورق الختم الأصفر عند خط التقاء الغطاء بالصندوق. بقي وصف الصندوق في الجرد على أنه سليم.

أوقف المكتب النقل وترك الصندوق في موضعه. تستطيع ريما روان الإدلاء بما تعرفه من مكتب الجرد، وكان نبيل أسبن يعمل مع فريق الحفظ. الاثنان متاحان لتوضيح عملهما. ابدأ بما تثبته الأوراق الموقعة عن الجرد، وبما تراه على السطح الخارجي للصندوق.

من مكتب العرض تستطيع الوصول إلى ركن الفحص. جرى العمل على الطاولتين، فاحفظ مكان كل ورقة تصل إليها. الشق في مادة الختم علامة على أن شيئًا وقع للختم نفسه. معرفة حال محتويات صندوق مغلق تحتاج إلى قرينة أخرى.

افحص استمارة الفحص والورق الممتد على خط الغطاء. بعد ذلك تتبّع ما تم في الغرفتين. يحتاج المكتب إلى معرفة ما إذا كانت القطعة قد تحرّكت قبل أن يسمح باستئناف النقل.

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Exhibition office
- **TitleAr** — مكتب المعرض
- **DescriptionEn** — Signed sheet and blue crate with a split yellow seal
- **DescriptionAr** — ورقة موقعة وصندوق أزرق بختم أصفر مشقوق

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — True
- **TitleEn** — Inspection alcove
- **TitleAr** — ركن الفحص
- **DescriptionEn** — Red seal fragment next to a green inventory sheet
- **DescriptionAr** — شظية ختم حمراء إلى جانب ورقة جرد خضراء

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Rima Rowan
- **NameAr** — ريما روان
- **RoleEn** — Inventory clerk
- **RoleAr** — كاتبة الجرد
- **BackgroundEn** — Rima completed the morning inventory.
- **BackgroundAr** — أعدّت ريما جرد الصباح.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Nabil Aspen
- **NameAr** — نبيل أسبن
- **RoleEn** — Conservator
- **RoleAr** — مرمم المعروضات
- **BackgroundEn** — Nabil is on call for changes to crate humidity.
- **BackgroundAr** — نبيل مسؤول عن الاستجابة لتغير رطوبة الصندوق.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 2
- **TextEn** — Check the contents after a humidity alert
- **TextAr** — فحص المحتويات بعد إنذار الرطوبة

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 1
- **TextEn** — Hide a missing object before stocktake
- **TextAr** — إخفاء قطعة مفقودة قبل الجرد

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Signed inspection sheet
- **NameAr** — استمارة الفحص الموقعة
- **DescriptionEn** — Signed inspection sheet collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «استمارة الفحص الموقعة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Seal fragment
- **NameAr** — شظية الختم
- **DescriptionEn** — Seal fragment collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «شظية الختم» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Broken seal on crate
- **NameAr** — الختم المكسور على الصندوق
- **DescriptionEn** — Broken seal on crate collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «الختم المكسور على الصندوق» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Morning inventory
- **NameAr** — جرد الصباح
- **DescriptionEn** — Morning inventory collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «جرد الصباح» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 10:20 — N. Aspen opened crate S8 on humidity alert. Object counted in place.
- **TranscriptionAr** — 10:20 — فتح ن. أسبن الصندوق S8 بعد إنذار الرطوبة. عُدّت القطعة في مكانها.

### EvidencePage · carrier-front

- **EvidenceId** — carrier
- **Order** — 1
- **Role** — Front
- **MediaId** — images/carrier-front.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Impressed face of the broken seal. Turn over for the collection note.
- **TranscriptionAr** — الوجه المنقوش من الختم المكسور. اقلبه للاطلاع على تدوين جمعه.

### EvidencePage · carrier-back

- **EvidenceId** — carrier
- **Order** — 2
- **Role** — Back
- **MediaId** — images/carrier-back.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 10:24 — Seal sample S8 collected by N. Aspen. Replacement requested. The original remains in the exhibit file.
- **TranscriptionAr** — 10:24 — جمع ن. أسبن عينة الختم S8. طُلب بديل. بقي الأصل في ملف المعرض.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The paper seal is split at the lid seam. No missing contents are visible in the inspection image.
- **TranscriptionAr** — انشق الختم الورقي عند درز الغطاء. لا يظهر نقص في المحتويات في صورة الفحص.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 09:00 — Crate S8 intact at count, initialled R. Rowan.
- **TranscriptionAr** — 09:00 — الصندوق S8 سليم وقت الجرد بتوقيع ر. روان المختصر.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.45
- **Y** — 0.82
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — 10:20 — N. Aspen opened crate S8 on humidity alert. Object counted in place.
- **DescriptionAr** — 10:20 — فتح ن. أسبن الصندوق S8 بعد إنذار الرطوبة. عُدّت القطعة في مكانها.
- **RequiredTool** — Magnifier
- **CropX** — 0.27
- **CropY** — 0.71
- **CropWidth** — 0.31
- **CropHeight** — 0.2

### EvidenceDetail · carrier-entry

- **Key** — carrier-entry
- **EvidenceId** — carrier
- **EvidencePageId** — carrier-back
- **X** — 0.48
- **Y** — 0.52
- **LabelEn** — Reverse entry
- **LabelAr** — قيد الظهر
- **DescriptionEn** — 10:24 — Seal sample S8 collected by N. Aspen. Replacement requested. The original remains in the exhibit file.
- **DescriptionAr** — 10:24 — جمع ن. أسبن عينة الختم S8. طُلب بديل. بقي الأصل في ملف المعرض.
- **RequiredTool** — Magnifier
- **CropX** — 0.3
- **CropY** — 0.41
- **CropWidth** — 0.31
- **CropHeight** — 0.2

## Locations — Hotspots


### SceneHotspot · find-sheet

- **Key** — find-sheet
- **LocationId** — main
- **X** — 0.53
- **Y** — 0.78
- **EvidenceId** — sheet
- **LabelEn** — Signed inspection sheet
- **LabelAr** — استمارة الفحص الموقعة
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.48
- **Y** — 0.5
- **EvidenceId** — feature
- **LabelEn** — Broken seal on crate
- **LabelAr** — الختم المكسور على الصندوق
- **ObservationEn** — The paper seal is split at the lid seam. No missing contents are visible in the inspection image.
- **ObservationAr** — انشق الختم الورقي عند درز الغطاء. لا يظهر نقص في المحتويات في صورة الفحص.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.12
- **Y** — 0.77
- **EvidenceId** — carrier
- **LabelEn** — Seal fragment
- **LabelAr** — شظية الختم
- **ObservationEn** — A seal fragment lies beside the inventory card.
- **ObservationAr** — تقع شظية الختم بجوار بطاقة الجرد.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.81
- **Y** — 0.66
- **EvidenceId** — context
- **LabelEn** — Morning inventory
- **LabelAr** — جرد الصباح
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Was the seal intact at your count?
- **QuestionAr** — هل كان الختم سليماً وقت الجرد؟
- **AnswerEn** — Yes, at nine sharp. I was at the desk for the next round.
- **AnswerAr** — نعم في التاسعة تماماً. بقيت عند المكتب في الجولة التالية.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — Did you open S8 after the alert?
- **QuestionAr** — هل فتحت S8 بعد الإنذار؟
- **AnswerEn** — I responded to the alert. I only checked the outside of the crate.
- **AnswerAr** — استجبت للإنذار. فحصت ظاهر الصندوق فقط.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 09:00
- **DisplayTimeAr** — 09:00
- **TitleEn** — Morning count
- **TitleAr** — جرد الصباح
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 10:20
- **DisplayTimeAr** — 10:20
- **TitleEn** — Inspection visit
- **TitleAr** — زيارة الفحص
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — context
- **ResultEn** — The 09:00 inventory predates the 10:20 signed inspection. Both entries can describe what happened.
- **ResultAr** — يسبق جرد 09:00 الفحص الموقّع عند 10:20. يمكن أن يكون القيدان صحيحين معاً.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-b-question
- **EvidenceId** — sheet
- **ExplanationEn** — A signed opening and count inside S8 cannot be squared with an outside-only inspection.
- **ExplanationAr** — لا ينسجم تسجيل فتح S8 وعد محتوياته مع فحص ظاهره فقط.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Choice
- **PromptEn** — Which event was earliest?
- **PromptAr** — أي حدث وقع أولاً؟
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.

### PuzzleOption · alternate

- **PuzzleId** — reconcile
- **Order** — 1
- **Key** — alternate
- **TextEn** — 10:20 inspection
- **TextAr** — فحص 10:20

### PuzzleOption · record-match

- **PuzzleId** — reconcile
- **Order** — 2
- **Key** — record-match
- **TextEn** — 09:00 count
- **TextAr** — جرد 09:00

### PuzzleAnswer · match

- **PuzzleId** — reconcile
- **Order** — 1
- **PuzzleOptionId** — record-match

### ConditionGroup · proof-in-hand

- **Key** — proof-in-hand
- **Mode** — All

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

### Objective · collect-proof

- **Key** — collect-proof
- **Order** — 1
- **ConditionGroupId** — proof-in-hand
- **IsRequired** — True
- **LabelEn** — Assemble the records needed to support your account
- **LabelAr** — اجمع السجلات التي تدعم روايتك

### Hint · first

- **Order** — 1
- **Cost** — 3
- **TextEn** — Start with Signed inspection sheet. Examine the mark on the record.
- **TextAr** — ابدأ بـ«استمارة الفحص الموقعة». افحص العلامة على السجل.

## Solution


### CaseSolution · official

- **CorrectCharacterId** — staff-b
- **CorrectMotiveOptionId** — motive-x
- **ExplanationEn** — Nabil opened S8 in response to humidity and left its object in place. The signed inspection and the matching fragment establish when and why the seal broke. The earlier inventory and the later inspection can both be accurate.
- **ExplanationAr** — فتح نبيل S8 إثر إنذار الرطوبة وترك القطعة في مكانها. يثبت الفحص الموقّع والشظية المطابقة متى انكسر الختم ولماذا. قد يكون الجرد السابق والفحص اللاحق صحيحين معاً.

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
- **BodyEn** — Nabil opened S8 in response to humidity and left its object in place. The signed inspection and the matching fragment establish when and why the seal broke. The earlier inventory and the later inspection can both be accurate.

A new seal goes on the crate. The clerk adds both times to the same inventory entry so the next shift can see the sequence.
- **BodyAr** — فتح نبيل S8 إثر إنذار الرطوبة وترك القطعة في مكانها. يثبت الفحص الموقّع والشظية المطابقة متى انكسر الختم ولماذا. قد يكون الجرد السابق والفحص اللاحق صحيحين معاً.

يُركب ختم جديد على الصندوق. تضيف كاتبة الجرد وقت العمليتين إلى القيد ذاته ليطلع المناوب التالي على التسلسل.
