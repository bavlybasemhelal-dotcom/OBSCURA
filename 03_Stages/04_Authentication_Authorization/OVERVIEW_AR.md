# المرحلة 04 — الحسابات والأدوار
## الهدف
صفحات حسابات حقيقية مصممة وربط Identity والصلاحيات.

## الناتج
Signup/Login/Logout وAdmin Login مستقل وحماية السيرفر.

## طريقة الاستخدام
اقرأ المراحل السابقة وتقاريرها. أرسل PROMPT.md كاملًا إلى Codex. كودكس ينفذ ويعمل Build فقط؛ ممنوع تشغيل التطبيق أو المتصفح أو الاختبارات الآلية أو تنفيذ أوامر قاعدة البيانات. أنت تختبر بنفسك وتبعت النتيجة؛ لا تنتقل إلى المرحلة التالية قبل موافقتك.

## اختبارك اليدوي
اعمل حساب جديد، اختبر خطأ الباسورد، سجّل خروج، ادخل الأدمن من الضغط مرتين على اللوجو في الصفحتين. جرّب رابط الأدمن مباشرة وأنت User.

## شروط القبول بواسطة الطالب (EN) — PENDING_OWNER_TEST
تُنفذ اختبارات التشغيل/المتصفح/قاعدة البيانات بواسطة صاحب المشروع فقط. نجاح الـBuild لا يعني نجاح هذه الاختبارات.

- New User signup and real login/log out works. User role assigned even if request injects Admin; duplicate/invalid fails.
- Configured seeded Admin signs in only through Admin Login; normal user cannot access admin route or create admin.
- Direct Admin CRUD test/shell route protected; unauthenticated redirected, User forbidden; admin secret absent from source.
- Both auth logos open Admin Login by double-click/double-tap; keyboard path and separate login verified.
- Real form JS validation and server validation, EN/AR, role dashboards. Q02/Q03.

