using AutoPalace.Dungeons;
using AutoPalace.Engine;
using AutoPalace.Game;
using AutoPalace.Learning;
using AutoPalace.Models;
using Xunit;

namespace AutoHeaven.Tests;

/// <summary>The Heavenly Naga's gaze (51-54): out of its cone, and turned away as well while close.</summary>
public class CalcifyingMistTests
{
    [Fact]
    public void ItsConeIsKnown() => Assert.True(GazeRule.Fans[GazeRule.CalcifyingMist] >= 90);

    [Theory]
    [InlineData(GazeRule.CalcifyingMist, 3f, true)]
    [InlineData(GazeRule.CalcifyingMist, 9.5f, true)]
    [InlineData(GazeRule.CalcifyingMist, 12f, false)]
    [InlineData(GazeRule.CursedGaze, 3f, false)]
    public void TurnsAwayToo(uint action, float distance, bool turn) => Assert.Equal(turn, GazeRule.TurnToo(action, distance, 7.8f));
}

/// <summary>Heaven-on-High's profile: the values the rest of the plugin builds on.</summary>
public class HeavenProfileTests
{
    private static readonly IDungeonProfile P = Dungeon.Current;

    [Fact]
    public void Identity()
    {
        Assert.Equal("AutoHeaven", P.PluginName);
        Assert.Equal("autoheaven", P.SiteApi);
        Assert.Equal(2u, P.DeepDungeonId);
        Assert.Equal(100, P.LastFloor);
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(90, true)]
    [InlineData(99, false)]
    [InlineData(100, true)]
    [InlineData(1, false)]
    public void BossFloors(int floor, bool boss) => Assert.Equal(boss, P.IsBossFloor(floor));

    [Theory]
    [InlineData(1u, Pomander.Safety)]
    [InlineData(11u, Pomander.Serenity)]
    [InlineData(12u, Pomander.None)]       // Rage, the Palace's
    [InlineData(14u, Pomander.Intuition)]
    [InlineData(15u, Pomander.Raising)]
    [InlineData(16u, Pomander.None)]       // Resolution, the Palace's
    [InlineData(17u, Pomander.Frailty)]
    [InlineData(18u, Pomander.Concealment)]
    [InlineData(19u, Pomander.Petrification)]
    [InlineData(20u, Pomander.None)]       // Lethargy, Eureka Orthos's
    public void SheetRowsAreThePomanders(uint row, Pomander item) => Assert.Equal(item, P.ItemOfRow(row));

    [Fact]
    public void SixteenDifferentItemsThatFitTheSnapshot()
    {
        Assert.Equal(16, P.Items.Distinct().Count());
        Assert.All(P.Items, i => Assert.True((int)i < PalaceSnapshot.ItemKinds));
        Assert.Contains(2009504u, P.TrapObjects); // the otter trap
    }

    [Theory]
    [InlineData(1, 62)]
    [InlineData(30, 70)]
    public void WantedLevelReachesTheCap(int floor, int level) => Assert.Equal(level, P.WantedLevel(floor));
}

/// <summary>One situation each and the pomander (or none) it should give.</summary>
public class HeavenPolicyTests
{
    private static readonly Arm Steady = new("steady", "Level: level up, then the Beacon", ClearMode.Leveling, 0, 1);

    private static PomanderContext Ctx(int floor, params (Pomander P, int N)[] bag)
    {
        var c = new PomanderContext
        {
            Palace = new PalaceSnapshot { InPalace = true, Floor = floor },
            Config = new Configuration(),
            Kind = RunKind.Title,
            Plan = new FloorPlan(Steady, Steady.Clear, Steady.MaxPull, true, false, false, 0.45, "test"),
            HpRatio = 1f,
            FloorStartDone = true,
            BossBuffsDone = true,
            DangerBuffsDone = true,
        };
        foreach (var (p, n) in bag) c.Palace.Pomanders[(int)p] = n;
        return c;
    }

    private static PomanderContext Fight(PomanderContext c, int aggro, float hp = 1f, int near = 1)
    {
        c.InCombat = true;
        c.Aggro = aggro;
        c.HpRatio = hp;
        c.MonstersNear = near;
        return c;
    }

    private static Pomander? Pick(PomanderContext c) => HeavenPolicy.Decide(c)?.Pomander;

