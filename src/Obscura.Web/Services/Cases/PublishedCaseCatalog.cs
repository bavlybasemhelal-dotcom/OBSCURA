using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;

namespace Obscura.Web.Services.Cases;

public sealed record PublishedCaseSummary(Guid Id, string Slug, string TitleEn, string TitleAr,
    string? SummaryEn, string? SummaryAr, CaseDifficulty Difficulty, int Revision);

public sealed class PublishedCaseCatalog(ApplicationDbContext db)
{
    public IQueryable<PublishedCaseSummary> Query() => db.Cases.AsNoTracking()
        .Where(entry => entry.Status == CaseStatus.Published)
        .Select(entry => new PublishedCaseSummary(entry.Id, entry.Slug, entry.TitleEn, entry.TitleAr,
            entry.SummaryEn, entry.SummaryAr, entry.Difficulty, entry.Revision));
}
