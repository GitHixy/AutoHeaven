using System;
using AutoPalace.Dungeons;
using AutoPalace.Game;

namespace AutoPalace.Engine;

/// <summary>
/// Which pomander to use right now, if any, in Heaven-on-High. Big pulls and emergencies first, then cures, then the
/// boss and danger buffs, then the floor-start routine. The same shape as the Palace's rules, with three of its own in
/// place of Rage, Lust and Resolution: Frailty (every monster on the floor deals 30% less and takes 30% more for three
/// minutes), Petrification (every monster is stone for 30 s and dies in a hit) and Concealment (unseen by monsters and
/// traps until we act or get hit). "Maygi" is Maygi's Heaven-on-High handbook.
/// </summary>
public static class HeavenPolicy
{
    /// <summary>Under this much HP a Petrification saves the fight, however few monsters it's for.</summary>
    private const float LastWayOut = 0.3f;

    public static (Pomander Pomander, string Why)? Decide(PomanderContext c)
    {
        var p = c.Palace;
        var cfg = c.Config;
        if (!cfg.AutoPomanders || c.Transfigured) return null;

        bool Has(Pomander x) => p.Count(x) > 0;
        bool Fresh(Pomander x) => Has(x) && !c.UsedThisFloor.Contains(x);
        var title = c.Kind == RunKind.Title;

        // No items: Serenity is the only way out. Up to 50 the potions are hardly needed and the last one is kept.
        if (c.ItemPenalty)
            return cfg.PomanderSerenity && !c.InCombat && Fresh(Pomander.Serenity) && (p.Floor > 50 || p.Count(Pomander.Serenity) >= 2)
                ? (Pomander.Serenity, "No items on this floor") : null;
        // Steel and Strength carry over floors: a new one while the last has more than two minutes left wastes it.
        bool Lasts(Pomander x) => x switch
        {
            Pomander.Steel => c.SteelLeft > 120,
            Pomander.Strength => c.StrengthLeft > 120,
            _ => false,
        };
        // Witching for each new pack, never two on the same one.
        bool WitchingReady() => Has(Pomander.Witching)
                                && (!c.UsedThisFloor.Contains(Pomander.Witching)
                                    || (c.SinceWitching > TimeSpan.FromSeconds(25) && c.FreshAggro >= 2));
        // The last Steel and Strength of a set belong to its boss. Kenko (70) needs neither (Maygi).
        var hardSet = title && !p.IsBossFloor && p.Floor % 10 >= 6 && p.Floor is < 61 or > 70 and < 91;
        bool Spare(Pomander x) => Fresh(x) && (!hardSet || x is not (Pomander.Steel or Pomander.Strength) || p.Count(x) > 1);

        // ------------------------------------------------------------ big pulls
        var bigPull = c.TankPacks ? c.Aggro >= 5 || (c.Aggro >= 4 && c.HpRatio < 0.5f) || (c.Aggro >= 3 && c.HpRatio < 0.4f) : c.Aggro >= 3;
        var petrified = c.UsedThisFloor.Contains(Pomander.Petrification);
        // Many monsters and the way still closed: a hit each for the kills it wants (StoneRule).
        var crowd = !p.PassageActive && c.MonstersNear >= StoneRule.Crowd;
        if (cfg.PomanderEmergency && c.InCombat && bigPull && !p.IsBossFloor)
        {
            // One answer per pack: what's on us is witched or stone already.
            var unanswered = c.SinceWitching >= TimeSpan.FromSeconds(25) && c.SincePetrification >= TimeSpan.FromSeconds(25);
            if (unanswered && crowd && Fresh(Pomander.Petrification))
                return (Pomander.Petrification, $"{c.Aggro} on us and {c.MonstersNear} near: a hit each");
            if (WitchingReady() && c.SincePetrification >= TimeSpan.FromSeconds(StoneRule.Lasts)) return (Pomander.Witching, $"{c.Aggro} enemies on us");
            if (unanswered)
            {
                if (Fresh(Pomander.Petrification) && !p.PassageActive) return (Pomander.Petrification, $"{c.Aggro} enemies on us and no Witching: Petrification");
                if (Fresh(Pomander.Frailty)) return (Pomander.Frailty, $"{c.Aggro} enemies on us and no Witching: Frailty");
            }
        }
        if (cfg.PomanderEmergency && c.SpareWitching && WitchingReady() && c.SincePetrification >= TimeSpan.FromSeconds(StoneRule.Lasts))
            return (Pomander.Witching, $"{c.Aggro} enemies on us: one of three Witchings");

        // ------------------------------------------------------------ emergencies
        if (cfg.PomanderEmergency && c.InCombat && c.HpRatio < c.Plan.EmergencyHp)
        {
            if (title && !c.RaisingArmed && Has(Pomander.Raising))
                return (Pomander.Raising, $"HP {c.HpRatio:P0}: a second life now");
            // Stone: nothing hits us any more.
            if (c.SincePetrification < TimeSpan.FromSeconds(StoneRule.Lasts) && !p.IsBossFloor) return null;
            if (c.Aggro >= 2 && WitchingReady() && !p.IsBossFloor)
                return (Pomander.Witching, $"HP {c.HpRatio:P0} with {c.Aggro} enemies on us");
            // From 51 two of them take a third of our HP in the time a Steel and a Frailty need: what ends the fight goes first.
            if (p.Floor >= 51 && !p.IsBossFloor && !c.AllWitched && Fresh(Pomander.Petrification) && c.Aggro >= 2 && (crowd || c.HpRatio < LastWayOut))
                return (Pomander.Petrification, $"HP {c.HpRatio:P0} with {c.Aggro} on us: turn them to stone");
            if (!c.AllWitched && (p.IsBossFloor || c.HpRatio < 0.5f ? Fresh(Pomander.Steel) : Spare(Pomander.Steel)) && c.SteelLeft <= 0)
                return (Pomander.Steel, $"HP {c.HpRatio:P0}: harden up");
            if (!p.IsBossFloor && !c.AllWitched && c.Aggro >= 1)
            {
                if (Fresh(Pomander.Frailty)) return (Pomander.Frailty, $"HP {c.HpRatio:P0}: weaken them");
                if (Fresh(Pomander.Petrification) && c.HpRatio < LastWayOut)
                    return (Pomander.Petrification, $"HP {c.HpRatio:P0} with {c.Aggro} on us: turn them to stone");
            }
        }

        // The kills the Beacon still wants, a hit each: on 97-99, the hardest floors, any Petrification, and from 71 whenever
        // the set runs out of time. A spare one from 51, with many near.
        if (title && c.InCombat && !p.IsBossFloor && !p.PassageActive && c.Aggro >= 1 && c.MonstersNear >= 2 && !c.AllWitched
            && Fresh(Pomander.Petrification) && (p.Floor >= 97 || (p.Floor >= 71 && c.RageForTime)
                                                 || (p.Floor >= 51 && crowd && p.Count(Pomander.Petrification) >= 2)))
            return (Pomander.Petrification, p.Floor >= 97 ? "97-99: every monster to stone" : "the kills in a hit each");
        // Behind the clock: 30% more damage taken by everything on the floor.
        if (title && c.InCombat && c.RageForTime && !p.IsBossFloor && !p.PassageActive && c.Aggro >= 1 && !petrified && Fresh(Pomander.Frailty))
            return (Pomander.Frailty, "the set's clock is running out: Frailty for the kills");

        // The third of a stack waits for nothing: its next coffer can't even be opened. Two stay for the emergencies. Over 401
        // floors up to 50, no Petrification was used at all.
        if (title && c.InCombat && !p.IsBossFloor && !p.PassageActive && p.Floor < 71 && !c.AllWitched
            && c.SinceWitching >= TimeSpan.FromSeconds(25) && c.SincePetrification >= TimeSpan.FromSeconds(25))
        {
            if (c.Aggro >= 3 && p.Count(Pomander.Petrification) >= 3 && Fresh(Pomander.Petrification))
                return (Pomander.Petrification, $"{c.Aggro} on us and three in the bag: a hit each");
            if (c.Aggro >= 2 && p.Count(Pomander.Frailty) >= 3 && Fresh(Pomander.Frailty))
                return (Pomander.Frailty, $"{c.Aggro} on us and three in the bag: weaken the floor");
        }

        // ------------------------------------------------------------ cures
        if (cfg.PomanderPurity && c.Pox && Has(Pomander.Purity))
            return (Pomander.Purity, "Pox");
        // Up to 50 the last one is kept from Amnesia too, unless HP runs low.
        if (cfg.PomanderSerenity && Fresh(Pomander.Serenity) && c.CureAmnesia
            && (p.Floor > 50 || p.Count(Pomander.Serenity) >= 2 || c.HpRatio < 0.6f))
            return (Pomander.Serenity, "Amnesia: no abilities");
        // Floor 99 always has Gloom and two more enchantments (Maygi).
        if (cfg.PomanderSerenity && !c.InCombat && Fresh(Pomander.Serenity) && p.Floor == 99 && (c.Gloom || c.BadEnchantment))
            return (Pomander.Serenity, "Floor 99's enchantments");
        // Other bad enchantments, and Gloom from 71, only from a stack of two: the last one is kept for a no-items floor.
        if (cfg.PomanderSerenity && !c.InCombat && Fresh(Pomander.Serenity) && p.Count(Pomander.Serenity) >= (p.PassageActive ? 3 : 2)
            && (c.BadEnchantment || (p.Floor > 70 && c.Gloom)))
            return (Pomander.Serenity, "Bad floor enchantment");

        if (c.InCombat) return null;

        // Keep a Raising on us all the time: it stays until a KO uses it or the set ends. Up to 50 two wait for the deep
        // floors: over every player's floors 78 were armed there for 2 deaths in 1,991, and 18 below for 27 in 539. Low HP
        // still arms one anywhere.
        if (cfg.PomanderRaisingOnBoss && title && !c.RaisingArmed && Fresh(Pomander.Raising) && (p.Floor > 50 || p.Count(Pomander.Raising) >= 3))
            return (Pomander.Raising, "A second life ready");

        // ------------------------------------------------------------ boss floor, before the pull
        if (p.IsBossFloor)
        {
            if (c.BossEngaged || c.BossBuffsDone || p.Floor == 100) return null;
            // Up to 30 they come back faster than they go. The bosses of 40 and 50 are easy without, and 51-70 wants them
            // all: only from a full stack. Kenko (70) needs none; the last two bosses get everything.
            bool ForBoss(Pomander x) => Fresh(x) && !Lasts(x) && (p.Floor is <= 30 or >= 80 || p.Count(x) >= 3);
            if (cfg.PomanderBuffsOnBoss && ForBoss(Pomander.Steel)) return (Pomander.Steel, "Boss ahead");
            if (cfg.PomanderBuffsOnBoss && ForBoss(Pomander.Strength)) return (Pomander.Strength, "Boss ahead");
            return null;
        }

        // ------------------------------------------------------------ the way out is open, with monsters asleep across it
        // Pulling them away one by one takes 30 to 70 s. Up to 70 the last one is kept for the hard floors.
        if (title && p.PassageActive && c.GuardsAhead > 0 && !c.HoardAhead && Fresh(Pomander.Concealment)
            && (p.Floor >= 71 || p.Count(Pomander.Concealment) >= 2))
            return (Pomander.Concealment, "monsters asleep on the way out: past them unseen");

        // ------------------------------------------------------------ a known killer is close
        if (c.DangerNear && title)
        {
            // The way is open: past it unseen.
            if (p.PassageActive && Fresh(Pomander.Concealment) && (p.Floor >= 71 || p.Count(Pomander.Concealment) >= 3))
                return (Pomander.Concealment, "Dangerous monster on the way out: past it unseen");
            if (!c.DangerBuffsDone)
            {
                bool Plenty(Pomander x) => Spare(x) && !Lasts(x) && p.Count(x) >= (p.Floor >= 71 ? 2 : 3);
                if (Plenty(Pomander.Steel)) return (Pomander.Steel, "Dangerous monster nearby");
                if (Plenty(Pomander.Strength)) return (Pomander.Strength, "Dangerous monster nearby");
            }
        }

        // ------------------------------------------------------------ deep floors
        // From 71 one monster's plain attacks can kill: a spare Steel on every floor, then a spare Strength. Past 90 there
        // is no boss left to keep one for.
        if (title && p.Floor >= 71)
            foreach (var x in new[] { Pomander.Steel, Pomander.Strength })
                if (p.Count(x) >= (p.Floor > 90 ? 1 : 2) && Fresh(x) && !Lasts(x))
                    return (x, "Deep floor: a spare one for the fights");
        if (c.LastStrengthNow)
            return (Pomander.Strength, "Seven minutes left in the set: it lasts to the end");
        if (title && c.SetLate && Spare(Pomander.Strength) && !Lasts(Pomander.Strength) && p.Count(Pomander.Strength) >= 2)
            return (Pomander.Strength, "Catching up on the set clock");

        // Fake exits are traps too, and a Safety takes them away (Maygi). Over every player's floors, HP fell under 30% on a
        // quarter of those with a fake, against one in twenty.
        if (title && !p.IsBossFloor && p.FakeExits && p.Count(Pomander.Safety) >= (p.Floor >= 31 ? 1 : 2) && Fresh(Pomander.Safety))
            return (Pomander.Safety, "Fake Beacons on this floor: disarm them");

        // ------------------------------------------------------------ the hoard
        if (c.HoardSensed && !c.Plan.Caution && Fresh(Pomander.Intuition))
            return (Pomander.Intuition, "The Accursed Hoard is on this floor");

        return c.FloorStartDone ? null : FloorStart(c, title, Has, Fresh);
    }

