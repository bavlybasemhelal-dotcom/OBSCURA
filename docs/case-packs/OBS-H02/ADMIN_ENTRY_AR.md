# إدخال اختفاء القيّم في استوديو OBSCURA

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-h02-category** والاسم **Museum Administration / إدارة المتاحف**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-H02** والرابط **obs-h02**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

## ربط قرينتين لاكتشاف رسالة اختيارية

بعد حفظ **القيد المدوّن** و**قيد الظهر**، أنشئ في **القواعد** مجموعة `quiet-shelf-discovery` بنمط **الكل**، وضع فيها شرطين من نوع **فحص تفصيل**، واحدًا لكل تفصيل. أضف في محرر الأدلة تفصيل **سرّ الرف الهادئ** على ظهر حافظة الفهرس عند `X = 0.5` و`Y = 0.13`، واضبط أداة الفحص على **بدون أداة** ومجموعة الشرط على المجموعة الجديدة. العنوان والوصف باللغتين في سجل `quiet-shelf-note` داخل [بيانات القضية](case.json). أضف تأثيرًا من المجموعة نفسها يستهدف **فتح تفصيل الدليل** واختر الرسالة. اعتمد نفس الإعداد لأي رسالة جديدة مبنية على فحص تفصيلين مختلفين. تظهر في عارض الأدلة بعد تحقق الشروط، ولا تحتاج إلى هدف أو بند تقييم.

لقاعدة التطوير التي فيها القضية منشورة بالفعل، يمكن لصاحب المشروع إضافة هذه البيانات بملف [إضافة سر الرف الهادئ](add-quiet-shelf.sql). الحزمة الحالية تتضمنها تلقائيًا عند التجهيز الأول للقضية.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | Empty curator's chair behind a museum desk with a pale appointment sheet | كرسي القيّمة الفارغ خلف مكتب المتحف وعلى المنضدة استمارة مواعيد فاتحة |
| images/opening.jpg | Story | PublicCase | Empty curator's chair behind a museum desk with a pale appointment sheet | كرسي القيّمة الفارغ خلف مكتب المتحف وعلى المنضدة استمارة مواعيد فاتحة |
| images/main.jpg | Panorama | PublicCase | Pale appointment sheet with an empty office desk in the background | استمارة مواعيد فاتحة وخلفها مكتب خالٍ |
| images/side.jpg | Panorama | PublicCase | Navy packet and orange register in the dry study room | حافظة كحلية وسجل برتقالي في غرفة المراجعة |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Neve Sol | صورة نيف سول |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Mina Kest | صورة مينا كيست |
| images/sheet.jpg | Evidence | PublicCase | Appointment sheet | استمارة المواعيد |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Catalogue packet | وجه حافظة الفهرس |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Catalogue packet | ظهر حافظة الفهرس |
| images/feature.jpg | Evidence | PublicCase | Vacant work desk | مكتب العمل الخالي |
| images/context.jpg | Evidence | PublicCase | Reception register | سجل الاستقبال |
| images/ending.jpg | Ending | Solution | The curator reading in a quiet study | القيّمة تقرأ في غرفة مراجعة هادئة |
| images/witness-1.jpg | Portrait | PublicCase | Portrait of Ovan Cliff | صورة أوفان كليف |
| images/witness-2.jpg | Portrait | PublicCase | Portrait of Ravi Plover | صورة رافي بلوفر |
| images/witness-3.jpg | Portrait | PublicCase | Portrait of Iva Glade | صورة إيفا غليد |
| images/annex.jpg | Panorama | PublicCase | Open reception ledger and internal mail tray | سجل استقبال مفتوح وصينية بريد داخلي |
| images/backup-register.jpg | Evidence | LockedDetail | Reception duplicate | نسخة سجل الاستقبال |
| images/interoffice-tray.jpg | Evidence | LockedDetail | Internal mail tray | صينية البريد الداخلي |
| images/room-policy.jpg | Evidence | LockedDetail | Authored case record: Quiet room policy | سجل مؤلف للقضية: سياسة الغرفة الهادئة |
| images/switchboard-register.jpg | Evidence | LockedDetail | Authored case record: Switchboard routing record | سجل مؤلف للقضية: سجل تحويل المقسم |
| images/runner-receipt.jpg | Evidence | LockedDetail | Authored case record: Runner’s receipt | سجل مؤلف للقضية: إيصال المساعد |
| images/access-list.jpg | Evidence | LockedDetail | Authored case record: Daily room access list | سجل مؤلف للقضية: قائمة دخول الغرف اليومية |
| images/catalogue-dispute.jpg | Evidence | LockedDetail | Authored case record: Catalogue review note | سجل مؤلف للقضية: مذكرة مراجعة الفهرس |
| images/closure-note.jpg | Ending | Solution | Authored case record: Closure note | سجل مؤلف للقضية: مذكرة إغلاق |

