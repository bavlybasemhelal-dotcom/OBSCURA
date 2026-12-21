# إدخال بيت المرايا في استوديو OBSCURA

1. ادخل من `/Admin/Login`. افتح `/Admin/Categories` وأنشئ التصنيف بالمفتاح **obs-h03-category** والاسم **Family Archive / أرشيف العائلة**.
2. افتح `/Admin/Cases/Create` وأنشئ المسودة بالقيم في Metadata أدناه. استخدم الرمز **OBS-H03** والرابط **obs-h03**.
3. من صفحة القضية افتح Media على `/Admin/Cases/{caseId}/Media`. ارفع الصور التالية واختر الدور والوصول والنص البديل لكل صورة.
4. احفظ سجلات Studio بالترتيب أدناه. اختَر السجل بالاسم أو بالمفتاح المعروض. لا تلصق المفاتيح في حقول GUID. اضبط الشروط التابعة بعد حفظ الجداول التي تشير إليها ثم ارجع لتعيين المجموعة لصاحبها.
5. افتح `/Admin/Cases/{caseId}/Studio/validate`، ثم Playtest على `/Admin/Cases/{caseId}/Playtest/Room`. بعد التحقق انشر ثم استخدم حساب User للعب.

| الملف | الدور | الوصول | Alt EN | Alt AR |
|---|---|---|---|---|
| images/cover.jpg | Cover | PublicCase | Framed family photograph and its reflection in a pale green mirrored parlour | صورة عائلية بإطار مع انعكاسها في مرآة الردهة الخضراء الفاتحة |
| images/opening.jpg | Story | PublicCase | Framed family photograph and its reflection in a pale green mirrored parlour | صورة عائلية بإطار مع انعكاسها في مرآة الردهة الخضراء الفاتحة |
| images/main.jpg | Panorama | PublicCase | Loan record and mirrored family display in a parlour | سجل إعارة وعرض عائلي أمام المرايا |
| images/side.jpg | Panorama | PublicCase | Blue wallet and inventory in the family archive | حافظة زرقاء وجرد في أرشيف العائلة |
| images/staff-a.jpg | Portrait | PublicCase | Portrait of Irene Nook | صورة آيرين نوك |
| images/staff-b.jpg | Portrait | PublicCase | Portrait of Jonah Elm | صورة جونا إلم |
| images/sheet.jpg | Evidence | PublicCase | Display loan record | سجل إعارة العرض |
| images/carrier-front.jpg | Evidence | PublicCase | Front of Photo wallet | وجه حافظة الصور |
| images/carrier-back.jpg | Evidence | LockedDetail | Reverse of Photo wallet | ظهر حافظة الصور |
| images/feature.jpg | Evidence | PublicCase | Mirrored photo display | عرض الصور أمام المرايا |
| images/context.jpg | Evidence | PublicCase | Shared inventory page | صفحة الجرد المشترك |
| images/ending.jpg | Ending | Solution | Family photograph returned to shared custody | الصورة العائلية وقد عادت إلى العهدة المشتركة |
| images/witness-1.jpg | Portrait | PublicCase | Portrait of Bao Rush | صورة باو رَش |
| images/witness-2.jpg | Portrait | PublicCase | Portrait of Adela Drift | صورة أديلا دريفت |
| images/witness-3.jpg | Portrait | PublicCase | Portrait of Imani Rill | صورة إيماني ريل |
| images/annex.jpg | Panorama | PublicCase | Mounted family photograph and a paper receipt | صورة عائلية مركّبة وإيصال ورقي |
| images/mounted-print.jpg | Evidence | LockedDetail | Mounted photograph | الصورة المركّبة |
| images/trust-receipt.jpg | Evidence | LockedDetail | Trust expense receipt | إيصال نفقة الصندوق |
| images/escrow-note.jpg | Evidence | LockedDetail | Authored case record: Escrow note | سجل مؤلف للقضية: مذكرة الضمان |
| images/branch-budget.jpg | Evidence | LockedDetail | Authored case record: Branch budget sheet | سجل مؤلف للقضية: كشف ميزانية الفرع |
| images/parlour-plan.jpg | Evidence | LockedDetail | Authored case record: Parlour floor plan | سجل مؤلف للقضية: مخطط الصالة |
| images/one-print-inventory.jpg | Evidence | LockedDetail | Authored case record: Print accession line | سجل مؤلف للقضية: قيد تسجيل المطبوعة |
| images/return-witness.jpg | Evidence | LockedDetail | Authored case record: Return witness note | سجل مؤلف للقضية: مذكرة شاهد الرد |
| images/closure-note.jpg | Ending | Solution | Authored case record: Closure note | سجل مؤلف للقضية: مذكرة إغلاق |