    [Theory]
    [InlineData(3, 2, false, true)]
    [InlineData(2, 2, false, false)] // kept for three
    [InlineData(3, 1, false, false)]
    [InlineData(3, 2, true, false)]  // a pack the tank took
    public void One_of_three_witchings_goes_on_two_monsters(int count, int aggro, bool packs, bool used)
    {
        var c = Ctx(35, (Pomander.Witching, count));
        c.InCombat = true;
        c.Aggro = aggro;
        c.TankPacks = packs;
        Assert.Equal(used ? Pomander.Witching : null, Pick(c));
    }

    [Theory]
    [InlineData(38, 400, 0, Pomander.Strength)]
    [InlineData(38, 480, 0, null)]      // the boss may still need it
    [InlineData(38, 400, 300, null)]    // one is running already
    [InlineData(40, 400, 0, null)]      // the boss floor has its own rule
    public void The_last_strength_goes_when_it_covers_the_rest_of_the_set(int floor, int setLeft, int running, Pomander? expected)
    {
        var c = Ctx(floor, (Pomander.Strength, 1));
        c.SetLeft = setLeft;
        c.StrengthLeft = running;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(45, 2, false, null)]
    [InlineData(45, 2, true, Pomander.Flight)]
    [InlineData(45, 3, false, Pomander.Flight)]
    [InlineData(71, 1, false, Pomander.Flight)]
    public void Two_flights_wait_for_the_deep_floors(int floor, int held, bool late, Pomander? expected)
    {
        var c = Ctx(floor, (Pomander.Flight, held));
        c.FloorStartDone = false;
        c.SetLate = late;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(35, 2, null)]
    [InlineData(35, 3, Pomander.Raising)]
    [InlineData(51, 1, Pomander.Raising)]
    public void Two_raisings_wait_for_the_deep_floors(int floor, int held, Pomander? expected)
        => Assert.Equal(expected, Pick(Ctx(floor, (Pomander.Raising, held))));

    [Fact]
    public void Low_hp_still_arms_one_early() => Assert.Equal(Pomander.Raising, Pick(Fight(Ctx(35, (Pomander.Raising, 1)), 1, hp: 0.3f)));

    [Fact]
    public void EmptyBagGivesNothing() => Assert.Null(Pick(Ctx(15)));

    [Fact]
    public void APackIsWitchedFirstThenTurnedToStoneThenWeakened()
    {
        Assert.Equal(Pomander.Witching, Pick(Fight(Ctx(45, (Pomander.Witching, 1), (Pomander.Petrification, 1), (Pomander.Frailty, 1)), 3)));
        Assert.Equal(Pomander.Petrification, Pick(Fight(Ctx(45, (Pomander.Petrification, 1), (Pomander.Frailty, 1)), 3)));
        Assert.Equal(Pomander.Frailty, Pick(Fight(Ctx(45, (Pomander.Frailty, 1)), 3)));
    }

    [Fact]
    public void NothingMoreOnAPackJustWitched()
    {
        var c = Fight(Ctx(45, (Pomander.Petrification, 1), (Pomander.Frailty, 1)), 3);
        c.UsedThisFloor.Add(Pomander.Witching);
        c.SinceWitching = TimeSpan.FromSeconds(5);
        Assert.Null(Pick(c));
    }

    [Theory]
    [InlineData(75, 1, 4, false, null)]                    // the last one waits for 97-99
    [InlineData(75, 2, 4, false, Pomander.Petrification)]
    [InlineData(75, 2, 3, false, null)]                    // too few to be worth it
    [InlineData(75, 1, 2, true, Pomander.Petrification)]   // the hour is running out
    [InlineData(65, 2, 4, false, Pomander.Petrification)]
    [InlineData(45, 2, 4, false, null)]
    [InlineData(98, 1, 2, false, Pomander.Petrification)]
    public void PetrificationForTheKills(int floor, int count, int near, bool late, Pomander? expected)
    {
        var c = Fight(Ctx(floor, (Pomander.Petrification, count)), 1, near: near);
        c.RageForTime = late;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(61, 2, 4, 0.34f, Pomander.Petrification)]
    [InlineData(61, 2, 2, 0.34f, Pomander.Steel)]
    [InlineData(61, 2, 2, 0.25f, Pomander.Petrification)]
    [InlineData(61, 1, 4, 0.25f, Pomander.Steel)]
    [InlineData(45, 2, 4, 0.34f, Pomander.Steel)]
    public void LowOnTheHardFloorsStoneComesBeforeSteel(int floor, int aggro, int near, float hp, Pomander expected)
    {
        var c = Fight(Ctx(floor, (Pomander.Petrification, 1), (Pomander.Steel, 2), (Pomander.Frailty, 1)), aggro, near: near);
        c.HpRatio = hp;
        Assert.Equal(expected, Pick(c));
        c.SincePetrification = TimeSpan.FromSeconds(3);
        Assert.Null(Pick(c));
    }