## Metadata


### Case · case

- **Code** — OBS-H02
- **Slug** — obs-h02
- **Difficulty** — Hard
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — The Disappearing Curator
- **TitleAr** — اختفاء القيّم
- **SummaryEn** — During a catalogue dispute at Lantern Quay Museum, curator Neve Sol does not appear for the trustees’ appointment. Her desk is empty and the calls are going to reception.
- **SummaryAr** — خلال خلاف على الفهرس في متحف رصيف الفانوس، غابت القيّمة نيف سول عن موعد الأمناء. مكتبها فارغ والمكالمات تحول إلى الاستقبال.
- **BriefingEn** — Check the schedule and access record before attributing the silence to anyone’s interference.
- **BriefingAr** — تحقق من الجدول وسجل الدخول قبل أن تنسب الانقطاع إلى تدخل أي شخص.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — The Meeting Without Its Curator
- **TitleAr** — اجتماع غابت عنه القيّمة
- **BodyEn** — The trustees arrived at Lantern Quay Museum expecting to discuss the catalogue with Neve Sol. Her work chair was empty. The disputed originals were not on the desk. Calls to her extension went to reception, where the morning shift was already answering the museum's other lines.

One trustee thought Neve had walked out before the review. Others could only say that her extension was forwarding calls. The museum had received no report of an emergency, and reception and collections staff had been on duty through the morning. The empty office made the trustees' suspicion easy to picture. The records would have to say whether it belonged there.

Mina Kest leads reception, where a call can arrive without bringing news of who forwarded it. Trustee Ovan Cliff knows what the committee had arranged. The collections runner and inventory examiner deal with other parts of the morning's work. Their accounts begin from different desks, so pay attention to what each person actually had a chance to see.

Start at the pale appointment sheet in the curatorial office. Follow the catalogue paperwork and the reception records as the case opens them. Reconstruct the movements you can support before deciding what the silence on Neve's line means.
- **BodyAr** — وصل أمناء متحف رصيف الفانوس للاجتماع مع نيف سول بشأن الفهرس. كان كرسيها فارغًا، والأصول المختلف عليها لم تكن فوق المكتب. صارت المكالمات إلى تحويلتها تُحال إلى الاستقبال، حيث بدأ موظفو الصباح بالفعل في الرد على الخطوط الأخرى.

ظن أحد الأمناء أنها غادرت قبل المراجعة. وكل ما استطاع الآخرون تأكيده أن الخط يحوّل المكالمات. لم يتلق المتحف بلاغًا عن حالة طارئة، وظل موظفو الاستقبال والمجموعات على رأس العمل طوال الصباح. سهّل المكتب الفارغ تخيّل ما يقوله الأمناء، وسيكون على السجلات أن تثبت إن كان ظنهم في محله.

تتولى مينا كيست الاستقبال. هناك يمكن أن تصل مكالمة من دون أن يعرف من يجيبها من غيّر وجهتها. يعرف أمين المتحف أوفان كليف ما رتّبته اللجنة، ويتابع عامل المجموعات وفاحصة الجرد أجزاءً أخرى من عمل الصباح. كل إفادة تبدأ من موضع مختلف، لذلك انتبه لما كان أمام صاحبها بالفعل.

