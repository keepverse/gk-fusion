using FusionRpg.Core.Creatures.Layers;
using FusionRpg.Core.Power;
using FusionRpg.Core.Stats;
using FusionRpg.Core.Stats.Aptitudes;
using FusionRpg.Core.Stats.Derived;
using FusionRpg.Core.Stats.Derived.Subsystems;
using FusionRpg.Core.Status;
using Xunit;
using FusionRpg.Core.Workspace;

namespace FusionRpg.Injector.Tests;

/// <summary>
/// action-enrich AE2.2 (spec-lawn-action-base.md §Design): the lawn grant's baked amount depends on an
/// owner Θ the binder reads from <c>CheatState.PowerIndex</c>. That read must be the actor host's own value
/// for the same entity, and nothing on the board may move it.
/// </summary>
public class LawnGrantThetaParityTests
{
    /// <summary>The Θ these tests drive the fixture hub with — a real, non-zero ladder index, so the
    /// identity below is never the vacuous 0 == 0 it started as.</summary>
    const int Theta = 37;

    static LawnGrantThetaParityTests()
    {
        // CheatState.PowerIndex constructs InjectorPowerIndexProvider(PowerTuningHub.Tuning), which
        // throws before Configure has run — the real hosts do it at RpgHost/Program startup, neither of
        // which runs in this assembly. v2 is the version production pins (spec-green-baseline.md).
        PowerTuningHub.Configure(PowerTuningLoader.Parse(ReadTuning("power-scale.v2.json")));
        // The host's channels read DerivedStatPolicy, and its level contributor StatusPolicy and the pool
        // shares — the same host-startup configure, for the same reason.
        DerivedStatPolicy.Configure(DerivedStatTuningLoader.Parse(ReadTuning("derived-stats.v2.json")));
        FusionRpg.Core.Status.StatusPolicy.Configure(
            FusionRpg.Core.Status.StatusTuningLoader.Parse(ReadTuning("status.v1.json")));
        StatsTuningHub.Configure(StatsTuningLoader.Parse(ReadTuning("stats.v1.json")));
        FusionRpg.Core.Battle.BattleRuleset.ConfigureResources(
            FusionRpg.Core.Battle.BattleResourceTuningLoader.Parse(ReadTuning("battle-resources.v2.json")));
    }

    static string ReadTuning(string file) =>
        File.ReadAllText(Path.Combine(FindRepoRoot(), "data", "tuning", file));

    static StatContext Ctx() => new() { PlayerId = CheatState.CurrentPlayerId };

    static double HubTheta(IPowerIndexProvider index, params BoundDerivedAtom[] grants) =>
        new LawnActorHost(StatSystemBootstrap.CreateDefault(), new Board(index, grants))
            .ResolveDerived(Ctx()).Get(DerivedStatChannels.ProgressionPower);

    /// <summary>The channel carries the provider's Θ — a real value, so this is not 0 == 0.</summary>
    [Fact]
    public void The_Hub_channel_carries_the_power_providers_Theta()
    {
        Assert.Equal((double)Theta, HubTheta(new FixedPowerIndexProvider(Theta)), precision: 6);
    }

    /// <summary>The binder reads <c>CheatState.PowerIndex</c>; the production hub is built with that
    /// same instance, so the channel it must agree with is written by the very provider it reads.</summary>
    [Fact]
    public void The_binders_Theta_source_is_the_provider_that_writes_that_channel()
    {
        var lawnTheta = CheatState.PowerIndex.ActorIndex(Ctx());
        Assert.Equal((double)lawnTheta, HubTheta(CheatState.PowerIndex), precision: 6);
    }

    [Fact]
    public void A_grant_that_tries_to_replace_the_power_index_is_refused()
    {
        var planted = new BoundDerivedAtom(DerivedStatChannels.ProgressionPower, DerivedModifierOp.Replace, Theta + 7, "test.planted");
        Assert.Equal((double)Theta, HubTheta(new FixedPowerIndexProvider(Theta), planted), precision: 6);
    }

    sealed class Board(IPowerIndexProvider index, IReadOnlyList<BoundDerivedAtom> grants) : ILawnBoard
    {
        public int PowerIndex(StatContext entity) => index.ActorIndex(entity);
        public AptitudeAllocation Aptitudes(StatContext entity) => AptitudeAllocation.Empty;
        public IReadOnlyList<ProjectedLayerRow> SpeciesLayers(StatContext entity) => Array.Empty<ProjectedLayerRow>();
        public IReadOnlyList<BoundDerivedAtom> Grants(StatContext entity) => grants;
        public IReadOnlyList<StatusDerivedMod> Statuses(StatContext entity) => Array.Empty<StatusDerivedMod>();
    }

    static string FindRepoRoot()
    {
        return KeepverseRoots.Core();
    }
}
