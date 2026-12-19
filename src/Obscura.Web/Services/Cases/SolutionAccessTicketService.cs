using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace Obscura.Web.Services.Cases;

public sealed record SolutionTicketPayload(
    string UserId,
    Guid CaseId,
    int Revision,
    bool IsAdminPlaytest,
    int SuspectScore,
    int SuspectWeight,
    int MotiveScore,
    int MotiveWeight,
    int EvidenceScore,
    int EvidenceWeight,
    int HintsScore,
    int HintsWeight,
    int TotalScore);

/// <summary>
/// Issues and verifies short-lived authenticated Data Protection tickets binding a verified correct
/// deduction to the current user ID, case ID, case revision, and playtest/player scope.
/// </summary>
public sealed class SolutionAccessTicketService(IDataProtectionProvider dataProtectionProvider)
{
    private const string Purpose = "OBSCURA.SolutionReveal.v1";
    private static readonly TimeSpan DefaultLifetime = TimeSpan.FromMinutes(30);

    private readonly ITimeLimitedDataProtector _protector =
        dataProtectionProvider.CreateProtector(Purpose).ToTimeLimitedDataProtector();

    public string Issue(
        string userId,
        Guid caseId,
        int revision,
        bool isAdminPlaytest,
        DeductionScoreBreakdown scores,
        TimeSpan? lifetime = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        var payload = new SolutionTicketPayload(
            userId,
            caseId,
            revision,
            isAdminPlaytest,
            scores.SuspectScore,
            scores.SuspectWeight,
            scores.MotiveScore,
            scores.MotiveWeight,
            scores.EvidenceScore,
            scores.EvidenceWeight,
            scores.HintsScore,
            scores.HintsWeight,
            scores.TotalScore);

        var json = JsonSerializer.Serialize(payload);
        return _protector.Protect(json, lifetime ?? DefaultLifetime);
    }

    public bool TryValidate(
        string? ticket,
        string expectedUserId,
        Guid expectedCaseId,
        int expectedRevision,
        bool expectedAdminPlaytest,
        out SolutionTicketPayload? payload)
    {
        payload = null;
        if (string.IsNullOrWhiteSpace(ticket) || string.IsNullOrWhiteSpace(expectedUserId)
            || expectedCaseId == Guid.Empty || expectedRevision < 1)
        {
            return false;
        }

        try
        {
            var json = _protector.Unprotect(ticket);
            var parsed = JsonSerializer.Deserialize<SolutionTicketPayload>(json);
            if (parsed is null)
            {
                return false;
            }

            if (!string.Equals(parsed.UserId, expectedUserId, StringComparison.Ordinal)
                || parsed.CaseId != expectedCaseId
                || parsed.Revision != expectedRevision
                || parsed.IsAdminPlaytest != expectedAdminPlaytest)
            {
                return false;
            }

            payload = parsed;
            return true;
        }
        catch (CryptographicException)
        {
            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
