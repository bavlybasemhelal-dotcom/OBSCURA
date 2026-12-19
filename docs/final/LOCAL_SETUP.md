# تجهيز OBSCURA محليًا

نفّذ الأوامر من المجلد الذي يحتوي على `Obscura.sln`. هذه خطوات لصاحب المشروع. استخدم PowerShell، و‎.NET SDK ‎`11.0.100` أو تحديثًا في النطاق الذي يسمح به `global.json`، وPostgreSQL المحلي. ملفات `cmd` تتوقع PostgreSQL 18 على Windows. البناء الأول يحتاج الإنترنت إذا كانت الحزم أو أداة EF غير موجودة محليًا.

## تشغيل القاعدة الحالية

1. لو الموقع مفتوح، أوقفه بـ`Ctrl+C` في نافذته. شغّل [Open-OBSCURA.cmd](../../Open-OBSCURA.cmd). سيب النافذة مفتوحة بعد `Now listening`.
2. لو الاتصال والجداول موجودين والقضايا الست ظاهرة بالفعل، ادخل من [تسجيل الدخول](http://localhost:5080/Login) أو [دخول المشرف](http://localhost:5080/Admin/Login). افحص [الاتصال](http://localhost:5080/health) وتوقّع `Healthy` عند نجاح الاتصال بقاعدة PostgreSQL.
3. عند التشغيل لأول مرة، يطلب `Open-OBSCURA.cmd` كلمة مرور PostgreSQL ويحفظ الاتصال داخل User Secrets. أوقف الموقع بعد تسجيل الاتصال، شغّل [Setup-OBSCURA-Stage04.cmd](../../Setup-OBSCURA-Stage04.cmd) واكتب بريد المشرف وكلمة مروره الخاصة، ثم شغّل [Open-OBSCURA-Stage11.cmd](../../Open-OBSCURA-Stage11.cmd) لتجهيز القضايا الرسمية وتشغيل الموقع. كلمة مرور المشرف تحتاج ١٢ حرفًا على الأقل مع أحرف كبيرة وصغيرة ورقم ورمز. التسجيل العام لحساب المحقق من [/Register](http://localhost:5080/Register).

يستخدم `Open-OBSCURA.cmd` القاعدة الحالية. تجهيز المرحلة ١١ يحافظ على القضايا السابقة ويحتفظ بالقضايا الرسمية التي سبق تجهيزها. لعرض ست بطاقات فقط، استخدم القاعدة الفارغة أدناه. الإعداد المحلي يستخدم HTTP على `localhost` في بروفايل `http`.

## قبول المرحلة ١٢ على قاعدة فارغة

1. في pgAdmin على نفس السيرفر المحلي أنشئ قاعدة جديدة باسم `obscura_dev_stage12_qa`، أو اسمًا فريدًا بنفس البادئة لو الاسم موجود. عيّن Owner إلى دور PostgreSQL محلي مخصص للتجربة يملك صلاحية إنشاء الجداول في القاعدة الجديدة. استخدم نافذة PowerShell مستقلة ولا تعدّل User Secrets الخاصة بالقاعدة الحالية.
2. أوقف تطبيق OBSCURA الحالي بـ`Ctrl+C` لتحرير المنفذ `5080`. نفّذ التالي بعد تعديل اسم الدور والقاعدة فقط. سيُطلب منك باسورد **دور PostgreSQL التجريبي**. سلسلة الاتصال ومسار الوسائط هنا في جلسة PowerShell الحالية. تخزين الوسائط ينفصل عن ملفات العرض الموجودة.

```powershell
$stage12Project = '.\src\Obscura.Web\Obscura.Web.csproj'
$stage12Packs = (Resolve-Path -LiteralPath '.\docs\case-packs').Path
$stage12DbName = 'obscura_dev_stage12_qa'
$stage12DbRole = 'obscura_stage12_qa'
$stage12Password = Read-Host 'Local PostgreSQL QA role password' -AsSecureString
$stage12Connection = [System.Data.Common.DbConnectionStringBuilder]::new()
$stage12Connection['Host'] = '127.0.0.1'
$stage12Connection['Port'] = 5432
$stage12Connection['Database'] = $stage12DbName
$stage12Connection['Username'] = $stage12DbRole
$stage12Connection['Password'] = [System.Net.NetworkCredential]::new('', $stage12Password).Password
$env:ConnectionStrings__Obscura = $stage12Connection.PSBase.ConnectionString
$env:OBSCURA_MIGRATION_CONNECTION = $env:ConnectionStrings__Obscura
$env:Storage__CaseMediaPath = Join-Path $PWD.Path ('src\Obscura.Web\App_Data\' + $stage12DbName + '-media')
$stage12Connection.Clear()
$stage12Password.Dispose()
```

3. شغّل الأوامر بالترتيب وتوقّف لو ظهر خطأ. `Setup-OBSCURA-Stage04.cmd` يطبق migration الحالية ويجهّز المشرف على اسم القاعدة المعروض. أدخل بيانات مشرف خاصة بالتجربة. شغّله مرة ثانية بنفس البريد والبيانات للتأكد من أن إعداد Identity قابل للإعادة. أمر EF الصريح أدناه يراجع حالة الـmigration بعد الإعداد، ويتوقع `The database is already up to date`.

```powershell
dotnet restore .\Obscura.sln
dotnet tool restore
dotnet build .\Obscura.sln --configuration Release --no-restore
.\Setup-OBSCURA-Stage04.cmd
dotnet ef database update --project $stage12Project --startup-project $stage12Project --configuration Release --no-build
dotnet run --project $stage12Project --configuration Release --launch-profile http --no-build -- --validate-case-packs $stage12Packs
dotnet run --project $stage12Project --configuration Release --launch-profile http --no-build -- --seed-official-cases $stage12Packs
```

المتوقع على القاعدة الفارغة `Added 6; preserved 0`. شغّل الاستعلام التالي في pgAdmin على **قاعدة التجربة** واحفظ النتائج، ثم أعد سطر `--seed-official-cases`. المتوقّع `Added 0; preserved 6` ونفس المعرّفات والأرقام والتواريخ. في الحالة التي تُعد فيها مشرفًا مرتين، يعيد الاستعلام مشرفًا واحدًا. شغّل فحص الست قضايا قبل إدخال أي حزمة يدوية. القيم للصعوبة `0` سهل و`1` متوسط و`2` صعب، و`Status = 1` منشورة.

```sql
BEGIN READ ONLY;
SELECT current_database() AS database_name;
SELECT "Code", "Slug", "Id", "Status", "Difficulty", "Revision", "UpdatedAt"
FROM "Cases" ORDER BY "Code";
SELECT "Difficulty", count(*) FROM "Cases" WHERE "Status" = 1
GROUP BY "Difficulty" ORDER BY "Difficulty";
SELECT count(*) AS admin_count FROM "AspNetUserRoles" AS ur
JOIN "AspNetRoles" AS r ON r."Id" = ur."RoleId"
WHERE r."NormalizedName" = 'ADMIN';
COMMIT;
```

القائمة الأولية تحتاج `OBS-E01` و`OBS-E02` و`OBS-M01` و`OBS-M02` و`OBS-H01` و`OBS-H02`. قارن كامل ناتج `Cases` بالقائمة. الحزم اليدوية `OBS-E03` و`OBS-E04` و`OBS-M03` و`OBS-M04` و`OBS-M05` و`OBS-H03` و`OBS-H04` تظل ملفات تأليف حتى يدخلها المشرف.

4. شغّل الصفحة ثم نفّذ [قائمة القبول](READINESS.md). نفس الأمر يعمل بعد قطع الاتصال الخارجي طالما PostgreSQL وحزم البناء والوسائط المحلية متاحة.

```powershell
dotnet run --project $stage12Project --configuration Release --launch-profile http --no-build
```

5. بعد التجربة أوقف الموقع وأغلق نافذة PowerShell المؤقتة. سيب قاعدة التجربة ووسائطها لو هتحتاج ترجع لنتيجة الفحص. شغّل مسار التشغيل المعتاد من نافذة جديدة للرجوع لاستخدام User Secrets. عند رغبتك في إزالة قضية التجربة، احذف مسودة `OBS-E04` أو ألغِ نشرها واحذفها من لوحة المشرف في قاعدة التجربة وحدها. المحقق يمسح تقدمه من `Room → Reset progress / إعادة ضبط التقدم` مع التأكيد، وده ينطبق على القضية والحساب الحاليين.

## أوامر اختيارية لصاحب المشروع

```powershell
dotnet test .\tests\Obscura.Tests\Obscura.Tests.csproj --configuration Release --no-build --filter 'FullyQualifiedName~Obscura.Tests&FullyQualifiedName!~PostgreSql'
```

ملفات `PostgreSql*Tests.cs` تستعمل اتصالًا اختياريًا منفصلًا حسب المجموعة. لو اخترت تشغيلها، جهّز قاعدة PostgreSQL إضافية فارغة ومُرحّلة لكل مجموعة تستخدمها. حافظ على قاعدة العرض وقاعدة القبول اليدوي لأن الاختبارات تزرع وتحذف سجلات وتجري معاملات. أمثلة أسماء المتغيرات `OBSCURA_AUTH_TEST_CONNECTION` و`OBSCURA_ADMIN_TEST_CONNECTION` و`OBSCURA_STAGE10_TEST_CONNECTION`، وتوثيق المتغيرات بجوار الاختبارات في المصدر. شغّل مجموعة `PostgreSqlStage10Tests` في جلسة جديدة بعد ضبط متغيرها بآلية الإدخال الآمن أعلاه، مع اتصال قاعدة اختبارات منفصلة.

```powershell
dotnet test .\tests\Obscura.Tests\Obscura.Tests.csproj --configuration Release --no-build --filter 'FullyQualifiedName~PostgreSqlStage10Tests'
```

نسخة احتياطية اختيارية للعرض. خُد Backup من قاعدة العرض في pgAdmin بصيغة Custom، واحتفظ بنسخة من مجلد الوسائط الذي يخصها في نفس توقيت النسخة. القاعدة تحتوي مراجع الوسائط، والملفات نفسها خارجها. خزّن المخرجات خارج Git. عند الحاجة للاسترجاع استخدم قاعدة منفصلة ومسار وسائط منفصل حتى تتأكد من صحة النسخة.

| العرض | الفحص |
|---|---|
| لا توجد `Now listening` أو المنفذ مستخدم | أوقف نافذة OBSCURA القديمة بـ`Ctrl+C`. شغّل من جذر المشروع باستخدام بروفايل `http`. |
| `/health` يعرض `Unhealthy` | تأكد من تشغيل خدمة PostgreSQL ومن اسم القاعدة والمنفذ والاتصال في نفس الجلسة. |
| تسجيل الحساب غير متاح على قاعدة جديدة | شغّل `Setup-OBSCURA-Stage04.cmd` وتأكد من اكتمال migration وإعداد الأدوار. |
| خطأ عند تجهيز القضايا | راجع سطر رمز القضية في مخرجات تجهيز الحزم. تصادم الرمز مع Draft يحتاج مراجعة السجل في لوحة المشرف أو استخدام قاعدة قبول فارغة. |
| صورة موجودة في قاعدة البيانات ولا تظهر | تأكد من استخدام نفس `Storage:CaseMediaPath` الذي كان مفعّلًا عند الرفع أو التجهيز. افحص السجل وملف الوسائط الخاص به. |