## Metadata


### Case · case

- **Code** — OBS-H03
- **Slug** — obs-h03
- **Difficulty** — Hard
- **CoverMediaId** — images/cover.jpg
- **TitleEn** — The House of Mirrors
- **TitleAr** — بيت المرايا
- **SummaryEn** — Two branches of the Rowanwell family present conflicting claims to photographs displayed in their mirrored former reception room. The same initials appear on a loan docket and a cabinet inventory.
- **SummaryAr** — يعرض فرعان من عائلة روانويل ادعاءين متعارضين بشأن صور في صالة استقبالهم القديمة ذات المرايا. تظهر الأحرف المختصرة نفسها على مذكرة إعارة وجرد خزانة.
- **BriefingEn** — Distinguish custody of a photograph from its ownership and identify who recorded a transfer that never occurred.
- **BriefingAr** — ميّز بين عهدة الصورة وملكيتها وحدد من قيد نقلاً لم يحدث.

## Story


### StoryChapter · arrival

- **Order** — 1
- **MediaId** — images/opening.jpg
- **TitleEn** — A Photograph Seen Twice
- **TitleAr** — صورة تُرى مرتين
- **BodyEn** — Visitors to the old Rowanwell reception room could see the same framed photograph on the wall and in the mirror. After a conservation invoice prompted two branches of the family to review their accounts, they arrived carrying competing records. Both were sure that their paperwork explained who owned the print on display.

The same initials appeared on a loan docket and a cabinet inventory. Imani Rill, the mediator, asked for an unbroken inventory record before trying to settle either claim. Irene Nook knew the family archive, Jonah Elm worked with the estate papers, and the photographer and conservator had seen the print at different points in its life on display.

The mirrored room tells you where the print is today. The archive may tell you who received it at some earlier point. A person who handled an object may have been responsible for its care, for its return, or for signing that it was present. Find out which of those things the docket and inventory were meant to record.

Begin in the parlour and compare the display with the loan entry. Carry the question into the family archive and follow the records from hand to hand. The mediator needs to know whether the supposed transfer actually happened before deciding how to account for the photograph.
- **BodyAr** — من الردهة القديمة في بيت عائلة روانويل يستطيع الزائر رؤية الصورة نفسها على الجدار وفي المرآة. بعدما دفعت فاتورة الحفظ فرعين من العائلة إلى مراجعة حساباتهما، حضر الطرفان بأوراق متعارضة. وكان كل منهما واثقًا أن أوراقه تفسّر لمن تعود الصورة المعروضة.

ظهرت الأحرف الأولى نفسها في قيد إعارة وجرد خزانة. طلبت إيماني ريل، الوسيطة، سلسلة متصلة من قيود الجرد قبل النظر في الادعاءين. تعرف آيرين نوك أرشيف العائلة، ويعمل جونا إلم على أوراق التركة، أما المصور ومختصة الحفظ فقد شاهدا الصورة في مراحل مختلفة من عرضها.

تخبرك الردهة ذات المرايا أين توجد الصورة اليوم. قد يبيّن الأرشيف من تسلّمها في وقت سابق. وقد يتعامل شخص مع صورة لأنه يحفظها أو يرجعها أو يوقّع على وجودها في مكانها. حدّد أيّ إجراء كان يُفترض أن يسجّله قيد الإعارة أو جرد الخزانة.

