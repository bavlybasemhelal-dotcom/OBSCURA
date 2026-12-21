-- Owner-run, additive content update for a development database with OBS-H02 already published.
BEGIN;

DO $quiet_shelf$
DECLARE
    case_id uuid;
    group_id uuid;
    sheet_detail_id uuid;
    carrier_detail_id uuid;
    carrier_id uuid;
    back_page_id uuid;
    note_id uuid;
BEGIN
    SELECT "Id" INTO case_id
    FROM "Cases"
    WHERE "Code" = 'OBS-H02' AND "Slug" = 'obs-h02' AND "Status" = 1
    FOR UPDATE;

    IF case_id IS NULL THEN
        RAISE EXCEPTION 'OBS-H02 is not published in this database. Use the official case setup for a new database.';
    END IF;

    SELECT detail."Id" INTO sheet_detail_id
    FROM "EvidenceDetails" detail
    JOIN "Evidence" evidence ON evidence."CaseId" = detail."CaseId" AND evidence."Id" = detail."EvidenceId"
    WHERE detail."CaseId" = case_id AND evidence."Key" = 'sheet' AND detail."Key" = 'sheet-entry';

    SELECT detail."Id", detail."EvidenceId", detail."EvidencePageId"
    INTO carrier_detail_id, carrier_id, back_page_id
    FROM "EvidenceDetails" detail
    JOIN "Evidence" evidence ON evidence."CaseId" = detail."CaseId" AND evidence."Id" = detail."EvidenceId"
    WHERE detail."CaseId" = case_id AND evidence."Key" = 'carrier' AND detail."Key" = 'carrier-entry';

    IF sheet_detail_id IS NULL OR carrier_detail_id IS NULL THEN
        RAISE EXCEPTION 'The two authored clue records for OBS-H02 are missing.';
    END IF;

    SELECT "Id" INTO group_id FROM "ConditionGroups"
    WHERE "CaseId" = case_id AND "Key" = 'quiet-shelf-discovery';

    SELECT "Id" INTO note_id FROM "EvidenceDetails"
    WHERE "CaseId" = case_id AND "EvidenceId" = carrier_id AND "Key" = 'quiet-shelf-note';

    IF group_id IS NOT NULL OR note_id IS NOT NULL THEN
        IF EXISTS (
            SELECT 1 FROM "EvidenceDetails" detail
            JOIN "ConditionGroups" rules ON rules."CaseId" = detail."CaseId" AND rules."Id" = detail."ConditionGroupId"
            WHERE detail."CaseId" = case_id AND detail."Id" = note_id
              AND detail."EvidencePageId" = back_page_id AND detail."RequiredTool" = 0
              AND rules."Id" = group_id AND rules."Mode" = 0
        ) AND (
            SELECT COUNT(DISTINCT "EvidenceDetailId") FROM "CaseConditions"
            WHERE "CaseId" = case_id AND "ConditionGroupId" = group_id AND "Kind" = 1
              AND "EvidenceDetailId" IN (sheet_detail_id, carrier_detail_id)
        ) = 2 AND (
            SELECT COUNT(*) FROM "CaseConditions"
            WHERE "CaseId" = case_id AND "ConditionGroupId" = group_id
        ) = 2 AND EXISTS (
            SELECT 1 FROM "CaseEffects"
            WHERE "CaseId" = case_id AND "ConditionGroupId" = group_id
              AND "Trigger" = 6 AND "Target" = 1 AND "EvidenceDetailId" = note_id
        ) THEN
            RAISE NOTICE 'The Quiet Shelf is already installed.';
            RETURN;
        END IF;
        RAISE EXCEPTION 'A record with the Quiet Shelf key already exists with different rules. Existing content was preserved.';
    END IF;

    group_id := gen_random_uuid();
    note_id := gen_random_uuid();

    INSERT INTO "ConditionGroups" ("CaseId", "Id", "Key", "Mode")
    VALUES (case_id, group_id, 'quiet-shelf-discovery', 0);

    INSERT INTO "CaseConditions" ("CaseId", "Id", "ConditionGroupId", "Order", "Kind", "EvidenceDetailId")
    VALUES (case_id, gen_random_uuid(), group_id, 1, 1, sheet_detail_id),
           (case_id, gen_random_uuid(), group_id, 2, 1, carrier_detail_id);

    INSERT INTO "EvidenceDetails" (
        "CaseId", "Id", "EvidenceId", "EvidencePageId", "Key", "X", "Y",
        "LabelEn", "LabelAr", "DescriptionEn", "DescriptionAr", "RequiredTool", "ConditionGroupId")
    VALUES (
        case_id, note_id, carrier_id, back_page_id, 'quiet-shelf-note', 0.5, 0.13,
        'The Quiet Shelf', 'سرّ الرف الهادئ',
        'D5 appears on both the booking sheet and the dispatch record. The cataloguers had a name for the shelf where documents from the same review waited together: the Quiet Shelf. The repeated room code was enough for the next shift to put the papers in the same place without passing a note.',
        'رمز D5 موجود في استمارة الحجز وقيد إرسال الحافظة. كان موظفو الفهرسة يسمّوا مكان تجميع أوراق المراجعة «الرف الهادئ». تكرار رمز الغرفة كان يكفي عشان موظف الوردية التالية يجمع الورق في المكان نفسه من غير ما يحتاج رسالة بين الوردّيتين.',
        0, group_id);

    INSERT INTO "CaseEffects" ("CaseId", "Id", "Trigger", "ConditionGroupId", "Target", "EvidenceDetailId")
    VALUES (case_id, gen_random_uuid(), 6, group_id, 1, note_id);

    RAISE NOTICE 'The Quiet Shelf installed for OBS-H02.';
END;
$quiet_shelf$;

COMMIT;
