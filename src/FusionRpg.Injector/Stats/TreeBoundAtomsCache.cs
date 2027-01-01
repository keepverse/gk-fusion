using FusionRpg.Core.Stats;
using FusionRpg.Core.Stats.Derived.Subsystems;

namespace FusionRpg.Injector.Stats;

/// <summary>
/// The open nodes of the commander's shared trees, as <see cref="RpgClient.RefreshTreeBoundAtomsAsync"/> last
/// fetched them: the injector has no store to read them from. They reach every entity of the player alike, so
/// <see cref="For"/> ignores which one asks.
/// </summary>
public static class TreeBoundAtomsCache
{
    static volatile IReadOnlyList<BoundDerivedAtom> _atoms = Array.Empty<BoundDerivedAtom>();

    /// <summary>Called from the transport (<c>RpgClient.RefreshTreeBoundAtomsAsync</c>) after a
    /// successful fetch. A tree spend changes every living entity's resolve, so this is a stat
    /// invalidation like <see cref="CheatState.ApplyCommanderAllocation"/>'s own — never touched from
    /// a hot-path stat resolve.</summary>
    public static void Apply(IReadOnlyList<BoundDerivedAtom> atoms)
    {
        _atoms = atoms;
        CheatState.Stats.Invalidate();
    }

    /// <summary>Every cached commander-scope tree atom. Never null; never throws — an empty cache (no
    /// fetch yet, or the player owns no shared-tree nodes) is a normal state, not an error.</summary>
    public static IReadOnlyList<BoundDerivedAtom> For(StatContext ctx) => _atoms;
}
