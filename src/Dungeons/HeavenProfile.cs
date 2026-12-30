using System.Collections.Generic;
using System;
using System.Numerics;
using AutoPalace.Game;

namespace AutoPalace.Dungeons;

/// <summary>
/// Heaven-on-High: Kyusei on Onokoro in the Ruby Sea, floors 1-100, Beacon of Passage, Empyrean Potions, pomanders and
/// magicite. Ids from the game's sheets (DeepDungeon row 2, EObj, ENpc) and VBM's Deep Dungeon module.
/// </summary>
public sealed class HeavenProfile : IDungeonProfile
{
    public string PluginName => "AutoHeaven";
    public string ShortCommand => "/aheav";
    public string Tagline => "Heaven-on-High, solo, on autopilot";
    public string SiteApi => "autoheaven";
    public string RepoUrl => "https://github.com/GitHixy/AutoHeaven";

    public string Name => "Heaven-on-High";
    public string Inside => "Heaven-on-High";
    public uint DeepDungeonId => 2;
    public int LastFloor => 100;
    public int ShortcutFloor => 21;
    public string ShortcutWords => "twenty-one";
    public (int Floor, string Title)[] Goals { get; } = [(100, "Lone Hero")];
    public string DataKey => "HeavenOnHigh";

    // Maygi's handbook: from 51 nearly every marked area kills, from 61 "things start to get spicy", from 71 plain
    // attacks alone can kill and a second monster is death for anyone but a tank.
    public int DeepFloor => 71;
    public (int From, int To) AlteredFloors => (1, 58);
    public int PairsApartFrom => 61;
    public int GuardedGoldUpTo => 70;
    public int AreasKillFrom => 51;

    // Floor 1 starts at 61, the dungeon syncs to 70.
    public int LevelCap => 70;
    public int WantedLevel(int floor) => Math.Min(70, 61 + (floor + 2) / 3);

    // A boss every ten floors to 90. Floor 100 is only the way out, like the Palace's 200: the end of its set all the same.
    public bool IsBossFloor(int floor) => floor > 0 && floor % 10 == 0;
    public int Bracket(int floor) => floor <= 0 ? 0 : Math.Clamp((floor - 1) / 10, 0, 9);

    public string EntryPlace => "Onokoro";
    public ushort EntryTerritory => 613;   // The Ruby Sea
    public uint EntryAetheryte => 106;     // Onokoro
    public uint EntryNpc => 1025846;
    public string EntryNpcName => "Kyusei";
    public Vector3 EntryNpcPosition => new(-2.00f, 3.03f, -611.34f);

    public uint AppraiserNpc => 1025847;
    public string AppraiserName => "the Confederate appraiser";
    public Vector3 AppraiserPosition => new(-6.89f, 2.95f, -612.11f);
    public string SackSuffix => "-haloed Sack";

    public uint PassageObject => 2009507;  // Beacon of Passage
    public string PassageName => "Beacon";
    // Fitted on the corridors between rooms: 64 or 56 y east-west depending on the set, 56 north-south.
    public Vector2 RoomPitch => new(60f, 56f);
    public uint BossExitObject => 2009506; // Beacon of Return
    // The dungeon's last floor is one way down to the exit.
    public Vector3 LastFloorEnd => new(0f, 600.1f, -22.2f);
    public uint LobbyExitObject => 2009523;
    public uint SilverCoffer => 2007357;
    public uint GoldCoffer => 2007358;
    public uint HoardObject => 2007542;
    // The Palace's five (the landmine first) and the otter trap, which halves HP and takes every action away for 30 s.
    public uint[] TrapObjects { get; } = [2007182, 2007183, 2007184, 2007185, 2007186, 2009504];
    public IReadOnlyDictionary<uint, BossPush> BossPushes { get; } = new Dictionary<uint, BossPush>();