    [Theory]
    [InlineData(45, 0.35f, false)]
    [InlineData(64, 0.35f, false)]
    [InlineData(45, 0.25f, true)]
    public void PetrificationForOneMonsterWaitsForRealDanger(int floor, float hp, bool used)
    {
        var c = Fight(Ctx(floor, (Pomander.Petrification, 1)), 1);
        c.HpRatio = hp;
        Assert.Equal(used, Pick(c) == Pomander.Petrification);
    }

    [Fact]
    public void ManyNearAreWorthMoreThanAWitching()
    {
        var c = Fight(Ctx(55, (Pomander.Witching, 1), (Pomander.Petrification, 1)), 3, near: 5);
        Assert.Equal(Pomander.Petrification, Pick(c));
        c.SincePetrification = TimeSpan.FromSeconds(3);
        c.UsedThisFloor.Add(Pomander.Petrification);
        Assert.Null(Pick(c));
        c.SincePetrification = TimeSpan.MaxValue;
        c.UsedThisFloor.Clear();
        c.Palace.PassageProgress = 11;
        Assert.Equal(Pomander.Witching, Pick(c));
    }

    [Theory]
    [InlineData(20, 20, true)]
    [InlineData(80, 20, true)]
    [InlineData(80, 8, false)]
    [InlineData(20, 1, false)]
    public void StoneMonstersWeReachInTime(float distance, double left, bool reached)
        => Assert.Equal(reached, StoneRule.InTime(distance, 20f, left));

    [Fact]
    public void NoPetrificationForKillsOnceTheWayIsOpen()
    {
        var c = Fight(Ctx(98, (Pomander.Petrification, 1)), 1, near: 3);
        c.Palace.PassageProgress = 11;
        Assert.Null(Pick(c));
    }

    [Theory]
    [InlineData(Pomander.Petrification, 3, 3, Pomander.Petrification)]
    [InlineData(Pomander.Petrification, 3, 2, null)]   // two of them are a plain fight
    [InlineData(Pomander.Petrification, 2, 4, null)]   // two are kept
    [InlineData(Pomander.Frailty, 3, 2, Pomander.Frailty)]
    [InlineData(Pomander.Frailty, 3, 1, null)]
    [InlineData(Pomander.Frailty, 2, 4, null)]
    public void TheThirdOfAStackIsSpentInAFight(Pomander held, int count, int aggro, Pomander? expected)
    {
        var c = Fight(Ctx(45, (held, count)), aggro);
        c.TankPacks = true;
        Assert.Equal(expected, Pick(c));
        c.Palace.PassageProgress = 11;
        Assert.Null(Pick(c));
    }

    [Theory]
    [InlineData(70, 1, null)]              // Kenko needs none, 71-80 does
    [InlineData(70, 3, Pomander.Steel)]
    [InlineData(80, 1, Pomander.Steel)]
    [InlineData(30, 1, Pomander.Steel)]
    [InlineData(50, 2, null)]              // kept for 51-70
    [InlineData(50, 3, Pomander.Steel)]
    [InlineData(60, 2, null)]
    [InlineData(100, 3, null)]             // no boss there
    public void SteelForTheBoss(int floor, int count, Pomander? expected)
    {
        var c = Ctx(floor, (Pomander.Steel, count));
        c.BossBuffsDone = false;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(75, 1, null)]              // the boss's
    [InlineData(75, 2, Pomander.Steel)]
    [InlineData(93, 1, Pomander.Steel)]    // no boss left to keep it for
    [InlineData(65, 2, null)]
    public void ASpareSteelForTheDeepFloors(int floor, int count, Pomander? expected)
        => Assert.Equal(expected, Pick(Ctx(floor, (Pomander.Steel, count))));

