# إدخال التوقيع المزور في استوديو OBSCURA

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-m01-category** والاسم **Transfer Registry / سجل النقل**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-M01** والرابط **obs-m01**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | Open transfer ledger and a cream authorization sheet on the registry desk | سجل نقل مفتوح واستمارة تفويض كريمية على مكتب السجل |
| images/opening.jpg | Story | PublicCase | Open transfer ledger and a cream authorization sheet on the registry desk | سجل نقل مفتوح واستمارة تفويض كريمية على مكتب السجل |
| images/main.jpg | Panorama | PublicCase | Cream docket and large open transfer ledger | مذكرة كريمية ودفتر نقل كبير مفتوح |
| images/side.jpg | Panorama | PublicCase | Blue dispatch pouch and a red reference card | حافظة شحن زرقاء وبطاقة مرجعية حمراء |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Amal Sedge | صورة أمل سيدج |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Kian Birch | صورة كيان بيرش |
| images/sheet.jpg | Evidence | PublicCase | Authorization docket | مذكرة الإذن |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Dispatch carrier | وجه حافظة الشحن |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Dispatch carrier | ظهر حافظة الشحن |
| images/feature.jpg | Evidence | PublicCase | Transfer ledger | دفتر النقل |
| images/context.jpg | Evidence | PublicCase | Authority reference card | بطاقة مرجع الصلاحيات |
| images/ending.jpg | Ending | Solution | The ceramic object safe in its walnut cabinet | القطعة الخزفية آمنة في خزانة الجوز |
| images/witness-1.jpg | Portrait | PublicCase | Portrait of Dima Ash | صورة ديما آش |
| images/value-notice.jpg | Evidence | LockedDetail | Authored case record: Insurance notice | سجل مؤلف للقضية: إشعار التأمين |
| images/loading-list.jpg | Evidence | LockedDetail | Authored case record: Vehicle list | سجل مؤلف للقضية: قائمة المركبات |
| images/photocopy-log.jpg | Evidence | LockedDetail | Authored case record: Copy counter entry | سجل مؤلف للقضية: قيد النسخ |
| images/closure-note.jpg | Ending | Solution | Authored case record: Closure note | سجل مؤلف للقضية: مذكرة إغلاق |

## Metadata


### Case · case

- **Code** — OBS-M01
- **Slug** — obs-m01
- **Difficulty** — Medium
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — The Forged Signature
- **TitleAr** — التوقيع المزور
- **SummaryEn** — The Red Sluice Registry has a ledger line authorizing transit for a ceramic model. The signatory’s name looks right, yet the transfer was added after dispatch was suspended.
- **SummaryAr** — يحمل سجل بوابة الماء الحمراء قيداً يجيز نقل نموذج خزفي. يبدو اسم الموقّع صحيحاً، غير أن القيد أضيف بعد تعليق الشحن.
- **BriefingEn** — Distinguish a valid authorization from a delivery mark and reconstruct who reopened the transfer.
- **BriefingAr** — ميّز بين إذن النقل الصحيح وعلامة التسليم، وحدد من أعاد فتح المعاملة.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — The Line That Reopened the Shipment
- **TitleAr** — قيد أعاد فتح الشحنة
- **BodyEn** — The Red Sluice Registry was closing its monthly books when a lender's representative came to watch the last shipment. The ceramic model stood where the staff had left it, waiting for its insured value to be reviewed. Dispatch had been suspended. Now the transfer line in the open ledger appeared to authorize travel.

The name beside the line looked like one the registry knew. That made the change easy to accept at a glance. The representative kept the model in the office and asked for both desks' copies. A signed-looking line could settle a question about the paperwork; it could not tell the representative which step had allowed someone to move the model.

Amal Sedge kept the registry records. Kian Birch handled the dispatch schedule, and Dima Ash worked with the insurance papers. Each desk dealt with a different part of the same shipment. The registry's cream docket and the blue carrier used by dispatch belong to that chain, but they do not have to record the same event or serve the same purpose.

Start at the open transfer ledger and its authorization docket. Compare what each record was meant to establish before judging the mark beside the name. The representative needs an account of when the suspended transfer began to look valid again.
- **BodyAr** — كان سجل رِد سلويس يوشك أن يغلق دفاتر الشهر حين حضر ممثل المُعير لمتابعة الشحنة الأخيرة. بقي المجسم الخزفي في مكانه حتى تنتهي مراجعة قيمته المؤمّن عليها، وكان الإرسال معلَّقًا. لكن سطر النقل في الدفتر المفتوح بدا الآن كأنه يسمح بتحريك المجسم.

بدا الاسم المدوّن بجوار القيد مألوفًا، وكان من السهل قبول السطر للوهلة الأولى. أبقى الممثل المجسم في المكتب وطلب نسختي السجل والإرسال. وجود ما يشبه توقيعًا قد يفسّر شكل الورقة، لكنه لا يوضّح متى حصل أي شخص على إذن بنقل القطعة.

