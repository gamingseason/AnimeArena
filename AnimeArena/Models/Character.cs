namespace AnimeArena.Models;

public class Character
{
    public string Name { get; init; } = "";
    public string Series { get; init; } = "";
    public string Emoji { get; init; } = "🥋";
    public string Color { get; init; } = "#FFFFFF";
    public string Summary { get; init; } = "";
    public string SpecialMove { get; init; } = "";

    public int Hp { get; init; }
    public int Attack { get; init; }
    public int Defense { get; init; }
    public int Speed { get; init; }
    public int Special { get; init; }   // power of signature move
    public int Crit { get; init; }      // crit chance %
    public int Evasion { get; init; }   // dodge chance %

    // Overall power rating used for tiers and balanced matchmaking.
    public int Power => Hp / 3 + Attack + Defense + Speed + Special;
    public string Tier => AnimeArena.Services.TierService.Of(this);
    public Microsoft.Maui.Graphics.Color TierColor => AnimeArena.Services.TierService.ColorOf(Tier);
}