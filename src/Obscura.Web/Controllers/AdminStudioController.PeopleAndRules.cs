using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using Obscura.Web.Services.Cases;
using Obscura.Web.ViewModels.Admin;

namespace Obscura.Web.Controllers;

public sealed partial class AdminStudioController
{
    [HttpPost("Characters/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCharacter([FromRoute] Guid caseId, CharacterInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid) return FirstModelError(caseId, "characters");

        Character entity;
        if (input.Id is Guid id)
        {
            var found = await db.Characters.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new Character { CaseId = caseId };
            db.Characters.Add(entity);
        }

        entity.Key = input.Key;
        entity.Order = input.Order;
        entity.NameEn = Clean(input.NameEn);
        entity.NameAr = Clean(input.NameAr);
        entity.RoleEn = Clean(input.RoleEn);
        entity.RoleAr = Clean(input.RoleAr);
        entity.BackgroundEn = CleanNullable(input.BackgroundEn);
        entity.BackgroundAr = CleanNullable(input.BackgroundAr);
        entity.PotentialMotiveEn = CleanNullable(input.PotentialMotiveEn);
        entity.PotentialMotiveAr = CleanNullable(input.PotentialMotiveAr);
        entity.PortraitMediaId = input.PortraitMediaId;

        return await CommitAsync(caseId, input.ExpectedRevision, "characters", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Characters/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCharacter([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.Characters.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.CharacterRelationships.AnyAsync(x => x.CaseId == caseId && (x.FromCharacterId == id || x.ToCharacterId == id), cancellationToken)
            || await db.InterviewQuestions.AnyAsync(x => x.CaseId == caseId && x.CharacterId == id, cancellationToken)
            || await db.CaseSolutions.AnyAsync(x => x.CaseId == caseId && x.CorrectCharacterId == id, cancellationToken))
        {
            return Failure(caseId, "characters", text["AdminItemInUse"].Value);
        }

        db.Characters.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "characters", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Relationships/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveRelationship([FromRoute] Guid caseId, RelationshipInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return FirstModelError(caseId, "characters");
        if (input.FromCharacterId == input.ToCharacterId)
        {
            return Failure(caseId, "characters", text["AdminDistinctCharactersRequired"].Value);
        }

        CharacterRelationship entity;
        if (input.Id is Guid id)
        {
            var found = await db.CharacterRelationships.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new CharacterRelationship { CaseId = caseId };
            db.CharacterRelationships.Add(entity);
        }

        entity.FromCharacterId = input.FromCharacterId;
        entity.ToCharacterId = input.ToCharacterId;
        entity.LabelEn = Clean(input.LabelEn);
        entity.LabelAr = Clean(input.LabelAr);
        entity.ConditionGroupId = input.ConditionGroupId;

        return await CommitAsync(caseId, input.ExpectedRevision, "characters", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Relationships/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRelationship([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.CharacterRelationships.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        db.CharacterRelationships.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "characters", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Motives/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveMotive([FromRoute] Guid caseId, MotiveOptionInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid) return FirstModelError(caseId, "characters");

        MotiveOption entity;
        if (input.Id is Guid id)
        {
            var found = await db.MotiveOptions.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new MotiveOption { CaseId = caseId };
            db.MotiveOptions.Add(entity);
        }

        entity.Key = input.Key;
        entity.Order = input.Order;
        entity.TextEn = Clean(input.TextEn);
        entity.TextAr = Clean(input.TextAr);

        return await CommitAsync(caseId, input.ExpectedRevision, "characters", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Motives/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMotive([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.MotiveOptions.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.CaseSolutions.AnyAsync(x => x.CaseId == caseId && x.CorrectMotiveOptionId == id, cancellationToken))
        {
            return Failure(caseId, "characters", text["AdminItemInUse"].Value);
        }

        db.MotiveOptions.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "characters", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Questions/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveQuestion([FromRoute] Guid caseId, InterviewQuestionInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid) return FirstModelError(caseId, "interrogation");

        InterviewQuestion question;
        InterviewAnswer? answer;
        if (input.Id is Guid id)
        {
            var found = await db.InterviewQuestions.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            question = found;
            answer = await db.InterviewAnswers.SingleOrDefaultAsync(x => x.CaseId == caseId && x.InterviewQuestionId == id, cancellationToken);
        }
        else
        {
            question = new InterviewQuestion { CaseId = caseId };
            db.InterviewQuestions.Add(question);
            answer = null;
        }

        question.CharacterId = input.CharacterId;
        question.Key = input.Key;
        question.Order = input.Order;
        question.QuestionEn = Clean(input.QuestionEn);
        question.QuestionAr = Clean(input.QuestionAr);
        question.ConditionGroupId = input.ConditionGroupId;

        if (answer is null)
        {
            answer = new InterviewAnswer { CaseId = caseId, InterviewQuestionId = question.Id };
            db.InterviewAnswers.Add(answer);
        }
        answer.AnswerEn = Clean(input.AnswerEn);
        answer.AnswerAr = Clean(input.AnswerAr);

        return await CommitAsync(caseId, input.ExpectedRevision, "interrogation", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Questions/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteQuestion([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var question = await db.InterviewQuestions.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (question is null) return NotFound();

        if (await db.TimelineEvents.AnyAsync(x => x.CaseId == caseId && x.InterviewQuestionId == id, cancellationToken)
            || await db.ContradictionRules.AnyAsync(x => x.CaseId == caseId && x.InterviewQuestionId == id, cancellationToken)
            || await db.CaseConditions.AnyAsync(x => x.CaseId == caseId && x.InterviewQuestionId == id, cancellationToken)
            || await db.CaseEffects.AnyAsync(x => x.CaseId == caseId && (x.SourceQuestionId == id || x.InterviewQuestionId == id), cancellationToken))
        {
            return Failure(caseId, "interrogation", text["AdminItemInUse"].Value);
        }

        var answer = await db.InterviewAnswers.SingleOrDefaultAsync(x => x.CaseId == caseId && x.InterviewQuestionId == id, cancellationToken);
        if (answer is not null)
        {
            db.InterviewAnswers.Remove(answer);
        }
        db.InterviewQuestions.Remove(question);

        return await CommitAsync(caseId, expectedRevision, "interrogation", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Timeline/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTimelineEvent([FromRoute] Guid caseId, TimelineEventInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid) return FirstModelError(caseId, "interrogation");

        TimelineEvent entity;
        if (input.Id is Guid id)
        {
            var found = await db.TimelineEvents.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new TimelineEvent { CaseId = caseId };
            db.TimelineEvents.Add(entity);
        }

        entity.Key = input.Key;
        entity.Order = input.Order;
        entity.DisplayTimeEn = Clean(input.DisplayTimeEn);
        entity.DisplayTimeAr = Clean(input.DisplayTimeAr);
        entity.TitleEn = Clean(input.TitleEn);
        entity.TitleAr = Clean(input.TitleAr);
        entity.DetailsEn = Clean(input.DetailsEn);
        entity.DetailsAr = Clean(input.DetailsAr);
        entity.EvidenceId = input.EvidenceId;
        entity.InterviewQuestionId = input.InterviewQuestionId;

        return await CommitAsync(caseId, input.ExpectedRevision, "interrogation", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Timeline/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTimelineEvent([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.TimelineEvents.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        db.TimelineEvents.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "interrogation", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Hints/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveHint([FromRoute] Guid caseId, HintInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return FirstModelError(caseId, "rules");

        Hint entity;
        if (input.Id is Guid id)
        {
            var found = await db.Hints.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new Hint { CaseId = caseId };
            db.Hints.Add(entity);
        }

        entity.Order = input.Order;
        entity.Cost = input.Cost;
        entity.TextEn = Clean(input.TextEn);
        entity.TextAr = Clean(input.TextAr);
        entity.ConditionGroupId = input.ConditionGroupId;

        return await CommitAsync(caseId, input.ExpectedRevision, "rules", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Hints/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHint([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.Hints.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        db.Hints.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "rules", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Comparisons/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveComparison([FromRoute] Guid caseId, ComparisonRuleInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return FirstModelError(caseId, "rules");
        if (input.FirstEvidenceId == input.SecondEvidenceId)
        {
            return Failure(caseId, "rules", text["AdminDistinctEvidenceRequired"].Value);
        }

        var (first, second) = CaseAuthoringRules.CanonicalEvidencePair(input.FirstEvidenceId, input.SecondEvidenceId);

        ComparisonRule entity;
        if (input.Id is Guid id)
        {
            var found = await db.ComparisonRules.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new ComparisonRule { CaseId = caseId };
            db.ComparisonRules.Add(entity);
        }

        entity.FirstEvidenceId = first;
        entity.SecondEvidenceId = second;
        entity.ResultEn = Clean(input.ResultEn);
        entity.ResultAr = Clean(input.ResultAr);
        entity.ConditionGroupId = input.ConditionGroupId;

        return await CommitAsync(caseId, input.ExpectedRevision, "rules", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Comparisons/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComparison([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.ComparisonRules.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.CaseConditions.AnyAsync(x => x.CaseId == caseId && x.ComparisonRuleId == id, cancellationToken)
            || await db.CaseEffects.AnyAsync(x => x.CaseId == caseId && x.ComparisonRuleId == id, cancellationToken))
        {
            return Failure(caseId, "rules", text["AdminItemInUse"].Value);
        }

        db.ComparisonRules.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "rules", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Contradictions/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveContradiction([FromRoute] Guid caseId, ContradictionRuleInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return FirstModelError(caseId, "rules");

        if (input.EvidenceDetailId is Guid detailId && !await db.EvidenceDetails.AnyAsync(
                d => d.CaseId == caseId && d.Id == detailId && d.EvidenceId == input.EvidenceId, cancellationToken))
        {
            return Failure(caseId, "rules", text["AdminInvalidReference"].Value);
        }

        ContradictionRule entity;
        if (input.Id is Guid id)
        {
            var found = await db.ContradictionRules.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new ContradictionRule { CaseId = caseId };
            db.ContradictionRules.Add(entity);
        }

        entity.InterviewQuestionId = input.InterviewQuestionId;
        entity.EvidenceId = input.EvidenceId;
        entity.EvidenceDetailId = input.EvidenceDetailId;
        entity.ExplanationEn = Clean(input.ExplanationEn);
        entity.ExplanationAr = Clean(input.ExplanationAr);

        return await CommitAsync(caseId, input.ExpectedRevision, "rules", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Contradictions/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteContradiction([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.ContradictionRules.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.CaseConditions.AnyAsync(x => x.CaseId == caseId && x.ContradictionRuleId == id, cancellationToken)
            || await db.CaseEffects.AnyAsync(x => x.CaseId == caseId && x.ContradictionRuleId == id, cancellationToken))
        {
            return Failure(caseId, "rules", text["AdminItemInUse"].Value);
        }

        db.ContradictionRules.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "rules", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Puzzles/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePuzzle([FromRoute] Guid caseId, PuzzleInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid) return FirstModelError(caseId, "rules");

        Puzzle entity;
        if (input.Id is Guid id)
        {
            var found = await db.Puzzles.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            if (found.Kind != input.Kind &&
                (await db.PuzzleOptions.AnyAsync(x => x.CaseId == caseId && x.PuzzleId == id, cancellationToken)
                 || await db.PuzzleAnswers.AnyAsync(x => x.CaseId == caseId && x.PuzzleId == id, cancellationToken)))
            {
                return Failure(caseId, "rules", text["AdminPuzzleKindInUse"].Value);
            }
            entity = found;
        }
        else
        {
            entity = new Puzzle { CaseId = caseId };
            db.Puzzles.Add(entity);
        }

        entity.Key = input.Key;
        entity.Order = input.Order;
        entity.Kind = input.Kind;
        entity.PromptEn = Clean(input.PromptEn);
        entity.PromptAr = Clean(input.PromptAr);
        entity.SuccessEn = CleanNullable(input.SuccessEn);
        entity.SuccessAr = CleanNullable(input.SuccessAr);
        entity.ConditionGroupId = input.ConditionGroupId;

        return await CommitAsync(caseId, input.ExpectedRevision, "rules", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Puzzles/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePuzzle([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.Puzzles.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.CaseConditions.AnyAsync(x => x.CaseId == caseId && x.PuzzleId == id, cancellationToken)
            || await db.CaseEffects.AnyAsync(x => x.CaseId == caseId && x.PuzzleId == id, cancellationToken))
        {
            return Failure(caseId, "rules", text["AdminItemInUse"].Value);
        }

        var answers = await db.PuzzleAnswers.Where(x => x.CaseId == caseId && x.PuzzleId == id).ToListAsync(cancellationToken);
        var options = await db.PuzzleOptions.Where(x => x.CaseId == caseId && x.PuzzleId == id).ToListAsync(cancellationToken);
        db.PuzzleAnswers.RemoveRange(answers);
        db.PuzzleOptions.RemoveRange(options);
        db.Puzzles.Remove(entity);

        return await CommitAsync(caseId, expectedRevision, "rules", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("PuzzleOptions/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePuzzleOption([FromRoute] Guid caseId, PuzzleOptionInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid) return FirstModelError(caseId, "rules");

        PuzzleOption entity;
        if (input.Id is Guid id)
        {
            var found = await db.PuzzleOptions.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new PuzzleOption { CaseId = caseId, PuzzleId = input.PuzzleId };
            db.PuzzleOptions.Add(entity);
        }

        entity.Order = input.Order;
        entity.Key = input.Key;
        entity.TextEn = Clean(input.TextEn);
        entity.TextAr = Clean(input.TextAr);

        return await CommitAsync(caseId, input.ExpectedRevision, "rules", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("PuzzleOptions/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePuzzleOption([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.PuzzleOptions.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.PuzzleAnswers.AnyAsync(x => x.CaseId == caseId && x.PuzzleOptionId == id, cancellationToken))
        {
            return Failure(caseId, "rules", text["AdminItemInUse"].Value);
        }

        db.PuzzleOptions.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "rules", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("PuzzleAnswers/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePuzzleAnswer([FromRoute] Guid caseId, PuzzleAnswerInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return FirstModelError(caseId, "rules");

        var puzzle = await db.Puzzles.AsNoTracking()
            .SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == input.PuzzleId, cancellationToken);
        if (puzzle is null)
        {
            return Failure(caseId, "rules", text["AdminInvalidReference"].Value);
        }

        PuzzleAnswer entity;
        if (input.Id is Guid id)
        {
            var found = await db.PuzzleAnswers.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new PuzzleAnswer { CaseId = caseId, PuzzleId = puzzle.Id };
            db.PuzzleAnswers.Add(entity);
        }

        entity.Order = input.Order;
        entity.PuzzleOptionId = null;
        entity.TextEn = null;
        entity.TextAr = null;
        entity.Number = null;

        switch (puzzle.Kind)
        {
            case PuzzleKind.Choice or PuzzleKind.Order:
                if (input.PuzzleOptionId is not Guid optId)
                {
                    return Failure(caseId, "rules", text["AdminPuzzleAnswerValueRequired"].Value);
                }
                entity.PuzzleOptionId = optId;
                break;
            case PuzzleKind.Text:
                if (string.IsNullOrWhiteSpace(input.TextEn) && string.IsNullOrWhiteSpace(input.TextAr))
                {
                    return Failure(caseId, "rules", text["AdminPuzzleAnswerValueRequired"].Value);
                }
                entity.TextEn = Clean(input.TextEn);
                entity.TextAr = Clean(input.TextAr);
                break;
            case PuzzleKind.Number:
                if (!input.Number.HasValue)
                {
                    return Failure(caseId, "rules", text["AdminPuzzleAnswerValueRequired"].Value);
                }
                entity.Number = input.Number;
                break;
        }

        return await CommitAsync(caseId, input.ExpectedRevision, "rules", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("PuzzleAnswers/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePuzzleAnswer([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.PuzzleAnswers.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        db.PuzzleAnswers.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "rules", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("ConditionGroups/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveConditionGroup([FromRoute] Guid caseId, ConditionGroupInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid) return FirstModelError(caseId, "rules");

        ConditionGroup entity;
        if (input.Id is Guid id)
        {
            var found = await db.ConditionGroups.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new ConditionGroup { CaseId = caseId };
            db.ConditionGroups.Add(entity);
        }

        entity.Key = input.Key;
        entity.Mode = input.Mode;

        return await CommitAsync(caseId, input.ExpectedRevision, "rules", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("ConditionGroups/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConditionGroup([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.ConditionGroups.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.Locations.AnyAsync(x => x.CaseId == caseId && x.ConditionGroupId == id, cancellationToken)
            || await db.SceneHotspots.AnyAsync(x => x.CaseId == caseId && x.ConditionGroupId == id, cancellationToken)
            || await db.Evidence.AnyAsync(x => x.CaseId == caseId && x.ConditionGroupId == id, cancellationToken)
            || await db.EvidenceDetails.AnyAsync(x => x.CaseId == caseId && x.ConditionGroupId == id, cancellationToken)
            || await db.CharacterRelationships.AnyAsync(x => x.CaseId == caseId && x.ConditionGroupId == id, cancellationToken)
            || await db.InterviewQuestions.AnyAsync(x => x.CaseId == caseId && x.ConditionGroupId == id, cancellationToken)
            || await db.Hints.AnyAsync(x => x.CaseId == caseId && x.ConditionGroupId == id, cancellationToken)
            || await db.ComparisonRules.AnyAsync(x => x.CaseId == caseId && x.ConditionGroupId == id, cancellationToken)
            || await db.Puzzles.AnyAsync(x => x.CaseId == caseId && x.ConditionGroupId == id, cancellationToken)
            || await db.Objectives.AnyAsync(x => x.CaseId == caseId && x.ConditionGroupId == id, cancellationToken)
            || await db.CaseEffects.AnyAsync(x => x.CaseId == caseId && x.ConditionGroupId == id, cancellationToken))
        {
            return Failure(caseId, "rules", text["AdminItemInUse"].Value);
        }

        var rows = await db.CaseConditions.Where(x => x.CaseId == caseId && x.ConditionGroupId == id).ToListAsync(cancellationToken);
        db.CaseConditions.RemoveRange(rows);
        db.ConditionGroups.Remove(entity);

        return await CommitAsync(caseId, expectedRevision, "rules", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Conditions/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCondition([FromRoute] Guid caseId, CaseConditionInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return FirstModelError(caseId, "rules");

        CaseCondition entity;
        if (input.Id is Guid id)
        {
            var found = await db.CaseConditions.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new CaseCondition { CaseId = caseId, ConditionGroupId = input.ConditionGroupId };
            db.CaseConditions.Add(entity);
        }

        entity.Order = input.Order;
        entity.Kind = input.Kind;
        entity.EvidenceId = input.Kind == ConditionKind.DiscoveredEvidence ? input.EvidenceId : null;
        entity.EvidenceDetailId = input.Kind == ConditionKind.InspectedDetail ? input.EvidenceDetailId : null;
        entity.InterviewQuestionId = input.Kind == ConditionKind.AnsweredQuestion ? input.InterviewQuestionId : null;
        entity.PuzzleId = input.Kind == ConditionKind.SolvedPuzzle ? input.PuzzleId : null;
        entity.ContradictionRuleId = input.Kind == ConditionKind.ConfirmedContradiction ? input.ContradictionRuleId : null;
        entity.LocationId = input.Kind == ConditionKind.ExploredLocation ? input.LocationId : null;
        entity.ObjectiveId = input.Kind == ConditionKind.CompletedObjective ? input.ObjectiveId : null;
        entity.ComparisonRuleId = input.Kind == ConditionKind.MadeComparison ? input.ComparisonRuleId : null;
        entity.MinimumCount = input.Kind == ConditionKind.RecordedTheory ? input.MinimumCount : null;

        var hasRequiredTarget = input.Kind switch
        {
            ConditionKind.DiscoveredEvidence => entity.EvidenceId.HasValue,
            ConditionKind.InspectedDetail => entity.EvidenceDetailId.HasValue,
            ConditionKind.AnsweredQuestion => entity.InterviewQuestionId.HasValue,
            ConditionKind.SolvedPuzzle => entity.PuzzleId.HasValue,
            ConditionKind.ConfirmedContradiction => entity.ContradictionRuleId.HasValue,
            ConditionKind.ExploredLocation => entity.LocationId.HasValue,
            ConditionKind.CompletedObjective => entity.ObjectiveId.HasValue,
            ConditionKind.MadeComparison => entity.ComparisonRuleId.HasValue,
            ConditionKind.RecordedTheory => entity.MinimumCount is > 0,
            ConditionKind.CorrectDeduction => true,
            _ => false
        };

        if (!hasRequiredTarget)
        {
            return Failure(caseId, "rules", text["AdminConditionTargetRequired"].Value);
        }

        return await CommitAsync(caseId, input.ExpectedRevision, "rules", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Conditions/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCondition([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.CaseConditions.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        db.CaseConditions.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "rules", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Effects/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEffect([FromRoute] Guid caseId, CaseEffectInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return FirstModelError(caseId, "rules");

        CaseEffect entity;
        if (input.Id is Guid id)
        {
            var found = await db.CaseEffects.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new CaseEffect { CaseId = caseId };
            db.CaseEffects.Add(entity);
        }

        entity.Trigger = input.Trigger;
        entity.SceneHotspotId = input.Trigger == EffectTrigger.SceneHotspot ? input.SceneHotspotId : null;
        entity.SourceDetailId = input.Trigger == EffectTrigger.EvidenceDetail ? input.SourceDetailId : null;
        entity.SourceQuestionId = input.Trigger == EffectTrigger.InterviewQuestion ? input.SourceQuestionId : null;
        entity.PuzzleId = input.Trigger == EffectTrigger.Puzzle ? input.PuzzleId : null;
        entity.ComparisonRuleId = input.Trigger == EffectTrigger.Comparison ? input.ComparisonRuleId : null;
        entity.ContradictionRuleId = input.Trigger == EffectTrigger.Contradiction ? input.ContradictionRuleId : null;
        entity.ConditionGroupId = input.Trigger == EffectTrigger.ConditionGroup ? input.ConditionGroupId : null;

        entity.Target = input.Target;
        entity.EvidenceId = input.Target == EffectTarget.Evidence ? input.EvidenceId : null;
        entity.EvidenceDetailId = input.Target == EffectTarget.EvidenceDetail ? input.EvidenceDetailId : null;
        entity.InterviewQuestionId = input.Target == EffectTarget.InterviewQuestion ? input.InterviewQuestionId : null;
        entity.LocationId = input.Target == EffectTarget.Location ? input.LocationId : null;
        entity.ObjectiveId = input.Target == EffectTarget.Objective ? input.ObjectiveId : null;

        var hasTrigger = input.Trigger switch
        {
            EffectTrigger.SceneHotspot => entity.SceneHotspotId.HasValue,
            EffectTrigger.EvidenceDetail => entity.SourceDetailId.HasValue,
            EffectTrigger.InterviewQuestion => entity.SourceQuestionId.HasValue,
            EffectTrigger.Puzzle => entity.PuzzleId.HasValue,
            EffectTrigger.Comparison => entity.ComparisonRuleId.HasValue,
            EffectTrigger.Contradiction => entity.ContradictionRuleId.HasValue,
            EffectTrigger.ConditionGroup => entity.ConditionGroupId.HasValue,
            _ => false
        };
        var hasTarget = input.Target switch
        {
            EffectTarget.Evidence => entity.EvidenceId.HasValue,
            EffectTarget.EvidenceDetail => entity.EvidenceDetailId.HasValue,
            EffectTarget.InterviewQuestion => entity.InterviewQuestionId.HasValue,
            EffectTarget.Location => entity.LocationId.HasValue,
            EffectTarget.Objective => entity.ObjectiveId.HasValue,
            _ => false
        };

        if (!hasTrigger || !hasTarget)
        {
            return Failure(caseId, "rules", text["AdminEffectEndpointsRequired"].Value);
        }

        return await CommitAsync(caseId, input.ExpectedRevision, "rules", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Effects/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEffect([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.CaseEffects.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        db.CaseEffects.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "rules", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Objectives/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveObjective([FromRoute] Guid caseId, ObjectiveInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid) return FirstModelError(caseId, "rules");

        Objective entity;
        if (input.Id is Guid id)
        {
            var found = await db.Objectives.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new Objective { CaseId = caseId };
            db.Objectives.Add(entity);
        }

        entity.Key = input.Key;
        entity.Order = input.Order;
        entity.LabelEn = Clean(input.LabelEn);
        entity.LabelAr = Clean(input.LabelAr);
        entity.ConditionGroupId = input.ConditionGroupId;
        entity.IsRequired = input.IsRequired;

        return await CommitAsync(caseId, input.ExpectedRevision, "rules", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Objectives/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteObjective([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.Objectives.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.CaseConditions.AnyAsync(x => x.CaseId == caseId && x.ObjectiveId == id, cancellationToken)
            || await db.CaseEffects.AnyAsync(x => x.CaseId == caseId && x.ObjectiveId == id, cancellationToken))
        {
            return Failure(caseId, "rules", text["AdminItemInUse"].Value);
        }

        db.Objectives.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "rules", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Solution/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSolution([FromRoute] Guid caseId, SolutionInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return FirstModelError(caseId, "solution");

        var entity = await db.CaseSolutions.SingleOrDefaultAsync(x => x.CaseId == caseId, cancellationToken);
        if (entity is null)
        {
            entity = new CaseSolution { CaseId = caseId };
            db.CaseSolutions.Add(entity);
        }

        entity.CorrectCharacterId = input.CorrectCharacterId;
        entity.CorrectMotiveOptionId = input.CorrectMotiveOptionId;
        entity.ExplanationEn = Clean(input.ExplanationEn);
        entity.ExplanationAr = Clean(input.ExplanationAr);

        return await CommitAsync(caseId, input.ExpectedRevision, "solution", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Solution/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSolution([FromRoute] Guid caseId, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.CaseSolutions.SingleOrDefaultAsync(x => x.CaseId == caseId, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.SolutionEvidence.AnyAsync(x => x.CaseId == caseId && x.CaseSolutionId == entity.Id, cancellationToken))
        {
            return Failure(caseId, "solution", text["AdminItemInUse"].Value);
        }

        db.CaseSolutions.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "solution", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("SolutionEvidence/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSolutionEvidence([FromRoute] Guid caseId, SolutionEvidenceInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return FirstModelError(caseId, "solution");

        var solution = await db.CaseSolutions.SingleOrDefaultAsync(x => x.CaseId == caseId, cancellationToken);
        if (solution is null)
        {
            return Failure(caseId, "solution", text["AdminSaveSolutionFirst"].Value);
        }

        if (!input.IsRequired && input.Weight <= 0)
        {
            return Failure(caseId, "solution", text["AdminSolutionEvidenceWeightRule"].Value);
        }

        SolutionEvidence entity;
        if (input.Id is Guid id)
        {
            var found = await db.SolutionEvidence.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new SolutionEvidence { CaseId = caseId, CaseSolutionId = solution.Id };
            db.SolutionEvidence.Add(entity);
        }

        entity.EvidenceId = input.EvidenceId;
        entity.IsRequired = input.IsRequired;
        entity.Weight = input.Weight;

        return await CommitAsync(caseId, input.ExpectedRevision, "solution", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("SolutionEvidence/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSolutionEvidence([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.SolutionEvidence.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        db.SolutionEvidence.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "solution", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Evaluation/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEvaluationSettings([FromRoute] Guid caseId, EvaluationSettingsInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return FirstModelError(caseId, "solution");

        var entity = await db.EvaluationSettings.SingleOrDefaultAsync(x => x.CaseId == caseId, cancellationToken);
        if (entity is null)
        {
            entity = new EvaluationSettings { CaseId = caseId };
            db.EvaluationSettings.Add(entity);
        }

        entity.SuspectWeight = input.SuspectWeight;
        entity.MotiveWeight = input.MotiveWeight;
        entity.EvidenceWeight = input.EvidenceWeight;
        entity.HintsWeight = input.HintsWeight;

        if (!CaseAuthoringRules.HasValidWeights(entity))
        {
            return Failure(caseId, "solution", text["AdminWeightsSumRule"].Value);
        }

        return await CommitAsync(caseId, input.ExpectedRevision, "solution", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Evaluation/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEvaluationSettings([FromRoute] Guid caseId, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.EvaluationSettings.SingleOrDefaultAsync(x => x.CaseId == caseId, cancellationToken);
        if (entity is null) return NotFound();

        db.EvaluationSettings.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "solution", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Endings/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEndingChapter([FromRoute] Guid caseId, EndingChapterInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return FirstModelError(caseId, "solution");

        if (input.MediaId is Guid mid && !await db.CaseMedia.AnyAsync(
                m => m.CaseId == caseId && m.Id == mid && m.Role == MediaRole.Ending && m.Access == MediaAccess.Solution, cancellationToken))
        {
            return Failure(caseId, "solution", text["AdminEndingMediaAccessRule"].Value);
        }

        EndingChapter entity;
        if (input.Id is Guid id)
        {
            var found = await db.EndingChapters.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new EndingChapter { CaseId = caseId };
            db.EndingChapters.Add(entity);
        }

        entity.Order = input.Order;
        entity.TitleEn = Clean(input.TitleEn);
        entity.TitleAr = Clean(input.TitleAr);
        entity.BodyEn = Clean(input.BodyEn);
        entity.BodyAr = Clean(input.BodyAr);
        entity.MediaId = input.MediaId;
        entity.CaptionEn = CleanNullable(input.CaptionEn);
        entity.CaptionAr = CleanNullable(input.CaptionAr);

        return await CommitAsync(caseId, input.ExpectedRevision, "solution", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Endings/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEndingChapter([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.EndingChapters.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        db.EndingChapters.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "solution", "AdminItemDeleted", cancellationToken);
    }
}