تحتفظ أمل سيدج بسجلات المكتب. يتولى كيان بيرش جدول الإرسال، وتعمل ديما آش على أوراق التأمين. يتعامل كل مكتب مع جزء مختلف من الشحنة نفسها. استمارة التفويض الكريمية والحافظة الزرقاء من أوراق المعاملة الواحدة، لكن كلًا منهما قد يسجّل إجراءً مختلفًا.

ابدأ بسجل النقل المفتوح واستمارة التفويض. حدّد وظيفة كل سجل قبل الحكم على العلامة المكتوبة بجوار الاسم. يريد ممثل المُعير معرفة متى بدأ النقل المعلَّق يبدو مصرحًا به من جديد.

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Registry office
- **TitleAr** — مكتب السجل
- **DescriptionEn** — Cream docket and large open transfer ledger
- **DescriptionAr** — مذكرة كريمية ودفتر نقل كبير مفتوح

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — False
- **TitleEn** — Dispatch bay
- **TitleAr** — حجرة الشحن
- **DescriptionEn** — Blue dispatch pouch and a red reference card
- **DescriptionAr** — حافظة شحن زرقاء وبطاقة مرجعية حمراء
- **ConditionGroupId** — open-side

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Amal Sedge
- **NameAr** — أمل سيدج
- **RoleEn** — Registry custodian
- **RoleAr** — أمينة السجل
- **BackgroundEn** — Amal keeps the originals and can close dispatch for review.
- **BackgroundAr** — تحفظ أمل الأصول ويمكنها تعليق الشحن للمراجعة.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Kian Birch
- **NameAr** — كيان بيرش
- **RoleEn** — Dispatch scheduler
- **RoleAr** — منسق الشحن
- **BackgroundEn** — Kian was responsible for the last freight allocation of the month.
- **BackgroundAr** — كان كيان مسؤولاً عن حجز الشحن الأخير في الشهر.

### Character · witness-1

- **Key** — witness-1
- **Order** — 3
- **PortraitMediaId** — images/witness-1.jpg
- **NameEn** — Dima Ash
- **NameAr** — ديما آش
- **RoleEn** — Insurance clerk
- **RoleAr** — موظفة التأمين
- **BackgroundEn** — The valuation remains provisional until a revised figure is countersigned.
- **BackgroundAr** — يظل التقييم مؤقتاً حتى المصادقة على المبلغ المعدّل.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 1
- **TextEn** — Keep a freight reservation from expiring
- **TextAr** — تفادي انتهاء حجز الشحن

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 2
- **TextEn** — Conceal the model’s insured value for personal gain
- **TextAr** — إخفاء مبلغ تأمين النموذج لمنفعة شخصية

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Authorization docket
- **NameAr** — مذكرة الإذن
- **DescriptionEn** — Authorization docket collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «مذكرة الإذن» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Dispatch carrier
- **NameAr** — حافظة الشحن
- **DescriptionEn** — Dispatch carrier collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «حافظة الشحن» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Transfer ledger
- **NameAr** — دفتر النقل
- **DescriptionEn** — Transfer ledger collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «دفتر النقل» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Authority reference card
- **NameAr** — بطاقة مرجع الصلاحيات
- **DescriptionEn** — Authority reference card collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «بطاقة مرجع الصلاحيات» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · value-notice

- **Key** — value-notice
- **Order** — 5
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Insurance notice
- **NameAr** — إشعار التأمين
- **DescriptionEn** — Insurance notice collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «إشعار التأمين» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · loading-list

- **Key** — loading-list
- **Order** — 6
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Vehicle list
- **NameAr** — قائمة المركبات
- **DescriptionEn** — Vehicle list collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «قائمة المركبات» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · photocopy-log

- **Key** — photocopy-log
- **Order** — 7
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Copy counter entry
- **NameAr** — قيد النسخ
- **DescriptionEn** — Copy counter entry collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «قيد النسخ» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 13:40 — A. Sedge refused T18 pending a corrected insured value. Her dry seal appears on the refusal only.
- **TranscriptionAr** — 13:40 — رفضت أ. سيدج المعاملة T18 لحين تصحيح مبلغ التأمين. ختمها النافر موجود على الرفض وحده.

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
- **TranscriptionEn** — 13:58 — K. Birch reactivated T18 using the docket image in place of a fresh signature. Booking expires at 14:00.
- **TranscriptionAr** — 13:58 — أعاد ك. بيرش تفعيل T18 بصورة المذكرة عوضاً عن توقيع جديد. ينتهي الحجز عند 14:00.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 13:59 — T18 entered as approved. The reproduced mark includes the same tear-shaped ink smudge as the refusal copy.
- **TranscriptionAr** — 13:59 — قُيدت T18 بصفة معتمدة. تحتوي العلامة المستنسخة لطخة حبر دمْعية مطابقة لنسخة الرفض.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Receipt marks confirm handling only. Transit requires a new signed approval. No later approval is indexed under T18.
- **TranscriptionAr** — تثبت علامات الاستلام المناولة فقط. يتطلب النقل موافقة جديدة موقعة. لا يظهر إذن لاحق في فهرس T18.

