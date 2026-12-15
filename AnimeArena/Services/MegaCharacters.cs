using AnimeArena.Models;
using static AnimeArena.Services.CharacterData;

namespace AnimeArena.Services;

// Extra fighters for series that already exist.
public static class MegaCharacters
{
    public static readonly List<Character> List = new()
    {
        // ---- Dragon Ball Z ----
        C("Raditz", "Dragon Ball Z", "🦱", "#6D597A", 250,100,80,98,92,14,10, "Double Sunday", "Goku's ruthless older brother."),
        C("Nappa", "Dragon Ball Z", "🧔", "#BC6C25", 285,104,92,80,88,12,6, "Bomber DX", "A hulking Saiyan brute."),
        C("Bardock", "Dragon Ball Z", "⚔️", "#E76F51", 265,106,84,102,100,16,12, "Final Spirit Cannon", "Goku's father, who fights fate itself."),
        C("Cooler", "Dragon Ball Z", "👽", "#9D4EDD", 285,110,94,110,112,14,14, "Supernova", "Frieza's proud, ruthless older brother."),
        C("Beerus", "Dragon Ball Z", "🐱", "#7209B7", 320,118,100,110,128,14,16, "Hakai", "The god of destruction, who naps between fights."),
        C("Whis", "Dragon Ball Z", "🧖", "#74C0FC", 315,114,100,130,126,14,26, "Angelic Strike", "An angelic attendant who is far above everyone."),
        C("Jiren", "Dragon Ball Z", "🛡️", "#C1121F", 325,120,102,106,118,14,10, "Power Impact", "A stoic warrior with overwhelming strength."),
        C("Hit", "Dragon Ball Z", "⏱️", "#6C757D", 260,108,82,118,102,22,22, "Time-Skip Strike", "A silent assassin who skips moments in time."),
        C("Vegito", "Dragon Ball Z", "🌀", "#4CC9F0", 300,120,94,114,124,16,14, "Final Kamehameha", "The fusion of Goku and Vegeta."),
        C("Gogeta", "Dragon Ball Z", "💫", "#48CAE4", 305,122,96,114,126,16,14, "Stardust Fall", "A cocky fusion of two Saiyans."),
        C("Dabura", "Dragon Ball Z", "👹", "#E63946", 275,104,90,92,98,12,8, "Demon King's Slash", "A demon king who turns foes to stone."),
        C("Zarbon", "Dragon Ball Z", "💠", "#2A9D8F", 255,100,84,104,96,14,16, "Elegant Blast", "A graceful, proud elite warrior."),
        C("Captain Ginyu", "Dragon Ball Z", "💃", "#F4A261", 260,98,82,104,100,14,14, "Body Change", "A theatrical elite who swaps bodies."),
        C("Goku Black", "Dragon Ball Z", "🕶️", "#212529", 295,116,92,112,120,16,14, "Black Kamehameha", "A dark twin with a cruel agenda."),
        C("Kid Buu", "Dragon Ball Z", "🍬", "#FF8FAB", 315,110,92,114,108,14,18, "Vanishing Ball", "A chaotic, unpredictable form of Buu."),
        C("Toppo", "Dragon Ball Z", "⚖️", "#E5989B", 280,108,92,98,106,14,10, "Destruction Sphere", "A devoted warrior of justice."),
        C("Videl", "Dragon Ball Z", "🥊", "#3A86FF", 230,86,70,96,76,12,14, "Videl Kick", "A brave, quick-fisted fighter."),

        // ---- Naruto ----
        C("Orochimaru", "Naruto", "🐍", "#9D4EDD", 265,98,80,100,118,14,16, "Serpent Summon", "A cunning shinobi obsessed with immortality."),
        C("Kisame", "Naruto", "🦈", "#4895EF", 295,106,92,90,100,12,8, "Water Shark Bomb", "A shark-like swordsman with massive chakra."),
        C("Deidara", "Naruto", "💣", "#FFD166", 245,96,74,100,116,14,14, "C4 Karura", "An explosive artist who calls art a bang."),
        C("Sasori", "Naruto", "🪆", "#BC4749", 250,96,84,98,108,14,14, "Puppet Barrage", "A master puppeteer with poison tricks."),
        C("Hidan", "Naruto", "⛓️", "#6D597A", 275,100,86,94,92,14,10, "Ritual Curse", "A zealot who shrugs off lethal wounds."),
        C("Kakuzu", "Naruto", "🧵", "#495057", 285,104,90,92,100,14,10, "Earth Grudge Fear", "A patient mercenary with extra hearts."),
        C("Pain", "Naruto", "🌐", "#F77F00", 275,100,88,100,122,14,14, "Shinra Tensei", "A leader who controls gravity."),
        C("Konan", "Naruto", "📄", "#4361EE", 240,88,76,98,108,12,16, "Paper Storm", "A calm kunoichi who becomes paper."),
        C("Kabuto", "Naruto", "🧪", "#8D99AE", 255,96,80,100,110,14,16, "Sage Mode Strike", "A scheming medic-nin."),
        C("Killer Bee", "Naruto", "🐙", "#E63946", 285,104,90,96,104,14,12, "Octopus Hold", "A rapping jinchuriki with eight tails."),
        C("Hashirama", "Naruto", "🌳", "#52B788", 310,110,96,100,126,14,12, "Wood Release: Deep Forest", "The First Hokage, the God of Shinobi."),
        C("Tobirama", "Naruto", "💧", "#4CC9F0", 265,100,86,112,108,16,18, "Water Dragon Jutsu", "The Second Hokage with great speed."),
        C("Hiruzen", "Naruto", "🐒", "#A98467", 255,96,82,92,112,12,12, "Five Elements Jutsu", "The Third Hokage, the Professor."),
        C("Kushina", "Naruto", "🌸", "#E63946", 270,98,84,98,106,14,14, "Adamantine Chains", "A fierce, loving mother."),
        C("Sakura", "Naruto", "🌸", "#F4ACB7", 255,106,80,96,92,14,12, "Cherry Blossom Impact", "A strong medical ninja."),
        C("Shikamaru", "Naruto", "🌑", "#495057", 240,84,76,92,106,12,14, "Shadow Possession", "A lazy genius strategist."),
        C("Temari", "Naruto", "🌬️", "#E9C46A", 240,92,76,98,108,14,14, "Wind Scythe", "A wind-user with a big fan."),
        C("Kiba", "Naruto", "🐶", "#BC6C25", 250,96,78,102,88,14,14, "Fang Over Fang", "A wild ninja with a canine partner."),
        C("Choji", "Naruto", "🍖", "#E76F51", 285,98,92,76,86,12,6, "Human Boulder", "A kind giant with great power."),
        C("Tenten", "Naruto", "🎯", "#E5989B", 235,92,72,96,98,22,14, "Weapon Rain", "A weapons expert who rarely misses."),
        C("Zabuza", "Naruto", "🗡️", "#6C757D", 275,104,86,96,98,16,12, "Silent Killing", "A feared swordsman with a huge blade."),
        C("Haku", "Naruto", "🧊", "#CAF0F8", 235,88,70,114,102,14,22, "Crystal Ice Mirrors", "A gentle ice-user with dazzling speed."),
        C("Danzo", "Naruto", "🩹", "#6D597A", 265,96,88,92,110,12,12, "Izanagi", "A shrewd leader with hidden power."),
        C("Kaguya", "Naruto", "🐰", "#F8F9FA", 320,112,100,100,132,14,16, "Truth-Seeking Orbs", "The ancestor of chakra."),

        // ---- One Piece ----
        C("Crocodile", "One Piece", "🏜️", "#E9C46A", 280,102,90,98,106,14,16, "Desert Spada", "A cunning pirate who turns to sand."),
        C("Doflamingo", "One Piece", "🪶", "#FF8FAB", 295,108,90,104,110,14,14, "Overheat", "A flashy pirate who controls strings."),
        C("Akainu", "One Piece", "🌋", "#C1121F", 305,114,96,94,114,14,8, "Great Eruption", "A merciless marine with magma power."),
        C("Aokiji", "One Piece", "🧊", "#74C0FC", 285,106,92,96,112,12,14, "Ice Age", "A lazy admiral with freezing power."),
        C("Kizaru", "One Piece", "💡", "#FFD60A", 275,104,86,124,108,14,22, "Yasakani Sacred Jewel", "A laid-back admiral at light speed."),
        C("Monkey D. Garp", "One Piece", "🥜", "#6C757D", 305,114,96,88,98,12,8, "Fist of Love", "A legendary marine with a mighty fist."),
        C("Sengoku", "One Piece", "🔔", "#F77F00", 280,104,92,92,106,12,10, "Buddha Shockwave", "A wise admiral with a golden form."),
        C("Big Mom", "One Piece", "🍰", "#FF8FAB", 335,116,98,84,110,12,6, "Soul Pocus", "A giant empress with endless hunger."),
        C("Rob Lucci", "One Piece", "🐆", "#2B2D42", 270,108,86,108,98,18,16, "Rokuogan", "An elite assassin with a leopard form."),
        C("Usopp", "One Piece", "🎯", "#F4A261", 225,84,66,96,88,20,20, "Firebird Star", "A sniper who survives on wits."),
        C("Nami", "One Piece", "⛈️", "#FF8500", 225,78,68,98,100,14,16, "Thunderbolt Tempo", "A navigator who weaponizes the weather."),
        C("Chopper", "One Piece", "🦌", "#F28482", 245,90,78,90,86,12,12, "Heavy Point", "A reindeer doctor with many forms."),
        C("Franky", "One Piece", "🤖", "#4CC9F0", 285,100,98,84,92,12,8, "Radical Beam", "A cyborg shipwright with big gadgets."),
        C("Brook", "One Piece", "🎻", "#E9ECEF", 245,98,72,106,96,16,18, "Soul Solid", "A skeleton swordsman and musician."),
        C("Buggy", "One Piece", "🤡", "#4361EE", 255,84,76,90,90,10,22, "Bara Bara Festival", "A clown pirate with luck on his side."),
        C("Boa Hancock", "One Piece", "💋", "#7209B7", 265,104,84,104,102,16,16, "Slave Arrow", "A proud empress who turns foes to stone."),
        C("Enel", "One Piece", "⚡", "#FFD60A", 285,108,84,112,114,14,18, "El Thor", "A self-declared god with lightning power."),
        C("Marco", "One Piece", "🔥", "#4895EF", 275,104,88,100,106,14,14, "Phoenix Brand", "A calm phoenix who heals himself."),
        C("Sabo", "One Piece", "🎩", "#E63946", 270,106,84,104,110,16,14, "Dragon Claw", "A revolutionary with flames and fists."),
        C("Silvers Rayleigh", "One Piece", "🕶️", "#6C757D", 290,112,94,98,102,16,12, "Haki Slash", "A legendary first mate."),
        C("Gol D. Roger", "One Piece", "👑", "#FFB703", 305,118,98,104,112,18,14, "Pirate King's Strike", "The Pirate King."),
        C("Monkey D. Dragon", "One Piece", "🌪️", "#2D6A4F", 295,112,94,106,118,14,16, "Storm Slash", "A mysterious revolutionary leader."),
        C("Eustass Kid", "One Piece", "🧲", "#C1121F", 285,110,88,92,108,14,10, "Punk Gibson", "A brash pirate with magnetism."),
        C("Cavendish", "One Piece", "🌹", "#E9ECEF", 250,98,76,106,98,18,18, "Beautiful Slash", "A narcissistic swordsman with a split nature."),
        C("Bartolomeo", "One Piece", "🛡️", "#80ED99", 260,92,102,86,84,10,10, "Barrier Crash", "A loud fan with an unbreakable barrier."),

        // ---- My Hero Academia ----
        C("Aizawa", "My Hero Academia", "🧣", "#6C757D", 255,98,80,104,98,16,18, "Erasure", "A stoic teacher who cancels Quirks."),
        C("Toga", "My Hero Academia", "🩸", "#E63946", 235,92,70,106,96,16,20, "Blood Transform", "A cheerful villain who copies enemies."),
        C("Stain", "My Hero Academia", "🔪", "#8D99AE", 250,100,76,110,92,18,18, "Bloodcurdle", "A zealous hero killer."),
        C("Mirko", "My Hero Academia", "🐰", "#F8F9FA", 270,108,82,116,92,18,18, "Luna Fall", "A rabbit hero with a mighty kick."),
        C("Momo Yaoyorozu", "My Hero Academia", "🧪", "#E63946", 235,84,74,92,108,12,14, "Creation", "A genius who creates whatever she needs."),
        C("Iida", "My Hero Academia", "🏃", "#4361EE", 245,94,82,116,84,14,16, "Recipro Burst", "A class rep with rocket legs."),
        C("Tsuyu", "My Hero Academia", "🐸", "#52B788", 240,86,72,98,90,12,18, "Frog Strike", "A calm hero with frog abilities."),
        C("All For One", "My Hero Academia", "👁️", "#212529", 330,108,96,100,134,16,14, "Quirk Steal", "The ultimate villain who steals quirks."),
        C("Nighteye", "My Hero Academia", "🔮", "#FFD166", 245,92,78,96,108,14,14, "Foresight Strike", "A strategic hero who sees futures."),
        C("Gran Torino", "My Hero Academia", "🚀", "#E9C46A", 245,96,76,118,92,18,22, "Jet Rush", "A veteran who bounces off walls."),
        C("Gentle Criminal", "My Hero Academia", "🎩", "#7B2CBF", 240,90,74,100,100,14,16, "Elastic Trick", "A theatrical villain with elastic power."),

        // ---- Demon Slayer ----
        C("Muichiro", "Demon Slayer", "☁️", "#90E0EF", 245,100,78,112,102,18,18, "Mist Breathing", "A hazy, genius Hashira."),
        C("Nezuko", "Demon Slayer", "🎋", "#F4ACB7", 270,100,84,106,100,14,14, "Blood Burst", "A kind demon girl with brutal strength."),
        C("Daki", "Demon Slayer", "🎀", "#E5989B", 255,96,78,104,98,14,16, "Obi Barrage", "A demon with sash-blades."),
        C("Gyutaro", "Demon Slayer", "🩸", "#C1121F", 275,102,86,98,98,14,12, "Blood Sickle", "A demon with deadly sickles."),
        C("Doma", "Demon Slayer", "❄️", "#74C0FC", 280,104,84,100,114,14,14, "Frozen Lotus", "A smiling demon of ice."),
        C("Kanao", "Demon Slayer", "🪙", "#B5179E", 235,94,74,110,100,16,18, "Flower Breathing", "A silent swordswoman with sharp sight."),
        C("Genya", "Demon Slayer", "🔫", "#F8F9FA", 260,98,84,94,88,14,10, "Demon Eating", "A gruff slayer with demon power."),
        C("Yoriichi", "Demon Slayer", "☀️", "#FFB703", 310,124,96,124,120,22,20, "Sun Breathing", "The legendary swordsman who surpasses all."),
        C("Hantengu", "Demon Slayer", "😭", "#6A040F", 265,96,86,92,102,12,12, "Emotion Clones", "A cowardly demon who splits into many."),
        C("Kaigaku", "Demon Slayer", "⚡", "#F77F00", 255,98,76,106,92,16,14, "Thunder Breathing", "A fallen swordsman turned demon."),

        // ---- Jujutsu Kaisen ----
        C("Kenjaku", "Jujutsu Kaisen", "🧠", "#6A040F", 275,98,86,98,128,14,16, "Curse Womb", "A mastermind with endless schemes."),
        C("Jogo", "Jujutsu Kaisen", "🌋", "#E63946", 270,106,84,98,116,14,12, "Maximum: Meteor", "A fiery special-grade curse."),
        C("Hanami", "Jujutsu Kaisen", "🌲", "#2D6A4F", 285,100,92,92,108,12,12, "Cursed Bud", "A calm, plant-based curse."),
        C("Panda", "Jujutsu Kaisen", "🐼", "#F8F9FA", 295,102,98,84,84,12,8, "Gorilla Mode", "A kind, sturdy abnormal-born curse."),
        C("Toge Inumaki", "Jujutsu Kaisen", "🍙", "#A8DADC", 235,88,72,98,110,12,14, "Cursed Speech", "A quiet sorcerer who speaks commands."),
        C("Higuruma", "Jujutsu Kaisen", "⚖️", "#4361EE", 255,96,80,96,108,14,12, "Deadly Sentencing", "A lawyer-turned-sorcerer with a court domain."),
        C("Kashimo", "Jujutsu Kaisen", "⚡", "#FFD60A", 270,106,84,108,110,16,14, "Lightning Fang", "A hungry fighter with electric power."),
        C("Mei Mei", "Jujutsu Kaisen", "🪶", "#9D4EDD", 245,96,78,102,96,14,16, "Bird Strike", "A calculating sorcerer who loves money."),
        C("Yuki Tsukumo", "Jujutsu Kaisen", "💥", "#FFB703", 285,112,90,100,112,16,12, "Garuda", "A free-spirited special-grade sorcerer."),
        C("Naoya Zenin", "Jujutsu Kaisen", "💨", "#6D597A", 250,100,76,122,92,16,20, "Projection Sorcery", "A speed-obsessed prince."),

        // ---- Attack on Titan ----
        C("Historia", "Attack on Titan", "👑", "#F4ACB7", 235,86,76,92,96,12,12, "Royal Resolve", "A kind queen with a hidden strength."),
        C("Sasha", "Attack on Titan", "🏹", "#BC6C25", 240,92,72,104,88,18,16, "Bow Shot", "A sharp-eyed hunter."),
        C("Connie", "Attack on Titan", "🥾", "#A98467", 235,90,72,102,86,14,16, "Maneuver Dash", "A quick, loyal soldier."),
        C("Grisha", "Attack on Titan", "🩺", "#6B705C", 265,94,86,90,104,12,10, "Founding Strike", "A doctor with a hidden past."),
        C("Falco Grice", "Attack on Titan", "🦅", "#52B788", 245,94,78,104,92,14,14, "Falcon Dive", "A hopeful youth with wings."),
        C("Gabi", "Attack on Titan", "🔫", "#E76F51", 235,94,70,102,84,16,14, "Sharpshot", "A fierce young warrior."),
        C("Ymir", "Attack on Titan", "🦴", "#8A5A44", 255,98,82,96,96,12,12, "Jaw Strike", "A fierce, independent Titan."),
        C("Bertholdt", "Attack on Titan", "🔥", "#E63946", 295,106,90,88,100,10,8, "Colossal Steam", "A towering, gentle warrior."),
        C("Mike Zacharias", "Attack on Titan", "🐺", "#6C757D", 255,100,80,104,86,16,14, "Scent Tracking", "An elite veteran with a wolf's nose."),
        C("Dot Pixis", "Attack on Titan", "🍷", "#A98467", 245,90,80,88,100,10,10, "Pixis Gambit", "A cheerful, cunning commander."),

        // ---- Black Clover ----
        C("Vanessa", "Black Clover", "🪡", "#E5989B", 245,88,74,96,108,12,14, "Thread Magic", "A tipsy mage who ties up foes."),
        C("Mimosa", "Black Clover", "🌸", "#F4ACB7", 235,80,76,92,108,10,12, "Plant Healing", "A kind healer with plant magic."),
        C("Klaus", "Black Clover", "🔷", "#4361EE", 250,94,82,94,106,12,12, "Crystal Barrage", "A proud noble with crystal magic."),
        C("Secre", "Black Clover", "👻", "#CAF0F8", 245,90,76,98,110,12,14, "Spatial Prison", "A gifted spatial mage."),
        C("Finral", "Black Clover", "🌀", "#80ED99", 240,90,74,104,100,12,18, "Spatial Gate", "A teleporting mage who grows brave."),
        C("Gauche", "Black Clover", "🪞", "#9D4EDD", 240,94,74,100,96,14,16, "Mirror Strike", "A devoted brother with a mirror."),
        C("Grey", "Black Clover", "🦢", "#ADB5BD", 235,86,72,98,100,12,14, "Transformation", "A lady of many shapes."),
        C("Charmy", "Black Clover", "🍰", "#FFD166", 250,90,78,92,104,12,12, "Cotton Cloud", "A hungry mage with sugar power."),
        C("Magna", "Black Clover", "🔥", "#E63946", 265,100,80,94,98,14,10, "Flame Strike", "A loud, tough fire mage."),
        C("Gordon", "Black Clover", "🦇", "#6D597A", 240,88,72,96,102,12,14, "Poison Fang", "A shy poison mage."),
        C("Nozel", "Black Clover", "🪙", "#CAF0F8", 275,102,88,98,118,14,14, "Silver Eagle", "A proud, silver-feathered captain."),
        C("William Vangeance", "Black Clover", "☀️", "#FFD60A", 265,100,84,100,116,14,14, "Sun Beam", "A calm, radiant captain."),
        C("Marx", "Black Clover", "🔮", "#7B2CBF", 245,88,76,94,106,12,12, "Foresight", "A thoughtful mage with future-sight."),

        // ---- Fullmetal Alchemist ----
        C("Maes Hughes", "Fullmetal Alchemist", "🔪", "#3A86FF", 245,92,76,96,90,16,14, "Throwing Knives", "A friendly officer with sharp aim."),
        C("Alex Armstrong", "Fullmetal Alchemist", "💪", "#E9C46A", 295,108,96,86,92,12,8, "Armstrong Fist", "A flexing giant with hefty strength."),
        C("Van Hohenheim", "Fullmetal Alchemist", "⌛", "#9D4EDD", 280,98,92,92,124,12,14, "Philosopher's Surge", "A thousand-year-old alchemist."),
        C("Pride", "Fullmetal Alchemist", "🌑", "#212529", 285,100,90,96,114,14,16, "Shadow Strike", "A childlike homunculus with ancient shadows."),
        C("Gluttony", "Fullmetal Alchemist", "👅", "#6A040F", 305,98,86,80,92,10,6, "Devour", "A hungry homunculus with a big mouth."),
        C("Sloth", "Fullmetal Alchemist", "😴", "#6C757D", 295,106,88,114,84,12,10, "Lazy Slam", "A lazy giant with insane speed."),
        C("Kimblee", "Fullmetal Alchemist", "💣", "#BC4749", 250,94,76,96,112,14,16, "Explosive Alchemy", "A smiling bomber."),
        C("Lan Fan", "Fullmetal Alchemist", "🗡️", "#E63946", 230,94,72,108,88,16,18, "Automail Slash", "A loyal Xingese warrior."),
        C("Mei Chang", "Fullmetal Alchemist", "🐼", "#FFB703", 225,76,66,98,100,10,16, "Alkahestry", "A clever young alchemist from Xing."),

        // ---- JoJo's Bizarre Adventure ----
        C("Speedwagon", "JoJo's Bizarre Adventure", "🎩", "#4361EE", 235,86,70,90,80,12,12, "Razor Hat", "A loyal ally with a heart of gold."),
        C("Jonathan Joestar", "JoJo's Bizarre Adventure", "🧑‍🎓", "#4CC9F0", 275,102,88,92,100,14,10, "Sunlight Yellow Overdrive", "A noble, steadfast gentleman."),
        C("William Zeppeli", "JoJo's Bizarre Adventure", "🌀", "#FFD166", 255,96,80,94,104,12,12, "Hamon Breath", "A wise Hamon master."),
        C("Rohan Kishibe", "JoJo's Bizarre Adventure", "📖", "#F4A261", 240,86,72,94,114,12,14, "Heaven's Door", "A manga artist who reads people."),
        C("Okuyasu", "JoJo's Bizarre Adventure", "🕳️", "#E5989B", 270,102,84,92,98,12,10, "The Hand", "A kind, simple bruiser."),
        C("Koichi", "JoJo's Bizarre Adventure", "🔔", "#2A9D8F", 235,84,72,94,100,12,14, "Echoes ACT3", "A growing stand user."),
        C("Iggy", "JoJo's Bizarre Adventure", "🐶", "#E9ECEF", 220,82,64,108,94,12,20, "The Fool", "A grumpy dog with sand powers."),
        C("Fugo", "JoJo's Bizarre Adventure", "🧪", "#80ED99", 240,94,72,94,114,12,12, "Purple Haze", "A volatile stand user."),
        C("Mista", "JoJo's Bizarre Adventure", "🔫", "#E63946", 245,96,74,98,104,20,18, "Sex Pistols", "A lucky gunman."),
        C("Narancia", "JoJo's Bizarre Adventure", "✈️", "#4895EF", 235,90,70,100,100,16,16, "Aerosmith", "A quick-tempered young gangster."),
        C("Abbacchio", "JoJo's Bizarre Adventure", "⏪", "#8D99AE", 245,92,76,96,110,14,14, "Moody Blues", "A stern ally with a replay stand."),
        C("Diavolo", "JoJo's Bizarre Adventure", "👑", "#7209B7", 285,104,90,100,128,14,18, "King Crimson", "A paranoid boss who erases time."),
        C("Weather Report", "JoJo's Bizarre Adventure", "⛈️", "#74C0FC", 255,96,78,96,112,14,14, "Heavy Weather", "A calm stand user who controls the weather."),
        C("Anasui", "JoJo's Bizarre Adventure", "🌹", "#9D4EDD", 240,90,74,96,106,12,14, "Diver Down", "A brave stand user."),
        C("Diego Brando", "JoJo's Bizarre Adventure", "🦖", "#FFB703", 270,104,84,108,112,16,16, "Scary Monsters", "A cocky jockey with dinosaur power."),
        C("Hol Horse", "JoJo's Bizarre Adventure", "🤠", "#BC6C25", 240,90,72,98,98,18,16, "Emperor", "A sly gunman."),
        C("Stroheim", "JoJo's Bizarre Adventure", "🪖", "#6C757D", 285,106,92,84,92,12,10, "Machine-Gun Eyes", "A cyborg soldier."),
        C("Kars", "JoJo's Bizarre Adventure", "🌑", "#6A040F", 320,112,96,108,126,16,16, "Light Mode Blade", "The ultimate lifeform."),

        // ---- Bleach ----
        C("Orihime", "Bleach", "🛡️", "#F4A261", 235,70,80,88,114,10,12, "Santen Kesshun", "A kind healer with a protective shield."),
        C("Rangiku", "Bleach", "❄️", "#FFD166", 245,92,76,98,100,14,16, "Haineko", "A playful lieutenant with an ash blade."),
        C("Soi Fon", "Bleach", "🐝", "#F77F00", 235,98,74,116,94,18,22, "Suzumebachi", "A swift captain with a lethal sting."),
        C("Shunsui", "Bleach", "🎭", "#E63946", 275,106,88,98,114,16,14, "Katen Kyokotsu", "A laid-back captain."),
        C("Yamamoto", "Bleach", "🔥", "#C1121F", 305,114,96,90,126,14,8, "Ryujin Jakka", "The Captain-Commander with a fiery blade."),
        C("Unohana", "Bleach", "🌿", "#7209B7", 270,102,88,98,106,16,16, "Minazuki", "A gentle healer and legendary fighter."),
        C("Mayuri", "Bleach", "🧪", "#FFD60A", 260,92,80,92,114,12,14, "Ashisogi Jizo", "A mad scientist captain."),
        C("Komamura", "Bleach", "🐺", "#6C757D", 295,108,92,88,98,12,8, "Kokujo Tengen Myo-o", "A giant wolf captain."),
        C("Starrk", "Bleach", "🔫", "#4CC9F0", 285,108,88,104,126,16,14, "Cero Metralleta", "A lazy Espada with a gun."),
        C("Barragan", "Bleach", "💀", "#6A040F", 295,104,92,86,124,12,8, "Respira", "The Espada king of decay."),
        C("Halibel", "Bleach", "🦈", "#2A9D8F", 265,102,86,102,106,14,14, "Cascada", "A calm Espada who commands water."),
        C("Nnoitra", "Bleach", "🪓", "#E5E5E5", 280,108,86,98,92,16,12, "Santa Teresa", "A brutal, battle-loving Espada."),
        C("Urahara", "Bleach", "🎩", "#8D99AE", 260,98,82,104,118,16,18, "Benihime", "A shrewd shopkeeper with many tricks."),
        C("Isshin", "Bleach", "🩺", "#FFB703", 270,106,84,100,108,16,14, "Getsuga Tensho", "A goofy father with serious power."),
        C("Shinji Hirako", "Bleach", "🙃", "#FFD166", 255,98,78,106,104,16,16, "Sakanade", "A blond Vizard with a tricky blade."),

        // ---- Hunter x Hunter ----
        C("Zeno Zoldyck", "Hunter x Hunter", "🐉", "#6C757D", 270,108,88,106,112,16,16, "Dragon Dive", "An elder assassin."),
        C("Silva Zoldyck", "Hunter x Hunter", "🗡️", "#2B2D42", 275,106,88,104,106,16,16, "Rolling Eye", "A cold family assassin."),
        C("Ging", "Hunter x Hunter", "🎣", "#E9C46A", 280,106,86,102,120,16,16, "Rock Paper Scissors", "A legendary Hunter."),
        C("Kite", "Hunter x Hunter", "🔬", "#E76F51", 255,98,78,100,106,16,14, "Crazy Slots", "A skilled explorer."),
        C("Nobunaga", "Hunter x Hunter", "🗡️", "#52B788", 260,102,80,100,96,16,14, "Iaido Slash", "A straight-laced swordsman."),
        C("Machi", "Hunter x Hunter", "🧵", "#F4ACB7", 240,92,76,100,100,14,16, "Thread Bind", "A calm thread user."),
        C("Shalnark", "Hunter x Hunter", "📱", "#4361EE", 235,86,70,98,108,12,14, "Black Voice", "A tech-savvy fighter."),
        C("Feng", "Hunter x Hunter", "🌫️", "#9D4EDD", 245,92,74,98,102,14,14, "Spirit Strike", "A calm Spirit fighter."),
        C("Knuckle", "Hunter x Hunter", "👊", "#BC4749", 275,106,86,92,96,14,10, "Hotarubi", "A brawler with a big heart."),

        // ---- One Punch Man ----
        C("Blast", "One Punch Man", "🌍", "#4CC9F0", 305,118,100,104,120,14,14, "Unknown Power", "The mysterious top hero."),
        C("King the Strongest", "One Punch Man", "👑", "#FFB703", 240,70,70,90,70,10,20, "King Engine", "The Strongest Man by reputation."),
        C("Zombieman", "One Punch Man", "🧟", "#6C757D", 295,96,84,90,84,10,6, "Zombie Strike", "A tough hero who refuses to stay down."),
        C("Drive Knight", "One Punch Man", "🔧", "#CAF0F8", 265,104,98,92,100,14,10, "Armor Assault", "A cyborg knight."),
        C("Pig God", "One Punch Man", "🐷", "#F28482", 305,98,92,76,80,10,6, "Heavy Splat", "A heavyweight monster."),
        C("Child Emperor", "One Punch Man", "👦", "#4361EE", 215,60,64,86,100,10,16, "Genius Gadget", "A boy genius with big tools."),
        C("Watchdog Man", "One Punch Man", "🐕", "#BC6C25", 255,100,78,100,80,14,12, "Chop Strike", "A rough, loyal hero."),
        C("Do-S", "One Punch Man", "🟣", "#7209B7", 280,104,86,94,92,14,10, "Dark Grapple", "A dominant fighter."),
        C("Gouketsu", "One Punch Man", "🪨", "#6D597A", 320,110,100,88,86,12,6, "Iron Boulder", "An armored monster."),
        C("Elder Centipede", "One Punch Man", "🐛", "#6A040F", 330,112,98,92,94,12,8, "Centipede Fang", "A towering centipede."),
        C("Awakened Cockroach", "One Punch Man", "🪳", "#2B2D42", 300,106,86,128,94,18,22, "Roach Rush", "A speedy monster."),
        C("Homeless Emperor", "One Punch Man", "🏚️", "#8D99AE", 280,104,88,96,92,14,10, "Alley Strike", "A rugged street hero."),
        C("Tank-Top Master", "One Punch Man", "👕", "#FFD166", 290,102,92,86,84,12,8, "Strong Punch", "A heavyweight."),

        // ---- Fairy Tail ----
        C("Elfman", "Fairy Tail", "🦁", "#6C757D", 285,104,92,86,88,12,8, "Beast Soul", "A strong mage."),
        C("Lisanna", "Fairy Tail", "🐱", "#F4ACB7", 240,86,74,96,96,10,14, "Animal Soul", "A shapeshifter mage."),
        C("Happy", "Fairy Tail", "🐈", "#4CC9F0", 205,60,56,108,74,10,24, "Max Speed", "A flying blue cat."),
        C("Mystogan", "Fairy Tail", "🌫️", "#8D99AE", 255,96,80,104,110,14,16, "Staff Strike", "A masked mage."),
        C("Sting", "Fairy Tail", "⚪", "#F8F9FA", 260,102,82,102,108,14,14, "White Dragon's Roar", "A bright dragon slayer."),
        C("Rogue", "Fairy Tail", "⚫", "#212529", 255,100,80,100,108,14,16, "Shadow Dragon's Roar", "A shadow dragon slayer."),
        C("Master Hades", "Fairy Tail", "🦇", "#6D597A", 285,104,90,98,124,14,14, "Pirate Slash", "A dark guild master."),
        C("Acnologia", "Fairy Tail", "🐲", "#212529", 340,118,102,98,126,14,10, "Dragon King's Roar", "The Black Dragon."),
        C("Ultear", "Fairy Tail", "⏳", "#B5179E", 245,88,76,96,110,12,14, "Arc of Time", "A time mage."),
        C("Ur", "Fairy Tail", "❄️", "#CAF0F8", 255,92,80,98,112,12,14, "Ice Make: Gate", "An ice mage mentor."),
        C("Levy", "Fairy Tail", "📖", "#4361EE", 225,70,68,92,100,10,14, "Solid Script", "A bookish mage."),
        C("Jura", "Fairy Tail", "🪨", "#BC6C25", 275,100,98,84,106,12,8, "Rock Fist", "A steadfast Wizard Saint."),

        // ---- Yu Yu Hakusho ----
        C("Mukuro", "Yu Yu Hakusho", "🕷️", "#6A040F", 290,106,88,100,110,16,14, "Dark Strike", "A cold, powerful demon lord."),
        C("Raizen", "Yu Yu Hakusho", "👹", "#E63946", 310,114,92,96,112,14,10, "Raizen Slam", "A demon lord who loves to fight."),
        C("Itsuki", "Yu Yu Hakusho", "🧓", "#6D597A", 270,100,86,94,106,12,12, "Spirit Blade", "A sly tournament fighter."),
        C("Bui", "Yu Yu Hakusho", "🪓", "#BC6C25", 280,106,88,92,88,12,10, "Axe Slam", "A rough demon fighter."),

        // ---- Solo Leveling ----
        C("Hwang Dongsoo", "Solo Leveling", "💢", "#E63946", 280,106,86,92,90,14,10, "Heavy Blow", "A rough B-Rank hunter."),
        C("Yoo Jinho", "Solo Leveling", "🛡️", "#4361EE", 255,92,84,90,92,10,10, "Guardian Wall", "A dependable ally."),
        C("Liu Zhigang", "Solo Leveling", "🐉", "#C1121F", 295,110,92,94,98,14,10, "Dragon Fist", "A strong Chinese hunter."),
        C("Goto Ryuji", "Solo Leveling", "🔥", "#F77F00", 290,108,90,96,102,14,12, "Flame Slash", "A top Japanese hunter."),

        // ---- Mob Psycho 100 ----
        C("Tome Kurata", "Mob Psycho 100", "🧹", "#F4A261", 245,92,76,96,104,12,12, "Psychic Sweep", "A calm, skilled esper."),
        C("Tsubomi", "Mob Psycho 100", "🌸", "#FF8FAB", 225,70,66,92,86,10,14, "Kindly Strike", "A kind classmate."),
        C("Ichi Mezato", "Mob Psycho 100", "🔥", "#E63946", 255,96,76,100,104,14,14, "Esper Rush", "A tough esper."),
        C("Koyama", "Mob Psycho 100", "🧢", "#4361EE", 235,84,70,96,86,12,14, "Chill Strike", "A loyal club member."),

        // ---- Fate ----
        C("Karna", "Fate", "☀️", "#FFB703", 285,112,94,104,124,16,14, "Vasavi Shakti", "A radiant warrior."),
        C("Arjuna", "Fate", "🏹", "#4361EE", 275,108,88,106,122,18,14, "Pashupata", "A divine archer."),
        C("Nero Claudius", "Fate", "🌹", "#E63946", 270,106,86,100,108,14,12, "Aestus Domus Aurea", "A theatrical emperor."),
        C("Enkidu", "Fate", "⛓️", "#52B788", 285,108,90,110,112,14,16, "Enuma Elish", "A friend turned weapon."),
        C("Mordred", "Fate", "🗡️", "#C1121F", 275,110,88,106,108,16,14, "Clarent Blood Arthur", "A fierce knight."),
        C("Merlin (Fate)", "Fate", "🔮", "#7209B7", 270,86,86,96,140,12,16, "Avalon", "A mage of ultimate trickery."),
        C("Okita Souji", "Fate", "🌸", "#F4ACB7", 245,104,76,122,92,22,22, "Mumyo Sandan-Tsuki", "A swift swordswoman."),
        C("Ozymandias", "Fate", "🔺", "#FFD60A", 280,106,90,98,120,14,12, "Ramesseum Tentyris", "A grand king."),

        // ---- Rurouni Kenshin ----
        C("Kaoru", "Rurouni Kenshin", "🎌", "#E63946", 235,84,72,96,80,12,14, "Kamiya Kasshin Strike", "A dojo master."),
        C("Yahiko", "Rurouni Kenshin", "🎒", "#F4A261", 225,84,66,100,76,12,16, "Shinai Rush", "A feisty young swordsman."),
        C("Anji", "Rurouni Kenshin", "🙏", "#6C757D", 295,106,100,84,86,10,6, "Futae no Kiwami", "A strong fighting monk."),
        C("Kamatari", "Rurouni Kenshin", "💃", "#F28482", 250,96,74,104,92,14,18, "Tricky Strike", "An elegant, unpredictable fighter."),

        // ---- Fire Force ----
        C("Iris", "Fire Force", "⛪", "#F4ACB7", 245,86,78,92,110,10,14, "Prayer Light", "A kind sister."),
        C("Tamaki", "Fire Force", "🐱", "#FFD166", 235,86,74,98,92,12,16, "Lucky Sweep", "A cat-eared fighter."),
        C("Princess Hibana", "Fire Force", "👑", "#E63946", 255,100,78,104,98,14,14, "Royal Flame", "A proud princess."),
        C("Joker", "Fire Force", "🃏", "#212529", 265,102,80,106,98,16,16, "Joker Strike", "A mysterious fighter."),
        C("Sho Kusakabe", "Fire Force", "🔥", "#F77F00", 260,98,80,102,100,14,14, "Flame Rush", "A hot-blooded rival."),
        C("Charon", "Fire Force", "⚓", "#6C757D", 280,100,88,88,92,12,10, "Anchor Smash", "A steady boatman."),

        // ---- Soul Eater ----
        C("Soul Evans", "Soul Eater", "🎹", "#E63946", 245,100,76,102,100,14,14, "Scythe Slash", "A cool weapon partner."),
        C("Tsubaki", "Soul Eater", "🥷", "#212529", 235,92,72,110,96,14,18, "Shadow Strike", "A skillful ninja partner."),
        C("Liz Thompson", "Soul Eater", "🔫", "#FFB703", 230,92,68,100,94,16,16, "Pistol Rush", "A brave weapon."),
        C("Patty Thompson", "Soul Eater", "🔫", "#4CC9F0", 230,92,68,100,94,16,16, "Cheerful Barrage", "A cheerful weapon."),
        C("Blair", "Soul Eater", "🐈", "#9D4EDD", 235,80,70,102,108,10,18, "Cat Magic", "A cat witch."),
        C("Giriko", "Soul Eater", "🪚", "#BC6C25", 250,100,76,98,90,14,12, "Chainsaw Slash", "A rowdy demon weapon."),
        C("Excalibur", "Soul Eater", "🗡️", "#FFD60A", 260,100,84,100,94,14,12, "Legendary Strike", "A boastful legend."),
        C("Marie", "Soul Eater", "💚", "#80ED99", 240,92,76,98,96,14,14, "Resonance Strike", "A caring teacher."),
        C("Mifune", "Soul Eater", "⚔️", "#6C757D", 265,106,84,100,92,18,16, "Samurai Slash", "A noble samurai."),
        C("Free", "Soul Eater", "🐺", "#8D99AE", 270,100,86,98,100,14,14, "Werewolf Strike", "An immortal werewolf."),
        C("Eruka", "Soul Eater", "🐸", "#2A9D8F", 220,70,66,92,92,10,16, "Frog Magic", "A tricky witch."),

        // ---- Tokyo Ghoul ----
        C("Yamori", "Tokyo Ghoul", "⛓️", "#6A040F", 285,106,88,94,94,14,10, "Torture Strike", "A sadistic ghoul."),
        C("Nishiki", "Tokyo Ghoul", "🕷️", "#E63946", 250,98,78,102,92,14,14, "Kagune Lash", "A proud ghoul."),
        C("Kurona", "Tokyo Ghoul", "🐍", "#7209B7", 245,94,76,100,92,12,14, "Shadow Rush", "A fierce ghoul."),
        C("Amon", "Tokyo Ghoul", "🔨", "#6C757D", 275,104,86,92,92,14,10, "Quinque Slam", "A determined investigator."),
        C("Akira Mado", "Tokyo Ghoul", "📋", "#F4ACB7", 240,94,76,98,92,16,14, "Sharp Slash", "A dedicated investigator."),
        C("Furuta", "Tokyo Ghoul", "🎭", "#212529", 255,92,78,98,112,12,16, "Mind Games", "A cunning manipulator."),
        C("Rize", "Tokyo Ghoul", "🕷️", "#9D4EDD", 275,106,84,104,102,16,14, "Predator Strike", "A ruthless ghoul."),
        C("Banjo", "Tokyo Ghoul", "💪", "#BC6C25", 280,104,90,88,84,12,8, "Brawler Slam", "A loyal brawler."),
        C("Enji Koma", "Tokyo Ghoul", "🔥", "#F77F00", 270,102,84,92,92,14,10, "Hammer Blow", "A tough investigator."),

        // ---- Overlord ----
        C("Narberal", "Overlord", "🗡️", "#6C757D", 240,96,76,100,106,14,14, "Lightning Spell", "A loyal maid."),
        C("Entoma", "Overlord", "🕷️", "#9D4EDD", 235,92,74,98,98,12,14, "Acid Spray", "A bug maid."),
        C("Victim", "Overlord", "🧟", "#6A040F", 270,100,88,92,92,12,10, "Undead Strike", "A giant undead."),
        C("Gazef", "Overlord", "🛡️", "#E9C46A", 265,102,84,98,92,16,14, "Six Lights Slash", "The Warrior-Captain."),
        C("Climb", "Overlord", "🔰", "#4361EE", 240,88,80,90,86,12,12, "Hero's Resolve", "A loyal knight."),
        C("Zesshi", "Overlord", "🌑", "#212529", 265,106,80,108,96,18,18, "Shadow Slash", "A high-level assassin."),
        C("Pandora's Actor", "Overlord", "🎭", "#7B2CBF", 255,92,80,96,112,12,14, "Mimic Strike", "A theatrical mimic."),
        C("Lupusregina", "Overlord", "🐺", "#E63946", 245,96,76,100,98,14,14, "Holy Strike", "A cheerful maid."),

        // ---- Fist of the North Star ----
        C("Falco", "Fist of the North Star", "🦅", "#FFB703", 270,100,86,96,92,14,14, "Gaiden Strike", "A loyal fighter."),
        C("Heart", "Fist of the North Star", "💗", "#F28482", 275,96,90,86,88,10,8, "Heavy Fist", "A gentle giant."),
        C("Ryuga", "Fist of the North Star", "🐉", "#6A040F", 290,104,90,102,98,16,14, "Dragon Strike", "A ruthless rival."),
        C("Juda", "Fist of the North Star", "🌑", "#6D597A", 265,100,84,100,96,14,14, "Shadow Strike", "A cunning fighter."),
        C("Shu", "Fist of the North Star", "🕊️", "#E9ECEF", 255,98,82,98,94,14,14, "Nanto Strike", "A principled master."),
        C("Fudoh", "Fist of the North Star", "🪨", "#BC6C25", 285,100,94,86,88,10,8, "Mountain Fist", "A giant of conviction."),

        // ---- Baki ----
        C("Mohammad Alai Jr.", "Baki", "👊", "#2A9D8F", 265,106,82,106,92,16,14, "Boxing Barrage", "A fast, determined boxer."),
        C("Katsumi Orochi", "Baki", "🐍", "#52B788", 270,104,86,98,90,14,12, "Judo Throw", "A skilled judoka."),
        C("Yuri Chakov", "Baki", "💪", "#E63946", 290,106,88,92,86,12,10, "Bear Hug", "A massive Russian fighter."),
        C("Shinogi Kodo", "Baki", "🤸", "#4361EE", 255,100,80,104,90,16,16, "Kodo Strike", "A master of martial arts."),

        // ---- Record of Ragnarok ----
        C("Odin", "Record of Ragnarok", "👁️", "#6C757D", 310,110,96,92,122,14,10, "Gungnir", "The all-father."),
        C("Shiva", "Record of Ragnarok", "🔱", "#7209B7", 300,112,92,104,118,14,14, "Cosmic Dance", "A powerful destroyer."),
        C("Beelzebub", "Record of Ragnarok", "🪰", "#6A040F", 290,106,88,100,108,14,14, "Fly Swarm", "A demon with sharp tricks."),
        C("Apollo", "Record of Ragnarok", "☀️", "#FFD60A", 290,108,90,104,112,14,14, "Solar Arrow", "A radiant god."),
        C("Raiden Tameemon", "Record of Ragnarok", "💪", "#E63946", 330,118,98,86,92,12,8, "Sumo Slam", "The strongest sumo."),
        C("Qin Shi Huang", "Record of Ragnarok", "🐉", "#FFB703", 300,108,96,96,108,14,12, "Emperor's Strike", "A mighty emperor."),
        C("Leonidas", "Record of Ragnarok", "🛡️", "#C1121F", 305,110,100,92,92,12,8, "Spartan Charge", "A king of warriors."),
        C("Nikola Tesla", "Record of Ragnarok", "⚡", "#4CC9F0", 265,92,80,98,126,14,14, "Electric Surge", "A genius inventor."),
        C("Zerofuku", "Record of Ragnarok", "🎰", "#F77F00", 290,104,92,96,112,14,16, "Lucky Strike", "A lucky god."),
        C("Loki", "Record of Ragnarok", "🎭", "#2A9D8F", 270,96,82,104,116,14,18, "Trick Strike", "A trickster god."),
        C("Susanoo", "Record of Ragnarok", "🌊", "#4361EE", 295,110,92,100,108,14,12, "Storm Slash", "A stormy god."),

        // ---- Sword Art Online ----
        C("Heathcliff", "Sword Art Online", "🛡️", "#C1121F", 285,106,100,96,110,14,12, "Divine Shield", "An invincible guild leader."),
        C("Silica", "Sword Art Online", "🐉", "#F4ACB7", 225,80,66,104,84,12,18, "Dragon Strike", "A young dragon tamer."),
        C("Lisbeth", "Sword Art Online", "🔨", "#F28482", 240,90,76,96,84,12,14, "Smith Strike", "A skilled blacksmith."),
        C("Agil", "Sword Art Online", "🪓", "#BC6C25", 280,100,90,84,78,10,8, "Axe Slam", "A dependable merchant."),

        // ---- Gurren Lagann ----
        C("Kittan", "Gurren Lagann", "🔫", "#E63946", 270,104,82,98,96,16,14, "Lagann Strike", "A loyal bruiser."),
        C("Boota", "Gurren Lagann", "🐷", "#F4ACB7", 215,60,60,86,70,10,16, "Mole Dash", "A tiny, loyal pig-mole."),
        C("Leeron", "Gurren Lagann", "🔧", "#6C757D", 235,80,72,90,96,10,12, "Gadget Rush", "A clever mechanic."),
        C("Gimmy", "Gurren Lagann", "👦", "#4CC9F0", 235,86,72,94,80,12,14, "Lagann Rush", "A bold young fighter."),
        C("Adiane", "Gurren Lagann", "💎", "#9D4EDD", 250,92,76,98,100,12,14, "Crystal Strike", "A regal warrior."),

        // ---- Chainsaw Man ----
        C("Pochita", "Chainsaw Man", "🪚", "#F77F00", 255,98,76,96,94,14,12, "Chainsaw Charge", "The chainsaw devil."),
        C("Angel Devil", "Chainsaw Man", "😇", "#E9ECEF", 235,86,70,100,106,12,16, "Soul Touch", "A lazy devil with lifespan power."),
        C("Kobeni", "Chainsaw Man", "😰", "#F4ACB7", 220,74,66,100,76,10,24, "Panic Dodge", "A terrified but lucky hunter."),
        C("Yoru", "Chainsaw Man", "⚔️", "#212529", 270,104,82,102,106,16,14, "War Strike", "The war devil."),
        C("Katana Man", "Chainsaw Man", "🗡️", "#6C757D", 255,102,78,106,94,18,16, "Katana Slash", "A skilled assassin."),
        C("Gun Devil", "Chainsaw Man", "🔫", "#6A040F", 330,116,92,94,126,14,8, "Mass Shot", "A towering devil of guns."),

        // ---- Seven Deadly Sins ----
        C("Merlin", "Seven Deadly Sins", "🔮", "#7209B7", 270,90,86,98,134,12,18, "Infinity", "A powerful mage with endless magic."),
        C("Hawk", "Seven Deadly Sins", "🐷", "#F4ACB7", 215,60,60,86,70,10,16, "Garbage Smash", "A cheerful pig."),
        C("Elizabeth", "Seven Deadly Sins", "👸", "#FFD166", 245,80,76,92,118,10,14, "Goddess Light", "A kind princess."),
        C("Zeldris", "Seven Deadly Sins", "🔥", "#E63946", 295,112,92,104,114,16,14, "Demon Flame", "A cold demon prince."),
        C("Estarossa", "Seven Deadly Sins", "😈", "#C1121F", 295,112,90,106,114,16,14, "Demon Blast", "A fierce demon."),
        C("Derieri", "Seven Deadly Sins", "🌪️", "#4361EE", 265,102,84,98,108,14,14, "Wind Slash", "A calm commandment."),
        C("Monspeet", "Seven Deadly Sins", "🧊", "#74C0FC", 270,104,86,98,108,14,14, "Ice Strike", "A cruel ice user."),
        C("Galand", "Seven Deadly Sins", "🪞", "#9D4EDD", 265,100,82,100,108,14,16, "Mirror Strike", "A proud fighter."),
        C("Gilthunder", "Seven Deadly Sins", "⚡", "#FFD60A", 260,100,80,100,106,14,14, "Thunder Slash", "A proud paladin."),
        C("Hendrickson", "Seven Deadly Sins", "🦅", "#8D99AE", 280,108,90,98,106,14,12, "Judgment Strike", "A fanatical leader."),
        C("Mael", "Seven Deadly Sins", "🪽", "#CAF0F8", 285,108,92,102,110,14,14, "Heaven Strike", "A noble archangel."),
        C("Ludociel", "Seven Deadly Sins", "👼", "#FFD166", 290,110,92,104,112,14,14, "Judgment Light", "An archangel."),

        // ---- Cowboy Bebop ----
        C("Julia", "Cowboy Bebop", "🌹", "#E63946", 235,90,70,100,92,16,18, "Quick Shot", "A mysterious, quick-witted woman."),
        C("Mad Pierrot", "Cowboy Bebop", "🤡", "#7B2CBF", 260,100,76,108,90,16,18, "Wild Strike", "A chaotic, unnerving assassin."),

        // ---- Dr. Stone ----
        C("Ryusui", "Dr. Stone", "⛵", "#4CC9F0", 255,96,78,102,100,14,14, "Sail Strike", "A flamboyant captain."),
        C("Gen Asagiri", "Dr. Stone", "🎩", "#9D4EDD", 225,70,66,92,100,10,16, "Mentalist Trick", "A clever mentalist."),
        C("Magma", "Dr. Stone", "🔥", "#F77F00", 270,100,82,92,88,12,10, "Magma Strike", "A bold fighter."),
        C("Ukyo", "Dr. Stone", "🏹", "#52B788", 240,92,74,98,92,22,16, "Archer Shot", "A sharp archer."),
        C("Kinro", "Dr. Stone", "💪", "#E5989B", 275,100,84,92,84,12,10, "Brute Strike", "A bruiser."),
        C("Hyoga", "Dr. Stone", "🧊", "#CAF0F8", 270,102,80,100,92,14,14, "Spear Strike", "A fierce spear user."),
        C("Stanley Snyder", "Dr. Stone", "🔫", "#6C757D", 280,106,86,98,92,18,12, "Sniper Rush", "An elite soldier."),

        // ---- Kill la Kill ----
        C("Gamagori", "Kill la Kill", "🔨", "#E63946", 285,106,92,88,84,12,8, "Bondage Strike", "A disciplined enforcer."),
        C("Inumuta", "Kill la Kill", "📱", "#4361EE", 240,88,74,96,100,12,14, "Data Strike", "A clever analyst."),
        C("Sanageyama", "Kill la Kill", "⚔️", "#52B788", 260,100,80,102,92,16,14, "Bamboo Slash", "A fierce swordsman."),
        C("Jakuzure", "Kill la Kill", "🎻", "#F4ACB7", 240,88,74,96,100,12,14, "Sound Strike", "An elegant fighter."),
        C("Senketsu", "Kill la Kill", "👘", "#C1121F", 255,100,84,100,100,14,12, "Kamui Strike", "A sentient uniform."),

        // ---- Akame ga Kill ----
        C("Bulat", "Akame ga Kill", "🛡️", "#6C757D", 275,104,92,98,92,14,12, "Incursio Strike", "A noble assassin."),
        C("Sheele", "Akame ga Kill", "✂️", "#9D4EDD", 240,96,74,98,92,16,14, "Extase Cut", "A clumsy but deadly assassin."),
        C("Lubbock", "Akame ga Kill", "🧵", "#4CC9F0", 235,88,72,98,94,14,16, "Cross Tail", "A cheeky strings user."),
        C("Wave", "Akame ga Kill", "🌊", "#4361EE", 255,100,80,100,96,14,14, "Grand Chariot Strike", "A determined fighter."),
        C("Kurome", "Akame ga Kill", "🌑", "#212529", 240,100,72,108,92,18,18, "Yatsufusa Slash", "A cold, quick assassin."),
        C("Seryu", "Akame ga Kill", "🐕", "#E5989B", 265,100,82,96,92,14,12, "Koro Strike", "A zealous police officer."),
        C("Najenda", "Akame ga Kill", "🦾", "#E63946", 255,96,80,96,100,14,14, "Cyber Strike", "A veteran leader."),
        C("Chelsea", "Akame ga Kill", "🎭", "#F4ACB7", 235,86,72,100,100,12,18, "Gaea Strike", "A trickster assassin."),

        // ---- Kaiju No. 8 ----
        C("Isao Shinomiya", "Kaiju No. 8", "🛡️", "#6C757D", 270,104,86,100,100,16,14, "Defense Force Strike", "A veteran commander."),
        C("Gen Narumi", "Kaiju No. 8", "🔧", "#F4A261", 255,98,80,98,96,14,14, "Armor Strike", "A tough mentor."),
        C("Haruichi Izumo", "Kaiju No. 8", "🌟", "#4CC9F0", 250,96,78,100,98,14,14, "Blade Rush", "A skilled fighter."),
        C("Kaiju No. 9", "Kaiju No. 8", "🦂", "#6A040F", 320,112,96,98,120,14,12, "Kaiju Roar", "A dangerous kaiju."),
        C("Kaiju No. 10", "Kaiju No. 8", "🕷️", "#9D4EDD", 305,108,92,100,110,14,12, "Kaiju Strike", "A cunning kaiju."),

        // ---- Vinland Saga ----
        C("Floki", "Vinland Saga", "🔨", "#BC6C25", 265,100,82,96,92,14,12, "Axe Slam", "A boisterous raider."),
        C("Snake", "Vinland Saga", "🐍", "#2D6A4F", 240,92,74,100,96,16,16, "Sly Strike", "A sly healer."),
        C("Thorgil", "Vinland Saga", "🪓", "#E63946", 255,100,80,100,92,16,14, "Berserker Rush", "A wild shieldmaiden."),
        C("Ketil", "Vinland Saga", "👑", "#6C757D", 255,90,80,84,88,10,10, "Greedy Command", "A scheming landlord."),
        C("Halfdan", "Vinland Saga", "🗡️", "#8D99AE", 260,98,80,98,94,14,14, "Raider Strike", "A seasoned raider."),

        // ---- Berserk ----
        C("Puck", "Berserk", "🧚", "#80ED99", 205,54,52,100,100,10,24, "Fairy Dust", "A mischievous elf."),
        C("Judeau", "Berserk", "🗡️", "#4361EE", 240,92,74,102,92,18,16, "Knife Throw", "A calm knife thrower."),
        C("Pippin", "Berserk", "🔨", "#BC6C25", 270,100,86,86,80,12,8, "Heavy Strike", "A large soldier."),
        C("Corkus", "Berserk", "🛡️", "#6C757D", 250,92,78,92,84,12,12, "Shield Bash", "A reliable fighter."),
        C("Rickert", "Berserk", "🔧", "#F4A261", 230,80,72,90,84,10,12, "Craft Strike", "A talented smith."),
        C("Schierke", "Berserk", "🔮", "#7209B7", 230,70,72,92,116,10,14, "Elemental Ward", "A skilled young witch."),
        C("Farnese", "Berserk", "✝️", "#E5E5E5", 235,76,70,92,100,10,14, "Holy Strike", "A reformed knight."),
        C("Serpico", "Berserk", "🗡️", "#2B2D42", 250,96,78,106,92,18,18, "Swift Blade", "A fast knight."),

        // ---- Hellsing ----
        C("Rip van Winkle", "Hellsing", "🧵", "#6C757D", 245,92,76,100,96,14,16, "Thread Strike", "A deadly, quiet fighter."),
        C("Zorin Blitz", "Hellsing", "🌑", "#C1121F", 270,104,86,100,102,16,16, "Shadow Strike", "A fierce vampire."),
        C("Jan Valentine", "Hellsing", "🔴", "#E63946", 265,106,80,108,92,16,16, "Rapid Strike", "A fast vampire."),
        C("Luke Valentine", "Hellsing", "🟡", "#FFD166", 255,100,78,104,92,14,16, "Blood Strike", "A cocky vampire."),
        C("Tubalcain Alhambra", "Hellsing", "🃏", "#7209B7", 260,98,80,100,106,14,16, "Card Strike", "A trickster."),

        // ---- Trigun ----
        C("Chapel", "Trigun", "⛪", "#6C757D", 265,102,84,98,96,16,14, "Heavy Gun Strike", "A grim fighter."),
        C("Zazie", "Trigun", "🪁", "#9D4EDD", 245,92,76,100,98,14,16, "Beast Strike", "A strange fighter."),
        C("Rai-Dei", "Trigun", "🗡️", "#E63946", 250,100,78,102,92,16,16, "Blade Rush", "A veteran duelist."),
        C("Livio", "Trigun", "🔫", "#4361EE", 265,102,82,98,96,16,14, "Gun Rush", "A fierce gunman."),
        C("Midvalley", "Trigun", "🦁", "#BC6C25", 280,104,88,92,92,12,10, "Hammer Strike", "A brute with a big gun."),

        // ---- Sailor Moon ----
        C("Chibiusa", "Sailor Moon", "🐰", "#F4ACB7", 230,76,70,94,100,10,14, "Pink Sugar Strike", "A cheerful future princess."),
        C("Sailor Saturn", "Sailor Moon", "🪐", "#7209B7", 270,106,88,92,128,12,10, "Silence Glaive", "A solemn guardian of destruction."),
        C("Sailor Uranus", "Sailor Moon", "💨", "#FFD166", 250,102,80,106,106,16,16, "World Shaking", "A bold, fast guardian."),
        C("Sailor Neptune", "Sailor Moon", "🌊", "#4CC9F0", 245,92,80,100,110,14,14, "Deep Submerge", "A graceful guardian."),
        C("Sailor Pluto", "Sailor Moon", "⏳", "#6D597A", 260,96,86,96,118,12,14, "Dead Scream", "A guardian of time."),
        C("Queen Beryl", "Sailor Moon", "👑", "#C1121F", 270,98,84,94,116,12,14, "Dark Energy", "A cruel queen."),
        C("Sailor Galaxia", "Sailor Moon", "🌌", "#FFD60A", 300,108,92,100,128,14,14, "Galactic Strike", "A cosmic warrior."),
    };
}