ابدأ في الردهة وقارن العرض بقيد الإعارة. خذ السؤال إلى أرشيف العائلة وتتبّع من تداول السجلات. تحتاج الوسيطة إلى معرفة ما إذا كان النقل المدوَّن قد حدث فعلًا قبل أن تقرر كيف توثّق وضع الصورة.

## Locations


### Location · main

- **Key** — main
- **Order** — 1
- **PanoramaMediaId** — images/main.jpg
- **StartsAccessible** — True
- **TitleEn** — Mirrored parlour
- **TitleAr** — صالة المرايا
- **DescriptionEn** — Loan record and mirrored family display in a parlour
- **DescriptionAr** — سجل إعارة وعرض عائلي أمام المرايا

### Location · side

- **Key** — side
- **Order** — 2
- **PanoramaMediaId** — images/side.jpg
- **StartsAccessible** — False
- **TitleEn** — Family archive
- **TitleAr** — أرشيف العائلة
- **DescriptionEn** — Blue wallet and inventory in the family archive
- **DescriptionAr** — حافظة زرقاء وجرد في أرشيف العائلة
- **ConditionGroupId** — open-side

### Location · annex

- **Key** — annex
- **Order** — 3
- **PanoramaMediaId** — images/annex.jpg
- **StartsAccessible** — False
- **TitleEn** — Conservation annex
- **TitleAr** — ملحق الترميم
- **DescriptionEn** — Mounted family photograph and a paper receipt
- **DescriptionAr** — صورة عائلية مركّبة وإيصال ورقي
- **ConditionGroupId** — open-annex

## Characters


### Character · staff-a

- **Key** — staff-a
- **Order** — 1
- **PortraitMediaId** — images/staff-a.jpg
- **NameEn** — Irene Nook
- **NameAr** — آيرين نوك
- **RoleEn** — Family archivist
- **RoleAr** — أمينة أرشيف العائلة
- **BackgroundEn** — Irene maintains the shared photographic inventory.
- **BackgroundAr** — تدير آيرين جرد الصور المشترك.

### Character · staff-b

- **Key** — staff-b
- **Order** — 2
- **PortraitMediaId** — images/staff-b.jpg
- **NameEn** — Jonah Elm
- **NameAr** — جونا إلم
- **RoleEn** — Estate secretary
- **RoleAr** — سكرتير التركة
- **BackgroundEn** — Jonah prepared the branch accounts for division.
- **BackgroundAr** — أعدّ جونا حسابات الفروع للقسمة.

### Character · witness-1

- **Key** — witness-1
- **Order** — 3
- **PortraitMediaId** — images/witness-1.jpg
- **NameEn** — Bao Rush
- **NameAr** — باو رَش
- **RoleEn** — Display photographer
- **RoleAr** — مصور المعرض
- **BackgroundEn** — The photographer can match the reflection to the original mount by a single corner crease.
- **BackgroundAr** — يمكن للمصور مطابقة الانعكاس مع الأصل بأثر طيّة واحدة عند الزاوية.

### Character · witness-2

- **Key** — witness-2
- **Order** — 4
- **PortraitMediaId** — images/witness-2.jpg
- **NameEn** — Adela Drift
- **NameAr** — أديلا دريفت
- **RoleEn** — Photograph conservator
- **RoleAr** — مرممة الصور
- **BackgroundEn** — The conservation intake recorded one original print and no duplicate inventory entry.
- **BackgroundAr** — أثبت قيد الترميم مطبوعة أصلية واحدة بلا قيد مكرر.

### Character · witness-3

- **Key** — witness-3
- **Order** — 5
- **PortraitMediaId** — images/witness-3.jpg
- **NameEn** — Imani Rill
- **NameAr** — إيماني ريل
- **RoleEn** — Estate mediator
- **RoleAr** — وسيطة التركة
- **BackgroundEn** — The trust paid an invoice separately from the division accounts.
- **BackgroundAr** — سدد الصندوق فاتورة مستقلة عن حسابات القسمة.

### CharacterRelationship · shift

- **FromCharacterId** — staff-a
- **ToCharacterId** — staff-b
- **LabelEn** — Worked on the same handover
- **LabelAr** — عملا على التسليم نفسه