    [Theory]
    [InlineData(85, 1, 11, Pomander.Concealment)]
    [InlineData(85, 1, 5, null)]
    [InlineData(45, 3, 11, Pomander.Concealment)]
    [InlineData(45, 2, 11, null)]
    public void PastADangerousMonsterUnseenOnceTheWayIsOpen(int floor, int count, int progress, Pomander? expected)
    {
        var c = Ctx(floor, (Pomander.Concealment, count));
        c.DangerNear = true;
        c.Palace.PassageProgress = progress;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(62, 2, 2, false, true)]
    [InlineData(62, 1, 2, false, false)]   // the last one is for the hard floors
    [InlineData(75, 1, 1, false, true)]
    [InlineData(75, 1, 0, false, false)]
    [InlineData(75, 3, 2, true, false)]    // the hoard first
    public void PastTheGuardsOfTheWayOutUnseen(int floor, int count, int guards, bool hoard, bool used)
    {
        var c = Ctx(floor, (Pomander.Concealment, count));
        c.Palace.PassageProgress = 11;
        c.GuardsAhead = guards;
        c.HoardAhead = hoard;
        Assert.Equal(used, Pick(c) == Pomander.Concealment);
        c.Palace.PassageProgress = 5;
        Assert.Null(Pick(c));
    }

    [Theory]
    [InlineData(45, 1, null)]
    [InlineData(45, 2, Pomander.Safety)]
    [InlineData(62, 1, Pomander.Safety)]
    [InlineData(39, 1, Pomander.Safety)]   // the boss floor has no traps
    [InlineData(12, 3, null)]
    public void SafetyWhereTrapsKill(int floor, int count, Pomander? expected)
    {
        var c = Ctx(floor, (Pomander.Safety, count));
        c.FloorStartDone = false;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(false, true, 1, 0.9f, true)]
    [InlineData(true, false, 0, 0.9f, false)]
    [InlineData(true, true, 1, 0.9f, false)]
    [InlineData(true, true, 1, 0.5f, true)]
    [InlineData(true, true, 3, 0.9f, true)]
    public void TheLastSerenityAgainstAmnesia(bool open, bool fighting, int onUs, float hp, bool used)
    {
        var c = Ctx(63, (Pomander.Serenity, 1));
        c.Amnesia = true;
        c.InCombat = fighting;
        c.Aggro = onUs;
        c.HpRatio = hp;
        if (open) c.Palace.PassageProgress = 11;
        Assert.Equal(used, Pick(c) == Pomander.Serenity);
    }

    [Theory]
    [InlineData(35, 1, true)]
    [InlineData(15, 1, false)]
    [InlineData(15, 2, true)]
    public void SafetyWhereTheMapMarksAFakeBeacon(int floor, int held, bool used)
    {
        var c = Ctx(floor, (Pomander.Safety, held));
        c.Palace.FakeExits = true;
        Assert.Equal(used, Pick(c) == Pomander.Safety);
    }

    [Theory]
    [InlineData(19, 1, 0.9f, false)]
    [InlineData(19, 2, 0.9f, true)]
    [InlineData(19, 1, 0.5f, true)]
    [InlineData(31, 1, 0.9f, false)]
    [InlineData(51, 1, 0.9f, true)]
    public void AmnesiaOnAnEarlyFloorLeavesTheLastSerenity(int floor, int held, float hp, bool used)
    {
        var c = Ctx(floor, (Pomander.Serenity, held));
        c.Amnesia = true;
        c.HpRatio = hp;
        Assert.Equal(used, Pick(c) == Pomander.Serenity);
    }

    [Fact]
    public void SerenityOnFloor99EvenIfItsTheLast()
    {
        var c = Ctx(99, (Pomander.Serenity, 1));
        c.Gloom = true;
        Assert.Equal(Pomander.Serenity, Pick(c));
        c.Palace.Floor = 85;
        Assert.Null(Pick(c));
    }

    [Theory]
    [InlineData(2, false, true)]
    [InlineData(2, true, false)]   // the floor is over: the second one waits for the next
    [InlineData(3, true, true)]    // a full stack
    public void SerenityForAnEnchantmentIsKeptOnceTheBeaconIsOpen(int count, bool open, bool used)
    {
        var c = Ctx(67, (Pomander.Serenity, count));
        c.BadEnchantment = true;
        if (open) c.Palace.PassageProgress = 11;
        Assert.Equal(used, Pick(c) == Pomander.Serenity);
    }

