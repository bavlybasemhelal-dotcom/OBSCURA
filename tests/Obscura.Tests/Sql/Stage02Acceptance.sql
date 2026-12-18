\set ON_ERROR_STOP on
\encoding UTF8
SELECT current_database() AS test_database, current_user AS test_role;
SELECT "MigrationId" FROM "__EFMigrationsHistory" ORDER BY "MigrationId";
BEGIN;

DO $checks$
DECLARE
    case_a uuid := gen_random_uuid();
    case_b uuid := gen_random_uuid();
    room_a uuid := gen_random_uuid();
    room_b uuid := gen_random_uuid();
    hotspot uuid := gen_random_uuid();
    category uuid := gen_random_uuid();
    suffix text := replace(case_a::text, '-', '');
BEGIN
    IF current_database() !~ '^obscura_test_stage02_[a-z0-9_]+$' THEN
        RAISE EXCEPTION 'Use a dedicated Stage 02 database.';
    END IF;

    IF to_regclass('public."AspNetUsers"') IS NULL OR to_regclass('public."AspNetRoles"') IS NULL
       OR to_regclass('public."CaseSolutions"') IS NULL OR to_regclass('public."CaseEffects"') IS NULL THEN
        RAISE EXCEPTION 'Expected Identity and case tables were not created.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" LIKE '%InitialCaseSchema') THEN
        RAISE EXCEPTION 'Expected the initial case migration in the history table.';
    END IF;

    INSERT INTO "Categories" ("Id", "Slug", "NameEn", "NameAr")
    VALUES (category, 'test-' || suffix, 'Archive test', 'تصنيف اختبار');

    INSERT INTO "Cases" ("Id", "Code", "Slug", "CategoryId", "TitleEn", "TitleAr", "Difficulty", "Status", "Revision", "CreatedAt", "UpdatedAt")
    VALUES (case_a, 'TEST-A-' || upper(suffix), 'test-a-' || suffix, category, 'First draft', 'المسودة الأولى', 0, 0, 1, now(), now()),
           (case_b, 'TEST-B-' || upper(suffix), 'test-b-' || suffix, category, 'Second draft', 'المسودة الثانية', 1, 0, 1, now(), now());

    INSERT INTO "Locations" ("Id", "CaseId", "Key", "Order", "TitleEn", "TitleAr", "StartsAccessible", "MapX", "MapY")
    VALUES (room_a, case_a, 'archive', 0, 'Archive', 'الأرشيف', true, 0.5, 0.25),
           (room_b, case_b, 'archive', 0, 'Archive', 'الأرشيف', true, 0.5, 0.25);
    INSERT INTO "SceneHotspots" ("Id", "CaseId", "LocationId", "Key", "X", "Y", "LabelEn", "LabelAr", "ObservationEn", "ObservationAr")
    VALUES (hotspot, case_a, room_a, 'drawer', 0.25, 0.75, 'Drawer', 'درج', 'Closed drawer', 'درج مغلق');

    IF NOT EXISTS (
        SELECT 1 FROM "Cases" c
        JOIN "Locations" l ON l."CaseId" = c."Id"
        JOIN "SceneHotspots" h ON h."CaseId" = l."CaseId" AND h."LocationId" = l."Id"
        WHERE c."Id" = case_a AND c."Status" = 0 AND c."TitleAr" = 'المسودة الأولى' AND h."Id" = hotspot
    ) THEN
        RAISE EXCEPTION 'Draft or owned hotspot could not be read.';
    END IF;
    RAISE NOTICE 'PASS: read a bilingual draft, location and hotspot.';

    BEGIN
        UPDATE "SceneHotspots" SET "LocationId" = room_b WHERE "CaseId" = case_a AND "Id" = hotspot;
        RAISE EXCEPTION 'A cross-case location was accepted.';
    EXCEPTION WHEN foreign_key_violation THEN
        RAISE NOTICE 'PASS: cross-case reference rejected.';
    END;
    BEGIN
        UPDATE "SceneHotspots" SET "X" = 1.01 WHERE "CaseId" = case_a AND "Id" = hotspot;
        RAISE EXCEPTION 'An out-of-bounds coordinate was accepted.';
    EXCEPTION WHEN check_violation THEN
        RAISE NOTICE 'PASS: normalized coordinate enforced.';
    END;
    BEGIN
        INSERT INTO "Locations" ("Id", "CaseId", "Key", "Order", "TitleEn", "TitleAr", "StartsAccessible")
        VALUES (gen_random_uuid(), case_a, 'archive', 1, 'Another archive', 'أرشيف آخر', true);
        RAISE EXCEPTION 'A duplicate scoped key was accepted.';
    EXCEPTION WHEN unique_violation THEN
        RAISE NOTICE 'PASS: duplicate key rejected in the same case.';
    END;
    BEGIN
        INSERT INTO "EvaluationSettings" ("Id", "CaseId", "SuspectWeight", "MotiveWeight", "EvidenceWeight", "HintsWeight")
        VALUES (gen_random_uuid(), case_a, 40, 20, 31, 10);
        RAISE EXCEPTION 'Evaluation weights totaling 101 were accepted.';
    EXCEPTION WHEN check_violation THEN
        RAISE NOTICE 'PASS: invalid evaluation weights rejected.';
    END;
    BEGIN
        DELETE FROM "Locations" WHERE "CaseId" = case_a AND "Id" = room_a;
        RAISE EXCEPTION 'A referenced location was deleted.';
    EXCEPTION WHEN foreign_key_violation THEN
        RAISE NOTICE 'PASS: deleting a referenced child is blocked.';
    END;

    DELETE FROM "Cases" WHERE "Id" = case_a;
    IF EXISTS (SELECT 1 FROM "Locations" WHERE "CaseId" = case_a) OR
       EXISTS (SELECT 1 FROM "SceneHotspots" WHERE "CaseId" = case_a) OR
       NOT EXISTS (SELECT 1 FROM "Locations" WHERE "CaseId" = case_b AND "Id" = room_b) THEN
        RAISE EXCEPTION 'Case cascade affected the wrong rows.';
    END IF;
    RAISE NOTICE 'PASS: case deletion removes owned rows only.';
END;
$checks$;

ROLLBACK;