### EvidencePage · value-notice-front

- **EvidenceId** — value-notice
- **Order** — 1
- **Role** — Page
- **MediaId** — images/value-notice.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 13:20 — T18 insurance limit left pending. A mere docket image cannot close the review.
- **TranscriptionAr** — 13:20 — بقي حد تأمين T18 معلقاً. صورة المذكرة وحدها لا تغلق المراجعة.

### EvidencePage · loading-list-front

- **EvidenceId** — loading-list
- **Order** — 1
- **Role** — Page
- **MediaId** — images/loading-list.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 13:55 — There is one remaining vehicle slot. An unconfirmed freight booking lapses at 14:00.
- **TranscriptionAr** — 13:55 — بقي موضع شحن واحد. ينتهي الحجز غير المؤكد عند 14:00.

### EvidencePage · photocopy-log-front

- **EvidenceId** — photocopy-log
- **Order** — 1
- **Role** — Page
- **MediaId** — images/photocopy-log.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 13:51 — T18 refusal copied for dispatch reference only. Registry original remained in the office.
- **TranscriptionAr** — 13:51 — نُسخ رفض T18 لمرجع الشحن فقط. بقي الأصل في مكتب السجل.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.52
- **Y** — 0.56
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — 13:40 — A. Sedge refused T18 pending a corrected insured value. Her dry seal appears on the refusal only.
- **DescriptionAr** — 13:40 — رفضت أ. سيدج المعاملة T18 لحين تصحيح مبلغ التأمين. ختمها النافر موجود على الرفض وحده.
- **RequiredTool** — Magnifier
- **CropX** — 0.34
- **CropY** — 0.45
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
- **DescriptionEn** — 13:58 — K. Birch reactivated T18 using the docket image in place of a fresh signature. Booking expires at 14:00.
- **DescriptionAr** — 13:58 — أعاد ك. بيرش تفعيل T18 بصورة المذكرة عوضاً عن توقيع جديد. ينتهي الحجز عند 14:00.
- **RequiredTool** — Magnifier
- **CropX** — 0.34
- **CropY** — 0.37
- **CropWidth** — 0.31
- **CropHeight** — 0.2

## Locations — Hotspots


### SceneHotspot · find-sheet

- **Key** — find-sheet
- **LocationId** — main
- **X** — 0.28
- **Y** — 0.77
- **EvidenceId** — sheet
- **LabelEn** — Authorization docket
- **LabelAr** — مذكرة الإذن
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.75
- **Y** — 0.62
- **EvidenceId** — feature
- **LabelEn** — Transfer ledger
- **LabelAr** — دفتر النقل
- **ObservationEn** — 13:59 — T18 entered as approved. The reproduced mark includes the same tear-shaped ink smudge as the refusal copy.
- **ObservationAr** — 13:59 — قُيدت T18 بصفة معتمدة. تحتوي العلامة المستنسخة لطخة حبر دمْعية مطابقة لنسخة الرفض.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.37
- **Y** — 0.64
- **EvidenceId** — carrier
- **LabelEn** — Dispatch carrier
- **LabelAr** — حافظة الشحن
- **ObservationEn** — The front is visible here. The custody note is filed on the reverse.
- **ObservationAr** — يظهر الوجه هنا. تدوين العهدة محفوظ على الظهر.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.79
- **Y** — 0.66
- **EvidenceId** — context
- **LabelEn** — Authority reference card
- **LabelAr** — بطاقة مرجع الصلاحيات
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Was the refused docket reused?
- **QuestionAr** — هل أُعيد استخدام مذكرة الرفض؟
- **AnswerEn** — It stayed in the refusal tray. I did not alter its entry.
- **AnswerAr** — بقيت في صينية الرفض. لم أعدّل قيدها.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — Who reactivated T18?
- **QuestionAr** — من أعاد تفعيل T18؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — I reserved a lorry. The registry must have supplied a fresh approval.
- **AnswerAr** — حجزت مركبة. لا بد أن السجل أتاح موافقة جديدة.

### InterviewQuestion · witness-1-question