ابدأ باستمارة المواعيد في مكتب القيّمة. اتبع أوراق الفهرس وقيود الاستقبال كلما أصبحت متاحة. ثبّت التحركات التي تستطيع دعمها قبل أن تنسب الصمت على خط نيف إلى سبب بعينه.

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Curatorial office
- **TitleAr** — مكتب القيّمة
- **DescriptionEn** — Pale appointment sheet with an empty office desk in the background
- **DescriptionAr** — استمارة مواعيد فاتحة وخلفها مكتب خالٍ

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — False
- **TitleEn** — Dry study room
- **TitleAr** — غرفة المراجعة الجافة
- **DescriptionEn** — Navy packet and orange register in the dry study room
- **DescriptionAr** — حافظة كحلية وسجل برتقالي في غرفة المراجعة
- **ConditionGroupId** — open-side

### Location · annex

- **Key** — annex
- **Order** — 3
- **PanoramaMediaId** — images/annex.jpg
- **StartsAccessible** — False
- **TitleEn** — Visitor reception
- **TitleAr** — استقبال الزوار
- **DescriptionEn** — Open reception ledger and internal mail tray
- **DescriptionAr** — سجل استقبال مفتوح وصينية بريد داخلي
- **ConditionGroupId** — open-annex

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Neve Sol
- **NameAr** — نيف سول
- **RoleEn** — Museum curator
- **RoleAr** — قيّمة المتحف
- **BackgroundEn** — Neve had requested an uninterrupted review of two catalogue originals.
- **BackgroundAr** — طلبت نيف فترة مراجعة متصلة لأصلين من الفهرس.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Mina Kest
- **NameAr** — مينا كيست
- **RoleEn** — Reception lead
- **RoleAr** — مسؤولة الاستقبال
- **BackgroundEn** — Mina regularly diverts calls during inventory work.
- **BackgroundAr** — تحول مينا المكالمات عادةً أثناء الجرد.

### Character · witness-1

- **Key** — witness-1
- **Order** — 3
- **PortraitMediaId** — images/witness-1.jpg
- **NameEn** — Ovan Cliff
- **NameAr** — أوفان كليف
- **RoleEn** — Trustee
- **RoleAr** — عضو مجلس الأمناء
- **BackgroundEn** — The board needed availability by noon and had a separate switchboard extension.
- **BackgroundAr** — احتاج المجلس إلى التواصل قبل الظهر وله تحويلة مستقلة.

### Character · witness-2

- **Key** — witness-2
- **Order** — 4
- **PortraitMediaId** — images/witness-2.jpg
- **NameEn** — Ravi Plover
- **NameAr** — رافي بلوفر
- **RoleEn** — Collections runner
- **RoleAr** — مساعد المجموعات
- **BackgroundEn** — The runner transported the two folders and did not remove them from the museum.
- **BackgroundAr** — نقل المساعد الحافظتين داخل المتحف دون إخراجهما.

### Character · witness-3

- **Key** — witness-3
- **Order** — 5
- **PortraitMediaId** — images/witness-3.jpg
- **NameEn** — Iva Glade
- **NameAr** — إيفا غليد
- **RoleEn** — Inventory examiner
- **RoleAr** — فاحصة الجرد
- **BackgroundEn** — There is an unlisted quiet reserve room used for fragile originals.
- **BackgroundAr** — توجد غرفة احتياطية هادئة غير مدرجة مخصصة للأصول الهشة.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 2
- **TextEn** — Review disputed originals in a reserved quiet room
- **TextAr** — مراجعة الأصول المختلف عليها في غرفة هادئة محجوزة

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 1
- **TextEn** — Avoid meeting trustees by taking the originals out of the museum
- **TextAr** — تفادي اجتماع الأمناء بإخراج الأصول من المتحف

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Appointment sheet
- **NameAr** — استمارة المواعيد
- **DescriptionEn** — Appointment sheet collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «استمارة المواعيد» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Catalogue packet
- **NameAr** — حافظة الفهرس
- **DescriptionEn** — Catalogue packet collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «حافظة الفهرس» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Vacant work desk
- **NameAr** — مكتب العمل الخالي
- **DescriptionEn** — Vacant work desk collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «مكتب العمل الخالي» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Reception register
- **NameAr** — سجل الاستقبال
- **DescriptionEn** — Reception register collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «سجل الاستقبال» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · backup-register

