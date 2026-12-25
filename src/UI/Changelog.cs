namespace AutoPalace.UI;

/// <summary>
/// This plugin's release notes, shown after an update. Newest first - add a new entry at the top
/// whenever the assembly version in AutoHeaven.csproj changes.
/// </summary>
public static partial class Changelog
{
    public static readonly Release[] Releases =
    [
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
