using AnimeArena.Models;

namespace AnimeArena.Services;

public record BattleRound(int Number, List<string> Events, int HpA, int HpB);

public class BattleResult
{
    public List<BattleRound> Rounds { get; } = new();
    public Character Winner { get; set; } = null!;
    public Character Loser { get; set; } = null!;
    public bool WonByDecision { get; set; }
}

public static class BattleEngine
{
    const int MaxRounds = 20;

    public static BattleResult Run(Character a, Character b, Random? rng = null)
    {
        rng ??= new Random();
        var result = new BattleResult();
        int hpA = a.Hp, hpB = b.Hp;

        for (int round = 1; round <= MaxRounds && hpA > 0 && hpB > 0; round++)
        {
            var events = new List<string>();

            // Faster fighter (with a little randomness) goes first.
            bool aFirst = a.Speed + rng.Next(0, 16) >= b.Speed + rng.Next(0, 16);
            var order = aFirst
                ? new[] { (a, b, true), (b, a, false) }
                : new[] { (b, a, false), (a, b, true) };

            foreach (var (atk, def, atkIsA) in order)
            {
                if (hpA <= 0 || hpB <= 0) break;

                if (rng.Next(100) < def.Evasion)
                {
                    events.Add($"{def.Emoji} {def.Name} dodges {atk.Name}'s attack!");
                    continue;
                }

                bool special = rng.Next(100) < 30;
                double power = special ? atk.Special * 1.6 : atk.Attack;
                double dmg = power * (0.85 + rng.NextDouble() * 0.30) * 100.0 / (100 + def.Defense);

                bool crit = rng.Next(100) < atk.Crit;
                if (crit) dmg *= 1.5;

                int final = Math.Max(1, (int)Math.Round(dmg));
                if (atkIsA) hpB = Math.Max(0, hpB - final);
                else hpA = Math.Max(0, hpA - final);

                string move = special ? $"unleashes {atk.SpecialMove}" : "attacks";
                events.Add($"{atk.Emoji} {atk.Name} {move} for {final} damage" + (crit ? " — CRITICAL HIT!" : "!"));
            }

            result.Rounds.Add(new BattleRound(round, events, hpA, hpB));
        }

        if (hpA <= 0 || hpB <= 0)
        {
            result.Winner = hpA > 0 ? a : b;
        }
        else
        {
            // Time limit: decide by remaining health percentage.
            result.WonByDecision = true;
            result.Winner = (double)hpA / a.Hp >= (double)hpB / b.Hp ? a : b;
        }
        result.Loser = result.Winner == a ? b : a;
        return result;
    }
}
