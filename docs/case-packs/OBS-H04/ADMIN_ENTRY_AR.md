# إدخال الملف الثالث عشر في استوديو OBSCURA

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-h04-category** والاسم **Municipal Records / سجلات البلدية**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-H04** والرابط **obs-h04**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | One empty dossier compartment surrounded by occupied slots in a municipal cabinet | خانة ملفات فارغة تحيط بها خانات مشغولة في خزانة أرشيف البلدية |
| images/opening.jpg | Story | PublicCase | One empty dossier compartment surrounded by occupied slots in a municipal cabinet | خانة ملفات فارغة تحيط بها خانات مشغولة في خزانة أرشيف البلدية |
| images/main.jpg | Panorama | PublicCase | Circulation slip and a partly empty municipal file cabinet | قسيمة تداول وخزانة ملفات بلدية فيها فراغ |
| images/side.jpg | Panorama | PublicCase | Dossier sleeve and annex intake register | غلاف الملف وسجل استلام الملحق |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Arlo Bracken | صورة آرلو براكن |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Sana Alder | صورة سانا ألدر |
| images/sheet.jpg | Evidence | PublicCase | Circulation slip | قسيمة التداول |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Dossier sleeve | وجه غلاف الملف |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Dossier sleeve | ظهر غلاف الملف |
| images/feature.jpg | Evidence | PublicCase | Empty file slot | موضع الملف الفارغ |
| images/context.jpg | Evidence | PublicCase | Annex intake register | سجل استلام الملحق |
| images/ending.jpg | Ending | Solution | The red dossier in its proper file location | الملف الأحمر في موضعه الصحيح |
| images/witness-1.jpg | Portrait | PublicCase | Portrait of Rhea Brine | صورة ريا براين |
| images/witness-2.jpg | Portrait | PublicCase | Portrait of Jin Mere | صورة جين مير |
| images/witness-3.jpg | Portrait | PublicCase | Portrait of Lina Tor | صورة لينا تور |
| images/annex.jpg | Panorama | PublicCase | Returns tray and yellow intake counterfoil | صينية رد وقسيمة استلام صفراء |
| images/sealed-tray.jpg | Evidence | LockedDetail | Sealed returns tray | صينية الرد المختوم |
| images/yellow-intake.jpg | Evidence | LockedDetail | Intake duplicate | نسخة قيد الاستلام |
| images/report-feed.jpg | Evidence | LockedDetail | Authored case record: Due-items filter printout | سجل مؤلف للقضية: مطبوعة مرشح المتأخرات |
| images/authority-index.jpg | Evidence | LockedDetail | Authored case record: Withdrawal authority index | سجل مؤلف للقضية: فهرس صيَغ السحب |
| images/hearing-slip.jpg | Evidence | LockedDetail | Hearing reschedule slip | قسيمة إعادة الجدولة |
| images/audit-cutoff.jpg | Evidence | LockedDetail | Authored case record: Council reporting cutoff | سجل مؤلف للقضية: موعد تقرير المجلس |
| images/card-print.jpg | Evidence | LockedDetail | Status-card tray log | سجل طباعة بطاقات الحالة |
| images/hearing-room.jpg | Panorama | PublicCase | Hearing form on the side table | استمارة جلسة على الطاولة الجانبية |
| images/audit-room.jpg | Panorama | PublicCase | Printer feed with a status card | بطاقة حالة على مغذي الطابعة |
| images/closure-note.jpg | Ending | Solution | Authored case record: Closure note | سجل مؤلف للقضية: مذكرة إغلاق |

## Metadata


### Case · case

- **Code** — OBS-H04
- **Slug** — obs-h04
- **Difficulty** — Hard
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — The Thirteenth File
- **TitleAr** — الملف الثالث عشر
- **SummaryEn** — The Thirteenth File is missing from the back of a council shelf. A metadata card declares it withdrawn, yet its intake jacket has no listed withdrawal authority.
- **SummaryAr** — اختفى الملف الثالث عشر من آخر رف المجلس. تذكر بطاقة الوصف أنه مسحوب، لكن غلاف الاستلام لا يذكر صلاحية للسحب.
- **BriefingEn** — Reconstruct how a postponed hearing became a false file withdrawal across the archive and registry.
- **BriefingAr** — أعد بناء التسلسل الذي حوّل تأجيل جلسة إلى قيد سحب مزيف في الأرشيف والسجل.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — The Empty Slot at the Council Archive
- **TitleAr** — الخانة الفارغة في أرشيف المجلس
- **BodyEn** — The due-items report at the municipal archive was almost ready to circulate when the auditor asked for its source dossier. In the council cabinet there was a clean gap where the Thirteenth File should have been. The metadata card described it as withdrawn. The intake jacket showed no listed authority for withdrawal.

