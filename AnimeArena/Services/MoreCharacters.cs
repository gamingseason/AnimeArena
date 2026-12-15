using AnimeArena.Models;
using static AnimeArena.Services.CharacterData;

namespace AnimeArena.Services;

public static class MoreCharacters
{
    public static readonly List<Character> List = new()
    {
        // ---------------- Bleach ----------------
        C("Ichigo", "Bleach", "🍊", "#FF8500", 280,110,84,104,118,16,12, "Getsuga Tensho", "A substitute Soul Reaper with a huge spiritual reserve and a fierce drive to protect his friends."),
        C("Rukia", "Bleach", "❄️", "#90E0EF", 235,92,76,100,108,14,16, "Some no Mai: Tsukishiro", "A disciplined Soul Reaper whose ice-based sword techniques are elegant and precise."),
        C("Byakuya", "Bleach", "🌸", "#F4ACB7", 255,100,84,106,114,16,18, "Senbonzakura Kageyoshi", "A noble, composed captain whose blade scatters into a storm of petals."),
        C("Kenpachi", "Bleach", "⚔️", "#BC4749", 305,116,88,92,92,18,6, "Reckless Slash", "A battle-hungry captain with raw strength and a love of a good fight."),
        C("Aizen", "Bleach", "🕶️", "#7B2CBF", 275,102,92,104,126,16,22, "Kyoka Suigetsu", "A calm mastermind who manipulates the battlefield and keeps opponents guessing."),
        C("Renji", "Bleach", "🐍", "#E63946", 260,102,82,96,104,14,10, "Roar, Zabimaru", "A determined lieutenant with a snake-like sword and an unrelenting fighting spirit."),

        // ---------------- Hunter x Hunter ----------------
        C("Gon", "Hunter x Hunter", "🎣", "#38B000", 265,104,80,100,108,14,12, "Jajanken: Rock", "A cheerful, determined young Hunter whose raw instinct and enhancement Nen hit hard."),
        C("Killua", "Hunter x Hunter", "⚡", "#CAF0F8", 235,98,72,124,106,20,22, "Godspeed", "A former assassin with incredible reflexes and electricity-based abilities."),
        C("Kurapika", "Hunter x Hunter", "⛓️", "#FFD166", 235,90,76,100,118,16,16, "Judgment Chain", "A focused, vengeful Hunter whose Nen chains are made for capturing and controlling."),
        C("Hisoka", "Hunter x Hunter", "🃏", "#D00000", 265,104,84,104,112,18,16, "Bungee Gum", "An unpredictable, thrill-seeking magician whose Nen is sticky, elastic and dangerous."),
        C("Netero", "Hunter x Hunter", "🙏", "#E9C46A", 270,108,90,110,114,16,14, "Guanyin Bodhisattva", "The elderly Chairman whose decades of training make him far deadlier than he looks."),
        C("Chrollo", "Hunter x Hunter", "📕", "#2B2D42", 255,96,80,102,122,14,18, "Skill Hunter", "A calm, charismatic leader who steals and reuses the abilities of others."),

        // ---------------- One Punch Man ----------------
        C("Saitama", "One Punch Man", "👊", "#FFD60A", 320,135,100,110,140,10,12, "Serious Punch", "A bored hero who trained until he became absurdly powerful. Most fights are over before they start."),
        C("Genos", "One Punch Man", "🤖", "#F77F00", 250,100,92,104,118,14,12, "Incineration Cannon", "A cyborg disciple with fast upgrades and a relentless sense of duty."),
        C("Garou", "One Punch Man", "🐺", "#6C757D", 275,110,86,114,108,18,18, "Water Stream Rock Smashing Fist", "A martial artist who learns and adapts mid-fight, turning every attack into a lesson."),
        C("Tatsumaki", "One Punch Man", "🌪️", "#2A9D8F", 235,84,76,100,130,12,18, "Psychic Gravity Crush", "A small but terrifying psychic who lifts and crushes opponents with a thought."),
        C("Sonic", "One Punch Man", "💨", "#3A0CA3", 225,96,70,126,92,22,24, "Ninja Slash", "A lightning-fast ninja who strikes from every angle before opponents can react."),
        C("Boros", "One Punch Man", "🌌", "#7209B7", 305,112,98,100,126,14,10, "Collapsing Star Roaring Cannon", "A powerful alien warlord who craves a worthy opponent and refuses to stay down."),

        // ---------------- Fairy Tail ----------------
        C("Natsu", "Fairy Tail", "🔥", "#F94144", 275,106,80,98,114,14,10, "Fire Dragon's Roar", "A passionate Dragon Slayer who gets stronger by eating flames and never backs down."),
        C("Erza", "Fairy Tail", "🛡️", "#C1121F", 255,102,90,100,108,16,14, "Requip Barrage", "A disciplined knight who swaps armor and weapons to fit any fight."),
        C("Gray", "Fairy Tail", "🧊", "#4CC9F0", 250,98,80,98,110,14,14, "Ice-Make: Hammer", "A cool, quick-thinking mage who shapes ice into weapons at will."),
        C("Lucy", "Fairy Tail", "⭐", "#FFB703", 235,88,72,94,112,12,14, "Urano Metria", "A bright, resourceful celestial mage who calls on spirits for backup."),
        C("Gajeel", "Fairy Tail", "🔩", "#6C757D", 285,106,100,86,102,12,8, "Iron Dragon's Club", "A tough Dragon Slayer who turns his body into iron."),
        C("Laxus", "Fairy Tail", "⚡", "#FFD60A", 275,108,86,104,116,16,12, "Lightning Dragon's Roar", "A proud, powerful mage whose lightning speed and strength make him a threat."),

        // ---------------- Yu Yu Hakusho ----------------
        C("Yusuke", "Yu Yu Hakusho", "👻", "#2A9D8F", 270,106,82,100,114,14,12, "Spirit Gun", "A street fighter turned Spirit Detective who fires a blast of spirit energy from his finger."),
        C("Kuwabara", "Yu Yu Hakusho", "🗡️", "#F4A261", 260,100,86,88,100,12,8, "Spirit Sword", "A loyal brawler with a stubborn heart and a sword formed from his own spirit."),
        C("Hiei", "Yu Yu Hakusho", "🔥", "#6A040F", 240,104,76,124,112,20,22, "Dragon of the Darkness Flame", "A fast, fierce fire demon with a quick sword and a sharper tongue."),
        C("Kurama", "Yu Yu Hakusho", "🌹", "#E63946", 235,90,76,108,112,16,20, "Rose Whip Lash", "A cunning fox spirit who uses plants like weapons and plans three moves ahead."),
        C("Toguro", "Yu Yu Hakusho", "💪", "#6D597A", 310,116,94,92,98,16,8, "100% Muscle Strike", "A battle-hardened demon who can raise his muscle power to extreme levels."),

        // ---------------- Solo Leveling ----------------
        C("Sung Jinwoo", "Solo Leveling", "🗡️", "#3A0CA3", 295,112,90,108,124,18,16, "Shadow Army", "A once-weak hunter who leveled up into a powerful Shadow Monarch with an army of shadow soldiers."),
        C("Cha Hae-In", "Solo Leveling", "⚔️", "#E5989B", 245,100,78,108,100,18,18, "Sword Dance", "A fast, elegant S-Rank hunter with a sharp blade and a sharper focus."),
        C("Thomas Andre", "Solo Leveling", "🇺🇸", "#BC6C25", 310,114,98,84,92,12,6, "Goliath Smash", "A towering, powerful hunter whose strength makes him one of the strongest fighters around."),
        C("Beru", "Solo Leveling", "🐜", "#7B2CBF", 285,108,92,110,98,18,14, "Ant King Strike", "A savage ant king turned loyal shadow soldier with relentless speed and strength."),
        C("Igris", "Solo Leveling", "🛡️", "#5C677D", 270,104,96,100,94,16,12, "Knight's Cleave", "A disciplined shadow knight whose sword technique makes him a loyal, dangerous ally."),

        // ---------------- Mob Psycho 100 ----------------
        C("Mob", "Mob Psycho 100", "💯", "#4CC9F0", 290,108,90,100,138,12,14, "Psychic Burst", "A quiet kid with enormous psychic power that spikes when his emotions run high."),
        C("Reigen", "Mob Psycho 100", "🪄", "#FFB703", 230,76,70,96,70,14,20, "Confident Bluff", "A fast-talking 'psychic' with no powers but plenty of charisma, tricks and nerve."),
        C("Ritsu", "Mob Psycho 100", "🔮", "#80ED99", 240,92,78,98,112,14,14, "Psychic Blades", "Mob's talented younger brother, determined to prove himself."),
        C("Toichiro", "Mob Psycho 100", "🕯️", "#6C757D", 265,102,88,94,108,16,12, "Dark Spirit Strike", "A cold, power-driven esper who pushes his abilities to the limit."),
        C("Teruki", "Mob Psycho 100", "✨", "#E9C46A", 245,98,78,102,114,14,14, "Psychic Burst", "A confident, gifted esper who learns that raw talent isn't everything."),

        // ---------------- Fate ----------------
        C("Saber", "Fate", "🗡️", "#4361EE", 275,108,92,102,120,16,12, "Excalibur", "A noble knight-king whose sacred sword delivers a devastating beam of light."),
        C("Archer", "Fate", "🏹", "#C1121F", 255,102,82,104,116,16,16, "Unlimited Blade Works", "A sharp-eyed Servant who calls up an endless arsenal of weapons."),
        C("Gilgamesh", "Fate", "👑", "#FFD60A", 270,104,90,100,130,16,12, "Gate of Babylon", "A proud king who launches a barrage of legendary weapons from a golden gate."),
        C("Lancer", "Fate", "🔱", "#3A86FF", 260,106,84,114,108,18,18, "Gae Bolg", "A swift spearman who never seems to miss and enjoys a good duel."),
        C("Berserker", "Fate", "🪓", "#343A40", 320,112,100,86,96,12,6, "Nine Lives", "A hulking, near-unstoppable warrior who can survive blow after blow."),
        C("Rider", "Fate", "🦄", "#9B5DE5", 255,98,82,112,112,14,18, "Bellerophon", "A graceful, fast Servant who strikes from above with a legendary steed."),
    };
}