### MotiveOption · motive-x

- **Key** — motive-x
- **Order** — 2
- **TextEn** — Count borrowed property toward one branch’s restoration contribution
- **TextAr** — احتساب المعار ضمن مساهمة أحد الفروع في الترميم

### MotiveOption · motive-y

- **Key** — motive-y
- **Order** — 1
- **TextEn** — Split ownership because the display photograph appears twice
- **TextAr** — تقسيم الملكية لظهور الصورة مرتين في العرض

## Evidence


### Evidence · sheet

- **Key** — sheet
- **Order** — 1
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Display loan record
- **NameAr** — سجل إعارة العرض
- **DescriptionEn** — Display loan record collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «سجل إعارة العرض» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · carrier

- **Key** — carrier
- **Order** — 2
- **Kind** — Document
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Photo wallet
- **NameAr** — حافظة الصور
- **DescriptionEn** — Photo wallet collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «حافظة الصور» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · feature

- **Key** — feature
- **Order** — 3
- **Kind** — Photograph
- **StartsAvailable** — False
- **LocationId** — main
- **NameEn** — Mirrored photo display
- **NameAr** — عرض الصور أمام المرايا
- **DescriptionEn** — Mirrored photo display collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «عرض الصور أمام المرايا» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · context

- **Key** — context
- **Order** — 4
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — side
- **NameEn** — Shared inventory page
- **NameAr** — صفحة الجرد المشترك
- **DescriptionEn** — Shared inventory page collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «صفحة الجرد المشترك» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · mounted-print

- **Key** — mounted-print
- **Order** — 5
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Mounted photograph
- **NameAr** — الصورة المركّبة
- **DescriptionEn** — Mounted photograph collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «الصورة المركّبة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · trust-receipt

- **Key** — trust-receipt
- **Order** — 6
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Trust expense receipt
- **NameAr** — إيصال نفقة الصندوق
- **DescriptionEn** — Trust expense receipt collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «إيصال نفقة الصندوق» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · escrow-note

- **Key** — escrow-note
- **Order** — 7
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Escrow note
- **NameAr** — مذكرة الضمان
- **DescriptionEn** — Escrow note collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «مذكرة الضمان» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · branch-budget

- **Key** — branch-budget
- **Order** — 8
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Branch budget sheet
- **NameAr** — كشف ميزانية الفرع
- **DescriptionEn** — Branch budget sheet collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «كشف ميزانية الفرع» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · parlour-plan

- **Key** — parlour-plan
- **Order** — 9
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Parlour floor plan
- **NameAr** — مخطط الصالة
- **DescriptionEn** — Parlour floor plan collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «مخطط الصالة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · one-print-inventory

- **Key** — one-print-inventory
- **Order** — 10
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Print accession line
- **NameAr** — قيد تسجيل المطبوعة
- **DescriptionEn** — Print accession line collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «قيد تسجيل المطبوعة» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### Evidence · return-witness

- **Key** — return-witness
- **Order** — 11
- **Kind** — Record
- **StartsAvailable** — False
- **LocationId** — annex
- **NameEn** — Return witness note
- **NameAr** — مذكرة شاهد الرد
- **DescriptionEn** — Return witness note collected during the inquiry. Inspect the page for the record.
- **DescriptionAr** — جُمع «مذكرة شاهد الرد» أثناء التحقيق. افحص الصفحة لقراءة قيده.

### EvidencePage · sheet-front

- **EvidenceId** — sheet
- **Order** — 1
- **Role** — Page
- **MediaId** — images/sheet.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — 12:15 — P6 placed with West Branch for a single exhibition. Return after close. Title and reproduction rights reserved to the joint trust.
- **TranscriptionAr** — 12:15 — أُعيرت P6 للفرع الغربي لمعرض واحد. تُعاد بعد الإغلاق. يحتفظ الصندوق المشترك بالملكية وحقوق النسخ.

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
- **TranscriptionEn** — 12:36 — J. Elm entered P6 as West Branch property. Account note: count as branch contribution to restoration expenses.
- **TranscriptionAr** — 12:36 — قيّد ج. إلم الصورة P6 ملكاً للفرع الغربي. ملاحظة الحساب: تحتسب مساهمة للفرع في مصاريف الترميم.