The central archive officer could show the empty slot. The registry reported a withdrawal. The group preparing the hearing still expected the file. The council held the report while the accounts were checked. A record could change status at one desk before the next desk had heard anything about it.

Arlo Bracken knows the archive, Sana Alder works with registry records, and Rhea Brine catalogues them. The courier and the municipal auditor connect other stretches of the file's route. Establish where each person saw a dossier, a slip, or a record on a screen before treating their accounts as the same event.

Begin with the circulation slip and the cabinet's empty space. Follow the intake records through the doors the case opens. The hearing and the registry can both point toward the same file. Work out when the difference in their accounts first appeared.
- **BodyAr** — كان تقرير البنود المستحقة في أرشيف البلدية على وشك التوزيع حين طلبت المدققة الملف الذي استند إليه التقرير. في خزانة المجلس ظهرت مساحة فارغة في موضع الملف الثالث عشر. تصفه بطاقة الفهرسة بأنه مسحوب، ولا يظهر في غلاف الاستلام اسم جهة خوّلها السجل هذا الإجراء.

يستطيع مسؤول الأرشيف المركزي أن يريك الخانة الفارغة. أفاد مكتب السجل أن الملف سُحب، ولا يزال موظفو جلسة الاستماع ينتظرونه. أوقف المجلس توزيع التقرير حتى تُراجع هذه الروايات. يمكن أن يتغيّر وصف ملف في أوراق مكتب قبل أن يبلغ المكتب التالي أي خبر.

يعرف آرلو براكن الأرشيف، وتتابع سانا ألدر سجلات الاستلام، وتفهرسها ريا براين. ويربط المراسل ومدققة البلدية أجزاء أخرى من مسار الملف. حدّد أين رأى كل منهم الغلاف أو قصاصة التداول أو قيدًا على الشاشة قبل أن تجمع أقوالهم على أنها تصف واقعة واحدة.

ابدأ بقصاصة التداول وموضع الملف الفارغ. اتبع قيود الاستلام عبر الأبواب التي يتيحها لك التحقيق. يمكن أن يشير سجل الجلسة وسجل الاستلام إلى الملف نفسه، والمطلوب أن تعرف متى ظهر الاختلاف بينهما أول مرة.

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Municipal archive
- **TitleAr** — الأرشيف البلدي
- **DescriptionEn** — Circulation slip and a partly empty municipal file cabinet
- **DescriptionAr** — قسيمة تداول وخزانة ملفات بلدية فيها فراغ

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — False
- **TitleEn** — Registry annex
- **TitleAr** — ملحق السجل
- **DescriptionEn** — Dossier sleeve and annex intake register
- **DescriptionAr** — غلاف الملف وسجل استلام الملحق
- **ConditionGroupId** — open-side

### Location · annex

- **Key** — annex
- **Order** — 3
- **PanoramaMediaId** — images/annex.jpg
- **StartsAccessible** — False
- **TitleEn** — Accession workstation
- **TitleAr** — محطة تسجيل العهدة
- **DescriptionEn** — Returns tray and yellow intake counterfoil
- **DescriptionAr** — صينية رد وقسيمة استلام صفراء
- **ConditionGroupId** — open-annex

### Location · hearing-room

- **Key** — hearing-room
- **Order** — 4
- **PanoramaMediaId** — images/hearing-room.jpg
- **StartsAccessible** — False
- **TitleEn** — Council anteroom
- **TitleAr** — ردهة المجلس
- **DescriptionEn** — Hearing form on the side table
- **DescriptionAr** — استمارة جلسة على الطاولة الجانبية
- **ConditionGroupId** — open-hearing

### Location · audit-room