- **Key** — backup-register
- **Order** — 5
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Reception duplicate
- **NameAr** — نسخة سجل الاستقبال
- **DescriptionEn** — Reception duplicate collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «نسخة سجل الاستقبال» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · interoffice-tray

- **Key** — interoffice-tray
- **Order** — 6
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Internal mail tray
- **NameAr** — صينية البريد الداخلي
- **DescriptionEn** — Internal mail tray collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «صينية البريد الداخلي» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · room-policy

- **Key** — room-policy
- **Order** — 7
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Quiet room policy
- **NameAr** — سياسة الغرفة الهادئة
- **DescriptionEn** — Quiet room policy collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «سياسة الغرفة الهادئة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · switchboard-register

- **Key** — switchboard-register
- **Order** — 8
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Switchboard routing record
- **NameAr** — سجل تحويل المقسم
- **DescriptionEn** — Switchboard routing record collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «سجل تحويل المقسم» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · runner-receipt

- **Key** — runner-receipt
- **Order** — 9
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Runner’s receipt
- **NameAr** — إيصال المساعد
- **DescriptionEn** — Runner’s receipt collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «إيصال المساعد» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · access-list

- **Key** — access-list
- **Order** — 10
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Daily room access list
- **NameAr** — قائمة دخول الغرف اليومية
- **DescriptionEn** — Daily room access list collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «قائمة دخول الغرف اليومية» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · catalogue-dispute

- **Key** — catalogue-dispute
- **Order** — 11
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Catalogue review note
- **NameAr** — مذكرة مراجعة الفهرس
- **DescriptionEn** — Catalogue review note collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «مذكرة مراجعة الفهرس» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 09:40 — Unlisted conservation review approved for N. Sol in room D5 from 10:00 until 11:15.
- **TranscriptionAr** — 09:40 — أجيزت مراجعة ترميم غير معلنة لن. سول في الغرفة D5 من 10:00 إلى 11:15.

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
- **TranscriptionEn** — 09:55 — N. Sol dispatched the originals to D5 and requested quiet review. No interruption until 11:15 unless an emergency is reported.
- **TranscriptionAr** — 09:55 — أرسلت ن. سول الأصول إلى D5 وطلبت مراجعة هادئة دون مقاطعة إلى 11:15 إلا في الطوارئ.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The display copies and appointment folder stayed on the desk. There is no sign of a hurried evacuation.
- **TranscriptionAr** — ظلت نسخ العرض وحافظة الموعد على المكتب. لا أثر لإخلاء عاجل.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 09:57 — M. Kest issued the D5 key to N. Sol and countersigned at reception. 10:00 — diversion began on the curator’s line.
- **TranscriptionAr** — 09:57 — سلمت م. كيست مفتاح D5 إلى ن. سول ووقّعت في الاستقبال. 10:00 — بدأ تحويل خط القيّمة.

### EvidencePage · backup-register-front

- **EvidenceId** — backup-register
- **Order** — 1
- **Role** — Page
- **MediaId** — images/backup-register.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 09:57 — Neve signed out D5 key beside a visitor record. Her name appears in full on the paper duplicate.
- **TranscriptionAr** — 09:57 — وقّعت نيف لاستلام مفتاح D5 بجوار قيد زائر. يرد اسمها كاملاً في النسخة الورقية.

### EvidencePage · interoffice-tray-front

- **EvidenceId** — interoffice-tray
- **Order** — 1
- **Role** — Page
- **MediaId** — images/interoffice-tray.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The yellow routing strip identifies D5 as a room inside the collection wing. No outside courier was used.
- **TranscriptionAr** — يشير شريط التوجيه الأصفر إلى أن D5 غرفة داخل جناح المجموعات. لم تُستخدم خدمة بريد خارجي.

