# تشغيل OBSCURA محليًا

OBSCURA مشروع تحقيق خيالي بالعربية والإنجليزية باستخدام ASP.NET Core MVC وIdentity وPostgreSQL. ابدأ من [دليل التشغيل المحلي الحالي](docs/final/LOCAL_SETUP.md)، ثم [قائمة القبول النهائي](docs/final/READINESS.md) لاختبار نسخة المرحلة ١٢. [فهرس حزم القضايا](docs/case-packs/MANIFEST.md) يبيّن القضايا الست المجهزة والحزم السبع للإدخال اليدوي.

## مراجع الإعداد والمراحل السابقة

لاختبار بنية قاعدة البيانات من **المرحلة 02**، افتح `Test-OBSCURA-Stage02.cmd` واتبع [تقرير المرحلة 02](docs/stage-reports/02.md#قبول-صاحب-المشروع). الملف يجهز قاعدة اختبار منفصلة ويطبق المهاجرات عليها. [مخطط العلاقات](docs/database/ERD.md) و[قاموس البيانات](docs/database/DataDictionary.md) يصفان المخطط الحالي.

لمعاينة واجهة **المرحلة 03**، أوقف أي نسخة شغالة بـ`Ctrl+C` وافتح `Open-OBSCURA.cmd`. الملف يشغّل Release بملف تشغيل التطوير. افتح [الرئيسية](http://localhost:5080/) و[معرض مكونات التطوير](http://localhost:5080/_dev/components). خطوات القبول واستخدام المكونات موجودة في [تقرير المرحلة 03](docs/stage-reports/03.md).

لإعداد حسابات **المرحلة 04**، أوقف الموقع، وافتح `Setup-OBSCURA-Stage04.cmd` وأدخل بريد المشرف وكلمة مروره. الملف يطبّق مخطط المرحلة 02 على قاعدة التطوير ويحفظ حساب المشرف في Identity. بعدها شغّل `Open-OBSCURA.cmd` وافتح [تسجيل المحقق](http://localhost:5080/Register) أو [دخول المشرف](http://localhost:5080/Admin/Login). خطوات القبول واستعادة كلمة مرور المشرف موجودة في [تقرير المرحلة 04](docs/stage-reports/04.md).

لتجربة **المرحلة 05**، افتح `Open-OBSCURA.cmd` ثم افتح [الرئيسية](http://localhost:5080/). المقدمة متاحة على [أول فصل](http://localhost:5080/Onboarding)، وإعادة العرض متاحة من [طريقة اللعب](http://localhost:5080/HowToPlay). خطوات القبول ومصادر صور المقدمة في [تقرير المرحلة 05](docs/stage-reports/05.md).

## التشغيل السريع على جهاز المشروع

1. افتح `Open-OBSCURA.cmd` بدبل كليك من مجلد المشروع. أول مرة فقط، لو إعداد الاتصال لسه مش موجود، اكتب كلمة مرور مستخدم PostgreSQL المحلي `postgres` اللي اخترتها وقت التثبيت. الإدخال مخفي. الملف ينشئ قاعدة تطوير ودور دخول باسم يبدأ بـ`obscura_dev_` ويحفظ اتصال التطبيق في User Secrets على جهازك. لو الاتصال متضبط بالفعل، الملف يستخدمه مباشرة.
2. لما تظهر عبارة `Now listening`، سيب النافذة مفتوحة وافتح [الموقع](http://localhost:5080/). جرّب العربية والإنجليزية، وبعدها افتح [فحص الاتصال](http://localhost:5080/health) وتوقّع `Healthy`. لإنهاء التشغيل اضغط `Ctrl+C` في النافذة.

الملف يستخدم PostgreSQL 18 المثبت محليًا على المنفذ `5432`. لو ظهر خطأ، خُد نصه من النافذة من غير أي كلمة مرور. إعداد جداول التطبيق يبدأ في المرحلة 02. الخطوات التالية تشرح الإعداد اليدوي لو احتجته.

لو نسيت باسورد `postgres` الخاص بتثبيت PostgreSQL 18 المحلي وpgAdmin بيطلبه، اقفل رسالة pgAdmin. اضغط كليك يمين على `Reset-PostgreSQL-Password.cmd` واختار **Run as administrator**. اكتب الباسورد الجديد مرتين، وسيب النافذة مفتوحة لحد ما تظهر رسالة رجوع إعدادات الدخول الأصلية. لو النافذة اتقفلت أثناء التغيير، افتح نفس الملف كمسؤول عشان يرجّع إعدادات الدخول من النسخة الاحتياطية قبل أي محاولة جديدة. بعد النجاح افتح `Open-OBSCURA.cmd` واكتب الباسورد الجديد.

## المتطلبات

- Windows وPowerShell 7 للأوامر أدناه. نفّذها من المجلد الذي يحتوي على `Obscura.sln`.
- ‎.NET 11 SDK. يبدأ `global.json` من `11.0.100` ويسمح بأحدث تحديث مثبت داخل نفس مجموعة إصدارات SDK ‏`11.0.1xx`. يفضّل تحديث وقت التشغيل قبل تشغيل الموقع. [تنزيل .NET 11](https://dotnet.microsoft.com/en-us/download/dotnet/11.0)
- PostgreSQL محلي. على جهاز المشروع وُجد الإصدار `18.7` وخدمة Windows باسم `postgresql-x64-18`. الأوامر تستخدم المسار الكامل لـ`psql.exe` لأنه خارج `PATH`.
- تحتاج استعادة حزم NuGet إلى الإنترنت إذا كانت الحزم غير موجودة محليًا. بعدها تستخدم الواجهة ملفات الشعار وCSS المحلية، ويتصل التطبيق بقاعدة PostgreSQL المحلية.

## الاستعادة والبناء

```powershell
dotnet --version
dotnet restore .\Obscura.sln
dotnet build .\Obscura.sln --no-restore
```

## إعداد قاعدة تطوير مخصصة

نفّذ هذه الخطوات مرة واحدة ببيانات PostgreSQL المحلية. إذا كانت القاعدة أو الدور موجودين من إعداد سابق لك، استخدمهما كما هما. إذا كانت الأسماء تخص مشروعًا آخر فاختر أسماء جديدة وحدّث الأوامر وفقًا لها.

1. افتح `psql` بحساب إدارة PostgreSQL المحلي. هذا الحساب خاص بقاعدة البيانات.

   ```powershell
   $ObscuraPsql = 'C:\Program Files\PostgreSQL\18\bin\psql.exe'
   & $ObscuraPsql -h localhost -p 5432 -U postgres -d postgres -W -v ON_ERROR_STOP=1
   ```

2. في جلسة `psql`، أنشئ دور دخول محليًا وقاعدة يملكها هذا الدور. يطلب `\password` كلمة المرور تفاعليًا.

   ```sql
   CREATE ROLE obscura_dev LOGIN;
   \password obscura_dev
   CREATE DATABASE obscura_dev OWNER obscura_dev;
   \q
   ```

3. تحقّق من تسجيل الدخول بدور التطبيق. المتوقع أن يعرض الأمر `obscura_dev` في عمودي قاعدة البيانات والمستخدم.

   ```powershell
   & $ObscuraPsql -h localhost -p 5432 -U obscura_dev -d obscura_dev -W -v ON_ERROR_STOP=1 -c 'SELECT current_database(), current_user;'
   ```

4. اضبط الاتصال في User Secrets. الأمر فيه قيمة مثال تستبدلها بكلمة مرور دور PostgreSQL المحلي. لو كلمة المرور فيها فاصلة منقوطة، استخدم صيغة اقتباس قيمة كلمة المرور المدعومة في سلسلة الاتصال. بديل الإعداد هو متغير البيئة `ConnectionStrings__Obscura`.

   ```powershell
   dotnet user-secrets set --project .\src\Obscura.Web\Obscura.Web.csproj 'ConnectionStrings:Obscura' 'Host=localhost;Port=5432;Database=obscura_dev;Username=obscura_dev;Password=REPLACE_WITH_LOCAL_PASSWORD;Timeout=5'
   ```

   صفحة التطوير في المرحلة 01 تشتغل بمجرد ضبط الاتصال. أوامر تطبيق مخطط المرحلة 02 على قاعدة اختبار موثّقة في تقريرها.

## التشغيل والاختبار عندك

```powershell
dotnet run --project .\src\Obscura.Web\Obscura.Web.csproj --launch-profile http --no-build
```

- الرئيسية على [http://localhost:5080/](http://localhost:5080/).
- فحص الاتصال في بيئة `Development` على [http://localhost:5080/health](http://localhost:5080/health). المتوقع `200 Healthy` عند نجاح الاتصال و`503 Unhealthy` عند غياب الإعداد أو فشل الاتصال. نجاح الفحص يتحقق من قابلية الاتصال بقاعدة PostgreSQL فقط. في قاعدة جديدة تظل الجداول فارغة من جداول OBSCURA حتى المرحلة 02.
- أوقف التطبيق بـ`Ctrl+C`. خطوات الحالات السلبية والتنظيف في [تقرير اختبار المرحلة 01](docs/stage-reports/01.md).

بعد الـBuild، تقدر تشغّل اختبارات البداية الاختيارية بنفسك. تستخدم هذه الاختبارات مضيف اختبار داخل العملية، وتستبدل سلسلة الاتصال بقيمة فارغة. اختبار PostgreSQL الحقيقي يتم بالخطوات اليدوية أعلاه.

```powershell
dotnet test .\tests\Obscura.Tests\Obscura.Tests.csproj --no-build
```

## تنظيم الكود والإصدارات

- `src/Obscura.Web` هو مشروع التشغيل ومشروع EF migrations المستقبلي. الـControllers تستقبل الطلبات وتعرض Razor Views، و`Data` يحتوي DbContext، و`Models` يحتوي نموذج Identity، و`Services` يحتوي فحص PostgreSQL. نصوص الواجهة في مفاتيح متطابقة داخل `Resources`. ملفات العميل العامة تحت `wwwroot`.
- `Storage:CaseMediaPath` يحجز مكان رفع وسائط القضايا مستقبلًا في `src/Obscura.Web/App_Data/case-media`. المسار خارج الويب، ومستبعد من ملفات نشر المشروع وGit. مرحلة الإدارة هي التي ستنفّذ الرفع والوصول المصرح به.
- تطبيق الويب يستهدف `net11.0` ويستخدم ASP.NET Core من الـSDK، وIdentity EF وEF Core Design ‏`11.0.1`، ومزوّد Npgsql EF ‏`11.0.0`. إصدارات حزم الاختبار مثبتة في `tests/Obscura.Tests/Obscura.Tests.csproj`. أداة `dotnet-ef` مثبتة على الإصدار `11.0.1` في `.config/dotnet-tools.json`.
- استخدم PascalCase للأنواع والأعضاء العامة وcamelCase للمتغيرات، وخلّي نصوص الواجهة في الموارد وملفات CSS وJavaScript محلية.