- **Key** — audit-room
- **Order** — 5
- **PanoramaMediaId** — images/audit-room.jpg
- **StartsAccessible** — False
- **TitleEn** — Audit office
- **TitleAr** — مكتب التدقيق
- **DescriptionEn** — Printer feed with a status card
- **DescriptionAr** — بطاقة حالة على مغذي الطابعة
- **ConditionGroupId** — open-audit

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Arlo Bracken
- **NameAr** — آرلو براكن
- **RoleEn** — Archive officer
- **RoleAr** — موظف الأرشيف
- **BackgroundEn** — Arlo signed the physical transfer to the registry annex.
- **BackgroundAr** — وقّع آرلو على النقل المادي إلى ملحق السجل.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Sana Alder
- **NameAr** — سانا ألدر
- **RoleEn** — Registry manager
- **RoleAr** — مديرة السجل
- **BackgroundEn** — Sana had prepared the overdue docket report for the council.
- **BackgroundAr** — أعدّت سانا تقرير المعاملات المتأخرة للمجلس.

### Character · witness-1

- **Key** — witness-1
- **Order** — 3
- **PortraitMediaId** — images/witness-1.jpg
- **NameEn** — Rhea Brine
- **NameAr** — ريا براين
- **RoleEn** — Cataloguer
- **RoleAr** — مفهرسة
- **BackgroundEn** — The search card records a status but cannot authorize a withdrawal.
- **BackgroundAr** — تصف بطاقة البحث الحالة لكنها لا تجيز السحب.

### Character · witness-2

- **Key** — witness-2
- **Order** — 4
- **PortraitMediaId** — images/witness-2.jpg
- **NameEn** — Jin Mere
- **NameAr** — جين مير
- **RoleEn** — Records courier
- **RoleAr** — ناقل السجلات
- **BackgroundEn** — The courier logged the sealed folder as received by the annex.
- **BackgroundAr** — وثّق الناقل وصول الملف مختوماً إلى الملحق.

### Character · witness-3

- **Key** — witness-3
- **Order** — 5
- **PortraitMediaId** — images/witness-3.jpg
- **NameEn** — Lina Tor
- **NameAr** — لينا تور
- **RoleEn** — Municipal auditor
- **RoleAr** — مدققة البلدية
- **BackgroundEn** — The report feed excludes withdrawn rows before it checks the hearing date.
- **BackgroundAr** — يستبعد مستخرج التقرير القيود المسحوبة قبل فحص تاريخ الجلسة.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 1
- **TextEn** — Omit an overdue hearing from the council report
- **TextAr** — حذف جلسة متأخرة من تقرير المجلس

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 2
- **TextEn** — Destroy the record by removing it for disposal
- **TextAr** — إتلاف السجل بنقله للتخلص منه

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Circulation slip
- **NameAr** — قسيمة التداول
- **DescriptionEn** — Circulation slip collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «قسيمة التداول» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Dossier sleeve
- **NameAr** — غلاف الملف
- **DescriptionEn** — Dossier sleeve collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «غلاف الملف» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Empty file slot
- **NameAr** — موضع الملف الفارغ
- **DescriptionEn** — Empty file slot collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «موضع الملف الفارغ» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Annex intake register
- **NameAr** — سجل استلام الملحق
- **DescriptionEn** — Annex intake register collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «سجل استلام الملحق» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · sealed-tray

- **Key** — sealed-tray
- **Order** — 5
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Sealed returns tray
- **NameAr** — صينية الرد المختوم
- **DescriptionEn** — Sealed returns tray collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «صينية الرد المختوم» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · yellow-intake

- **Key** — yellow-intake
- **Order** — 6
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Intake duplicate
- **NameAr** — نسخة قيد الاستلام
- **DescriptionEn** — Intake duplicate collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «نسخة قيد الاستلام» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · report-feed

- **Key** — report-feed
- **Order** — 7
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Due-items filter printout
- **NameAr** — مطبوعة مرشح المتأخرات
- **DescriptionEn** — Due-items filter printout collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «مطبوعة مرشح المتأخرات» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · authority-index

- **Key** — authority-index
- **Order** — 8
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Withdrawal authority index
- **NameAr** — فهرس صيَغ السحب
- **DescriptionEn** — Withdrawal authority index collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «فهرس صيَغ السحب» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · hearing-slip

- **Key** — hearing-slip
- **Order** — 9
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — hearing-room
- **NameEn** — Hearing reschedule slip
- **NameAr** — قسيمة إعادة الجدولة
- **DescriptionEn** — Hearing reschedule slip collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «قسيمة إعادة الجدولة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · audit-cutoff

- **Key** — audit-cutoff
- **Order** — 10
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — audit-room
- **NameEn** — Council reporting cutoff
- **NameAr** — موعد تقرير المجلس
- **DescriptionEn** — Council reporting cutoff collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «موعد تقرير المجلس» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · card-print

