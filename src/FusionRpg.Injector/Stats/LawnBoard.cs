using FusionRpg.Core.Creatures.Layers;
using FusionRpg.Core.Stats;
using FusionRpg.Core.Stats.Aptitudes;
using FusionRpg.Core.Stats.Derived.Subsystems;
using FusionRpg.Core.Status;

namespace FusionRpg.Injector.Stats;

/// <summary>What this process knows about the entities on the live board: everything that shapes one, from
/// caches that are refreshed away from the hot path.</summary>
sealed class LawnBoard : ILawnBoard
{
    public int PowerIndex(StatContext entity) => CheatState.PowerIndex.ActorIndex(entity);
    public AptitudeAllocation Aptitudes(StatContext entity) => CheatState.SpeciesAllocation.Resolve(entity);
    public IReadOnlyList<ProjectedLayerRow> SpeciesLayers(StatContext entity) => CheatState.SpeciesLayer.Resolve(entity);

    /// <summary>Live grants on this entity, and the shared tree's open nodes, which reach every entity.</summary>
    public IReadOnlyList<BoundDerivedAtom> Grants(StatContext entity) =>
        GrantedDerivedAtoms.For(entity).Concat(TreeBoundAtomsCache.For(entity)).ToList();

    public IReadOnlyList<StatusDerivedMod> Statuses(StatContext entity) => StatusDerivedMods.For(entity);
}
