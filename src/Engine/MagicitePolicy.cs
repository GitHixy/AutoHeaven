namespace AutoPalace.Engine;

/// <summary>
/// When to use a magicite: it kills everything on the floor and nothing can hurt us for ten seconds. Rare (many sets go
/// by without one), so none is spent before the floors that can end a run. The Elder one kills a boss outright.
/// </summary>
public static class MagicitePolicy
{
    public const byte Elder = 4;

    /// <summary>
    /// With no second life a stone waits for this much HP, however careful the floor is. Past floor 60 HP fell under 65% 45
    /// times and under 40% 17 times, with the same two deaths after.
    /// </summary>
    private const float LastDitch = 0.4f;

    /// <summary>The slot to use now and why; null for none.</summary>
    /// <param name="stones">Which magicite each slot holds, 0 for none.</param>
    public static (int Slot, string Why)? Decide(byte[] stones, StoneMoment m)
    {
        if (!m.Title || !m.InCombat || m.Aggro == 0) return null;
        var elder = System.Array.IndexOf(stones, Elder);
        // Onra (90) is the last boss and the longest fight of the climb.
        if (m.Boss) return m.Floor == 90 && elder >= 0 ? (elder, "the last boss: Elder Magicite ends it") : null;

        var plain = System.Array.FindIndex(stones, s => s != 0 && s != Elder);
        // The Elder one waits for Onra; past him it's one more.
        var slot = plain >= 0 ? plain : m.Floor > 90 ? elder : -1;
        var held = 0;
        foreach (var s in stones) if (s != 0) held++;

        // Witched, weakened or petrified already: that fight is dealt with.
        if (m.HpRatio < System.Math.Min(m.EmergencyHp, LastDitch) && !m.Handled && !m.RaisingArmed && (slot >= 0 || elder >= 0))
            return (slot >= 0 ? slot : elder, $"HP {m.HpRatio:P0} with {m.Aggro} on us and no second life");
        // Its kills land 4 to 5 s later, just before the blow-up.
        if (m.Doomed && !m.Handled && (slot >= 0 || elder >= 0)) return (slot >= 0 ? slot : elder, "one on us is about to blow itself up");
        if (slot < 0 || m.PassageOpen || m.Floor < 71) return null;
        if (m.Aggro >= 2 && m.HpRatio < m.EmergencyHp && !m.Handled) return (slot, $"HP {m.HpRatio:P0} with {m.Aggro} on us");
        if (m.Floor >= 97) return (slot, "97-99: the whole floor at once");
        if (m.Floor >= 91 && held >= 2) return (slot, "91-96: a spare one for the floor");
        if (m.Floor >= 81 && held >= 2 && m.SetLate) return (slot, "the set's clock: a spare one for the floor");
        return null;
    }
}
