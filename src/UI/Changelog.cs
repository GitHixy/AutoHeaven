namespace AutoPalace.UI;

/// <summary>
/// This plugin's release notes, shown after an update. Newest first - add a new entry at the top
/// whenever the assembly version in AutoHeaven.csproj changes.
/// </summary>
public static partial class Changelog
{
    public static readonly Release[] Releases =
    [
        new("0.1.4", "No more standing around", [
            new(NoteKind.Fixed, "Tanks from floor 61 no longer stand still for up to 75 seconds until a defensive is back. They wait only when one is 15 seconds away or less."),
            new(NoteKind.Improved, "EchoAI also looks at the hits you take, how fast the monsters are dying, their next cast and how low your HP has been. It now sees six dangers in ten coming, with the same number of warnings. It still only watches."),
            new(NoteKind.Changed, "Overlay: EchoAI and what the plugin has learned share one section, EchoAI Learning Model. It says how many dangers EchoAI saw coming, and keeps count across restarts."),
        ]),
        new("0.1.3", "EchoAI starts watching", [
            new(NoteKind.Added, "EchoAI, the plugin's own model: in every fight the overlay shows how likely your HP is to fall under 30% in the next ten seconds, why, and how its warnings turned out. It runs on your PC and for now only watches. The fight recordings you share train it, and the plan is to let it make decisions; Settings turn sharing off."),
            new(NoteKind.Improved, "With three Petrifications or three Frailties held, one is used on the next group of monsters. Two stay for emergencies."),
            new(NoteKind.Improved, "With three Concealments held, one gets you past a dangerous monster once the way out is open, on every floor. Before, only from 71."),
            new(NoteKind.Added, "Fake Beacons: a Safety disarms them, and without one the bot rests to nearly full HP before stepping on an exit it isn't sure of."),
            new(NoteKind.Improved, "Up to floor 30 the last Serenity is kept from Amnesia, unless HP runs low."),
            new(NoteKind.Changed, "Floor reports also say which pomanders and stones you held when the floor began."),
        ]),
        new("0.1.2", "Amnesia", [
            new(NoteKind.Fixed, "Amnesia: Serenity is used in a fight too. With the exit open the last one is kept for a later floor."),
            new(NoteKind.Fixed, "With no second life ready, a stone waits for 40% HP. On hard floors it went at 65% with one monster on us."),
            new(NoteKind.Fixed, "Backing away from a pull no longer walks over a known trap."),
            new(NoteKind.Fixed, "A tank's invulnerability is no longer spent on casts that never did any damage."),
            new(NoteKind.Fixed, "Heavenly Ichijama is left alone while something else is on us."),
            new(NoteKind.Added, "Heavenly Shitaibana (67-69): away from it when its poison mist is due. It has no cast to see."),
            new(NoteKind.Improved, "In a set we don't know yet a tank pulls no more at once than in the one before."),
            new(NoteKind.Improved, "Time is kept for a boss we haven't met yet."),
            new(NoteKind.Improved, "Coffers left for the traps around them are tried again after a Safety or a Sight."),
        ]),
        new("0.1.1", "Two Nagas", [
            new(NoteKind.Fixed, "With two Nagas in the fight (51-54) the interrupt was never used on Baleful Roar."),
            new(NoteKind.Improved, "Silver coffers on 31-60: a few seconds of rest when only HP is missing, and a long floor no longer rules them out while the set has time."),
        ]),
        new("0.1.0", "Heaven-on-High", [
            new(NoteKind.Added, "Heaven-on-High solo, floors 1 to 100, on the same core as AutoPalace and AutoOrthos."),
            new(NoteKind.Added, "Kyusei's menus, save slots, every floor and boss, and the trip back for the next set, with one button."),
            new(NoteKind.Added, "Its own rules for pomanders and magicite: the last ones are kept for the floors that end runs."),
            new(NoteKind.Added, "Empyrean Potions bought from the Confederate custodian when they run low, and Max-Potions drunk as they drop."),
            new(NoteKind.Added, "Silver coffers off the way on floors 31-60, for the aetherpool, only close to full HP: some blow up."),
        ]),
    ];
}