    public uint PotionItem => 23163;
    public string PotionName => "Empyrean Potion";
    // The Confederate custodian runs the exchange from a talk script: its shop has no name of its own.
    public string PotionMenuEntry => "Exchange artifacts";
    // Twenty for one potsherd: bought like Eureka Orthos's, but the last thirty floors want one running in every fight.
    public (int WarnBelow, int Required, int BuyUpTo) PotionDefaults => (20, 0, 60);
    public bool PotionsDrop => false;
    /// <summary>The Naga of 51-54 casts an interruptible gaze ten seconds before its Baleful Roar.</summary>
    public bool KeepInterrupt => true;
    public int PotionsSoonerFrom => 61;
    public int HardAloneFrom => 61;
    public int TankAloneFrom => 71;
    public int TankCrowdsFrom => 51;
    // Heavenly Onryo (61-69): of a tank's fights with one of two on us, 30% went under 35% HP (60 recorded), against 16% for other pairs (182) and 6% alone (187).
    public uint[] FoughtAlone { get; } = [7265];
    // 1-20 hardly raise a pool past +30, and from 61 it's only for the magicite.
    public (int From, int To) SilverHunt => (31, 60);
    // Magicite turns up from 7. To the end: only coffers with nobody asleep around them nor on the way, and HP nearly full.
    public (int From, int To) StoneHunt => (7, 98);
    public bool SilverHoldsStones => true;
    public bool StoneIsSpare(byte stone) => stone != 0 && stone != Engine.MagicitePolicy.Elder;
    // Ifrit, Garuda, Titan and Odin, out of the magicites.
    public uint[] Allies { get; } = [1185, 1644, 1801, 887];
    // Komainu (damage dealt), Inugami (damage taken) and Senri, the "Fat Cat" (regen), each with its Favor.
    public System.Collections.Generic.IReadOnlyDictionary<uint, uint> Auspices { get; } = new System.Collections.Generic.Dictionary<uint, uint>
    {
        [7396] = AutoPalace.Game.Ids.KomainuFavor, [7397] = AutoPalace.Game.Ids.InugamiFavor, [7398] = AutoPalace.Game.Ids.SenriFavor,
    };
    // Heavenly Shitaibana (67-69): Acid Mist, 5 y around it, lands 11.3 to 12.1 s after a Bloody Caress and again at 13.4.
    // Its poison takes 10% of a tank's HP every 3 s for half a minute.
    public System.Collections.Generic.IReadOnlyList<AutoPalace.Engine.TimedBlast> TimedBlasts { get; } = [new(7346, 12413, 9.7f, 13.7f, 7.5f, 560)];
    // What monsters and coffers do drop: Max-Potions, an instant heal.
    public uint InstantPotionItem => 13637;
    public string InstantPotionName => "Max-Potion";
    // Each heals a share of our HP up to its cap: Hyper 20% to 8,800, Super 20% to 2,880, Max 24% to 1,920.
    public System.Collections.Generic.IReadOnlyList<(uint Id, string Name)> InstantPotions { get; } = [(38956, "Hyper-Potion"), (23167, "Super-Potion"), (13637, "Max-Potion")];

    // DeepDungeon row 2's sixteen slots: the Palace's without its transformations, and three of its own.
    public Pomander[] Items { get; } =
    [
        Pomander.Safety, Pomander.Sight, Pomander.Strength, Pomander.Steel, Pomander.Affluence, Pomander.Flight,
        Pomander.Alteration, Pomander.Purity, Pomander.Fortune, Pomander.Witching, Pomander.Serenity,
        Pomander.Frailty, Pomander.Concealment, Pomander.Intuition, Pomander.Raising, Pomander.Petrification,
    ];

    public Pomander[] Transformations { get; } = [];
    public Pomander? KillTransformation => null;

    public Pomander ItemOfRow(uint row) => row switch
    {
        >= 1 and <= 11 => (Pomander)row,
        14 => Pomander.Intuition,
        15 => Pomander.Raising,
        17 => Pomander.Frailty,
        18 => Pomander.Concealment,
        19 => Pomander.Petrification,
        _ => Pomander.None,
    };

    public string ItemName(Pomander item) => item == Pomander.None ? "none" : $"Pomander of {item}";

    public string StoneWord => "magicite";
    public bool StoneClears(byte stone) => stone != 0;
    public (string Name, string What) Stone(byte stone) => stone switch
    {
        1 => ("Inferno", "kills every monster on the floor"),
        2 => ("Crag", "kills every monster on the floor"),
        3 => ("Vortex", "kills every monster on the floor"),
        4 => ("Elder", "ends a boss outright"),
        _ => ($"Magicite {stone}", "kills every monster on the floor"),
    };

    public (int Floor, string Name)[] Bosses { get; } =
    [
        (10, "Mojabune"), (20, "Beccho"), (30, "Hiruko"), (40, "Bhima"), (50, "Gozu"),
        (60, "Suikazura"), (70, "Kenko"), (80, "Kajigakaka"), (90, "Onra"),
    ];
}
