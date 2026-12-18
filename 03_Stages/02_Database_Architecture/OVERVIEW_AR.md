# المرحلة 02 — تصميم قاعدة البيانات
## الهدف
تنفيذ Models وDbContext والمفاتيح والعلاقات والمهاجرات وقواعد التحقق.

## الناتج
قاعدة PostgreSQL قابلة لاستقبال أي قضية مؤلفة من الأدمن.

## طريقة الاستخدام
اقرأ المراحل السابقة وتقاريرها. أرسل PROMPT.md كاملًا إلى Codex. كودكس ينفذ ويعمل Build فقط؛ ممنوع تشغيل التطبيق أو المتصفح أو الاختبارات الآلية أو تنفيذ أوامر قاعدة البيانات. أنت تختبر بنفسك وتبعت النتيجة؛ لا تنتقل إلى المرحلة التالية قبل موافقتك.

## اختبارك اليدوي
افتح pgAdmin أو أداة PostgreSQL عندك وشوف الجداول والعلاقات الفعلية؛ راجع ERD وتأكد من تشغيل migration على قاعدة الاختبار.

## شروط القبول بواسطة الطالب (EN) — PENDING_OWNER_TEST
تُنفذ اختبارات التشغيل/المتصفح/قاعدة البيانات بواسطة صاحب المشروع فقط. نجاح الـBuild لا يعني نجاح هذه الاختبارات.

- Owner applies migrations on a disposable/local PostgreSQL test DB including standard Identity schema; never wipe real data.
- Required entities and relationships exist; owner verifies create/read representative draft using the prepared commands/checklist and relation integrity.
- Invalid cross-case reference/coordinate/duplicate rejected; delete semantics documented; owner verifies.
- ERD matches actual model and migration; no gameplay persistence table. Q01/Q04 structural checks.