- **Key** — witness-1-question
- **CharacterId** — witness-1
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The valuation remains provisional until a revised figure is countersigned.
- **AnswerAr** — يظل التقييم مؤقتاً حتى المصادقة على المبلغ المعدّل.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 13:40
- **DisplayTimeAr** — 13:40
- **TitleEn** — Registry review
- **TitleAr** — مراجعة السجل
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 13:58
- **DisplayTimeAr** — 13:58
- **TitleEn** — Dispatch update
- **TitleAr** — تحديث الشحن
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

### TimelineEvent · closing

- **Key** — closing
- **Order** — 3
- **DisplayTimeEn** — 13:59
- **DisplayTimeAr** — 13:59
- **TitleEn** — Ledger update
- **TitleAr** — تحديث الدفتر
- **DetailsEn** — Check which clock, register or shift the recorded time comes from.
- **DetailsAr** — تحقق من الساعة أو السجل أو الوردية التي ورد منها التوقيت.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — feature
- **ResultEn** — The same distinctive smudge links the approved ledger line to the refused docket. It is evidence of reuse.
- **ResultAr** — تربط اللطخة المميزة قيد الموافقة بمذكرة الرفض، وهي دليل على إعادة استخدام الصورة.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-b-question
- **EvidenceId** — carrier
- **EvidenceDetailId** — carrier-entry
- **ExplanationEn** — The dispatch record identifies reuse of the original image, contradicting Kian’s claim of a fresh approval.
- **ExplanationAr** — يثبت سجل الشحن استخدام الصورة الأصلية ويناقض قول كيان إن موافقة جديدة صدرت.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Number
- **PromptEn** — At what minute after 13:00 was T18 reactivated? Enter the minute only.
- **PromptAr** — بعد كم دقيقة من الساعة 13:00 أُعيد تفعيل T18؟ أدخل عدد الدقائق فقط.
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.
- **ConditionGroupId** — puzzle-ready

### PuzzleAnswer · match

- **PuzzleId** — reconcile
- **Order** — 1
- **Number** — 58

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
- **EvidenceId** — loading-list

### CaseCondition · proof-in-hand-4

- **ConditionGroupId** — proof-in-hand
- **Order** — 4
- **Kind** — DiscoveredEvidence
- **EvidenceId** — feature

### CaseCondition · resolved-1

- **ConditionGroupId** — resolved
- **Order** — 1
- **Kind** — CorrectDeduction

### CaseEffect · receive-value-notice

- **Trigger** — InterviewQuestion
- **Target** — Evidence
- **EvidenceId** — value-notice
- **SourceQuestionId** — witness-1-question

### CaseEffect · receive-photocopy-log

- **Trigger** — Comparison
- **Target** — Evidence
- **EvidenceId** — photocopy-log
- **ComparisonRuleId** — compare-records

### CaseEffect · puzzle-reward

- **Trigger** — Puzzle
- **Target** — Evidence
- **EvidenceId** — loading-list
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
- **TextEn** — Start with Authorization docket. Examine the mark on the record.
- **TextAr** — ابدأ بـ«مذكرة الإذن». افحص العلامة على السجل.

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
- **ExplanationEn** — Kian passed the refusal image off as authorization to keep T18’s booking. The tear-shaped mark matches the original and the dispatch carrier records his reactivation at 13:58. Amal’s refusal exposed the valuation difference. It did not authorize shipping.
- **ExplanationAr** — قدّم كيان صورة الرفض على أنها إذن للحفاظ على حجز T18. تطابق اللطخة الأصل وتثبت الحافظة أنه فعّل النقل عند 13:58. كشف رفض أمل فرق التقييم ولم يأذن بالشحن.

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

### SolutionEvidence · loading-list

- **CaseSolutionId** — official
- **EvidenceId** — loading-list
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · feature

- **CaseSolutionId** — official
- **EvidenceId** — feature
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · context

- **CaseSolutionId** — official
- **EvidenceId** — context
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
- **BodyEn** — Kian passed the refusal image off as authorization to keep T18’s booking. The tear-shaped mark matches the original and the dispatch carrier records his reactivation at 13:58. Amal’s refusal exposed the valuation difference. It did not authorize shipping.
- **BodyAr** — قدّم كيان صورة الرفض على أنها إذن للحفاظ على حجز T18. تطابق اللطخة الأصل وتثبت الحافظة أنه فعّل النقل عند 13:58. كشف رفض أمل فرق التقييم ولم يأذن بالشحن.

### EndingChapter · closure

- **Order** — 2
- **MediaId** — images/closure-note.jpg
- **TitleEn** — Afterwards
- **TitleAr** — ما بعد التحقيق
- **BodyEn** — The model stays in the cabinet. The registry separates approvals and refusals in both its dispatch queue and its ledger index.
- **BodyAr** — يبقى النموذج في الخزانة. يفصل السجل الموافقات عن حالات الرفض في طابور الشحن وفهرس الدفتر.
