using System;
using System.Linq;
using AutoPalace.Game;
using Dalamud.Game.ClientState.Objects.Types;

namespace AutoPalace.Engine;

/// <summary>Heaven-on-High's part of the runner (the contract is the core's Runner.Contract).</summary>
public sealed unsafe partial class Runner
{
    private static readonly string[] MagiciteNames = ["", "Inferno Magicite", "Crag Magicite", "Vortex Magicite", "Elder Magicite"];

    private DateTime lastMagicite = DateTime.MinValue;
    /// <summary>Asked for on this floor: some enchantments forbid magicite, and the game's no isn't worth asking for twice.</summary>
    private int magiciteTries;

    // The nine bosses are VBM's (it has a module for each): nothing of our own on top yet.
    private partial void FightBoss(DateTime now) => UseMagicite(now);

    private partial void EndBossTactics() { }

    private partial void DungeonMobsFirst(DateTime now) => UseMagicite(now);

    private void UseMagicite(DateTime now)
    {
        if (Plan == null || Run?.Kind != RunKind.Title || !Config.AutoPomanders || magiciteTries >= 2 || GameActions.IsDead
            || now - lastMagicite < TimeSpan.FromSeconds(12) || !GameActions.Ready || GameActions.Occupied) return;
        var me = GameActions.Player;
        if (me == null) return;
        var onUs = Plugin.ObjectTable.OfType<IBattleNpc>().Count(n => GameActions.IsEnemy(n) && !n.IsDead && n.TargetObjectId == me.GameObjectId);
        var handled = pomanderLastUsed.TryGetValue(Pomander.Witching, out var at) && now - at < TimeSpan.FromSeconds(25);
        if (MagicitePolicy.Decide(Snap.Stones, new MagiciteMoment(floor, Snap.IsBossFloor, GameActions.InCombat, onUs,
                GameActions.HpRatio, (float)Plan.EmergencyHp, raisingArmed || GameActions.HasStatusNamed("Raising"), Snap.PassageActive,
                behindSchedule, handled)) is not { } use) return;
        var stone = Snap.Stones[use.Slot];
        lastMagicite = now;
        magiciteTries++;
        if (Palace.UseStone(Snap, use.Slot))
            Note($"Floor {floor}: {(stone < MagiciteNames.Length ? MagiciteNames[stone] : "a magicite")} ({use.Why}).");
    }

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

    private partial void ResetDungeonFloor() => magiciteTries = 0;
}
