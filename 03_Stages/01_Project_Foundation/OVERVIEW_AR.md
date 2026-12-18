# المرحلة 01 — تأسيس المشروع
## الهدف
إعداد المشروع وربطه بـPostgreSQL. لا تصميم نهائي في هذه المرحلة.

## الناتج
مشروع MVC يعمل محليًا، بتبعيات متوافقة وخطوات تشغيل واضحة.

## طريقة الاستخدام
اقرأ المراحل السابقة وتقاريرها. أرسل PROMPT.md كاملًا إلى Codex. كودكس ينفذ ويعمل Build فقط؛ ممنوع تشغيل التطبيق أو المتصفح أو الاختبارات الآلية أو تنفيذ أوامر قاعدة البيانات. أنت تختبر بنفسك وتبعت النتيجة؛ لا تنتقل إلى المرحلة التالية قبل موافقتك.

## اختبارك اليدوي
افتح الموقع محليًا، تأكد إن صفحة MVC مبدئية شغالة وإن اتصال PostgreSQL موثق. مش مطلوب شكل الموقع النهائي في المرحلة دي.

## شروط القبول بواسطة الطالب (EN) — PENDING_OWNER_TEST
تُنفذ اختبارات التشغيل/المتصفح/قاعدة البيانات بواسطة صاحب المشروع فقط. نجاح الـBuild لا يعني نجاح هذه الاختبارات.

- Codex may restore/build and report compile result (report dependency download if needed).
- Application starts on localhost and a basic MVC route renders; no external runtime assets.
- Owner tests the PostgreSQL local connection using documented setup steps; PENDING_OWNER_TEST until owner reports.
- Secrets absent from source; .NET SDK/CLI inspected; run/test commands documented for owner, not executed. Q01 foundation partial.