### EvidencePage · feature-front

- **EvidenceId** — feature
- **Order** — 1
- **Role** — Page
- **MediaId** — images/feature.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — One photograph appears twice in the old salon view because of the angled mirror.
- **TranscriptionAr** — تظهر صورة واحدة مرتين في مشهد الصالة القديمة بسبب ميل المرآة.

### EvidencePage · context-front

- **EvidenceId** — context
- **Order** — 1
- **Role** — Page
- **MediaId** — images/context.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — End-of-day check — P6 returned to the shared cabinet and signed for by both branches.
- **TranscriptionAr** — فحص نهاية اليوم — أُعيدت P6 إلى الخزانة المشتركة ووقع الفرعان بالاستلام.

### EvidencePage · mounted-print-front

- **EvidenceId** — mounted-print
- **Order** — 1
- **Role** — Page
- **MediaId** — images/mounted-print.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The crease at one corner aligns with the reflected corner in the parlour photograph.
- **TranscriptionAr** — تطابق طيّة إحدى الزوايا زاويتها المنعكسة في صورة الصالة.

### EvidencePage · trust-receipt-front

- **EvidenceId** — trust-receipt
- **Order** — 1
- **Role** — Page
- **MediaId** — images/trust-receipt.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The joint trust paid actual conservation costs. No branch credit was posted for loaned items.
- **TranscriptionAr** — دفع الصندوق المشترك تكاليف الترميم الفعلية. لم يُسجل أي رصيد لفرع عن إعارة.

### EvidencePage · escrow-note-front

- **EvidenceId** — escrow-note
- **Order** — 1
- **Role** — Page
- **MediaId** — images/escrow-note.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — A transfer of title would require both branches to sign a new trust note. No such note exists for P6.
- **TranscriptionAr** — يتطلب نقل الملكية توقيع الفرعين على مذكرة صندوق جديدة. لا توجد مذكرة كهذه تخص P6.

### EvidencePage · branch-budget-front

- **EvidenceId** — branch-budget
- **Order** — 1
- **Role** — Page
- **MediaId** — images/branch-budget.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — An item counted as a contribution reduces later cash owed by that branch.
- **TranscriptionAr** — يؤدي قيد قطعة مساهمةً إلى خفض النقد المستحق لاحقاً على الفرع.

### EvidencePage · parlour-plan-front

- **EvidenceId** — parlour-plan
- **Order** — 1
- **Role** — Page
- **MediaId** — images/parlour-plan.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — The mirror faces the display mount at an angle and reflects the same stand across the camera’s view.
- **TranscriptionAr** — تقابل المرآة حامل العرض بميل وتعكس الحامل نفسه في مجال التصوير.

### EvidencePage · one-print-inventory-front

- **EvidenceId** — one-print-inventory
- **Order** — 1
- **Role** — Page
- **MediaId** — images/one-print-inventory.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — A single photographic print was accessioned as P6, with no additional negative received.
- **TranscriptionAr** — سُجلت مطبوعة واحدة تحت P6 دون استلام سلبية إضافية.

### EvidencePage · return-witness-front

- **EvidenceId** — return-witness
- **Order** — 1
- **Role** — Page
- **MediaId** — images/return-witness.jpg
- **SupportedTools** — Magnifier, Scanner, Compare
- **TranscriptionEn** — Both branches saw the same print replaced in the shared cabinet after the display.
- **TranscriptionAr** — شاهد الفرعان إعادة المطبوعة نفسها إلى الخزانة المشتركة بعد العرض.

### EvidenceDetail · sheet-entry

