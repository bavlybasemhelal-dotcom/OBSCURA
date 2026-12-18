using System.Text;
using Obscura.Tests.Fixtures;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using Obscura.Web.Services.Cases;
using Xunit;

namespace Obscura.Tests;

public sealed class CaseValidationAndMediaTests
{
    [Fact]
    public void ImageInspectorAcceptsValidPngAndRejectsSpoofedScriptPayload()
    {
        var validPng = TestOnlySampleCaseFixture.CreateMinimalPng();
        Assert.True(CaseMediaStorage.TryInspectImage(validPng, out var mime, out var width, out var height));
        Assert.Equal("image/png", mime);
        Assert.Equal(1, width);
        Assert.Equal(1, height);

        var fakeSvg = Encoding.UTF8.GetBytes("<svg xmlns=\"http://www.w3.org/2000/svg\"><script>alert(1)</script></svg>");
        Assert.False(CaseMediaStorage.TryInspectImage(fakeSvg, out _, out _, out _));

        var truncated = validPng[..33];
        Assert.False(CaseMediaStorage.TryInspectImage(truncated, out _, out _, out _));
    }

    [Fact]
    public void CanonicalEvidencePairOrdersDeterministicallyLikePostgreSqlUuid()
    {
        var a = new Guid("80000000-0000-0000-0000-000000000000");
        var b = new Guid("01000000-0000-0000-0000-000000000000");
        var (first, second) = CaseAuthoringRules.CanonicalEvidencePair(a, b);
        Assert.Equal(b, first);
        Assert.Equal(a, second);
    }

    [Fact]
    public void ReachabilityDetectsCircularDependencyAndAcceptsValidChain()
    {
        var caseId = Guid.NewGuid();
        var locId = Guid.NewGuid();
        var evId = Guid.NewGuid();
        var groupId = Guid.NewGuid();

        var location = new Location
        {
            CaseId = caseId,
            Id = locId,
            Key = "locked-room",
            StartsAccessible = false,
            ConditionGroupId = groupId
        };
        var hotspot = new SceneHotspot
        {
            CaseId = caseId,
            LocationId = locId,
            Key = "desk",
            X = 0.5m,
            Y = 0.5m,
            EvidenceId = evId
        };
        var evidence = new Evidence
        {
            CaseId = caseId,
            Id = evId,
            Key = "key",
            StartsAvailable = false
        };
        var group = new ConditionGroup
        {
            CaseId = caseId,
            Id = groupId,
            Key = "needs-key",
            Mode = ConditionMode.All
        };
        var condition = new CaseCondition
        {
            CaseId = caseId,
            ConditionGroupId = groupId,
            Kind = ConditionKind.DiscoveredEvidence,
            EvidenceId = evId
        };
        var requiredProof = new SolutionEvidence
        {
            CaseId = caseId,
            EvidenceId = evId,
            IsRequired = true,
            Weight = 100
        };

        var cyclic = CaseReachabilityValidator.Analyze(
            [location], [hotspot], [evidence], [], [], [], [], [],
            [group], [condition], [], [], [requiredProof]);

        Assert.Contains("Reachability.RequiredEvidence", cyclic.Issues);
        Assert.Contains("Reachability.UnreachableGate", cyclic.Issues);

        location.StartsAccessible = true;
        location.ConditionGroupId = null;

        var valid = CaseReachabilityValidator.Analyze(
            [location], [hotspot], [evidence], [], [], [], [], [],
            [group], [condition], [], [], [requiredProof]);

        Assert.Empty(valid.Issues);
        Assert.Equal(1, valid.ReachableEvidence);
    }

    [Fact]
    public void CorrectDeductionCanUnlockOptionalContentButCannotSupplyRequiredProof()
    {
        var caseId = Guid.NewGuid();
        var group = new ConditionGroup { CaseId = caseId, Mode = ConditionMode.All };
        var condition = new CaseCondition
        {
            CaseId = caseId, ConditionGroupId = group.Id, Kind = ConditionKind.CorrectDeduction
        };
        var initialProof = new Evidence { CaseId = caseId, StartsAvailable = true };
        var solvedExtra = new Evidence { CaseId = caseId, ConditionGroupId = group.Id };
        var requiredProof = new SolutionEvidence { CaseId = caseId, IsRequired = true, EvidenceId = initialProof.Id };

        var valid = CaseReachabilityValidator.Analyze(
            [], [], [initialProof, solvedExtra], [], [], [], [], [], [group], [condition], [], [], [requiredProof]);
        Assert.Empty(valid.Issues);
        Assert.Equal(2, valid.ReachableEvidence);

        requiredProof.EvidenceId = solvedExtra.Id;
        var invalid = CaseReachabilityValidator.Analyze(
            [], [], [initialProof, solvedExtra], [], [], [], [], [], [group], [condition], [], [], [requiredProof]);
        Assert.Contains("Reachability.RequiredEvidence", invalid.Issues);
        Assert.Equal(1, invalid.ReachableEvidence);
    }
}