    private static (Pomander Pomander, string Why)? FloorStart(PomanderContext c, bool title, Func<Pomander, bool> has, Func<Pomander, bool> fresh)
    {
        var p = c.Palace;
        var lastOfSet = p.Floor % 10 == 9;
        if (!title)
        {
            if (!lastOfSet && fresh(Pomander.Affluence)) return (Pomander.Affluence, "More coffers on the next floor");
            return fresh(Pomander.Fortune) ? (Pomander.Fortune, "Better coffers") : null;
        }

        // The otter trap takes every action away for 30 s, and from 61 a luring trap is death: see them or switch them
        // off, spares before that. The last floor before a boss spends them too, since the boss floor has none.
        var deadly = p.Floor >= 61 || lastOfSet;
        if (p.Floor >= 31 && p.Count(Pomander.Safety) >= (deadly ? 1 : 2) && fresh(Pomander.Safety))
            return (Pomander.Safety, deadly ? "Deep floor: disarm the traps" : "Disarm the traps (a spare Safety)");
        if (p.Floor >= 31 && p.Count(Pomander.Sight) >= (deadly ? 1 : 2) && fresh(Pomander.Sight) && !c.UsedThisFloor.Contains(Pomander.Safety))
            return (Pomander.Sight, deadly ? "Deep floor: show the traps" : "Show the traps (a spare Sight)");
        // Maygi: not past the seventh floor of a set, and not where every second counts.
        if (p.Floor < 71 && p.Floor % 10 is >= 1 and <= 7 && p.Count(Pomander.Intuition) >= 2 && fresh(Pomander.Intuition))
            return (Pomander.Intuition, "Look for the Accursed Hoard (a spare Intuition)");
        // The next floor holds a boss, or nothing at all. A deep floor is shortened by two minutes, a high one by twenty
        // seconds: two wait for the deep ones.
        if (!lastOfSet && fresh(Pomander.Flight) && (p.Floor >= 70 || p.Count(Pomander.Flight) >= 3 || c.SetLate))
            return (Pomander.Flight, "Fewer monsters on the next floor");
        if (AlterRule.Worth(p.Floor, p.Count(Pomander.Alteration), Dungeon.Current.AlteredFloors, c.SetLate, c.UsedThisFloor) && fresh(Pomander.Alteration))
            return (Pomander.Alteration, "A spare one: a room of mimics or mandragoras on the next floor");
        if (c.UsedThisFloor.Contains(Pomander.Fortune) || c.UsedThisFloor.Contains(Pomander.Affluence)) return null;
        // Affluence and Flight together only fill the next floor for nothing: from 91 the coffers aren't worth it.
        var affluence = !lastOfSet && p.Floor < 91;
        var killsHere = c.Altered || c.Plan.Clear != Learning.ClearMode.Passage || !affluence;
        if (killsHere && has(Pomander.Fortune)) return (Pomander.Fortune, "Better coffers (a floor of kills)");
        if (affluence && has(Pomander.Affluence)) return (Pomander.Affluence, "More coffers on the next floor");
        return has(Pomander.Fortune) ? (Pomander.Fortune, "Better coffers") : null;
    }
}