- **Key** — sheet-entry
- **EvidenceId** — sheet
- **EvidencePageId** — sheet-front
- **X** — 0.52
- **Y** — 0.48
- **LabelEn** — Recorded entry
- **LabelAr** — القيد المدوّن
- **DescriptionEn** — 12:15 — P6 placed with West Branch for a single exhibition. Return after close. Title and reproduction rights reserved to the joint trust.
- **DescriptionAr** — 12:15 — أُعيرت P6 للفرع الغربي لمعرض واحد. تُعاد بعد الإغلاق. يحتفظ الصندوق المشترك بالملكية وحقوق النسخ.
- **RequiredTool** — Magnifier
- **CropX** — 0.34
- **CropY** — 0.37
- **CropWidth** — 0.31
- **CropHeight** — 0.2

### EvidenceDetail · carrier-entry

- **Key** — carrier-entry
- **EvidenceId** — carrier
- **EvidencePageId** — carrier-back
- **X** — 0.5
- **Y** — 0.52
- **LabelEn** — Reverse entry
- **LabelAr** — قيد الظهر
- **DescriptionEn** — 12:36 — J. Elm entered P6 as West Branch property. Account note: count as branch contribution to restoration expenses.
- **DescriptionAr** — 12:36 — قيّد ج. إلم الصورة P6 ملكاً للفرع الغربي. ملاحظة الحساب: تحتسب مساهمة للفرع في مصاريف الترميم.
- **RequiredTool** — Magnifier
- **CropX** — 0.32
- **CropY** — 0.41
- **CropWidth** — 0.31
- **CropHeight** — 0.2

## Locations — Hotspots


### SceneHotspot · find-sheet

- **Key** — find-sheet
- **LocationId** — main
- **X** — 0.29
- **Y** — 0.84
- **EvidenceId** — sheet
- **LabelEn** — Display loan record
- **LabelAr** — سجل إعارة العرض
- **ObservationEn** — The record is within reach. Collect it to read the entry.
- **ObservationAr** — السجل في المتناول. اجمعه لقراءة القيد.

### SceneHotspot · find-feature

- **Key** — find-feature
- **LocationId** — main
- **X** — 0.84
- **Y** — 0.43
- **EvidenceId** — feature
- **LabelEn** — Mirrored photo display
- **LabelAr** — عرض الصور أمام المرايا
- **ObservationEn** — One photograph appears twice in the old salon view because of the angled mirror.
- **ObservationAr** — تظهر صورة واحدة مرتين في مشهد الصالة القديمة بسبب ميل المرآة.

### SceneHotspot · find-carrier

- **Key** — find-carrier
- **LocationId** — side
- **X** — 0.28
- **Y** — 0.68
- **EvidenceId** — carrier
- **LabelEn** — Photo wallet
- **LabelAr** — حافظة الصور
- **ObservationEn** — The front is visible here. The custody note is filed on the reverse.
- **ObservationAr** — يظهر الوجه هنا. تدوين العهدة محفوظ على الظهر.

### SceneHotspot · find-context

- **Key** — find-context
- **LocationId** — side
- **X** — 0.79
- **Y** — 0.7
- **EvidenceId** — context
- **LabelEn** — Shared inventory page
- **LabelAr** — صفحة الجرد المشترك
- **ObservationEn** — This independent record belongs with the case timeline.
- **ObservationAr** — ينتمي هذا السجل المستقل إلى التسلسل الزمني للقضية.

### SceneHotspot · find-mounted-print

- **Key** — find-mounted-print
- **LocationId** — annex
- **X** — 0.38
- **Y** — 0.73
- **EvidenceId** — mounted-print
- **LabelEn** — Mounted photograph
- **LabelAr** — الصورة المركّبة
- **ObservationEn** — Collect the independent record.
- **ObservationAr** — اجمع السجل المستقل.

### SceneHotspot · find-trust-receipt

- **Key** — find-trust-receipt
- **LocationId** — annex
- **X** — 0.8
- **Y** — 0.73
- **EvidenceId** — trust-receipt
- **LabelEn** — Trust expense receipt
- **LabelAr** — إيصال نفقة الصندوق
- **ObservationEn** — Collect the independent record.
- **ObservationAr** — اجمع السجل المستقل.

## Interrogation


### InterviewQuestion · staff-a-question