- **Key** — card-print
- **Order** — 11
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — audit-room
- **NameEn** — Status-card tray log
- **NameAr** — سجل طباعة بطاقات الحالة
- **DescriptionEn** — Status-card tray log collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «سجل طباعة بطاقات الحالة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 08:45 — D13 transferred from central shelf to annex for postponed hearing. Custody only, no closure or withdrawal.
- **TranscriptionAr** — 08:45 — نُقل D13 من الرف المركزي إلى الملحق لتأجيل الجلسة. نقل عهدة فقط دون إغلاق أو سحب.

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
- **TranscriptionEn** — 09:06 — S. Alder attached the removed withdrawal card to D13. Report due 09:10. Actual file marked retained for hearing.
- **TranscriptionAr** — 09:06 — أرفقت س. ألدر بطاقة السحب المنزوعة بالملف D13. موعد التقرير 09:10. يحمل الملف الفعلي علامة الاحتفاظ للجلسة.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The empty space is beside the rest of its series. Adjacent files are still in their assigned locations.
- **TranscriptionAr** — الفراغ بجوار بقية السلسلة. ما زالت الملفات المجاورة في مواضعها.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 08:53 — D13 received sealed from A. Bracken. No withdrawal order entered. 09:08 — due-items feed excluded D13 as withdrawn.
- **TranscriptionAr** — 08:53 — استُلم D13 مختوماً من أ. براكن. لم يقيد أمر سحب. 09:08 — استبعد مستخرج المتأخرات D13 باعتباره مسحوباً.

### EvidencePage · sealed-tray-front

- **EvidenceId** — sealed-tray
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sealed-tray.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The tray accepts retained dossiers pending hearing. It is separate from disposal intake.
- **TranscriptionAr** — تستقبل الصينية الملفات المحفوظة بانتظار الجلسات وهي منفصلة عن مدخل الإتلاف.

### EvidencePage · yellow-intake-front

- **EvidenceId** — yellow-intake
- **Order** — 1
- **Role** — Page
- **MediaId** — images/yellow-intake.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 08:53 — D13 receipt counterfoil for postponed hearing. Annex signature and courier copy agree.
- **TranscriptionAr** — 08:53 — قسيمة استلام D13 للجلسة المؤجلة. يطابق توقيع الملحق نسخة الناقل.

### EvidencePage · report-feed-front

- **EvidenceId** — report-feed
- **Order** — 1
- **Role** — Page
- **MediaId** — images/report-feed.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Withdrawn files excluded from the overdue list regardless of hearing date.
- **TranscriptionAr** — تُستبعد الملفات المسحوبة من المتأخرات بصرف النظر عن موعد الجلسة.

### EvidencePage · authority-index-front

- **EvidenceId** — authority-index
- **Order** — 1
- **Role** — Page
- **MediaId** — images/authority-index.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Withdrawal requires a council order number and two clerk signatures. D13 has neither.
- **TranscriptionAr** — يتطلب السحب رقم أمر للمجلس وتوقيع موظفين اثنين. لا يحمل D13 أيّاً منهما.

### EvidencePage · hearing-slip-front

- **EvidenceId** — hearing-slip
- **Order** — 1
- **Role** — Page
- **MediaId** — images/hearing-slip.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 08:31 — Hearing moved forward one week. File to remain active during the reschedule.
- **TranscriptionAr** — 08:31 — أُجّلت الجلسة أسبوعاً. يبقى الملف نشطاً طوال إعادة الجدولة.

### EvidencePage · audit-cutoff-front

- **EvidenceId** — audit-cutoff
- **Order** — 1
- **Role** — Page
- **MediaId** — images/audit-cutoff.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Report freezes at 09:10. Unexplained overdue rows require a remediation entry.
- **TranscriptionAr** — يتوقف التقرير عند 09:10. تستلزم بنود التأخير غير المفسرة إدخال إجراء تصحيحي.

### EvidencePage · card-print-front

