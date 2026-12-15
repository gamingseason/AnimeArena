using AnimeArena.Models;

namespace AnimeArena.Services;

public static class CharacterData
{
    internal static Character C(string name, string series, string emoji, string color,
        int hp, int atk, int def, int spd, int spc, int crit, int eva,
        string move, string summary) => new()
        {
            Name = name,
            Series = series,
            Emoji = emoji,
            Color = color,
            Hp = hp,
            Attack = atk,
            Defense = def,
            Speed = spd,
            Special = spc,
            Crit = crit,
            Evasion = eva,
            SpecialMove = move,
            Summary = summary
        };

    static readonly List<Character> Base = new()
    {
        // ---------------- Dragon Ball Z ----------------
        C("Goku", "Dragon Ball Z", "🐉", "#FF9F1C", 280,115,85,105,120,15,10, "Kamehameha", "A cheerful Saiyan who lives to test his limits. Relentless, adaptable and always hungry for a stronger opponent."),
        C("Vegeta", "Dragon Ball Z", "👑", "#4361EE", 270,112,88,100,118,18,8, "Final Flash", "Proud prince of the Saiyans. His rivalry-fueled pride drives him to train harder than anyone."),
        C("Piccolo", "Dragon Ball Z", "🟢", "#2EC4B6", 260,95,95,88,100,10,12, "Special Beam Cannon", "A calm, tactical Namekian warrior. Durable, patient, and a master of strategy."),
        C("Gohan", "Dragon Ball Z", "📚", "#9B5DE5", 265,108,84,98,122,14,10, "Father-Son Kamehameha", "A gentle scholar with hidden, explosive potential that surfaces when his loved ones are threatened."),
        C("Frieza", "Dragon Ball Z", "👾", "#B5179E", 270,106,92,112,115,16,14, "Death Ball", "A cruel, graceful galactic tyrant. Fast, ruthless and terrifyingly confident."),
        C("Cell", "Dragon Ball Z", "🦗", "#70E000", 290,108,95,98,112,12,10, "Solar Kamehameha", "A bio-engineered perfect warrior that regenerates and borrows the best of every fighter it has absorbed."),

        // ---------------- Naruto ----------------
        C("Naruto", "Naruto", "🍥", "#FF8500", 270,100,80,95,115,12,10, "Rasengan", "An energetic ninja with huge reserves of chakra and an unbreakable will to never give up."),
        C("Sasuke", "Naruto", "⚡", "#7209B7", 245,105,78,108,112,20,14, "Chidori", "A brilliant, fast and focused shinobi. Strikes with precision and lethal lightning."),
        C("Kakashi", "Naruto", "📖", "#8D99AE", 240,92,82,100,105,15,16, "Lightning Blade", "A veteran copy ninja who wins through experience, technique and clever planning."),
        C("Itachi", "Naruto", "🌙", "#D00000", 235,96,80,108,118,18,20, "Amaterasu", "A prodigy who wins with illusions and foresight, ending fights before they properly begin."),
        C("Jiraiya", "Naruto", "🐸", "#E5383B", 260,98,86,92,110,12,10, "Giant Rasengan", "A seasoned toad sage who blends sage-mode power, sealing techniques and sheer showmanship."),
        C("Rock Lee", "Naruto", "💪", "#2D6A4F", 245,106,76,118,85,18,14, "Hidden Lotus", "No ninjutsu, no problem. Pure taijutsu, relentless training and a burning will to prove himself."),

        // ---------------- One Piece ----------------
        C("Luffy", "One Piece", "👒", "#E63946", 300,108,80,92,100,10,12, "Gum-Gum Gatling", "A rubber-bodied pirate captain with endless stamina and an unpredictable fighting style."),
        C("Zoro", "One Piece", "⚔️", "#52B788", 270,110,90,90,98,18,10, "Three-Sword Style", "A disciplined swordsman who trains relentlessly. Hits brutally hard and shrugs off punishment."),
        C("Sanji", "One Piece", "🔥", "#FFD60A", 245,98,75,110,95,12,18, "Diable Jambe", "A fast, acrobatic fighter who battles only with kicks, wrapped in flames."),
        C("Law", "One Piece", "🔪", "#6C757D", 245,96,78,102,112,14,16, "Room: Shambles", "A cunning surgeon-pirate who warps the battlefield and cuts opponents apart in his own domain."),
        C("Ace", "One Piece", "🌋", "#F94144", 255,100,76,102,110,14,12, "Fire Fist", "A charismatic fire user who burns brightly and refuses to back down for anyone."),
        C("Jinbe", "One Piece", "🐟", "#277DA1", 285,102,100,80,100,10,8, "Fish-Man Karate", "A calm, honorable fish-man master whose water-based martial art is as sturdy as a tidal wall."),

        // ---------------- My Hero Academia ----------------
        C("Deku", "My Hero Academia", "💚", "#38B000", 255,102,82,95,108,12,12, "Detroit Smash", "A determined hero-in-training who analyzes everything and pushes past his limits."),
        C("Bakugo", "My Hero Academia", "💥", "#FF6B35", 250,106,78,100,104,18,12, "Howitzer Impact", "An explosive, fierce competitor with raw talent and a fiery temper."),
        C("Todoroki", "My Hero Academia", "❄️", "#48CAE4", 250,98,85,92,110,12,12, "Flashfreeze Heatwave", "A calm hero commanding both ice and fire. Precise and powerful."),
        C("All Might", "My Hero Academia", "🦸", "#FFB703", 295,116,92,98,118,14,8, "United States of Smash", "The symbol of peace. Overwhelming strength and an unshakeable smile, even at his limits."),
        C("Endeavor", "My Hero Academia", "🔥", "#E63946", 280,108,90,88,116,14,6, "Prominence Burn", "A stern, relentless flame hero who forces his way to the top through sheer heat and determination."),
        C("Shigaraki", "My Hero Academia", "🖐️", "#8D99AE", 260,100,76,92,114,16,10, "Decay", "A volatile villain whose every touch can reduce things to dust."),

        // ---------------- Demon Slayer ----------------
        C("Tanjiro", "Demon Slayer", "🌊", "#2A9D8F", 250,95,85,98,100,12,14, "Hinokami Kagura", "A kind-hearted swordsman with exceptional resolve and a powerful sense of smell."),
        C("Zenitsu", "Demon Slayer", "⚡", "#FFBE0B", 230,96,70,120,100,22,18, "Thunderclap and Flash", "Timid until it matters. Once focused, he strikes faster than the eye can follow."),
        C("Rengoku", "Demon Slayer", "🔥", "#F77F00", 265,105,88,95,108,14,10, "Flame Breathing: Ninth Form", "A passionate Flame Hashira with iron resolve who protects others at all costs."),
        C("Giyu", "Demon Slayer", "💧", "#1D4E89", 255,100,88,98,102,12,14, "Water Breathing: Eleventh Form", "A quiet, composed Water Hashira whose fluid technique adapts to anything."),
        C("Shinobu", "Demon Slayer", "🦋", "#9D4EDD", 220,92,66,122,106,20,20, "Dance of the Butterfly", "A graceful, lightning-quick Hashira whose precise strikes make up for her light frame."),
        C("Muzan", "Demon Slayer", "🩸", "#6A040F", 300,108,95,100,115,16,12, "Blood Whips", "The progenitor of demons. Cold, cruel and nearly impossible to put down."),

        // ---------------- Jujutsu Kaisen ----------------
        C("Gojo", "Jujutsu Kaisen", "🕶️", "#4CC9F0", 260,100,100,110,125,15,25, "Hollow Purple", "The cocky, nearly untouchable sorcerer. His techniques bend space itself."),
        C("Itadori", "Jujutsu Kaisen", "💢", "#F72585", 280,104,84,102,92,16,10, "Black Flash", "A physically gifted student with enormous stamina and a knack for perfectly timed strikes."),
        C("Sukuna", "Jujutsu Kaisen", "👹", "#9D0208", 290,112,92,100,120,20,15, "Malevolent Shrine", "The feared King of Curses. Ruthless, cunning and terrifyingly strong."),
        C("Megumi", "Jujutsu Kaisen", "🐺", "#264653", 235,92,80,98,108,12,16, "Chimera Shadow Garden", "A tactical sorcerer who summons shikigami and fights with clever, layered strategies."),
        C("Nobara", "Jujutsu Kaisen", "🔨", "#E76F51", 230,98,72,96,100,16,14, "Resonance", "A fearless sorcerer with a hammer, nails and a talent for turning pain back on her enemies."),
        C("Toji", "Jujutsu Kaisen", "🗡️", "#495057", 275,110,88,116,70,22,22, "Inverted Spear Strike", "A supremely trained fighter with no cursed energy and nearly superhuman physical ability."),

        // ---------------- Attack on Titan ----------------
        C("Eren", "Attack on Titan", "🦶", "#6B9080", 275,108,86,96,112,14,10, "Attack Titan Rush", "A relentless fighter driven by freedom and rage, with the power of the Titans on his side."),
        C("Levi", "Attack on Titan", "🗡️", "#ADB5BD", 240,106,80,122,92,22,22, "Spinning Slash", "Humanity's strongest soldier. A fast, precise blade master who shreds Titans with ease."),
        C("Mikasa", "Attack on Titan", "🧣", "#C1121F", 240,102,80,116,90,20,20, "Blade Whirl", "A highly skilled soldier with exceptional agility and fierce loyalty."),
        C("Armin", "Attack on Titan", "🧠", "#4895EF", 225,82,70,90,118,10,14, "Colossal Flame", "A brilliant tactician who wins by outthinking rivals, not outmuscling them."),
        C("Reiner", "Attack on Titan", "🛡️", "#8A5A44", 300,104,108,78,92,10,6, "Armored Charge", "A hardened warrior whose armored plating makes him very difficult to wear down."),
        C("Erwin", "Attack on Titan", "🦅", "#3A86FF", 245,94,80,92,100,12,12, "Commander's Charge", "A resolute commander who fights smart and leads from the front."),

        // ---------------- Black Clover ----------------
        C("Asta", "Black Clover", "🍀", "#2B2D42", 285,108,84,96,98,14,12, "Black Asta", "A magic-less kid with endless stamina who uses anti-magic swords and sheer willpower."),
        C("Yuno", "Black Clover", "🌀", "#80ED99", 250,98,78,108,118,14,16, "Spirit Dive", "A prodigy of wind magic whose elegance and speed set him apart."),
        C("Noelle", "Black Clover", "💧", "#4CC9F0", 255,94,86,90,114,10,12, "Sea Dragon's Nest", "A strong-willed water mage who grows braver and more powerful with every challenge."),
        C("Yami", "Black Clover", "🗡️", "#343A40", 295,112,92,96,106,16,12, "Dark Cloaked Dimensional Slash", "A gruff, imposing Captain who will never give up on a comrade."),
        C("Julius", "Black Clover", "⏳", "#FFD166", 260,92,82,100,126,12,16, "Time Magic", "A brilliant, playful Wizard King whose command of time unsettles every opponent."),
        C("Mereoleona", "Black Clover", "🦁", "#E63946", 285,112,88,100,108,16,12, "Fire Lion Fist", "A fearsome flame-wielding captain with strength and a hunger for a good fight."),

        // ---------------- Fullmetal Alchemist ----------------
        C("Edward", "Fullmetal Alchemist", "⚙️", "#FFB703", 255,98,82,104,106,14,14, "Alchemic Blade", "A prodigy alchemist who fights with quick reflexes and inventive, on-the-fly transmutations."),
        C("Alphonse", "Fullmetal Alchemist", "🛡️", "#8D99AE", 280,96,102,82,100,8,8, "Armored Fist", "A gentle soul in a suit of armor. Tough, kind and a skilled alchemist."),
        C("Mustang", "Fullmetal Alchemist", "🔥", "#E63946", 245,94,76,92,118,14,12, "Flame Alchemy", "A sharp, ambitious Colonel who commands flames with pinpoint control."),
        C("Scar", "Fullmetal Alchemist", "✋", "#9C6644", 265,102,82,98,104,16,14, "Deconstruction", "A vengeful martial artist whose right arm destroys anything from the inside."),
        C("Greed", "Fullmetal Alchemist", "💎", "#7B2CBF", 275,100,104,96,92,14,12, "Ultimate Shield", "A boastful homunculus whose body can harden into near-indestructible armor."),
        C("King Bradley", "Fullmetal Alchemist", "👁️", "#2D3142", 255,108,80,112,94,22,18, "Ultimate Eye", "A veteran swordsman with sharp reflexes who sees every opening in a fight."),

        // ---------------- JoJo's Bizarre Adventure ----------------
        C("Jotaro", "JoJo's Bizarre Adventure", "🧢", "#3A86FF", 270,112,90,106,100,16,12, "Star Platinum: ORA Barrage", "A cool, calculating fighter whose spirit, Star Platinum, delivers precise, devastating punches."),
        C("Dio", "JoJo's Bizarre Adventure", "🧛", "#FFD60A", 285,110,92,108,118,16,14, "The World: Time Stop", "A charismatic, ruthless vampire with a stand that bends time to his will."),
        C("Joseph", "JoJo's Bizarre Adventure", "🎩", "#8338EC", 250,96,78,98,102,18,20, "Hermit Purple Overdrive", "A quick-witted trickster who wins fights through improvisation, bluffs and Hamon."),
        C("Giorno", "JoJo's Bizarre Adventure", "🌹", "#F9C74F", 255,100,82,100,112,14,14, "Gold Experience", "A determined young gangster whose stand creates and mends life."),
        C("Josuke", "JoJo's Bizarre Adventure", "💈", "#4361EE", 265,104,86,102,100,14,12, "Crazy Diamond Barrage", "A kind-hearted fighter whose stand can repair damage, including his allies'."),
        C("Kira", "JoJo's Bizarre Adventure", "💣", "#7209B7", 250,96,80,94,120,16,16, "Killer Queen", "A quiet, meticulous menace whose stand turns anything he touches into a bomb."),

        // ---------------- Hell's Paradise ----------------
        C("Gabimaru", "Hell's Paradise", "🥷", "#E5383B", 265,104,84,110,100,18,18, "Tao Fire Strike", "A legendary shinobi seeking redemption, with remarkable speed, resilience and discipline."),
        C("Sagiri", "Hell's Paradise", "⚔️", "#6D597A", 240,98,78,100,96,16,16, "Decapitating Slash", "A highly trained executioner who masters the blade through discipline and duty."),
        C("Yuzuriha", "Hell's Paradise", "🌸", "#FF8FAB", 240,94,76,108,94,16,18, "Paradise Strike", "A fearless kunoichi with sharp tactics and a talent for staying alive."),
        C("Nurugai", "Hell's Paradise", "🪱", "#6A994E", 255,100,84,94,104,14,12, "Regeneration Strike", "A fearsome, unconventional fighter with unusual abilities and a taste for chaos."),
        C("Chobei", "Hell's Paradise", "🏯", "#BC6C25", 265,106,90,88,94,14,10, "Heavy Guard", "A sturdy, experienced executioner who holds his ground and strikes hard."),

        // ---------------- Chainsaw Man ----------------
        C("Denji", "Chainsaw Man", "🪚", "#F77F00", 295,106,82,96,92,16,10, "Chainsaw Barrage", "A scrappy devil hunter who is hard to kill and fights with feral, relentless energy."),
        C("Power", "Chainsaw Man", "🩸", "#E63946", 260,100,76,100,104,16,14, "Blood Hammer", "A wild blood fiend with plenty of confidence and the power to turn blood into weapons."),
        C("Makima", "Chainsaw Man", "🪢", "#CA6702", 270,96,92,92,124,12,16, "Control Devil", "A calm, calculating figure who commands others and controls the entire battlefield."),
        C("Aki", "Chainsaw Man", "🦊", "#264653", 240,94,78,98,106,14,14, "Fox Devil's Kon", "A disciplined devil hunter who stays levelheaded and commands a loyal fox spirit."),
        C("Kishibe", "Chainsaw Man", "🚬", "#6C757D", 255,102,86,104,96,22,20, "Veteran's Strike", "A legendary hunter with years of experience and a brutally efficient fighting style."),
        C("Reze", "Chainsaw Man", "💣", "#FFB703", 245,98,80,108,106,18,18, "Bomb Devil", "A charming and dangerous fighter who combines speed and explosive power."),

        // ---------------- Gachiakuta ----------------
        C("Rudo", "Gachiakuta", "🧤", "#E63946", 270,102,84,100,100,16,12, "Vivaldi Strike", "A scrappy outcast who fights with a glove forged from discarded things and a deep sense of defiance."),
        C("Enjin", "Gachiakuta", "💀", "#F4A261", 275,104,88,92,98,14,10, "Heavy Smash", "A veteran Cleaner with a sturdy build and a tough, no-nonsense fighting style."),
        C("Riyo", "Gachiakuta", "🎯", "#2A9D8F", 240,94,76,108,92,16,18, "Precision Strike", "A quick, sharp-eyed Cleaner who stays calm and fights with accuracy."),
        C("Zanka", "Gachiakuta", "🪓", "#8D99AE", 260,102,86,98,96,16,12, "Scrap Slash", "A tough, resourceful fighter who turns junk into dangerous weapons."),
        C("Regto", "Gachiakuta", "🧱", "#6C757D", 280,98,98,82,94,10,8, "Iron Wall", "A steady, defensive fighter who is hard to knock down."),

        // ---------------- Undead Unluck ----------------
        C("Andy", "Undead Unluck", "♾️", "#264653", 300,102,80,96,108,14,10, "Unlimited Regeneration", "An immortal who can't die, but feels all the pain. He fights with stubborn courage and a strong will."),
        C("Fuko", "Undead Unluck", "🍀", "#FFB703", 235,96,70,100,118,14,14, "Unluck: Misfortune", "A strange girl whose unluck brings terrible fortune to anything she touches."),
        C("Juiz", "Undead Unluck", "🕴️", "#495057", 260,100,84,98,110,14,14, "Union Strike", "A calm, formidable member of the Union with a mysterious fighting style."),
        C("Shen", "Undead Unluck", "🧊", "#4CC9F0", 255,98,86,94,106,12,12, "Cold Resolve", "A serious, disciplined fighter who stays composed and fights with determination."),
        C("Billy", "Undead Unluck", "🌪️", "#9B5DE5", 250,96,78,102,104,14,14, "Chaos Blow", "A capable fighter with a wild streak, hitting hard and unpredictably."),
    };

    public static readonly List<Character> All = Base.Concat(MoreCharacters.List).Concat(ExtraCharacters.List).Concat(BonusCharacters.List).Concat(MegaCharacters.List).Concat(MegaSeries.List).ToList();

    // Opponents with a similar power rating (always at least minCount of the closest).
    public static IEnumerable<Character> Balanced(Character me, IEnumerable<Character> pool, int tolerance = 40, int minCount = 12)
    {
        var ordered = pool.Where(c => c.Name != me.Name)
                          .OrderBy(c => Math.Abs(c.Power - me.Power))
                          .ToList();
        var close = ordered.Where(c => Math.Abs(c.Power - me.Power) <= tolerance).ToList();
        return close.Count >= minCount ? close : ordered.Take(minCount).ToList();
    }

    public static List<string> SeriesList => All.Select(c => c.Series).Distinct().ToList();
}