- **Key** — staff-a-question
- **CharacterId** — staff-a
- **Order** — 1
- **QuestionEn** — Were there two prints?
- **QuestionAr** — هل وُجدت نسختان؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The salon image has a reflection. The archive has one print with inventory number P6.
- **AnswerAr** — يظهر انعكاس في صورة الصالة. في الأرشيف مطبوعة واحدة برقم P6.

### InterviewQuestion · staff-b-question

- **Key** — staff-b-question
- **CharacterId** — staff-b
- **Order** — 1
- **QuestionEn** — How did you enter P6?
- **QuestionAr** — كيف قيدت P6؟
- **AnswerEn** — As a loan while it was out. The accounts did not change ownership.
- **AnswerAr** — كإعارة أثناء خروجها. لم يغيّر الحساب الملكية.

### InterviewQuestion · witness-1-question

- **Key** — witness-1-question
- **CharacterId** — witness-1
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The photographer can match the reflection to the original mount by a single corner crease.
- **AnswerAr** — يمكن للمصور مطابقة الانعكاس مع الأصل بأثر طيّة واحدة عند الزاوية.

### InterviewQuestion · witness-2-question

- **Key** — witness-2-question
- **CharacterId** — witness-2
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The conservation intake recorded one original print and no duplicate inventory entry.
- **AnswerAr** — أثبت قيد الترميم مطبوعة أصلية واحدة بلا قيد مكرر.

### InterviewQuestion · witness-3-question

- **Key** — witness-3-question
- **CharacterId** — witness-3
- **Order** — 1
- **QuestionEn** — What can your own record confirm?
- **QuestionAr** — ماذا يؤكد سجلك؟
- **ConditionGroupId** — ask-record
- **AnswerEn** — The trust paid an invoice separately from the division accounts.
- **AnswerAr** — سدد الصندوق فاتورة مستقلة عن حسابات القسمة.

### TimelineEvent · initial

- **Key** — initial
- **Order** — 1
- **DisplayTimeEn** — 12:15
- **DisplayTimeAr** — 12:15
- **TitleEn** — Display agreement
- **TitleAr** — اتفاق العرض
- **DetailsEn** — Check the case records for the source and stated time.
- **DetailsAr** — راجع سجلات القضية للتحقق من المصدر والوقت المدوّن.

### TimelineEvent · later

- **Key** — later
- **Order** — 2
- **DisplayTimeEn** — 12:36
- **DisplayTimeAr** — 12:36
- **TitleEn** — Branch account update
- **TitleAr** — تحديث حساب الفرع
- **DetailsEn** — Look for an independent record. Compare the two events before deciding who acted.
- **DetailsAr** — ابحث عن سجل مستقل وقارن الحدثين قبل الحكم على الفاعل.

### TimelineEvent · closing

- **Key** — closing
- **Order** — 3
- **DisplayTimeEn** — 18:00
- **DisplayTimeAr** — 18:00
- **TitleEn** — Joint closing check
- **TitleAr** — الفحص المشترك عند الإغلاق
- **DetailsEn** — Check which clock, register or shift the recorded time comes from.
- **DetailsAr** — تحقق من الساعة أو السجل أو الوردية التي ورد منها التوقيت.

## Rules


### ComparisonRule · compare-records

- **FirstEvidenceId** — sheet
- **SecondEvidenceId** — context
- **ResultEn** — The return and the display loan identify one shared original. Neither record includes a transfer of title.
- **ResultAr** — يحدد سجل الرد والإعارة أصلاً مشتركاً واحداً. لا يشتمل أي منهما على نقل للملكية.

### ContradictionRule · conflicting-statement

- **InterviewQuestionId** — staff-a-question
- **EvidenceId** — carrier
- **EvidenceDetailId** — carrier-entry
- **ExplanationEn** — The wallet’s property entry contradicts Jonah’s statement that he left the line as a loan.
- **ExplanationAr** — يناقض قيد الملكية في الحافظة قول جونا إنه أبقى السطر إعارة.

### Puzzle · reconcile

- **Key** — reconcile
- **Order** — 1
- **Kind** — Choice
- **PromptEn** — Which record describes the right retained by the trust?
- **PromptAr** — أي سجل يصف الحق المحتفظ به للصندوق؟
- **SuccessEn** — The answer agrees with the available records.
- **SuccessAr** — تتفق الإجابة مع السجلات المتاحة.
- **ConditionGroupId** — puzzle-ready