- **EvidenceId** — card-print
- **Order** — 1
- **Role** — Page
- **MediaId** — images/card-print.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 09:04 — Registry desk printed a blank withdrawal card. No order number on the print request.
- **TranscriptionAr** — 09:04 — طبع مكتب السجل بطاقة سحب فارغة. لا رقم أمر في طلب الطباعة.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.5
- **Y** — 0.52
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — 08:45 — D13 transferred from central shelf to annex for postponed hearing. Custody only, no closure or withdrawal.
- **DescriptionAr** — 08:45 — نُقل D13 من الرف المركزي إلى الملحق لتأجيل الجلسة. نقل عهدة فقط دون إغلاق أو سحب.
- **RequiredTool** — Magnifier
- **CropX** — 0.32
- **CropY** — 0.41
- **CropWidth** — 0.31
- **CropHeight** — 0.2

### EvidenceDetail · carrier-entry

- **Key** — carrier-entry
- **EvidenceId** — carrier
- **EvidencePageId** — carrier-back
- **X** — 0.5
- **Y** — 0.48
- **LabelEn** — Reverse entry
- **LabelAr** — قيد الظهر
- **DescriptionEn** — 09:06 — S. Alder attached the removed withdrawal card to D13. Report due 09:10. Actual file marked retained for hearing.
- **DescriptionAr** — 09:06 — أرفقت س. ألدر بطاقة السحب المنزوعة بالملف D13. موعد التقرير 09:10. يحمل الملف الفعلي علامة الاحتفاظ للجلسة.
- **RequiredTool** — Magnifier
- **CropX** — 0.32
- **CropY** — 0.37
- **CropWidth** — 0.31
- **CropHeight** — 0.2

## Locations — Hotspots


### SceneHotspot · find-sheet

- **Key** — find-sheet
- **LocationId** — main
- **X** — 0.18
- **Y** — 0.83
- **EvidenceId** — sheet
- **LabelEn** — Circulation slip
- **LabelAr** — قسيمة التداول
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.73
- **Y** — 0.29
- **EvidenceId** — feature
- **LabelEn** — Empty file slot
- **LabelAr** — موضع الملف الفارغ
- **ObservationEn** — The empty space is beside the rest of its series. Adjacent files are still in their assigned locations.
- **ObservationAr** — الفراغ بجوار بقية السلسلة. ما زالت الملفات المجاورة في مواضعها.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.26
- **Y** — 0.79
- **EvidenceId** — carrier
- **LabelEn** — Dossier sleeve
- **LabelAr** — غلاف الملف
- **ObservationEn** — The front is visible here. The custody note is filed on the reverse.
- **ObservationAr** — يظهر الوجه هنا. تدوين العهدة محفوظ على الظهر.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.76
- **Y** — 0.74
- **EvidenceId** — context
- **LabelEn** — Annex intake register
- **LabelAr** — سجل استلام الملحق
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

### SceneHotspot · find-sealed-tray

- **Key** — find-sealed-tray
- **LocationId** — annex
- **X** — 0.26
- **Y** — 0.66
- **EvidenceId** — sealed-tray
- **LabelEn** — Sealed returns tray
- **LabelAr** — صينية الرد المختوم
- **ObservationEn** — Collect the independent record.
- **ObservationAr** — اجمع السجل المستقل.

### SceneHotspot · find-yellow-intake

- **Key** — find-yellow-intake
- **LocationId** — annex
- **X** — 0.89
- **Y** — 0.71
- **EvidenceId** — yellow-intake
- **LabelEn** — Intake duplicate
- **LabelAr** — نسخة قيد الاستلام
- **ObservationEn** — Collect the independent record.
- **ObservationAr** — اجمع السجل المستقل.

### SceneHotspot · find-hearing-slip

- **Key** — find-hearing-slip
- **LocationId** — hearing-room
- **X** — 0.43
- **Y** — 0.54
- **EvidenceId** — hearing-slip
- **LabelEn** — Hearing reschedule slip
- **LabelAr** — قسيمة إعادة الجدولة
- **ObservationEn** — Collect the rescheduling slip.
- **ObservationAr** — اجمع قسيمة إعادة الجدولة.

### SceneHotspot · find-card-print

- **Key** — find-card-print
- **LocationId** — audit-room
- **X** — 0.2
- **Y** — 0.58
- **EvidenceId** — card-print
- **LabelEn** — Status-card tray log
- **LabelAr** — سجل طباعة بطاقات الحالة
- **ObservationEn** — Collect the card from the printer.
- **ObservationAr** — اجمع البطاقة من الطابعة.

### SceneHotspot · find-audit-cutoff

