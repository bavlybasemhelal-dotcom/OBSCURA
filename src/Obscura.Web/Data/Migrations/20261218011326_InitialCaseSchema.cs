using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Obscura.Web.Data.Migrations;

/// <inheritdoc />
public partial class _20261218011326_InitialCaseSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<string>(type: "text", nullable: false),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: true),
                SecurityStamp = table.Column<string>(type: "text", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                PhoneNumber = table.Column<string>(type: "text", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Slug = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                NameEn = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                NameAr = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                DescriptionEn = table.Column<string>(type: "text", nullable: true),
                DescriptionAr = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
                table.CheckConstraint("CK_Categories_slug", "\"Slug\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RoleId = table.Column<string>(type: "text", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<string>(type: "text", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                ProviderKey = table.Column<string>(type: "text", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                UserId = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "text", nullable: false),
                RoleId = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<string>(type: "text", nullable: false),
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CaseConditions",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                Kind = table.Column<int>(type: "integer", nullable: false),
                EvidenceId = table.Column<Guid>(type: "uuid", nullable: true),
                EvidenceDetailId = table.Column<Guid>(type: "uuid", nullable: true),
                InterviewQuestionId = table.Column<Guid>(type: "uuid", nullable: true),
                PuzzleId = table.Column<Guid>(type: "uuid", nullable: true),
                ContradictionRuleId = table.Column<Guid>(type: "uuid", nullable: true),
                LocationId = table.Column<Guid>(type: "uuid", nullable: true),
                ObjectiveId = table.Column<Guid>(type: "uuid", nullable: true),
                ComparisonRuleId = table.Column<Guid>(type: "uuid", nullable: true),
                MinimumCount = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaseConditions", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_CaseConditions_order", "\"Order\" >= 0");
                table.CheckConstraint("CK_CaseConditions_typed_source", "num_nonnulls(\"EvidenceId\", \"EvidenceDetailId\", \"InterviewQuestionId\", \"PuzzleId\", \"ContradictionRuleId\", \"LocationId\", \"ObjectiveId\", \"ComparisonRuleId\") = CASE WHEN \"Kind\" BETWEEN 0 AND 7 THEN 1 ELSE 0 END\nAND ((\"Kind\" = 0 AND \"EvidenceId\" IS NOT NULL AND \"MinimumCount\" IS NULL)\n     OR (\"Kind\" = 1 AND \"EvidenceDetailId\" IS NOT NULL AND \"MinimumCount\" IS NULL)\n     OR (\"Kind\" = 2 AND \"InterviewQuestionId\" IS NOT NULL AND \"MinimumCount\" IS NULL)\n     OR (\"Kind\" = 3 AND \"PuzzleId\" IS NOT NULL AND \"MinimumCount\" IS NULL)\n     OR (\"Kind\" = 4 AND \"ContradictionRuleId\" IS NOT NULL AND \"MinimumCount\" IS NULL)\n     OR (\"Kind\" = 5 AND \"LocationId\" IS NOT NULL AND \"MinimumCount\" IS NULL)\n     OR (\"Kind\" = 6 AND \"ObjectiveId\" IS NOT NULL AND \"MinimumCount\" IS NULL)\n     OR (\"Kind\" = 7 AND \"ComparisonRuleId\" IS NOT NULL AND \"MinimumCount\" IS NULL)\n     OR (\"Kind\" = 8 AND \"MinimumCount\" IS NOT NULL AND \"MinimumCount\" > 0)\n     OR (\"Kind\" = 9 AND \"MinimumCount\" IS NULL))");
            });

        migrationBuilder.CreateTable(
            name: "CaseEffects",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Trigger = table.Column<int>(type: "integer", nullable: false),
                SceneHotspotId = table.Column<Guid>(type: "uuid", nullable: true),
                SourceDetailId = table.Column<Guid>(type: "uuid", nullable: true),
                SourceQuestionId = table.Column<Guid>(type: "uuid", nullable: true),
                PuzzleId = table.Column<Guid>(type: "uuid", nullable: true),
                ComparisonRuleId = table.Column<Guid>(type: "uuid", nullable: true),
                ContradictionRuleId = table.Column<Guid>(type: "uuid", nullable: true),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                Target = table.Column<int>(type: "integer", nullable: false),
                EvidenceId = table.Column<Guid>(type: "uuid", nullable: true),
                EvidenceDetailId = table.Column<Guid>(type: "uuid", nullable: true),
                InterviewQuestionId = table.Column<Guid>(type: "uuid", nullable: true),
                LocationId = table.Column<Guid>(type: "uuid", nullable: true),
                ObjectiveId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaseEffects", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_CaseEffects_typed_target", "num_nonnulls(\"EvidenceId\", \"EvidenceDetailId\", \"InterviewQuestionId\", \"LocationId\", \"ObjectiveId\") = CASE WHEN \"Target\" BETWEEN 0 AND 4 THEN 1 ELSE 0 END\nAND ((\"Target\" = 0 AND \"EvidenceId\" IS NOT NULL)\n     OR (\"Target\" = 1 AND \"EvidenceDetailId\" IS NOT NULL)\n     OR (\"Target\" = 2 AND \"InterviewQuestionId\" IS NOT NULL)\n     OR (\"Target\" = 3 AND \"LocationId\" IS NOT NULL)\n     OR (\"Target\" = 4 AND \"ObjectiveId\" IS NOT NULL))");
                table.CheckConstraint("CK_CaseEffects_typed_trigger", "num_nonnulls(\"SceneHotspotId\", \"SourceDetailId\", \"SourceQuestionId\", \"PuzzleId\", \"ComparisonRuleId\", \"ContradictionRuleId\", \"ConditionGroupId\") = CASE WHEN \"Trigger\" BETWEEN 0 AND 6 THEN 1 ELSE 0 END\nAND ((\"Trigger\" = 0 AND \"SceneHotspotId\" IS NOT NULL)\n     OR (\"Trigger\" = 1 AND \"SourceDetailId\" IS NOT NULL)\n     OR (\"Trigger\" = 2 AND \"SourceQuestionId\" IS NOT NULL)\n     OR (\"Trigger\" = 3 AND \"PuzzleId\" IS NOT NULL)\n     OR (\"Trigger\" = 4 AND \"ComparisonRuleId\" IS NOT NULL)\n     OR (\"Trigger\" = 5 AND \"ContradictionRuleId\" IS NOT NULL)\n     OR (\"Trigger\" = 6 AND \"ConditionGroupId\" IS NOT NULL))");
            });

        migrationBuilder.CreateTable(
            name: "CaseMedia",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                StorageName = table.Column<string>(type: "character varying(125)", maxLength: 125, nullable: false),
                OriginalName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                ContentType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                Width = table.Column<int>(type: "integer", nullable: false),
                Height = table.Column<int>(type: "integer", nullable: false),
                Role = table.Column<int>(type: "integer", nullable: false),
                Access = table.Column<int>(type: "integer", nullable: false),
                AltEn = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                AltAr = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaseMedia", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_CaseMedia_access", "\"Access\" IN (0, 1, 2) AND (\"Role\" <> 7 OR \"Access\" = 2)");
                table.CheckConstraint("CK_CaseMedia_dimensions", "\"SizeBytes\" > 0 AND \"Width\" > 0 AND \"Height\" > 0");
                table.CheckConstraint("CK_CaseMedia_file", "\"StorageName\" ~ '^[a-z0-9][a-z0-9_-]{0,119}[.](png|jpe?g|webp)$' AND ((\"ContentType\" = 'image/png' AND \"StorageName\" LIKE '%.png') OR (\"ContentType\" = 'image/jpeg' AND \"StorageName\" ~ '[.]jpe?g$') OR (\"ContentType\" = 'image/webp' AND \"StorageName\" LIKE '%.webp'))");
                table.CheckConstraint("CK_CaseMedia_role", "\"Role\" BETWEEN 0 AND 7");
            });

        migrationBuilder.CreateTable(
            name: "Cases",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                TitleEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                TitleAr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                SummaryEn = table.Column<string>(type: "text", nullable: true),
                SummaryAr = table.Column<string>(type: "text", nullable: true),
                BriefingEn = table.Column<string>(type: "text", nullable: true),
                BriefingAr = table.Column<string>(type: "text", nullable: true),
                Difficulty = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                CoverMediaId = table.Column<Guid>(type: "uuid", nullable: true),
                MapMediaId = table.Column<Guid>(type: "uuid", nullable: true),
                Revision = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                PublishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cases", x => x.Id);
                table.CheckConstraint("CK_Cases_code", "\"Code\" ~ '^[A-Z0-9]+(-[A-Z0-9]+)*$'");
                table.CheckConstraint("CK_Cases_difficulty", "\"Difficulty\" BETWEEN 0 AND 2");
                table.CheckConstraint("CK_Cases_publish_date", "\"PublishedAt\" IS NULL OR \"PublishedAt\" >= \"CreatedAt\"");
                table.CheckConstraint("CK_Cases_revision", "\"Revision\" > 0 AND \"UpdatedAt\" >= \"CreatedAt\"");
                table.CheckConstraint("CK_Cases_slug", "\"Slug\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_Cases_status", "\"Status\" = 0 OR (\"Status\" = 1 AND \"CategoryId\" IS NOT NULL\n    AND \"CoverMediaId\" IS NOT NULL AND \"PublishedAt\" IS NOT NULL)");
                table.ForeignKey(
                    name: "FK_Cases_CaseMedia_Id_CoverMediaId",
                    columns: x => new { x.Id, x.CoverMediaId },
                    principalTable: "CaseMedia",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_Cases_CaseMedia_Id_MapMediaId",
                    columns: x => new { x.Id, x.MapMediaId },
                    principalTable: "CaseMedia",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_Cases_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Characters",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                NameEn = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                NameAr = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                RoleEn = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                RoleAr = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                BackgroundEn = table.Column<string>(type: "text", nullable: true),
                BackgroundAr = table.Column<string>(type: "text", nullable: true),
                PotentialMotiveEn = table.Column<string>(type: "text", nullable: true),
                PotentialMotiveAr = table.Column<string>(type: "text", nullable: true),
                PortraitMediaId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Characters", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_Characters_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_Characters_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_Characters_CaseMedia_CaseId_PortraitMediaId",
                    columns: x => new { x.CaseId, x.PortraitMediaId },
                    principalTable: "CaseMedia",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_Characters_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ConditionGroups",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Mode = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConditionGroups", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_ConditionGroups_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_ConditionGroups_mode", "\"Mode\" IN (0, 1)");
                table.ForeignKey(
                    name: "FK_ConditionGroups_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "EndingChapters",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                TitleEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                TitleAr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                BodyEn = table.Column<string>(type: "text", nullable: false),
                BodyAr = table.Column<string>(type: "text", nullable: false),
                MediaId = table.Column<Guid>(type: "uuid", nullable: true),
                CaptionEn = table.Column<string>(type: "text", nullable: true),
                CaptionAr = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EndingChapters", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_EndingChapters_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_EndingChapters_CaseMedia_CaseId_MediaId",
                    columns: x => new { x.CaseId, x.MediaId },
                    principalTable: "CaseMedia",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_EndingChapters_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "EvaluationSettings",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SuspectWeight = table.Column<int>(type: "integer", nullable: false),
                MotiveWeight = table.Column<int>(type: "integer", nullable: false),
                EvidenceWeight = table.Column<int>(type: "integer", nullable: false),
                HintsWeight = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EvaluationSettings", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_EvaluationSettings_weights", "\"SuspectWeight\" BETWEEN 0 AND 100 AND \"MotiveWeight\" BETWEEN 0 AND 100 AND \"EvidenceWeight\" BETWEEN 0 AND 100 AND \"HintsWeight\" BETWEEN 0 AND 100 AND \"SuspectWeight\" + \"MotiveWeight\" + \"EvidenceWeight\" + \"HintsWeight\" = 100");
                table.ForeignKey(
                    name: "FK_EvaluationSettings_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "MotiveOptions",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                TextEn = table.Column<string>(type: "text", nullable: false),
                TextAr = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MotiveOptions", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_MotiveOptions_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_MotiveOptions_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_MotiveOptions_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "StoryChapters",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                TitleEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                TitleAr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                BodyEn = table.Column<string>(type: "text", nullable: false),
                BodyAr = table.Column<string>(type: "text", nullable: false),
                MediaId = table.Column<Guid>(type: "uuid", nullable: true),
                CaptionEn = table.Column<string>(type: "text", nullable: true),
                CaptionAr = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StoryChapters", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_StoryChapters_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_StoryChapters_CaseMedia_CaseId_MediaId",
                    columns: x => new { x.CaseId, x.MediaId },
                    principalTable: "CaseMedia",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_StoryChapters_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CharacterRelationships",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                FromCharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                ToCharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                LabelEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                LabelAr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterRelationships", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_CharacterRelationships_distinct", "\"FromCharacterId\" <> \"ToCharacterId\"");
                table.ForeignKey(
                    name: "FK_CharacterRelationships_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterRelationships_Characters_CaseId_FromCharacterId",
                    columns: x => new { x.CaseId, x.FromCharacterId },
                    principalTable: "Characters",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_CharacterRelationships_Characters_CaseId_ToCharacterId",
                    columns: x => new { x.CaseId, x.ToCharacterId },
                    principalTable: "Characters",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_CharacterRelationships_ConditionGroups_CaseId_ConditionGrou~",
                    columns: x => new { x.CaseId, x.ConditionGroupId },
                    principalTable: "ConditionGroups",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "Hints",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                TextEn = table.Column<string>(type: "text", nullable: false),
                TextAr = table.Column<string>(type: "text", nullable: false),
                Cost = table.Column<int>(type: "integer", nullable: false),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Hints", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_Hints_cost", "\"Cost\" >= 0");
                table.CheckConstraint("CK_Hints_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_Hints_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Hints_ConditionGroups_CaseId_ConditionGroupId",
                    columns: x => new { x.CaseId, x.ConditionGroupId },
                    principalTable: "ConditionGroups",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "InterviewQuestions",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                QuestionEn = table.Column<string>(type: "text", nullable: false),
                QuestionAr = table.Column<string>(type: "text", nullable: false),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InterviewQuestions", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_InterviewQuestions_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_InterviewQuestions_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_InterviewQuestions_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InterviewQuestions_Characters_CaseId_CharacterId",
                    columns: x => new { x.CaseId, x.CharacterId },
                    principalTable: "Characters",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_InterviewQuestions_ConditionGroups_CaseId_ConditionGroupId",
                    columns: x => new { x.CaseId, x.ConditionGroupId },
                    principalTable: "ConditionGroups",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "Locations",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                TitleEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                TitleAr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                DescriptionEn = table.Column<string>(type: "text", nullable: true),
                DescriptionAr = table.Column<string>(type: "text", nullable: true),
                PanoramaMediaId = table.Column<Guid>(type: "uuid", nullable: true),
                MapX = table.Column<decimal>(type: "numeric(9,8)", precision: 9, scale: 8, nullable: true),
                MapY = table.Column<decimal>(type: "numeric(9,8)", precision: 9, scale: 8, nullable: true),
                StartsAccessible = table.Column<bool>(type: "boolean", nullable: false),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Locations", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_Locations_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_Locations_map_point", "(\"MapX\" IS NULL AND \"MapY\" IS NULL) OR (\"MapX\" IS NOT NULL AND \"MapY\" IS NOT NULL AND \"MapX\" BETWEEN 0 AND 1 AND \"MapY\" BETWEEN 0 AND 1)");
                table.CheckConstraint("CK_Locations_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_Locations_CaseMedia_CaseId_PanoramaMediaId",
                    columns: x => new { x.CaseId, x.PanoramaMediaId },
                    principalTable: "CaseMedia",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_Locations_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Locations_ConditionGroups_CaseId_ConditionGroupId",
                    columns: x => new { x.CaseId, x.ConditionGroupId },
                    principalTable: "ConditionGroups",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "Objectives",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                LabelEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                LabelAr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                IsRequired = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Objectives", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_Objectives_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_Objectives_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_Objectives_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Objectives_ConditionGroups_CaseId_ConditionGroupId",
                    columns: x => new { x.CaseId, x.ConditionGroupId },
                    principalTable: "ConditionGroups",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "Puzzles",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                Kind = table.Column<int>(type: "integer", nullable: false),
                PromptEn = table.Column<string>(type: "text", nullable: false),
                PromptAr = table.Column<string>(type: "text", nullable: false),
                SuccessEn = table.Column<string>(type: "text", nullable: true),
                SuccessAr = table.Column<string>(type: "text", nullable: true),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Puzzles", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_Puzzles_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_Puzzles_kind", "\"Kind\" BETWEEN 0 AND 3");
                table.CheckConstraint("CK_Puzzles_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_Puzzles_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Puzzles_ConditionGroups_CaseId_ConditionGroupId",
                    columns: x => new { x.CaseId, x.ConditionGroupId },
                    principalTable: "ConditionGroups",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "CaseSolutions",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CorrectCharacterId = table.Column<Guid>(type: "uuid", nullable: true),
                CorrectMotiveOptionId = table.Column<Guid>(type: "uuid", nullable: true),
                ExplanationEn = table.Column<string>(type: "text", nullable: false),
                ExplanationAr = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaseSolutions", x => new { x.CaseId, x.Id });
                table.ForeignKey(
                    name: "FK_CaseSolutions_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CaseSolutions_Characters_CaseId_CorrectCharacterId",
                    columns: x => new { x.CaseId, x.CorrectCharacterId },
                    principalTable: "Characters",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_CaseSolutions_MotiveOptions_CaseId_CorrectMotiveOptionId",
                    columns: x => new { x.CaseId, x.CorrectMotiveOptionId },
                    principalTable: "MotiveOptions",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "InterviewAnswers",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                InterviewQuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                AnswerEn = table.Column<string>(type: "text", nullable: false),
                AnswerAr = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InterviewAnswers", x => new { x.CaseId, x.Id });
                table.ForeignKey(
                    name: "FK_InterviewAnswers_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InterviewAnswers_InterviewQuestions_CaseId_InterviewQuestio~",
                    columns: x => new { x.CaseId, x.InterviewQuestionId },
                    principalTable: "InterviewQuestions",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "Evidence",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                Kind = table.Column<int>(type: "integer", nullable: false),
                NameEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                NameAr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                DescriptionEn = table.Column<string>(type: "text", nullable: true),
                DescriptionAr = table.Column<string>(type: "text", nullable: true),
                LocationId = table.Column<Guid>(type: "uuid", nullable: true),
                StartsAvailable = table.Column<bool>(type: "boolean", nullable: false),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Evidence", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_Evidence_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_Evidence_kind", "\"Kind\" BETWEEN 0 AND 4");
                table.CheckConstraint("CK_Evidence_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_Evidence_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Evidence_ConditionGroups_CaseId_ConditionGroupId",
                    columns: x => new { x.CaseId, x.ConditionGroupId },
                    principalTable: "ConditionGroups",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_Evidence_Locations_CaseId_LocationId",
                    columns: x => new { x.CaseId, x.LocationId },
                    principalTable: "Locations",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "PuzzleOptions",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PuzzleId = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                TextEn = table.Column<string>(type: "text", nullable: false),
                TextAr = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PuzzleOptions", x => new { x.CaseId, x.Id });
                table.UniqueConstraint("AK_PuzzleOptions_CaseId_PuzzleId_Id", x => new { x.CaseId, x.PuzzleId, x.Id });
                table.CheckConstraint("CK_PuzzleOptions_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_PuzzleOptions_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_PuzzleOptions_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PuzzleOptions_Puzzles_CaseId_PuzzleId",
                    columns: x => new { x.CaseId, x.PuzzleId },
                    principalTable: "Puzzles",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "ComparisonRules",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                FirstEvidenceId = table.Column<Guid>(type: "uuid", nullable: false),
                SecondEvidenceId = table.Column<Guid>(type: "uuid", nullable: false),
                ResultEn = table.Column<string>(type: "text", nullable: false),
                ResultAr = table.Column<string>(type: "text", nullable: false),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ComparisonRules", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_ComparisonRules_ordered_pair", "\"FirstEvidenceId\" < \"SecondEvidenceId\"");
                table.ForeignKey(
                    name: "FK_ComparisonRules_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ComparisonRules_ConditionGroups_CaseId_ConditionGroupId",
                    columns: x => new { x.CaseId, x.ConditionGroupId },
                    principalTable: "ConditionGroups",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_ComparisonRules_Evidence_CaseId_FirstEvidenceId",
                    columns: x => new { x.CaseId, x.FirstEvidenceId },
                    principalTable: "Evidence",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_ComparisonRules_Evidence_CaseId_SecondEvidenceId",
                    columns: x => new { x.CaseId, x.SecondEvidenceId },
                    principalTable: "Evidence",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "EvidencePages",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                EvidenceId = table.Column<Guid>(type: "uuid", nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                Role = table.Column<int>(type: "integer", nullable: false),
                MediaId = table.Column<Guid>(type: "uuid", nullable: true),
                TranscriptionEn = table.Column<string>(type: "text", nullable: true),
                TranscriptionAr = table.Column<string>(type: "text", nullable: true),
                SupportedTools = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EvidencePages", x => new { x.CaseId, x.Id });
                table.UniqueConstraint("AK_EvidencePages_CaseId_EvidenceId_Id", x => new { x.CaseId, x.EvidenceId, x.Id });
                table.CheckConstraint("CK_EvidencePages_order", "\"Order\" >= 0");
                table.CheckConstraint("CK_EvidencePages_role", "\"Role\" BETWEEN 0 AND 2");
                table.CheckConstraint("CK_EvidencePages_tools", "\"SupportedTools\" BETWEEN 0 AND 31");
                table.ForeignKey(
                    name: "FK_EvidencePages_CaseMedia_CaseId_MediaId",
                    columns: x => new { x.CaseId, x.MediaId },
                    principalTable: "CaseMedia",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_EvidencePages_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EvidencePages_Evidence_CaseId_EvidenceId",
                    columns: x => new { x.CaseId, x.EvidenceId },
                    principalTable: "Evidence",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "SceneHotspots",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                LocationId = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                X = table.Column<decimal>(type: "numeric(9,8)", precision: 9, scale: 8, nullable: false),
                Y = table.Column<decimal>(type: "numeric(9,8)", precision: 9, scale: 8, nullable: false),
                LabelEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                LabelAr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                ObservationEn = table.Column<string>(type: "text", nullable: false),
                ObservationAr = table.Column<string>(type: "text", nullable: false),
                EvidenceId = table.Column<Guid>(type: "uuid", nullable: true),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SceneHotspots", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_SceneHotspots_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_SceneHotspots_point", "\"X\" BETWEEN 0 AND 1 AND \"Y\" BETWEEN 0 AND 1");
                table.ForeignKey(
                    name: "FK_SceneHotspots_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SceneHotspots_ConditionGroups_CaseId_ConditionGroupId",
                    columns: x => new { x.CaseId, x.ConditionGroupId },
                    principalTable: "ConditionGroups",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_SceneHotspots_Evidence_CaseId_EvidenceId",
                    columns: x => new { x.CaseId, x.EvidenceId },
                    principalTable: "Evidence",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_SceneHotspots_Locations_CaseId_LocationId",
                    columns: x => new { x.CaseId, x.LocationId },
                    principalTable: "Locations",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "SolutionEvidence",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CaseSolutionId = table.Column<Guid>(type: "uuid", nullable: false),
                EvidenceId = table.Column<Guid>(type: "uuid", nullable: false),
                IsRequired = table.Column<bool>(type: "boolean", nullable: false),
                Weight = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SolutionEvidence", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_SolutionEvidence_weight", "\"Weight\" BETWEEN 0 AND 100 AND (\"IsRequired\" OR \"Weight\" > 0)");
                table.ForeignKey(
                    name: "FK_SolutionEvidence_CaseSolutions_CaseId_CaseSolutionId",
                    columns: x => new { x.CaseId, x.CaseSolutionId },
                    principalTable: "CaseSolutions",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_SolutionEvidence_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SolutionEvidence_Evidence_CaseId_EvidenceId",
                    columns: x => new { x.CaseId, x.EvidenceId },
                    principalTable: "Evidence",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "TimelineEvents",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                DisplayTimeEn = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                DisplayTimeAr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                TitleEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                TitleAr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                DetailsEn = table.Column<string>(type: "text", nullable: false),
                DetailsAr = table.Column<string>(type: "text", nullable: false),
                EvidenceId = table.Column<Guid>(type: "uuid", nullable: true),
                InterviewQuestionId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TimelineEvents", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_TimelineEvents_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_TimelineEvents_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_TimelineEvents_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_TimelineEvents_Evidence_CaseId_EvidenceId",
                    columns: x => new { x.CaseId, x.EvidenceId },
                    principalTable: "Evidence",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_TimelineEvents_InterviewQuestions_CaseId_InterviewQuestionId",
                    columns: x => new { x.CaseId, x.InterviewQuestionId },
                    principalTable: "InterviewQuestions",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "PuzzleAnswers",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PuzzleId = table.Column<Guid>(type: "uuid", nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                PuzzleOptionId = table.Column<Guid>(type: "uuid", nullable: true),
                TextEn = table.Column<string>(type: "text", nullable: true),
                TextAr = table.Column<string>(type: "text", nullable: true),
                Number = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PuzzleAnswers", x => new { x.CaseId, x.Id });
                table.CheckConstraint("CK_PuzzleAnswers_one_value", "num_nonnulls(\"PuzzleOptionId\", \"TextEn\", \"Number\") = 1 AND (\"TextEn\" IS NULL) = (\"TextAr\" IS NULL)");
                table.CheckConstraint("CK_PuzzleAnswers_order", "\"Order\" >= 0");
                table.ForeignKey(
                    name: "FK_PuzzleAnswers_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PuzzleAnswers_PuzzleOptions_CaseId_PuzzleId_PuzzleOptionId",
                    columns: x => new { x.CaseId, x.PuzzleId, x.PuzzleOptionId },
                    principalTable: "PuzzleOptions",
                    principalColumns: new[] { "CaseId", "PuzzleId", "Id" });
                table.ForeignKey(
                    name: "FK_PuzzleAnswers_Puzzles_CaseId_PuzzleId",
                    columns: x => new { x.CaseId, x.PuzzleId },
                    principalTable: "Puzzles",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "EvidenceDetails",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                EvidenceId = table.Column<Guid>(type: "uuid", nullable: false),
                EvidencePageId = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                X = table.Column<decimal>(type: "numeric(9,8)", precision: 9, scale: 8, nullable: false),
                Y = table.Column<decimal>(type: "numeric(9,8)", precision: 9, scale: 8, nullable: false),
                LabelEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                LabelAr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                DescriptionEn = table.Column<string>(type: "text", nullable: false),
                DescriptionAr = table.Column<string>(type: "text", nullable: false),
                RequiredTool = table.Column<int>(type: "integer", nullable: false),
                ConditionGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                LinkedEvidenceId = table.Column<Guid>(type: "uuid", nullable: true),
                DetailMediaId = table.Column<Guid>(type: "uuid", nullable: true),
                CropX = table.Column<decimal>(type: "numeric(9,8)", precision: 9, scale: 8, nullable: true),
                CropY = table.Column<decimal>(type: "numeric(9,8)", precision: 9, scale: 8, nullable: true),
                CropWidth = table.Column<decimal>(type: "numeric(9,8)", precision: 9, scale: 8, nullable: true),
                CropHeight = table.Column<decimal>(type: "numeric(9,8)", precision: 9, scale: 8, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EvidenceDetails", x => new { x.CaseId, x.Id });
                table.UniqueConstraint("AK_EvidenceDetails_CaseId_EvidenceId_Id", x => new { x.CaseId, x.EvidenceId, x.Id });
                table.CheckConstraint("CK_EvidenceDetails_crop", "num_nonnulls(\"CropX\", \"CropY\", \"CropWidth\", \"CropHeight\") = 0 OR (num_nonnulls(\"CropX\", \"CropY\", \"CropWidth\", \"CropHeight\") = 4 AND \"CropX\" >= 0 AND \"CropY\" >= 0 AND \"CropWidth\" > 0 AND \"CropHeight\" > 0 AND \"CropX\" + \"CropWidth\" <= 1 AND \"CropY\" + \"CropHeight\" <= 1)");
                table.CheckConstraint("CK_EvidenceDetails_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
                table.CheckConstraint("CK_EvidenceDetails_point", "\"X\" BETWEEN 0 AND 1 AND \"Y\" BETWEEN 0 AND 1");
                table.CheckConstraint("CK_EvidenceDetails_tool", "\"RequiredTool\" IN (0, 1, 2, 4, 8, 16)");
                table.ForeignKey(
                    name: "FK_EvidenceDetails_CaseMedia_CaseId_DetailMediaId",
                    columns: x => new { x.CaseId, x.DetailMediaId },
                    principalTable: "CaseMedia",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_EvidenceDetails_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EvidenceDetails_ConditionGroups_CaseId_ConditionGroupId",
                    columns: x => new { x.CaseId, x.ConditionGroupId },
                    principalTable: "ConditionGroups",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_EvidenceDetails_EvidencePages_CaseId_EvidenceId_EvidencePag~",
                    columns: x => new { x.CaseId, x.EvidenceId, x.EvidencePageId },
                    principalTable: "EvidencePages",
                    principalColumns: new[] { "CaseId", "EvidenceId", "Id" });
                table.ForeignKey(
                    name: "FK_EvidenceDetails_Evidence_CaseId_LinkedEvidenceId",
                    columns: x => new { x.CaseId, x.LinkedEvidenceId },
                    principalTable: "Evidence",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateTable(
            name: "ContradictionRules",
            columns: table => new
            {
                CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                InterviewQuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                EvidenceId = table.Column<Guid>(type: "uuid", nullable: false),
                EvidenceDetailId = table.Column<Guid>(type: "uuid", nullable: true),
                ExplanationEn = table.Column<string>(type: "text", nullable: false),
                ExplanationAr = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContradictionRules", x => new { x.CaseId, x.Id });
                table.ForeignKey(
                    name: "FK_ContradictionRules_Cases_CaseId",
                    column: x => x.CaseId,
                    principalTable: "Cases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ContradictionRules_EvidenceDetails_CaseId_EvidenceId_Eviden~",
                    columns: x => new { x.CaseId, x.EvidenceId, x.EvidenceDetailId },
                    principalTable: "EvidenceDetails",
                    principalColumns: new[] { "CaseId", "EvidenceId", "Id" });
                table.ForeignKey(
                    name: "FK_ContradictionRules_Evidence_CaseId_EvidenceId",
                    columns: x => new { x.CaseId, x.EvidenceId },
                    principalTable: "Evidence",
                    principalColumns: new[] { "CaseId", "Id" });
                table.ForeignKey(
                    name: "FK_ContradictionRules_InterviewQuestions_CaseId_InterviewQuest~",
                    columns: x => new { x.CaseId, x.InterviewQuestionId },
                    principalTable: "InterviewQuestions",
                    principalColumns: new[] { "CaseId", "Id" });
            });

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CaseConditions_CaseId_ComparisonRuleId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "ComparisonRuleId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseConditions_CaseId_ConditionGroupId_Order",
            table: "CaseConditions",
            columns: new[] { "CaseId", "ConditionGroupId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CaseConditions_CaseId_ContradictionRuleId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "ContradictionRuleId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseConditions_CaseId_EvidenceDetailId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "EvidenceDetailId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseConditions_CaseId_EvidenceId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "EvidenceId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseConditions_CaseId_InterviewQuestionId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "InterviewQuestionId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseConditions_CaseId_LocationId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "LocationId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseConditions_CaseId_ObjectiveId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "ObjectiveId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseConditions_CaseId_PuzzleId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "PuzzleId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_ComparisonRuleId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "ComparisonRuleId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_ConditionGroupId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "ConditionGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_ContradictionRuleId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "ContradictionRuleId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_EvidenceDetailId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "EvidenceDetailId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_EvidenceId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "EvidenceId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_InterviewQuestionId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "InterviewQuestionId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_LocationId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "LocationId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_ObjectiveId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "ObjectiveId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_PuzzleId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "PuzzleId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_SceneHotspotId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "SceneHotspotId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_SourceDetailId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "SourceDetailId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseEffects_CaseId_SourceQuestionId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "SourceQuestionId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseMedia_CaseId_StorageName",
            table: "CaseMedia",
            columns: new[] { "CaseId", "StorageName" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Cases_CategoryId",
            table: "Cases",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Cases_Code",
            table: "Cases",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Cases_Id_CoverMediaId",
            table: "Cases",
            columns: new[] { "Id", "CoverMediaId" });

        migrationBuilder.CreateIndex(
            name: "IX_Cases_Id_MapMediaId",
            table: "Cases",
            columns: new[] { "Id", "MapMediaId" });

        migrationBuilder.CreateIndex(
            name: "IX_Cases_Slug",
            table: "Cases",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Cases_Status_Difficulty_CategoryId",
            table: "Cases",
            columns: new[] { "Status", "Difficulty", "CategoryId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseSolutions_CaseId",
            table: "CaseSolutions",
            column: "CaseId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CaseSolutions_CaseId_CorrectCharacterId",
            table: "CaseSolutions",
            columns: new[] { "CaseId", "CorrectCharacterId" });

        migrationBuilder.CreateIndex(
            name: "IX_CaseSolutions_CaseId_CorrectMotiveOptionId",
            table: "CaseSolutions",
            columns: new[] { "CaseId", "CorrectMotiveOptionId" });

        migrationBuilder.CreateIndex(
            name: "IX_Categories_Slug",
            table: "Categories",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CharacterRelationships_CaseId_ConditionGroupId",
            table: "CharacterRelationships",
            columns: new[] { "CaseId", "ConditionGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_CharacterRelationships_CaseId_FromCharacterId_ToCharacterId",
            table: "CharacterRelationships",
            columns: new[] { "CaseId", "FromCharacterId", "ToCharacterId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CharacterRelationships_CaseId_ToCharacterId",
            table: "CharacterRelationships",
            columns: new[] { "CaseId", "ToCharacterId" });

        migrationBuilder.CreateIndex(
            name: "IX_Characters_CaseId_Key",
            table: "Characters",
            columns: new[] { "CaseId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Characters_CaseId_Order",
            table: "Characters",
            columns: new[] { "CaseId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Characters_CaseId_PortraitMediaId",
            table: "Characters",
            columns: new[] { "CaseId", "PortraitMediaId" });

        migrationBuilder.CreateIndex(
            name: "IX_ComparisonRules_CaseId_ConditionGroupId",
            table: "ComparisonRules",
            columns: new[] { "CaseId", "ConditionGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_ComparisonRules_CaseId_FirstEvidenceId_SecondEvidenceId",
            table: "ComparisonRules",
            columns: new[] { "CaseId", "FirstEvidenceId", "SecondEvidenceId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ComparisonRules_CaseId_SecondEvidenceId",
            table: "ComparisonRules",
            columns: new[] { "CaseId", "SecondEvidenceId" });

        migrationBuilder.CreateIndex(
            name: "IX_ConditionGroups_CaseId_Key",
            table: "ConditionGroups",
            columns: new[] { "CaseId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ContradictionRules_CaseId_EvidenceId_EvidenceDetailId",
            table: "ContradictionRules",
            columns: new[] { "CaseId", "EvidenceId", "EvidenceDetailId" });

        migrationBuilder.CreateIndex(
            name: "IX_ContradictionRules_CaseId_InterviewQuestionId_EvidenceId",
            table: "ContradictionRules",
            columns: new[] { "CaseId", "InterviewQuestionId", "EvidenceId" },
            unique: true,
            filter: "\"EvidenceDetailId\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_ContradictionRules_CaseId_InterviewQuestionId_EvidenceId_Ev~",
            table: "ContradictionRules",
            columns: new[] { "CaseId", "InterviewQuestionId", "EvidenceId", "EvidenceDetailId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EndingChapters_CaseId_MediaId",
            table: "EndingChapters",
            columns: new[] { "CaseId", "MediaId" });

        migrationBuilder.CreateIndex(
            name: "IX_EndingChapters_CaseId_Order",
            table: "EndingChapters",
            columns: new[] { "CaseId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EvaluationSettings_CaseId",
            table: "EvaluationSettings",
            column: "CaseId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Evidence_CaseId_ConditionGroupId",
            table: "Evidence",
            columns: new[] { "CaseId", "ConditionGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_Evidence_CaseId_Key",
            table: "Evidence",
            columns: new[] { "CaseId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Evidence_CaseId_LocationId",
            table: "Evidence",
            columns: new[] { "CaseId", "LocationId" });

        migrationBuilder.CreateIndex(
            name: "IX_Evidence_CaseId_Order",
            table: "Evidence",
            columns: new[] { "CaseId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EvidenceDetails_CaseId_ConditionGroupId",
            table: "EvidenceDetails",
            columns: new[] { "CaseId", "ConditionGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_EvidenceDetails_CaseId_DetailMediaId",
            table: "EvidenceDetails",
            columns: new[] { "CaseId", "DetailMediaId" });

        migrationBuilder.CreateIndex(
            name: "IX_EvidenceDetails_CaseId_EvidenceId_EvidencePageId",
            table: "EvidenceDetails",
            columns: new[] { "CaseId", "EvidenceId", "EvidencePageId" });

        migrationBuilder.CreateIndex(
            name: "IX_EvidenceDetails_CaseId_EvidencePageId_Key",
            table: "EvidenceDetails",
            columns: new[] { "CaseId", "EvidencePageId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EvidenceDetails_CaseId_LinkedEvidenceId",
            table: "EvidenceDetails",
            columns: new[] { "CaseId", "LinkedEvidenceId" });

        migrationBuilder.CreateIndex(
            name: "IX_EvidencePages_CaseId_EvidenceId_Order",
            table: "EvidencePages",
            columns: new[] { "CaseId", "EvidenceId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EvidencePages_CaseId_EvidenceId_Role",
            table: "EvidencePages",
            columns: new[] { "CaseId", "EvidenceId", "Role" },
            unique: true,
            filter: "\"Role\" IN (1, 2)");

        migrationBuilder.CreateIndex(
            name: "IX_EvidencePages_CaseId_MediaId",
            table: "EvidencePages",
            columns: new[] { "CaseId", "MediaId" });

        migrationBuilder.CreateIndex(
            name: "IX_Hints_CaseId_ConditionGroupId",
            table: "Hints",
            columns: new[] { "CaseId", "ConditionGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_Hints_CaseId_Order",
            table: "Hints",
            columns: new[] { "CaseId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InterviewAnswers_CaseId_InterviewQuestionId",
            table: "InterviewAnswers",
            columns: new[] { "CaseId", "InterviewQuestionId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InterviewQuestions_CaseId_CharacterId_Key",
            table: "InterviewQuestions",
            columns: new[] { "CaseId", "CharacterId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InterviewQuestions_CaseId_CharacterId_Order",
            table: "InterviewQuestions",
            columns: new[] { "CaseId", "CharacterId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InterviewQuestions_CaseId_ConditionGroupId",
            table: "InterviewQuestions",
            columns: new[] { "CaseId", "ConditionGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_Locations_CaseId_ConditionGroupId",
            table: "Locations",
            columns: new[] { "CaseId", "ConditionGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_Locations_CaseId_Key",
            table: "Locations",
            columns: new[] { "CaseId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Locations_CaseId_Order",
            table: "Locations",
            columns: new[] { "CaseId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Locations_CaseId_PanoramaMediaId",
            table: "Locations",
            columns: new[] { "CaseId", "PanoramaMediaId" });

        migrationBuilder.CreateIndex(
            name: "IX_MotiveOptions_CaseId_Key",
            table: "MotiveOptions",
            columns: new[] { "CaseId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MotiveOptions_CaseId_Order",
            table: "MotiveOptions",
            columns: new[] { "CaseId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Objectives_CaseId_ConditionGroupId",
            table: "Objectives",
            columns: new[] { "CaseId", "ConditionGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_Objectives_CaseId_Key",
            table: "Objectives",
            columns: new[] { "CaseId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Objectives_CaseId_Order",
            table: "Objectives",
            columns: new[] { "CaseId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PuzzleAnswers_CaseId_PuzzleId_Order",
            table: "PuzzleAnswers",
            columns: new[] { "CaseId", "PuzzleId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PuzzleAnswers_CaseId_PuzzleId_PuzzleOptionId",
            table: "PuzzleAnswers",
            columns: new[] { "CaseId", "PuzzleId", "PuzzleOptionId" });

        migrationBuilder.CreateIndex(
            name: "IX_PuzzleOptions_CaseId_PuzzleId_Key",
            table: "PuzzleOptions",
            columns: new[] { "CaseId", "PuzzleId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PuzzleOptions_CaseId_PuzzleId_Order",
            table: "PuzzleOptions",
            columns: new[] { "CaseId", "PuzzleId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Puzzles_CaseId_ConditionGroupId",
            table: "Puzzles",
            columns: new[] { "CaseId", "ConditionGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_Puzzles_CaseId_Key",
            table: "Puzzles",
            columns: new[] { "CaseId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Puzzles_CaseId_Order",
            table: "Puzzles",
            columns: new[] { "CaseId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SceneHotspots_CaseId_ConditionGroupId",
            table: "SceneHotspots",
            columns: new[] { "CaseId", "ConditionGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_SceneHotspots_CaseId_EvidenceId",
            table: "SceneHotspots",
            columns: new[] { "CaseId", "EvidenceId" });

        migrationBuilder.CreateIndex(
            name: "IX_SceneHotspots_CaseId_LocationId_Key",
            table: "SceneHotspots",
            columns: new[] { "CaseId", "LocationId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SolutionEvidence_CaseId_CaseSolutionId_EvidenceId",
            table: "SolutionEvidence",
            columns: new[] { "CaseId", "CaseSolutionId", "EvidenceId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SolutionEvidence_CaseId_EvidenceId",
            table: "SolutionEvidence",
            columns: new[] { "CaseId", "EvidenceId" });

        migrationBuilder.CreateIndex(
            name: "IX_StoryChapters_CaseId_MediaId",
            table: "StoryChapters",
            columns: new[] { "CaseId", "MediaId" });

        migrationBuilder.CreateIndex(
            name: "IX_StoryChapters_CaseId_Order",
            table: "StoryChapters",
            columns: new[] { "CaseId", "Order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TimelineEvents_CaseId_EvidenceId",
            table: "TimelineEvents",
            columns: new[] { "CaseId", "EvidenceId" });

        migrationBuilder.CreateIndex(
            name: "IX_TimelineEvents_CaseId_InterviewQuestionId",
            table: "TimelineEvents",
            columns: new[] { "CaseId", "InterviewQuestionId" });

        migrationBuilder.CreateIndex(
            name: "IX_TimelineEvents_CaseId_Key",
            table: "TimelineEvents",
            columns: new[] { "CaseId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TimelineEvents_CaseId_Order",
            table: "TimelineEvents",
            columns: new[] { "CaseId", "Order" },
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_CaseConditions_Cases_CaseId",
            table: "CaseConditions",
            column: "CaseId",
            principalTable: "Cases",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_CaseConditions_ComparisonRules_CaseId_ComparisonRuleId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "ComparisonRuleId" },
            principalTable: "ComparisonRules",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseConditions_ConditionGroups_CaseId_ConditionGroupId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "ConditionGroupId" },
            principalTable: "ConditionGroups",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseConditions_ContradictionRules_CaseId_ContradictionRuleId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "ContradictionRuleId" },
            principalTable: "ContradictionRules",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseConditions_EvidenceDetails_CaseId_EvidenceDetailId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "EvidenceDetailId" },
            principalTable: "EvidenceDetails",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseConditions_Evidence_CaseId_EvidenceId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "EvidenceId" },
            principalTable: "Evidence",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseConditions_InterviewQuestions_CaseId_InterviewQuestionId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "InterviewQuestionId" },
            principalTable: "InterviewQuestions",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseConditions_Locations_CaseId_LocationId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "LocationId" },
            principalTable: "Locations",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseConditions_Objectives_CaseId_ObjectiveId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "ObjectiveId" },
            principalTable: "Objectives",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseConditions_Puzzles_CaseId_PuzzleId",
            table: "CaseConditions",
            columns: new[] { "CaseId", "PuzzleId" },
            principalTable: "Puzzles",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_Cases_CaseId",
            table: "CaseEffects",
            column: "CaseId",
            principalTable: "Cases",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_ComparisonRules_CaseId_ComparisonRuleId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "ComparisonRuleId" },
            principalTable: "ComparisonRules",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_ConditionGroups_CaseId_ConditionGroupId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "ConditionGroupId" },
            principalTable: "ConditionGroups",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_ContradictionRules_CaseId_ContradictionRuleId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "ContradictionRuleId" },
            principalTable: "ContradictionRules",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_EvidenceDetails_CaseId_EvidenceDetailId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "EvidenceDetailId" },
            principalTable: "EvidenceDetails",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_EvidenceDetails_CaseId_SourceDetailId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "SourceDetailId" },
            principalTable: "EvidenceDetails",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_Evidence_CaseId_EvidenceId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "EvidenceId" },
            principalTable: "Evidence",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_InterviewQuestions_CaseId_InterviewQuestionId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "InterviewQuestionId" },
            principalTable: "InterviewQuestions",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_InterviewQuestions_CaseId_SourceQuestionId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "SourceQuestionId" },
            principalTable: "InterviewQuestions",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_Locations_CaseId_LocationId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "LocationId" },
            principalTable: "Locations",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_Objectives_CaseId_ObjectiveId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "ObjectiveId" },
            principalTable: "Objectives",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_Puzzles_CaseId_PuzzleId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "PuzzleId" },
            principalTable: "Puzzles",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseEffects_SceneHotspots_CaseId_SceneHotspotId",
            table: "CaseEffects",
            columns: new[] { "CaseId", "SceneHotspotId" },
            principalTable: "SceneHotspots",
            principalColumns: new[] { "CaseId", "Id" });

        migrationBuilder.AddForeignKey(
            name: "FK_CaseMedia_Cases_CaseId",
            table: "CaseMedia",
            column: "CaseId",
            principalTable: "Cases",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CaseMedia_Cases_CaseId",
            table: "CaseMedia");

        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "CaseConditions");

        migrationBuilder.DropTable(
            name: "CaseEffects");

        migrationBuilder.DropTable(
            name: "CharacterRelationships");

        migrationBuilder.DropTable(
            name: "EndingChapters");

        migrationBuilder.DropTable(
            name: "EvaluationSettings");

        migrationBuilder.DropTable(
            name: "Hints");

        migrationBuilder.DropTable(
            name: "InterviewAnswers");

        migrationBuilder.DropTable(
            name: "PuzzleAnswers");

        migrationBuilder.DropTable(
            name: "SolutionEvidence");

        migrationBuilder.DropTable(
            name: "StoryChapters");

        migrationBuilder.DropTable(
            name: "TimelineEvents");

        migrationBuilder.DropTable(
            name: "AspNetRoles");

        migrationBuilder.DropTable(
            name: "AspNetUsers");

        migrationBuilder.DropTable(
            name: "ComparisonRules");

        migrationBuilder.DropTable(
            name: "ContradictionRules");

        migrationBuilder.DropTable(
            name: "Objectives");

        migrationBuilder.DropTable(
            name: "SceneHotspots");

        migrationBuilder.DropTable(
            name: "PuzzleOptions");

        migrationBuilder.DropTable(
            name: "CaseSolutions");

        migrationBuilder.DropTable(
            name: "EvidenceDetails");

        migrationBuilder.DropTable(
            name: "InterviewQuestions");

        migrationBuilder.DropTable(
            name: "Puzzles");

        migrationBuilder.DropTable(
            name: "MotiveOptions");

        migrationBuilder.DropTable(
            name: "EvidencePages");

        migrationBuilder.DropTable(
            name: "Characters");

        migrationBuilder.DropTable(
            name: "Evidence");

        migrationBuilder.DropTable(
            name: "Locations");

        migrationBuilder.DropTable(
            name: "ConditionGroups");

        migrationBuilder.DropTable(
            name: "Cases");

        migrationBuilder.DropTable(
            name: "CaseMedia");

        migrationBuilder.DropTable(
            name: "Categories");
    }
}