### EvidencePage · room-policy-front

- **EvidenceId** — room-policy
- **Order** — 1
- **Role** — Page
- **MediaId** — images/room-policy.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Booked reviews keep the occupant available at the end of the session or for emergency interruption.
- **TranscriptionAr** — يُتاح التواصل مع شاغل الغرفة عند انتهاء جلسة المراجعة أو عند طارئ.

### EvidencePage · switchboard-register-front

- **EvidenceId** — switchboard-register
- **Order** — 1
- **Role** — Page
- **MediaId** — images/switchboard-register.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 09:45 — Trustee office diverts its own extension. 10:00 — Curator’s extension diverted by separate request.
- **TranscriptionAr** — 09:45 — حوّل مكتب الأمناء تحويلته. 10:00 — حُولت تحويلة القيّمة بموجب طلب منفصل.

### EvidencePage · runner-receipt-front

- **EvidenceId** — runner-receipt
- **Order** — 1
- **Role** — Page
- **MediaId** — images/runner-receipt.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 09:55 — Two original folders delivered to reservation D5 with matching office inventory.
- **TranscriptionAr** — 09:55 — سُلّمت حافظتان أصليتان للحجز D5 وطابقتا جرد المكتب.

### EvidencePage · access-list-front

- **EvidenceId** — access-list
- **Order** — 1
- **Role** — Page
- **MediaId** — images/access-list.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Museum staff grant D5 to Neve from 10:00 until 11:15. No board assignment to that room.
- **TranscriptionAr** — منح موظفو المتحف نيف حق استخدام D5 من 10:00 حتى 11:15. لم يُخصص الغرفة للأمناء.

### EvidencePage · catalogue-dispute-front

- **EvidenceId** — catalogue-dispute
- **Order** — 1
- **Role** — Page
- **MediaId** — images/catalogue-dispute.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Two originals disagree on an acquisition date. Annotation requested before trustees receive the catalogue.
- **TranscriptionAr** — يختلف أصلان حول تاريخ الاقتناء. طُلب التحقق قبل تسليم الفهرس للأمناء.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.49
- **Y** — 0.55
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — 09:40 — Unlisted conservation review approved for N. Sol in room D5 from 10:00 until 11:15.
- **DescriptionAr** — 09:40 — أجيزت مراجعة ترميم غير معلنة لن. سول في الغرفة D5 من 10:00 إلى 11:15.
- **RequiredTool** — Magnifier
- **CropX** — 0.31
- **CropY** — 0.44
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
- **DescriptionEn** — 09:55 — N. Sol dispatched the originals to D5 and requested quiet review. No interruption until 11:15 unless an emergency is reported.
- **DescriptionAr** — 09:55 — أرسلت ن. سول الأصول إلى D5 وطلبت مراجعة هادئة دون مقاطعة إلى 11:15 إلا في الطوارئ.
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
- **Y** — 0.8
- **EvidenceId** — sheet
- **LabelEn** — Appointment sheet
- **LabelAr** — استمارة المواعيد
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.71
- **Y** — 0.45
- **EvidenceId** — feature
- **LabelEn** — Vacant work desk
- **LabelAr** — مكتب العمل الخالي
- **ObservationEn** — The display copies and appointment folder stayed on the desk. There is no sign of a hurried evacuation.
- **ObservationAr** — ظلت نسخ العرض وحافظة الموعد على المكتب. لا أثر لإخلاء عاجل.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.35
- **Y** — 0.75
- **EvidenceId** — carrier
- **LabelEn** — Catalogue packet
- **LabelAr** — حافظة الفهرس
- **ObservationEn** — The front is visible here. The custody note is filed on the reverse.
- **ObservationAr** — يظهر الوجه هنا. تدوين العهدة محفوظ على الظهر.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.77
- **Y** — 0.73
- **EvidenceId** — context
- **LabelEn** — Reception register
- **LabelAr** — سجل الاستقبال
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

### SceneHotspot · find-backup-register

