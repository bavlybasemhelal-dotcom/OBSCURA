# المرحلة 06 — لوحة الأدمن وإنشاء القضايا
## الهدف
تنفيذ لوحة الأدمن وCRUD كامل لكل مكوّن من القضية، بمنشئ من خطوات وإدارة وسائط.

## الناتج
الأدمن ينشئ ويعدل ويحذف ويحفظ مسودات من خلال الموقع؛ التحقق قبل النشر.

## طريقة الاستخدام
اقرأ المراحل السابقة وتقاريرها. أرسل PROMPT.md كاملًا إلى Codex. كودكس ينفذ ويعمل Build فقط؛ ممنوع تشغيل التطبيق أو المتصفح أو الاختبارات الآلية أو تنفيذ أوامر قاعدة البيانات. أنت تختبر بنفسك وتبعت النتيجة؛ لا تنتقل إلى المرحلة التالية قبل موافقتك.

## اختبارك اليدوي
من حساب الأدمن اعمل مسودة قضية اختبار، ارفع صورة، حط hotspot وغيّر إحداثياته، أضف عناصر وعدّل واحذف واحفظ ثم افتحها ثانية. جرّب إدخال حاجة غلط.

## شروط القبول بواسطة الطالب (EN) — PENDING_OWNER_TEST
تُنفذ اختبارات التشغيل/المتصفح/قاعدة البيانات بواسطة صاحب المشروع فقط. نجاح الـBuild لا يعني نجاح هذه الاختبارات.

- Admin creates/edits/deletes actual category/case and all listed child types using UI; database retains valid drafts across restart. No fake Save actions.
- Bilingual visual wizard, upload/preview, dynamic hotspot/detail editor and typed rules. Cross-case, invalid coordinate, unsupported upload and malicious author content rejected.
- User/guest forbidden all Admin routes including mutating AJAX; draft not public; fixed intro untouched.
- Validation blocks incomplete case; Stage 10 final end-to-end playtest remains explicitly pending, not falsely passed. Q03/Q08/Q09.