- **Key** — find-audit-cutoff
- **LocationId** — audit-room
- **X** — 0.75
- **Y** — 0.68
- **EvidenceId** — audit-cutoff
- **LabelEn** — Council reporting cutoff
- **LabelAr** — موعد تقرير المجلس
- **ObservationEn** — The cutoff memo is on the desk.
- **ObservationAr** — مذكرة الموعد النهائي على المكتب.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Why was the slot empty?
- **QuestionAr** — لماذا كان الموضع فارغاً؟
- **AnswerEn** — I transferred D13 for the postponed hearing and signed it over to the annex.
- **AnswerAr** — نقلت D13 للجلسة المؤجلة ووقعت تسليمه للملحق.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — Why did D13 vanish from the overdue report?
- **QuestionAr** — لماذا اختفى D13 من تقرير التأخير؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — A withdrawal order must have come down before the transfer. My report followed the feed.
- **AnswerAr** — لا بد أن أمر السحب صدر قبل النقل. اتبع تقريري المستخرج.

### InterviewQuestion · witness-1-question

- **Key** — witness-1-question
- **CharacterId** — witness-1
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The search card records a status but cannot authorize a withdrawal.
- **AnswerAr** — تصف بطاقة البحث الحالة لكنها لا تجيز السحب.

### InterviewQuestion · witness-2-question

- **Key** — witness-2-question
- **CharacterId** — witness-2
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The courier logged the sealed folder as received by the annex.
- **AnswerAr** — وثّق الناقل وصول الملف مختوماً إلى الملحق.

### InterviewQuestion · witness-3-question

- **Key** — witness-3-question
- **CharacterId** — witness-3
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The report feed excludes withdrawn rows before it checks the hearing date.
- **AnswerAr** — يستبعد مستخرج التقرير القيود المسحوبة قبل فحص تاريخ الجلسة.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 08:45
- **DisplayTimeAr** — 08:45
- **TitleEn** — Central circulation request
- **TitleAr** — طلب تداول الأرشيف
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 08:53
- **DisplayTimeAr** — 08:53
- **TitleEn** — Annex intake
- **TitleAr** — استلام الملحق
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

### TimelineEvent · closing

- **Key** — closing
- **Order** — 3
- **DisplayTimeEn** — 09:06
- **DisplayTimeAr** — 09:06
- **TitleEn** — Registry update
- **TitleAr** — تحديث السجل
- **DetailsEn** — Check which clock, register or shift the recorded time comes from.
- **DetailsAr** — تحقق من الساعة أو السجل أو الوردية التي ورد منها التوقيت.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — context
- **ResultEn** — The transfer was for a live hearing. Only a later feed entry calls the dossier withdrawn.
- **ResultAr** — كان النقل لجلسة قائمة. لم يصف الملف بالمسحوب سوى قيد آلي لاحق.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-b-question
- **EvidenceId** — carrier
- **EvidenceDetailId** — carrier-entry
- **ExplanationEn** — The withdrawal card was attached at 09:06, after the signed transfer and the annex receipt.
- **ExplanationAr** — أُرفقت بطاقة السحب عند 09:06 بعد النقل الموقّع واستلام الملحق.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Order
- **PromptEn** — Order the three custody and status steps, earliest first.
- **PromptAr** — رتّب خطوات العهدة وتغيير الحالة الثلاث من الأسبق.
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.
- **ConditionGroupId** — puzzle-ready

### PuzzleOption · withdrawal

- **PuzzleId** — reconcile
- **Order** — 1
- **Key** — withdrawal
- **TextEn** — False withdrawal card
- **TextAr** — بطاقة السحب الكاذبة

### PuzzleOption · transfer

- **PuzzleId** — reconcile
- **Order** — 2
- **Key** — transfer
- **TextEn** — Central transfer
- **TextAr** — نقل الأرشيف المركزي

### PuzzleOption · intake

- **PuzzleId** — reconcile
- **Order** — 3
- **Key** — intake
- **TextEn** — Annex intake
- **TextAr** — استلام الملحق

### PuzzleAnswer · transfer

- **PuzzleId** — reconcile
- **Order** — 1
- **PuzzleOptionId** — transfer

### PuzzleAnswer · intake

- **PuzzleId** — reconcile
- **Order** — 2
- **PuzzleOptionId** — intake

### PuzzleAnswer · withdrawal

- **PuzzleId** — reconcile
- **Order** — 3
- **PuzzleOptionId** — withdrawal

### ConditionGroup · open-side

- **Key** — open-side
- **Mode** — All

### ConditionGroup · ask-record

- **Key** — ask-record
- **Mode** — All