### PuzzleOption · alternate

- **PuzzleId** — reconcile
- **Order** — 1
- **Key** — alternate
- **TextEn** — Salon photograph
- **TextAr** — صورة الصالة

### PuzzleOption · record-match

- **PuzzleId** — reconcile
- **Order** — 2
- **Key** — record-match
- **TextEn** — Display loan
- **TextAr** — إعارة العرض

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
- **Kind** — MadeComparison
- **ComparisonRuleId** — compare-records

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
- **EvidenceId** — escrow-note

### CaseCondition · resolved-1

- **ConditionGroupId** — resolved
- **Order** — 1
- **Kind** — CorrectDeduction

### CaseEffect · receive-branch-budget

- **Trigger** — InterviewQuestion
- **Target** — Evidence
- **EvidenceId** — branch-budget
- **SourceQuestionId** — witness-1-question

### CaseEffect · receive-parlour-plan

- **Trigger** — Comparison
- **Target** — Evidence
- **EvidenceId** — parlour-plan
- **ComparisonRuleId** — compare-records

### CaseEffect · receive-one-print-inventory

- **Trigger** — Contradiction
- **Target** — Evidence
- **EvidenceId** — one-print-inventory
- **ContradictionRuleId** — conflicting-statement

### CaseEffect · receive-return-witness

- **Trigger** — InterviewQuestion
- **Target** — Evidence
- **EvidenceId** — return-witness
- **SourceQuestionId** — witness-1-question

### CaseEffect · puzzle-reward

- **Trigger** — Puzzle
- **Target** — Evidence
- **EvidenceId** — escrow-note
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
- **TextEn** — Start with Display loan record. Examine the mark on the record.
- **TextAr** — ابدأ بـ«سجل إعارة العرض». افحص العلامة على السجل.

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
- **ExplanationEn** — Jonah scored a temporary loan as a branch contribution. The loan terms reserve title, and the return record traces the same P6 back to shared custody. Irene’s account of the mirror explains the apparent second print without positing missing property.
- **ExplanationAr** — احتسب جونا إعارة مؤقتة ضمن مساهمة الفرع. تحتفظ شروط الإعارة بالملكية، ويتتبع سجل الرد عودة P6 إلى العهدة المشتركة. يفسر قول آيرين بشأن المرآة ظهور نسخة ثانية دون افتراض وجود ممتلكات مفقودة.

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

### SolutionEvidence · escrow-note

- **CaseSolutionId** — official
- **EvidenceId** — escrow-note
- **IsRequired** — True
- **Weight** — 10

### SolutionEvidence · mounted-print

- **CaseSolutionId** — official
- **EvidenceId** — mounted-print
- **IsRequired** — False
- **Weight** — 10

### SolutionEvidence · parlour-plan

- **CaseSolutionId** — official
- **EvidenceId** — parlour-plan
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
- **BodyEn** — Jonah scored a temporary loan as a branch contribution. The loan terms reserve title, and the return record traces the same P6 back to shared custody. Irene’s account of the mirror explains the apparent second print without positing missing property.
- **BodyAr** — احتسب جونا إعارة مؤقتة ضمن مساهمة الفرع. تحتفظ شروط الإعارة بالملكية، ويتتبع سجل الرد عودة P6 إلى العهدة المشتركة. يفسر قول آيرين بشأن المرآة ظهور نسخة ثانية دون افتراض وجود ممتلكات مفقودة.

### EndingChapter · closure

- **Order** — 2
- **MediaId** — images/closure-note.jpg
- **TitleEn** — Afterwards
- **TitleAr** — ما بعد التحقيق
- **BodyEn** — A neutral mediator restores P6 to the shared ledger and replaces the erroneous value with the actual paid conservation expense.
- **BodyAr** — يعيد وسيط محايد P6 إلى السجل المشترك ويستبدل القيد الخاطئ بمبلغ الترميم المدفوع فعلاً.
