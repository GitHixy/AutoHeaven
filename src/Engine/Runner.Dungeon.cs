using System;
using AutoPalace.Game;
using Dalamud.Game.ClientState.Objects.Types;

namespace AutoPalace.Engine;

/// <summary>Heaven-on-High's part of the runner (the contract is the core's Runner.Contract).</summary>
public sealed unsafe partial class Runner
{
    // The nine bosses are VBM's (it has a module for each): nothing of our own on top yet.
    private partial void FightBoss(DateTime now) { }

    private partial void EndBossTactics() { }

    private partial void DungeonMobsFirst(DateTime now) { }

    private partial void DungeonMobsLate(DateTime now) { }

    // No monster here has a sting that repeats on a timer.
    private static partial bool IsRepeatingStinger(IBattleNpc n) => false;

    private partial (Pomander Pomander, string Why)? DecidePomander(PomanderContext c) => HeavenPolicy.Decide(c);

    private partial SkillTimer? DungeonSkillTimer(IBattleNpc n, double secondsInFight, bool witched) => null;

    // The dangerous ones are the bestiary's, played safe like anywhere else: none is beyond every job.
    private static partial bool NeverWake(IBattleNpc n) => false;

    private partial bool NeverWakeHandled => false;

    private partial string? DungeonMovementHold() => null;

    private partial bool DungeonHoldsFocus() => false;

    private partial (int Slot, string Why)? DecideStone(StoneMoment m) => MagicitePolicy.Decide(Snap.Stones, m);

    private static partial string StoneName(byte stone) => MagicitePolicy.Name(stone);

    private partial void ResetDungeonFloor() { }
}
