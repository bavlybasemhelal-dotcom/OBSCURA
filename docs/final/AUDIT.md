# مراجعة نطاق المرحلة ١٢

المراجعة على كود MVC الحالي باستخدام [كتالوج الشاشات المعتمد](../../01_Specifications/04_SCREEN_CATALOGUE.md)، و[المتطلبات الوظيفية](../../01_Specifications/01_PROJECT_REQUIREMENTS.md)، و[مصفوفة القبول](../../05_QA/ACCEPTANCE_MATRIX.md). المسارات أدناه مستخرجة من الـcontrollers والـviews. وجود مسار أو إجراء حفظ في الكود دليل تغطية ساكنة. نتيجة تشغيله تتبع [سجل القبول](READINESS.md#مصفوفة-القبول).

## الـ٥٨ مفهومًا على مسارات MVC

`{slug}` رابط القضية المنشورة، و`{id}` معرّف القضية الذي يظهر للمشرف. يستخدم المشرف `/Admin/Cases/{id}/Studio/{step}` للخطوات المشتركة. الصفوف المجمعة تمنع تكرار تعريف نفس الشاشة التي تخدم عدة مفاهيم.

| رقم | المفهوم | المسار أو القسم الفعلي |
|---:|---|---|
| 1 | الدخول العام | `/`، `Home/Index` يعرض فصل الترحيب مباشرة |
| 2 | المقدمة: الترحيب | `/Onboarding/1` |
| 3 | المقدمة: الدليل | `/Onboarding/2` |
| 4 | المقدمة: الاستجواب | `/Onboarding/3` |
| 5 | المقدمة: الحقيقة | `/Onboarding/4` |
| 6 | طريقة اللعب | `/HowToPlay` |
| 7 | دخول المحقق | `/Login` |
| 8 | إنشاء حساب | `/Register` |
| 9 | لوحة المحقق | `/Investigator` |
| 10 | المكتبة | `/Cases` |
| 11 | القصة | `/Cases/{slug}/Story/{chapter}` |
| 12 | الملف التمهيدي | `/Cases/{slug}/Briefing` |
| 13 | غرفة التحقيق | `/Cases/{slug}/Room` |
| 14 | مسرح القضية | `/Cases/{slug}/Scenes/{locationKey?}` |
| 15 | لوحة الأدلة | `/Cases/{slug}/Board` |
| 16 | عارض الأدلة | `/Cases/{slug}/Evidence/{evidenceKey?}` |
| 17 | ملفات المشتبه بهم | `/Cases/{slug}/Suspects` |
| 18 | الاستجواب | `/Cases/{slug}/Interrogation/{characterKey?}` |
| 19 | العلاقات | قسم العلاقات في `/Cases/{slug}/Suspects` |
| 20 | خريطة القضية | `/Cases/{slug}/Map` |
| 21 | التسلسل الزمني | `/Cases/{slug}/Timeline` |
| 22 | الدفتر | `/Cases/{slug}/Notebook` |
| 23 | التلميحات | `/Cases/{slug}/Hints` |
| 24 | مقارنة الأدلة | `/Cases/{slug}/Compare` |
| 25 | التناقضات | `/Cases/{slug}/Contradictions` |
| 26 | الألغاز | `/Cases/{slug}/Puzzles` |
| 27 | مجموعة أدوات التحقيق | شريط الأدوات في `Evidence` ورابط فعلي إلى `Compare` |
| 28 | الفرضيات | `/Cases/{slug}/Theories` |
| 29 | أهداف القضية | `/Cases/{slug}/Objectives` |
| 30 | تقديم الاستنتاج | `/Cases/{slug}/Deduction` |
| 31 | نتيجة الاستنتاج | منطقة النتيجة في نفس صفحة `Deduction` بعد التقييم |
| 32 | إعادة بناء الأحداث | `/Cases/{slug}/Reconstruction/{chapter?}` |
| 33 | التقرير الختامي | `/Cases/{slug}/Debrief` |
| 34 | لوحة المشرف | `/Admin` |
| 35 | إدارة القضايا | `/Admin/Cases` |
| 36 | إدارة التصنيفات | `/Admin/Categories` |
| 37 | معالج القضية | `/Admin/Cases/Create` و`Studio/metadata` وخطوات المعالج |
| 38 | إدارة الأدلة | `Studio/evidence` |
| 39 | إدارة الشخصيات | `Studio/characters` |
| 40 | إدارة الاستجوابات | `Studio/interrogation` |
| 41 | إدارة التسلسل الزمني | قسم Timeline في `Studio/interrogation` |
| 42 | إدارة التلميحات | قسم Hints في `Studio/interrogation` |
| 43 | إدارة الحل | `Studio/solution` |
| 44 | المعاينة | `/Admin/Cases/{id}/Preview` |
| 45 | النشر وإلغاؤه | `Studio/validate` وإجراءات Case Management |
| 46 | محرر القصة | `Studio/story` |
| 47 | محرر مسرح القضية | `Studio/locations`، قسم المواقع ونقاط المشهد |
| 48 | محرر الخريطة | `Studio/locations`، قسم صورة الخريطة ونقاط المواقع |
| 49 | إدارة العلاقات | قسم Relationships في `Studio/characters` |
| 50 | مكتبة الوسائط | `/Admin/Cases/{id}/Media` |
| 51 | أوزان التقييم | قسم Evaluation في `Studio/solution` |
| 52 | محرر النهاية | قسم Ending في `Studio/solution` |
| 53 | محرر تفاصيل الأدلة | صفحات الأدلة وتفاصيلها في `Studio/evidence` |
| 54 | إدارة الألغاز | قسم الألغاز في `Studio/rules` |
| 55 | قواعد التناقض | قسم Contradictions في `Studio/rules` |
| 56 | إدارة الأهداف | قسم Objectives في `Studio/rules` |
| 57 | تجربة اللعب والتحقق | `/Admin/Cases/{id}/Playtest/Room` و`Studio/validate` |
| 58 | دخول المشرف | `/Admin/Login`، إجراء مستقل يعيد استخدام واجهة بيانات الدخول |

مصادر المسارات [HomeController](../../src/Obscura.Web/Controllers/HomeController.cs)، [AccountController](../../src/Obscura.Web/Controllers/AccountController.cs)، [CasesController](../../src/Obscura.Web/Controllers/CasesController.cs)، [AdminStudioController](../../src/Obscura.Web/Controllers/AdminStudioController.cs)، [AdminPlaytestController](../../src/Obscura.Web/Controllers/AdminPlaytestController.cs).

## F01–F23

| ID | التغطية في المصدر |
|---|---|
| F01 | `InvestigatorCaseReader.GetPublishedCasesAsync` يفلتر الحالة والعنوان والوصف والرمز والتصنيف والصعوبة، و`Cases/Index` تعرض الفراغ. |
| F02 | `GetStoryAsync` يرتّب الفصول، و`Story` و`Briefing` يعرضان القصة وإعادة القراءة. |
| F03 | `Room.cshtml` و`case-journey.js` يربطان الأدوات والملخص والاستئناف وإعادة الضبط. |
| F04 | `Scenes.cshtml` و`investigation-engine.js` و`stage-transform.js` تربط التفاعل بتحويل الصورة وإحداثيات النقاط. |
| F05 | قراءة الفهرس مع شروط القضية، و`rule-evaluator.js` وحالة الاكتشاف تعرض المخزون المتاح. |
| F06 | `Evidence` يختار الصفحة والأداة والتفاصيل، ويعرض قصّ المصدر أو صورة التفصيل المؤلّفة. |
| F07 | الأداة لها قناع flashlight، وعلامات UV مؤلّفة، وتكبير، ونص Scanner مؤلّف، ورابط المقارنة حسب الدليل. |
| F08 | `Board` يحرّك البطاقات بالماوس أو الأسهم ويرسم الوصلات، مع نموذج ربط وملاحظات محلية. |
| F09 | `Suspects` يعرض الشخصيات والعلاقات وبوابات ظهورها من بيانات القضية. |
| F10 | `Interrogation/Ask` يقرأ رد السؤال بعد تطبيق الشرط، ومسار التحقيق يعرض المحضر. |
| F11 | `Timeline` يرتّب الأحداث ويعرض التفاصيل والروابط والارتباط بالتناقضات. |
| F12 | `Notebook` و`advanced-investigation.js` يحفظان ملاحظات محلية حسب الفئة. |
| F13 | `Hints/Reveal` يعرض التلميح المؤلّف حسب الشروط والترتيب، مع التكلفة والموافقة. |
| F14 | `Compare/Check` يطبق زوج الأدلة والقاعدة الموجودة في القضية. |
| F15 | `Contradictions/Check` يطابق السؤال والدليل والتفصيل ويفتح النتائج المرتبطة. |
| F16 | `Puzzles/Check` يقرأ الإجابات الخاصة على الخادم ويعيد نتيجة التحقق. |
| F17 | `Theories` يحفظ الفرضيات والأدلة المؤيدة والمعارضة محليًا ويرسل الاختيار إلى نموذج الاستنتاج. |
| F18 | `Objectives` و`rule-evaluator.js` يحدّثان القواعد والأهداف المطلوبة والاختيارية. |
| F19 | `CaseResultsService` يقيّم الدافع والمشتبه والأدلة والإصدار في نطاق القضية. |
| F20 | `DeductionEvaluator` يحسب الأوزان، و`deduction-results.js` يعرض النتيجة والمحاولات وإعادة المحاولة. |
| F21 | `Reconstruction` و`EndingMedia` يطلبان إثبات نجاح مرتبطًا بالحساب والقضية والإصدار. |
| F22 | `Debrief` يجمع النتيجة المصرح بها ومقاييس جلسة التحقيق المحلية. |
| F23 | `progress-store.js` يفصل حالة حساب وقضية وإصدار عن غيرها، ويفصل playtest ويستعيد أو يعيد ضبط الحالة. |

## إجراءات إدارة البيانات

| المجموعة | حفظ/تعديل/حذف في الكود |
|---|---|
| التصنيف والقضية | `AdminCategoriesController` يحفظ ويحذف التصنيف. `AdminCasesController` ينشئ المسودة ويقرأها ويحذفها وينشرها ويلغي النشر. تعديل البيانات في `Studio/Metadata`. |
| الصور | `AdminMediaController` يرفع ويحدّث البيانات الوصفية ويحذف الوسائط غير المرتبطة ويقرأ الملفات في نطاق القضية. استبدال الصورة يمر برفع ملف جديد وتغيير المرجع. |
| القصة والمشهد والخريطة والأدلة | `AdminStudioController.SceneAndEvidence` يدير فصول القصة، المواقع ونقاط الخريطة، العلامات، الأدلة والصفحات والتفاصيل. إزالة نقطة الخريطة تتم بمسح الإحداثيات ثم الحفظ. |
| الأدوار والمحتوى التحليلي | `AdminStudioController.PeopleAndRules` يدير الشخصيات والعلاقات والدوافع والأسئلة والأحداث والتلميحات والمقارنات والتناقضات والألغاز وخياراتها وإجاباتها ومجموعات الشروط والشروط والتأثيرات والأهداف. |
| الحل والإغلاق | نفس controller يدير الحل وأدلة الإثبات والأوزان وفصول النهاية. `ValidateForPublishAsync` يجمع الفحوص قبل النشر. |

الحماية المشتركة تستخدم دور `Admin` وطلبات POST محمية بـCSRF، مع ViewModels وقواعد ملكية في الخدمات وقيود EF. حماية التحقيق تستخدم دور `User` وقراءة `AsNoTracking`. الاختبارات الاختيارية الموجودة تغطي مخطط PostgreSQL والحسابات والإدارة والتحقيق والتقييم، وتظهر أوامرها في [التجهيز](LOCAL_SETUP.md).