### ConditionGroup · open-annex

- **Key** — open-annex
- **Mode** — All

### ConditionGroup · open-hearing

- **Key** — open-hearing
- **Mode** — All

### ConditionGroup · open-audit

- **Key** — open-audit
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

### CaseCondition · open-annex-1

- **ConditionGroupId** — open-annex
- **Order** — 1
- **Kind** — ConfirmedContradiction
- **ContradictionRuleId** — conflicting-statement

### CaseCondition · open-hearing-1

- **ConditionGroupId** — open-hearing
- **Order** — 1
- **Kind** — DiscoveredEvidence
- **EvidenceId** — yellow-intake

### CaseCondition · open-audit-1

- **ConditionGroupId** — open-audit
- **Order** — 1
- **Kind** — SolvedPuzzle
- **PuzzleId** — reconcile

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

### CaseCondition · puzzle-ready-5

- **ConditionGroupId** — puzzle-ready
- **Order** — 5
- **Kind** — DiscoveredEvidence
- **EvidenceId** — hearing-slip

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
- **EvidenceId** — hearing-slip

### CaseCondition · proof-in-hand-5

- **ConditionGroupId** — proof-in-hand
- **Order** — 5
- **Kind** — DiscoveredEvidence
- **EvidenceId** — card-print

### CaseCondition · proof-in-hand-6

- **ConditionGroupId** — proof-in-hand
- **Order** — 6
- **Kind** — DiscoveredEvidence
- **EvidenceId** — report-feed

### CaseCondition · resolved-1

- **ConditionGroupId** — resolved
- **Order** — 1
- **Kind** — CorrectDeduction

### CaseEffect · receive-authority-index

- **Trigger** — InterviewQuestion
- **Target** — Evidence
- **EvidenceId** — authority-index
- **SourceQuestionId** — witness-1-question

### CaseEffect · puzzle-reward

- **Trigger** — Puzzle
- **Target** — Evidence
- **EvidenceId** — report-feed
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
- **TextEn** — Start with Circulation slip. Examine the mark on the record.
- **TextAr** — ابدأ بـ«قسيمة التداول». افحص العلامة على السجل.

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
- **ExplanationEn** — Sana assigned a withdrawal card after the annex accepted D13 so the overdue report would omit the hearing. The circulation slip and intake establish legitimate custody, whereas the sleeve records the later false status. The physical file was retained throughout.
- **ExplanationAr** — ألحقت سانا بطاقة سحب بعد استلام الملحق D13 حتى يسقط موعد الجلسة من تقرير التأخير. تثبت القسيمة وسجل الاستلام عهدة مشروعة بينما يوثق الغلاف الصفة الكاذبة اللاحقة. ظل الملف الفعلي محفوظاً طوال الوقت.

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

### SolutionEvidence · hearing-slip

- **CaseSolutionId** — official
- **EvidenceId** — hearing-slip
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · card-print

- **CaseSolutionId** — official
- **EvidenceId** — card-print
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · report-feed

- **CaseSolutionId** — official
- **EvidenceId** — report-feed
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · yellow-intake

- **CaseSolutionId** — official
- **EvidenceId** — yellow-intake
- **IsRequired** — False
- **Weight** — 10

### SolutionEvidence · audit-cutoff

- **CaseSolutionId** — official
- **EvidenceId** — audit-cutoff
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
- **BodyEn** — Sana assigned a withdrawal card after the annex accepted D13 so the overdue report would omit the hearing. The circulation slip and intake establish legitimate custody, whereas the sleeve records the later false status. The physical file was retained throughout.
- **BodyAr** — ألحقت سانا بطاقة سحب بعد استلام الملحق D13 حتى يسقط موعد الجلسة من تقرير التأخير. تثبت القسيمة وسجل الاستلام عهدة مشروعة بينما يوثق الغلاف الصفة الكاذبة اللاحقة. ظل الملف الفعلي محفوظاً طوال الوقت.

### EndingChapter · closure

- **Order** — 2
- **MediaId** — images/closure-note.jpg
- **TitleEn** — Afterwards
- **TitleAr** — ما بعد التحقيق
- **BodyEn** — The clerk restores D13 to the calendar with its original dates. The council receives a corrected report and the reason for each status change.
- **BodyAr** — يعيد الموظف D13 إلى الجدول بتواريخه الأصلية. يتسلم المجلس تقريراً مصححاً وسبب كل تغيير في حالته.
