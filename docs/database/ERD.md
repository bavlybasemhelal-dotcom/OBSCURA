# مخطط بيانات OBSCURA — المرحلة 02

المرجع التنفيذي هو `ApplicationDbContext` وخرائط `CaseModel*.cs` وملفات `Data/Migrations`. [قاموس البيانات](DataDictionary.md) يطابق أسماء الجداول والأعمدة والمفاتيح في SQL المولّد. المخطط يعرض مجموعات العلاقات الرئيسية.

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : "UserId"
    AspNetRoles ||--o{ AspNetUserRoles : "RoleId"
    AspNetUsers ||--o{ AspNetUserClaims : "UserId"
    AspNetUsers ||--o{ AspNetUserLogins : "UserId"
    AspNetUsers ||--o{ AspNetUserTokens : "UserId"
    AspNetRoles ||--o{ AspNetRoleClaims : "RoleId"
    Categories o|--o{ Cases : "CategoryId"
    Cases ||--o{ CaseMedia : "CaseId"
    CaseMedia o|--o| Cases : "CoverMediaId / MapMediaId"
    Cases ||--o{ StoryChapters : "CaseId"
    Cases ||--o{ EndingChapters : "CaseId"
    Cases ||--o{ Locations : "CaseId"
    Locations ||--o{ SceneHotspots : "CaseId / LocationId"
    Cases ||--o{ Evidence : "CaseId"
    Evidence o|--o{ SceneHotspots : "CaseId / EvidenceId"
    Evidence ||--o{ EvidencePages : "CaseId / EvidenceId"
    EvidencePages ||--o{ EvidenceDetails : "CaseId / EvidenceId / EvidencePageId"
    Cases ||--o{ Characters : "CaseId"
    Characters ||--o{ CharacterRelationships : "FromCharacterId / ToCharacterId"
    Characters ||--o{ InterviewQuestions : "CaseId / CharacterId"
    InterviewQuestions ||--o| InterviewAnswers : "CaseId / InterviewQuestionId"
    Cases ||--o{ MotiveOptions : "CaseId"
    Cases ||--o{ TimelineEvents : "CaseId"
    Cases ||--o{ Hints : "CaseId"
    Cases ||--o{ ComparisonRules : "CaseId"
    Cases ||--o{ ContradictionRules : "CaseId"
    Cases ||--o{ Puzzles : "CaseId"
    Puzzles ||--o{ PuzzleOptions : "CaseId / PuzzleId"
    Puzzles ||--o{ PuzzleAnswers : "CaseId / PuzzleId"
    Cases ||--o{ ConditionGroups : "CaseId"
    ConditionGroups ||--o{ CaseConditions : "CaseId / ConditionGroupId"
    Cases ||--o{ CaseEffects : "CaseId"
    Cases ||--o{ Objectives : "CaseId"
    ConditionGroups o|--o{ Objectives : "CaseId / ConditionGroupId"
    Cases ||--o| CaseSolutions : "CaseId"
    CaseSolutions ||--o{ SolutionEvidence : "CaseId / CaseSolutionId"
    Cases ||--o| EvaluationSettings : "CaseId"
```

## الملكية والحذف والتزامن

- كل جدول محتوى مملوك للقضية له مفتاح أساسي `(CaseId, Id)` وعلاقة `CaseId → Cases.Id` مع `ON DELETE CASCADE`. المراجع الجانبية تحمل `CaseId` كذلك وتستخدم `NO ACTION`. وجود عنصر في قضية أخرى لا يكفي لإرضاء FK. حذف عنصر مُشار إليه يتطلب معالجة الروابط أولًا. حذف القضية كاملة يزيل صفوفها المملوكة في العملية نفسها. التصنيف مستقل، وإزالته مع وجود قضايا مرتبطة تُرفض. [قيود PostgreSQL](https://www.postgresql.org/docs/18/ddl-constraints.html)
- مفاتيح مسار الغلاف والخريطة تستخدم `Cases.Id` كمالك للوسيط. مفاتيح `EvidenceDetails` و`ContradictionRules` تحمل `EvidenceId` أيضًا لمنع ربط تفصيل بدليل آخر. إجابة تستخدم خيارًا تحمل `PuzzleId` في FK الخاص بالخيار. إنشاء مسودة جديدة مع وسائطها يتم بحفظ رأس المسودة قبل تعيين الغلاف والخريطة لتفادي دورة الإدراج بين الرأس والوسيط.
- مفاتيح `Key` مستقرة وتُفهرس في نطاق المالك المباشر. `Order` يبدأ عند الصفر أو أعلى ويكون فريدًا في نطاق الجدول أو الأب حسب القاموس. المقارنة غير مرتبة وتُحفظ بترتيب UUID تصاعدي قبل تطبيق الفهرس الفريد. التناقض له فهرس لتفصيل محدد وآخر للحالة التي يكون فيها التفصيل فارغًا. علاقة الشخصيات موجهة، لذا قد يختلف وصف العلاقة عند عكس الاتجاه.
- `CaseContentWriter.SaveDraftAsync` يحصر تغييرات الطلب في مسودة واحدة، ويتحقق من المراجع والإحداثيات، ويستخدم `Revision` كرمز تزامن EF. تعديل عنصر تابع ورفع رقم النسخة يلتزمان في عملية حفظ واحدة. التبويب الذي يحمل مراجعة قديمة يتلقى تعارضًا. إنشاء فئة مستقلة يتم قبل حفظ مسودة تشير إليها. هذه الخدمة لا تنشئ مسار نشر أو CRUD في المرحلة 02.
- الأسئلة وإجاباتها منفصلة. إجابات الألغاز، الحل الرسمي، أدلته، أوزان التقييم وفصول النهاية تبقى في نماذج خاصة. استعلام `PublishedCaseCatalog` يرجع حقول الملخص فقط ويستبعد المسودات. الوصول إلى المحتوى المقفل والوسائط الخاصة يحتاج خدمات المراحل اللاحقة. اسم الوسيط المُخزّن مُقيّد باسم ملف آمن وامتداد وصيغة متوافقين. ملفات الصور نفسها خارج `wwwroot` وتخضع لفحص الملفات عند تنفيذ الرفع.
- الشروط ذات أنواع ثابتة. لكل شرط مرجع واحد من النوع المطلوب، باستثناء شرط النظرية الذي يستخدم `MinimumCount` وشرط صحة الاستنتاج الذي لا يحتاج مرجعًا. كل تأثير له مصدر واحد وهدف واحد من النوع المسموح. كل صف إجابة لغز يحمل خيارًا أو قيمة رقمية أو نصًا باللغتين. ترتيب الخيارات الظاهر مستقل عن ترتيب الإجابة الخاصة.
- `CasePublicationValidator` يفحص اكتمال البنية المحفوظة مركزيًا، بما فيه اللغتان والأصول المرتبطة وأدوارها والحل والأوزان وبنية إجابات الألغاز. فحص الملف الفعلي ومسار اللعب وإتاحة الأدلة ومنع دورات الشروط جزء من مراحل التحرير والتقييم اللاحقة. وجود الحقول والعلاقات يسمح بحفظ مسودة ناقصة، ويُفصل اكتمالها عن صحة النوع والمراجع.
- `IdentityRoleSeeder.EnsureRolesAsync` يجهّز `Admin` و`User` عند استدعائه من إعداد Identity المصرّح به لاحقًا. لا يُستدعى عند التشغيل الحالي. الـmigration ينشئ المخطط من غير حسابات أو قضايا افتراضية.

| الحقل | القيم المخزنة |
|---|---|
| `Cases.Status` | Draft ‏0، Published ‏1. |
| `Cases.Difficulty` | Easy ‏0، Medium ‏1، Hard ‏2. |
| `CaseMedia.Access` | PublicCase ‏0، LockedDetail ‏1، Solution ‏2. |
| `EvidencePages.Role` | Page ‏0، Front ‏1، Back ‏2. |
| أدوات الدليل | None ‏0، Magnifier ‏1، Flashlight ‏2، Ultraviolet ‏4، Scanner ‏8، Compare ‏16. يدعم حقل الصفحة مجموعة أدوات متزامنة. حقل التفصيل يحدد أداة واحدة أو None. |
| `Puzzles.Kind` | Choice ‏0، Text ‏1، Number ‏2، Order ‏3. |
| `ConditionGroups.Mode` | All ‏0، Any ‏1. |

قيم أنواع الشروط والمؤثرات وبقية الأنواع محددة في `Models/Cases/CaseTypes.cs`.

## المتطلبات F01–F23

| المطلب | علاقة المخطط به |
|---|---|
| F01 المكتبة | `Cases` و`Categories` و`CaseMedia` للبحث والترشيحات والغلاف. القراءة العامة تُقيّد بـ`Published`. |
| F02 القصة والإحاطة | `StoryChapters.Order` و`Cases.BriefingEn/Ar` ووسائط القصة. |
| F03 غرفة التحقيق | `Cases` و`Objectives` وملخصات المحتوى. الاستئناف وإعادة البدء في المتصفح. |
| F04 مستكشف الأماكن | `Locations` بخريطة وصورة، و`SceneHotspots` بإحداثيات مقاسة. |
| F05 اكتشاف الأدلة | `Evidence.StartsAvailable` و`SceneHotspots.EvidenceId` و`CaseConditions` و`CaseEffects`. |
| F06 عارض الدليل | `EvidencePages` المتعددة و`EvidenceDetails` و`CaseMedia` وبيانات الاقتصاص. |
| F07 الأدوات | `EvidencePages.SupportedTools` و`EvidenceDetails.RequiredTool` والنص `TranscriptionEn/Ar`. |
| F08 لوحة الأدلة | مواد البطاقة من `Evidence` و`EvidencePages`. الترتيب والروابط والتعليمات محلية. |
| F09 الأشخاص والعلاقات | `Characters` و`CharacterRelationships` و`MotiveOptions`. |
| F10 الاستجواب | `InterviewQuestions` وشروطها و`InterviewAnswers` الخاصة وقواعد التناقض. |
| F11 الخط الزمني | `TimelineEvents` مرتبة مع مرجع دليل أو سؤال عند الحاجة. |
| F12 المفكرة | الحقول الشخصية والربط بمعرّفات الأدلة محلية. |
| F13 التلميحات | `Hints` مرتبة برقم تكلفة وشروط اختيارية. عداد الاستخدام محلي. |
| F14 المقارنة | `ComparisonRules` تربط الأدلة المعنية، مع شروط وشرح مؤلف. |
| F15 التناقض | `ContradictionRules` تربط السؤال والدليل والتفصيل الاختياري وتصدر عنها تأثيرات. |
| F16 الألغاز | `Puzzles` و`PuzzleOptions` و`PuzzleAnswers` الخاصة وتأثيرات النجاح. |
| F17 الفرضيات | المشتبه والدافع والدليل مراجع إلى بيانات القضية. محتوى الفرضيات محلي. |
| F18 الأهداف | `Objectives` و`ConditionGroups` و`CaseConditions` وتأثيرات مؤلفة. الحالة المحققة محلية. |
| F19 الاستنتاج | `CaseSolutions` و`SolutionEvidence` و`EvaluationSettings` ومراجعة القضية. |
| F20 النتائج | تقييم حتمي مستقبلي من الإعدادات الخاصة. المحاولات والنتيجة الظاهرة محلية. |
| F21 إعادة البناء | `EndingChapters` ووسائط `Solution`. تذكرة الوصول تُصدر عند التقييم الناجح في مرحلته. |
| F22 التقرير | البيانات المؤلفة من القضية. مدة الجلسة والتقدم والنتيجة في المتصفح. |
| F23 الحفظ | المفتاح المحلي يجمع الحساب المبهم والقضية والمراجعة. لا جداول تقدم أو ملاحظات أو محاولات. |

## وحدات الإدارة

| الوحدة | الجداول المعنية |
|---|---|
| Dashboard والقضايا والتصنيفات ومعالج القضية | `Categories` و`Cases` و`CaseMedia` وجداول المحتوى المرتبطة بالقضية نفسها. |
| Story Builder وEnding Builder وMedia Library | `StoryChapters` و`EndingChapters` و`CaseMedia`. |
| Crime Scene Editor وCase Map Editor | `Locations` و`SceneHotspots` ووسيط الخريطة ومواقعها. |
| Evidence Management وEvidence Detail Editor | `Evidence` و`EvidencePages` و`EvidenceDetails` و`CaseMedia`. |
| Character Management وRelationship Manager | `Characters` و`CharacterRelationships` و`MotiveOptions`. |
| Interrogation وTimeline وHint Management | `InterviewQuestions` و`InterviewAnswers` و`TimelineEvents` و`Hints`. |
| Puzzle Management وContradiction Rules وObjective Management | `Puzzles` و`PuzzleOptions` و`PuzzleAnswers` و`ComparisonRules` و`ContradictionRules` و`Objectives` وجداول الشروط والتأثيرات. |
| Solution Management وEvaluation Settings | `CaseSolutions` و`SolutionEvidence` و`EvaluationSettings`. |
| Preview وPlaytest & Validation وPublishing | القراءة من نفس العلاقات، وفحص جودة وحالة `Cases.Status` و`PublishedAt` و`Revision`. تجربة المشرف لا تكتب تقدمًا. |