- **Key** — find-backup-register
- **LocationId** — annex
- **X** — 0.4
- **Y** — 0.58
- **EvidenceId** — backup-register
- **LabelEn** — Reception duplicate
- **LabelAr** — نسخة سجل الاستقبال
- **ObservationEn** — Collect the independent record.
- **ObservationAr** — اجمع السجل المستقل.

### SceneHotspot · find-interoffice-tray

- **Key** — find-interoffice-tray
- **LocationId** — annex
- **X** — 0.82
- **Y** — 0.48
- **EvidenceId** — interoffice-tray
- **LabelEn** — Internal mail tray
- **LabelAr** — صينية البريد الداخلي
- **ObservationEn** — Collect the independent record.
- **ObservationAr** — اجمع السجل المستقل.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Why did you schedule a quiet session?
- **QuestionAr** — لماذا حجزتِ جلسة هادئة؟
- **AnswerEn** — I needed to check two original entries. I asked for uninterrupted time and gave reception a callback time.
- **AnswerAr** — احتجت إلى مراجعة قيدين أصليين. طلبت وقتاً دون مقاطعة وحددت للاستقبال موعد الرد.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — Did you see the curator collect a key?
- **QuestionAr** — هل رأيتِ القيّمة تستلم مفتاحاً؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — I stayed at the counter that morning. I did not give the curator a key.
- **AnswerAr** — بقيت عند المكتب ذلك الصباح. لم أسلّم القيّمة أي مفتاح.

### InterviewQuestion · witness-1-question

- **Key** — witness-1-question
- **CharacterId** — witness-1
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The board needed availability by noon and had a separate switchboard extension.
- **AnswerAr** — احتاج المجلس إلى التواصل قبل الظهر وله تحويلة مستقلة.

### InterviewQuestion · witness-2-question

- **Key** — witness-2-question
- **CharacterId** — witness-2
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The runner transported the two folders and did not remove them from the museum.
- **AnswerAr** — نقل المساعد الحافظتين داخل المتحف دون إخراجهما.

### InterviewQuestion · witness-3-question

- **Key** — witness-3-question
- **CharacterId** — witness-3
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — There is an unlisted quiet reserve room used for fragile originals.
- **AnswerAr** — توجد غرفة احتياطية هادئة غير مدرجة مخصصة للأصول الهشة.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 09:40
- **DisplayTimeAr** — 09:40
- **TitleEn** — Room-booking entry
- **TitleAr** — قيد حجز الغرفة
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 09:55
- **DisplayTimeAr** — 09:55
- **TitleEn** — Folder dispatch
- **TitleAr** — إرسال الحافظة
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

### TimelineEvent · closing

- **Key** — closing
- **Order** — 3
- **DisplayTimeEn** — 09:57
- **DisplayTimeAr** — 09:57
- **TitleEn** — Key counter entry
- **TitleAr** — قيد مكتب المفاتيح
- **DetailsEn** — Check which clock, register or shift the recorded time comes from.
- **DetailsAr** — تحقق من الساعة أو السجل أو الوردية التي ورد منها التوقيت.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — context
- **ResultEn** — The appointment and reception records independently place the curator at the museum and associate her with D5.
- **ResultAr** — يربط سجل المواعيد وسجل الاستقبال القيّمة بالغرفة D5 ويثبتان بقاءها في المتحف.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-b-question
- **EvidenceId** — context
- **ExplanationEn** — The signed collection at reception contradicts the receptionist’s recollection of a morning with no sighting.
- **ExplanationAr** — يناقض توقيع استلام المفتاح في الاستقبال ذاكرة الموظفة عن غياب أي مشاهدة.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Text
- **PromptEn** — Which room did the curator reserve? Include the room prefix.
- **PromptAr** — أي غرفة حجزت القيّمة؟ أدرج حرف رمز الغرفة.
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.
- **ConditionGroupId** — puzzle-ready

### PuzzleAnswer · match

- **PuzzleId** — reconcile
- **Order** — 1
- **TextEn** — D5
- **TextAr** — D5

### ConditionGroup · open-side

- **Key** — open-side
- **Mode** — All

### ConditionGroup · ask-record