    [Theory]
    [InlineData(5, 3, true)]
    [InlineData(9, 3, false)]  // a boss next
    [InlineData(35, 2, false)] // kept until one is spare
    [InlineData(57, 3, true)]
    [InlineData(58, 3, false)]
    [InlineData(75, 3, false)]
    public void A_spare_alteration_changes_a_room_of_the_next_floor(int floor, int count, bool used)
    {
        var c = Ctx(floor, (Pomander.Alteration, count));
        c.FloorStartDone = false;
        Assert.Equal(used, Pick(c) == Pomander.Alteration);
    }
}

public class MagicitePolicyTests
{
    private const byte Inferno = 1, Elder = MagicitePolicy.Elder;

    private static StoneMoment Fight(int floor, int aggro = 1, float hp = 1f, bool boss = false, bool raising = true, bool late = false,
        bool open = false, bool handled = false) => new(floor, boss, true, aggro, hp, 0.45f, raising, open, late, handled) { Title = true };

    private static int? Slot(byte[] stones, StoneMoment m) => MagicitePolicy.Decide(stones, m)?.Slot;

    [Fact]
    public void ASpareOneMakesRoomForTheCoffersOne()
    {
        var calm = Fight(37, aggro: 0) with { InCombat = false };
        Assert.Null(Slot([4, 1, 3], calm));
        Assert.Equal(1, Slot([4, 1, 3], calm with { RoomWanted = true }));
        Assert.Null(Slot([4, 4, 4], calm with { RoomWanted = true }));
    }

    [Fact]
    public void ACarefulFloorDoesNotSpendAStoneEarly()
    {
        Assert.Null(Slot([2, 0, 0], Fight(61, hp: 0.6f, raising: false) with { EmergencyHp = 0.65f }));
        Assert.Equal(0, Slot([2, 0, 0], Fight(61, aggro: 2, hp: 0.35f, raising: false) with { EmergencyHp = 0.65f }));
    }

    [Theory]
    [InlineData(1, 0.35f, false)]
    [InlineData(1, 0.19f, true)]
    [InlineData(2, 0.39f, true)]
    [InlineData(2, 0.41f, false)]
    public void OneMonsterAloneHasToBringUsLower(int aggro, float hp, bool used)
        => Assert.Equal(used, Slot([2, 0, 0], Fight(63, aggro: aggro, hp: hp, raising: false)) != null);

    [Fact]
    public void TheElderOneWaitsForOnra()
    {
        Assert.Equal(1, Slot([Inferno, Elder, 0], Fight(90, boss: true)));
        Assert.Null(Slot([Inferno, 0, 0], Fight(90, boss: true)));
        Assert.Null(Slot([Elder, 0, 0], Fight(80, boss: true)));
        Assert.Null(Slot([Elder, 0, 0], Fight(85, aggro: 3, hp: 0.3f)));
        Assert.Equal(0, Slot([Elder, 0, 0], Fight(97)));
    }

    [Theory]
    [InlineData(98, 1, false, true)]
    [InlineData(93, 1, false, false)]
    [InlineData(93, 2, false, true)]
    [InlineData(85, 2, false, false)]
    [InlineData(85, 2, true, true)]
    [InlineData(65, 3, true, false)]
    public void OnlyWhereRunsEnd(int floor, int held, bool late, bool used)
    {
        var stones = new byte[3];
        for (var i = 0; i < held; i++) stones[i] = Inferno;
        Assert.Equal(used, Slot(stones, Fight(floor, late: late)) != null);
    }

    [Fact]
    public void AnyFloorWhenTheRunIsAboutToEnd()
    {
        Assert.Equal(0, Slot([Inferno, 0, 0], Fight(35, aggro: 3, hp: 0.3f, raising: false)));
        Assert.Equal(0, Slot([Elder, 0, 0], Fight(35, aggro: 3, hp: 0.3f, raising: false)));
        Assert.Null(Slot([Inferno, 0, 0], Fight(35, aggro: 3, hp: 0.3f)));
        Assert.Null(Slot([Inferno, 0, 0], Fight(35, aggro: 3, hp: 0.3f, raising: false, handled: true)));
    }

    [Fact]
    public void BeforeABlowUpThatWouldKillUs()
    {
        Assert.Equal(0, Slot([Inferno, 0, 0], Fight(54) with { Doomed = true }));
        Assert.Equal(0, Slot([Elder, 0, 0], Fight(54) with { Doomed = true }));
        Assert.Null(Slot([Inferno, 0, 0], Fight(54, handled: true) with { Doomed = true }));
    }

    [Fact]
    public void NotOnceTheWayIsOpen() => Assert.Null(Slot([Inferno, 0, 0], Fight(98, open: true)));
}
