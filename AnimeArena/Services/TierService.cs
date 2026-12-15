using AnimeArena.Models;
using Microsoft.Maui.Graphics;

namespace AnimeArena.Services;

public static class TierService
{
    static int[]? _cuts;

    // S = top ~8%, A = next ~22%, B = next ~35%, C = the rest.
    public static string Of(Character c)
    {
        var cuts = _cuts ??= Compute();
        int p = c.Power;
        return p >= cuts[0] ? "S" : p >= cuts[1] ? "A" : p >= cuts[2] ? "B" : "C";
    }

    static int[] Compute()
    {
        var all = CharacterData.All.Select(c => c.Power).OrderByDescending(x => x).ToList();
        int n = all.Count;
        return new[] { all[(int)(n * 0.08)], all[(int)(n * 0.30)], all[(int)(n * 0.65)] };
    }

    public static Color ColorOf(string tier) => tier switch
    {
        "S" => Color.FromArgb("#FFD60A"),
        "A" => Color.FromArgb("#FF8500"),
        "B" => Color.FromArgb("#4CC9F0"),
        _ => Color.FromArgb("#8D99AE"),
    };
}