- **Key** — ask-record
- **Mode** — All

### ConditionGroup · open-annex

- **Key** — open-annex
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

### CaseCondition · open-annex-1

- **ConditionGroupId** — open-annex
- **Order** — 1
- **Kind** — ConfirmedContradiction
- **ContradictionRuleId** — conflicting-statement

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

### CaseCondition · puzzle-ready-4

- **ConditionGroupId** — puzzle-ready
- **Order** — 4
- **Kind** — ExploredLocation
- **LocationId** — annex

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
- **EvidenceId** — context

### CaseCondition · proof-in-hand-4

- **ConditionGroupId** — proof-in-hand
- **Order** — 4
- **Kind** — DiscoveredEvidence
- **EvidenceId** — backup-register

### CaseCondition · resolved-1

- **ConditionGroupId** — resolved
- **Order** — 1
- **Kind** — CorrectDeduction

### CaseEffect · receive-switchboard-register

- **Trigger** — InterviewQuestion
- **Target** — Evidence
- **EvidenceId** — switchboard-register
- **SourceQuestionId** — witness-1-question

### CaseEffect · receive-runner-receipt

- **Trigger** — Comparison
- **Target** — Evidence
- **EvidenceId** — runner-receipt
- **ComparisonRuleId** — compare-records

### CaseEffect · receive-access-list

- **Trigger** — Contradiction
- **Target** — Evidence
- **EvidenceId** — access-list
- **ContradictionRuleId** — conflicting-statement

### CaseEffect · receive-catalogue-dispute

- **Trigger** — InterviewQuestion
- **Target** — Evidence
- **EvidenceId** — catalogue-dispute
- **SourceQuestionId** — witness-1-question

### CaseEffect · puzzle-reward

- **Trigger** — Puzzle
- **Target** — Evidence
- **EvidenceId** — room-policy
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
- **TextEn** — Start with Appointment sheet. Examine the mark on the record.
- **TextAr** — ابدأ بـ«استمارة المواعيد». افحص العلامة على السجل.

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
- **ExplanationEn** — Neve voluntarily reserved D5, sent the originals there and collected the key herself. Her quiet review instruction pre-dates the reception diversion. Mina handled her calls, while the separate trustee request concerned another line.
- **ExplanationAr** — حجزت نيف الغرفة D5 طوعاً، وأرسلت الأصول إليها واستلمت مفتاحها بنفسها. سبق طلب الهدوء تحويل الاستقبال. تعاملت مينا مع مكالماتها، أما طلب الأمناء فكان يخص خطاً آخر.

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

### SolutionEvidence · context

- **CaseSolutionId** — official
- **EvidenceId** — context
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · backup-register

- **CaseSolutionId** — official
- **EvidenceId** — backup-register
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · runner-receipt

- **CaseSolutionId** — official
- **EvidenceId** — runner-receipt
- **IsRequired** — False
- **Weight** — 10

### SolutionEvidence · interoffice-tray

- **CaseSolutionId** — official
- **EvidenceId** — interoffice-tray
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
- **BodyEn** — Neve voluntarily reserved D5, sent the originals there and collected the key herself. Her quiet review instruction pre-dates the reception diversion. Mina handled her calls, while the separate trustee request concerned another line.
- **BodyAr** — حجزت نيف الغرفة D5 طوعاً، وأرسلت الأصول إليها واستلمت مفتاحها بنفسها. سبق طلب الهدوء تحويل الاستقبال. تعاملت مينا مع مكالماتها، أما طلب الأمناء فكان يخص خطاً آخر.

### EndingChapter · closure

- **Order** — 2
- **MediaId** — images/closure-note.jpg
- **TitleEn** — Afterwards
- **TitleAr** — ما بعد التحقيق
- **BodyEn** — At 11:15, Neve returns with a checked catalogue. Reception adds a public callback window to future quiet-room bookings.
- **BodyAr** — عند 11:15 تعود نيف بالفهرس المراجع. يضيف الاستقبال موعداً معلناً للرد على المكالمات في حجوزات غرفة المراجعة المقبلة.
