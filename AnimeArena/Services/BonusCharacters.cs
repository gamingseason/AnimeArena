using AnimeArena.Models;
using static AnimeArena.Services.CharacterData;

namespace AnimeArena.Services;

public static class BonusCharacters
{
    public static readonly List<Character> List = new()
    {
        // ======== MORE FOR EXISTING SERIES ========

        // Dragon Ball Z
        C("Krillin", "Dragon Ball Z", "🧑‍🦲", "#F4A261", 240,92,80,100,98,14,16, "Destructo Disc", "A loyal, resourceful fighter who punches above his weight."),
        C("Tien", "Dragon Ball Z", "👁️", "#2A9D8F", 250,98,82,98,106,16,14, "Tri-Beam", "A disciplined three-eyed martial artist with a powerful finishing beam."),
        C("Android 17", "Dragon Ball Z", "🛠️", "#118AB2", 265,104,90,106,102,14,14, "Barrier Blast", "A laid-back android with endless energy and strong barrier skills."),
        C("Gotenks", "Dragon Ball Z", "👻", "#9B5DE5", 255,108,80,110,112,16,16, "Ghost Kamikaze Attack", "A cocky fusion who loves showing off his tricks."),

        // Naruto
        C("Obito", "Naruto", "🌀", "#FF6B35", 270,100,86,104,118,16,22, "Kamui", "A tragic Uchiha who phases through attacks and warps space."),
        C("Neji", "Naruto", "🌀", "#CAF0F8", 240,96,80,102,98,18,16, "Eight Trigrams Palms", "A precise Hyuga prodigy who strikes pressure points."),
        C("Might Guy", "Naruto", "🟢", "#2D6A4F", 265,112,84,122,96,18,14, "Eight Gates Release", "A taijutsu master who gives all he has through sheer training."),
        C("Tsunade", "Naruto", "💪", "#FFD166", 265,108,84,94,104,14,10, "Heaven Spear Kick", "A legendary healer with monstrous strength."),

        // One Piece
        C("Shanks", "One Piece", "🏴‍☠️", "#E63946", 290,112,92,102,108,16,14, "Divine Departure", "A calm, charismatic emperor whose presence ends fights."),
        C("Blackbeard", "One Piece", "🕳️", "#212529", 315,110,98,80,114,12,6, "Black Hole", "A greedy pirate whose darkness swallows everything."),
        C("Katakuri", "One Piece", "🍩", "#9D4EDD", 290,108,90,106,104,16,16, "Mochi Thrust", "A disciplined commander with future-sight and sticky strength."),
        C("Smoker", "One Piece", "💨", "#ADB5BD", 265,100,90,92,96,14,10, "White Blow", "A determined marine who turns into smoke and refuses to quit."),

        // My Hero Academia
        C("Twice", "My Hero Academia", "🎭", "#4361EE", 245,94,74,98,102,14,14, "Double Strike", "A chaotic villain who creates copies of anything."),
        C("Tokoyami", "My Hero Academia", "🐦", "#2B2D42", 245,98,80,100,104,14,14, "Dark Shadow Barrage", "A calm hero with a shadow companion that grows in the dark."),
        C("Kirishima", "My Hero Academia", "🪨", "#E63946", 270,100,106,86,84,12,8, "Red Riot Unbreakable", "A cheerful hero with a body that hardens into rock."),
        C("Overhaul", "My Hero Academia", "🦠", "#6C757D", 255,100,80,98,114,14,14, "Disassemble and Reassemble", "A ruthless villain who tears apart and rebuilds."),

        // Demon Slayer
        C("Obanai", "Demon Slayer", "🐍", "#52B788", 245,100,80,106,98,18,16, "Serpent Breathing", "A cautious Hashira with winding, unpredictable swords."),
        C("Gyomei", "Demon Slayer", "🪨", "#6C757D", 315,112,100,80,92,12,6, "Stone Breathing", "The strongest Hashira, using a spiked axe and chain."),
        C("Tengen", "Demon Slayer", "🎆", "#F77F00", 270,106,86,104,106,16,16, "Sound Breathing", "A flashy Hashira with explosive swords."),
        C("Kokushibo", "Demon Slayer", "🌙", "#7209B7", 295,112,92,110,108,20,16, "Moon Breathing", "An upper-rank demon swordsman, ancient and relentless."),

        // Jujutsu Kaisen
        C("Aoi Todo", "Jujutsu Kaisen", "👏", "#9C6644", 295,108,92,102,98,16,14, "Boogie Woogie", "A loud, powerful sorcerer who swaps places mid-fight."),
        C("Suguru Geto", "Jujutsu Kaisen", "🌀", "#264653", 265,100,84,98,116,14,14, "Curse Manipulation", "A calm sorcerer who commands a swarm of curses."),
        C("Choso", "Jujutsu Kaisen", "🩸", "#C1121F", 260,100,84,100,112,14,12, "Piercing Blood", "A calm, protective curse user with high-pressure blood."),
        C("Hakari", "Jujutsu Kaisen", "🎰", "#FFD60A", 290,106,90,98,100,16,10, "Jackpot", "A flamboyant sorcerer who gets stronger when luck is on his side."),

        // Attack on Titan
        C("Porco", "Attack on Titan", "🦍", "#6B705C", 275,102,94,92,92,12,10, "Jaw Titan Bite", "A fast, aggressive warrior with a strong jaw."),
        C("Pieck", "Attack on Titan", "🐢", "#B08968", 255,92,82,98,96,12,14, "Cart Titan Strike", "A calm, patient soldier with great endurance."),
        C("Floch", "Attack on Titan", "🔥", "#BC4749", 240,92,72,96,88,14,12, "Thunder Spear Rush", "A fanatical soldier who fights to the very end."),
        C("Kenny", "Attack on Titan", "🔫", "#3D405B", 245,100,76,108,92,22,18, "Gun Strike", "A cunning veteran with a grin and a gun."),

        // Black Clover
        C("Fuegoleon", "Black Clover", "🦁", "#E63946", 265,104,88,98,112,14,12, "Crimson Lion Blaze", "A noble flame captain who burns bright for his squad."),
        C("Zenon", "Black Clover", "😈", "#3A0CA3", 275,106,88,100,112,16,14, "Devil Union", "A fierce devil-bonded mage who loves a fight."),
        C("Dante", "Black Clover", "👹", "#6A040F", 290,108,90,102,116,16,14, "Spatial Rift", "A strong, vicious mage with fearsome devil power."),

        // Fullmetal Alchemist
        C("Ling Yao", "Fullmetal Alchemist", "🐼", "#FFB703", 250,100,80,106,96,16,16, "Xingese Blade", "A clever prince with a quick blade and big ambitions."),
        C("Envy", "Fullmetal Alchemist", "🐲", "#80ED99", 275,100,84,106,104,14,18, "Shapeshifting Strike", "A spiteful homunculus who shifts shape at will."),
        C("Lust", "Fullmetal Alchemist", "🗡️", "#9D4EDD", 250,102,76,108,96,16,18, "Ultimate Spear", "A calm homunculus whose fingers extend into blades."),

        // JoJo's Bizarre Adventure
        C("Johnny Joestar", "JoJo's Bizarre Adventure", "🏇", "#4361EE", 250,96,78,98,110,14,14, "Tusk Act 4", "A determined rider who grows through each fight."),
        C("Gyro Zeppeli", "JoJo's Bizarre Adventure", "🌀", "#2A9D8F", 255,102,80,102,108,16,14, "Steel Ball Spin", "A steady, spinning technique master."),
        C("Avdol", "JoJo's Bizarre Adventure", "🔥", "#F77F00", 255,100,82,98,106,14,12, "Crossfire Hurricane", "A calm fortune-teller with a flaming stand."),
        C("Kakyoin", "JoJo's Bizarre Adventure", "🍒", "#52B788", 240,94,76,100,108,14,14, "Emerald Splash", "A sharp-witted fighter who strikes from a distance."),
        C("Funny Valentine", "JoJo's Bizarre Adventure", "🇺🇸", "#8D99AE", 270,98,92,96,118,14,16, "Dirty Deeds Done Dirt Cheap", "A cold, determined leader who bends dimensions."),

        // Bleach
        C("Uryu", "Bleach", "🏹", "#4CC9F0", 240,96,74,100,108,18,14, "Sprenger", "A proud Quincy archer with sharp precision."),
        C("Chad", "Bleach", "🦾", "#9C6644", 285,104,98,86,94,12,8, "Brazo Derecha", "A quiet, sturdy fighter who protects friends."),
        C("Gin", "Bleach", "🦊", "#CAF0F8", 245,98,76,112,98,18,20, "Kamishini no Yari", "A sly captain with an extending sword."),
        C("Yhwach", "Bleach", "🕯️", "#E9ECEF", 305,106,94,100,132,16,18, "Almighty", "A feared Quincy king who rewrites outcomes."),

        // Hunter x Hunter
        C("Pitou", "Hunter x Hunter", "🐱", "#F4A261", 260,100,78,112,112,16,20, "Terpsichora", "A powerful, fast chimera ant with healing abilities."),
        C("Uvogin", "Hunter x Hunter", "🦁", "#BC6C25", 295,112,90,92,92,12,8, "Big Bang Impact", "A bruiser who grows stronger as he takes damage."),
        C("Biscuit", "Hunter x Hunter", "🎀", "#F28482", 245,100,84,100,106,14,16, "Mad Tea Party", "A fierce expert teacher with a hidden form."),

        // One Punch Man
        C("Fubuki", "One Punch Man", "🌪️", "#2A9D8F", 245,84,74,100,112,12,16, "Hell Storm", "A proud psychic who runs her own group."),
        C("Puri-Puri Prisoner", "One Punch Man", "🧱", "#E63946", 275,100,90,96,92,14,12, "Prison Bound Strike", "A flamboyant but powerful S-rank hero."),
        C("Flashy Flash", "One Punch Man", "⚡", "#FFD60A", 240,100,74,124,92,22,22, "Flash Slash", "An elite ninja who blurs between spaces."),

        // Fairy Tail
        C("Juvia", "Fairy Tail", "🌧️", "#4895EF", 245,90,76,96,114,12,14, "Water Slicer", "A devoted mage whose body turns into water."),
        C("Makarov", "Fairy Tail", "🧓", "#E9C46A", 270,98,84,94,122,12,10, "Fairy Law", "A kindly guild master with enormous power."),
        C("Zeref", "Fairy Tail", "🖤", "#212529", 295,104,92,100,132,14,14, "Black Magic", "A feared dark mage with unimaginable power."),
        C("Cana", "Fairy Tail", "🃏", "#B5179E", 235,88,72,94,108,14,14, "Card Magic", "A tough card mage who fights with luck and spirit."),

        // Yu Yu Hakusho
        C("Yomi", "Yu Yu Hakusho", "👁️", "#6D597A", 270,102,86,100,108,14,12, "Spirit Waves", "A blind demon king with sharp senses."),
        C("Shishiwakamaru", "Yu Yu Hakusho", "💇", "#F4ACB7", 240,98,72,106,100,16,16, "Spirit Wave Sword", "A proud swordsman with an unusual flair."),
        C("Chu", "Yu Yu Hakusho", "🍺", "#9C6644", 260,100,80,96,94,14,12, "Drunken Fist", "A cheerful brawler who gets better with every drink."),

        // Fate
        C("Medea", "Fate", "🔮", "#7B2CBF", 245,80,76,94,124,12,16, "Rule Breaker", "A cunning sorceress with strong spells."),
        C("Diarmuid", "Fate", "🔴", "#E63946", 260,104,82,112,106,18,18, "Gae Dearg", "A graceful spearman with dual spears."),
        C("Iskandar", "Fate", "🐎", "#FFD60A", 295,108,92,100,110,14,12, "Ionian Hetairoi", "A larger-than-life king who rides to glory."),

        // Rurouni Kenshin
        C("Hiko Seijuro", "Rurouni Kenshin", "🍶", "#6A040F", 290,114,92,106,108,18,14, "Ryusosen", "A reclusive master of Hiten Mitsurugi."),
        C("Enishi", "Rurouni Kenshin", "🐍", "#212529", 255,100,78,108,98,16,16, "Chinese Kung Fu Strike", "A vengeful fighter with sharp skills."),
        C("Misao", "Rurouni Kenshin", "🥷", "#4CC9F0", 225,88,66,112,90,14,20, "Kunai Barrage", "An energetic ninja who loves a challenge."),

        // Soul Eater
        C("Stein", "Soul Eater", "🔬", "#8D99AE", 260,102,82,100,112,16,14, "Soul Menace", "A mad scientist with a lab coat and a lot of skill."),
        C("Medusa", "Soul Eater", "🐍", "#7B2CBF", 255,96,78,98,118,14,16, "Vector Arrow", "A cunning witch with a love of schemes."),
        C("Asura", "Soul Eater", "😡", "#6A040F", 300,110,92,98,126,14,10, "Wrath Explosion", "The Kishin, a being of madness and power."),

        // Tokyo Ghoul
        C("Yomo", "Tokyo Ghoul", "🕶️", "#495057", 270,106,90,100,98,16,14, "Kagune Slash", "A quiet, steadfast ghoul with serious strength."),
        C("Tsukiyama", "Tokyo Ghoul", "🍷", "#9D4EDD", 255,98,80,100,98,14,14, "Gourmet Rush", "A flamboyant ghoul with sharp tastes."),
        C("Suzuya", "Tokyo Ghoul", "🎪", "#F4ACB7", 250,100,76,108,96,18,18, "Jason Slash", "An unpredictable investigator with scary speed."),
        C("Hinami", "Tokyo Ghoul", "🌸", "#FFC8DD", 225,84,68,96,94,12,14, "Ukaku Burst", "A brave young ghoul with ranged power."),

        // Overlord
        C("Sebas", "Overlord", "🎩", "#6C757D", 290,108,96,96,92,14,12, "Dragon Fist", "A calm, honorable butler with deadly martial arts."),
        C("Mare", "Overlord", "🌳", "#80ED99", 255,80,86,88,120,10,10, "Nature Magic", "A shy dark elf with big magic."),
        C("Aura", "Overlord", "🏹", "#F4A261", 245,94,74,104,106,16,16, "Beast Tamer Shot", "A cheerful dark elf and beast tamer."),

        // Fist of the North Star
        C("Shin", "Fist of the North Star", "⭐", "#FFB703", 270,106,88,102,100,16,14, "Nanto Koshu Ken", "A proud Nanto master with a sharp edge."),
        C("Jagi", "Fist of the North Star", "💀", "#6A040F", 275,100,92,90,94,12,10, "Hokuto Brutality", "A cruel, brawny rival of Kenshiro."),

        // Baki
        C("Hanayama", "Baki", "🔥", "#C1121F", 300,112,92,92,86,16,8, "Yakuza Grip", "A tough, no-nonsense fighter who loves a brawl."),
        C("Doppo", "Baki", "🥋", "#8D99AE", 265,106,86,100,90,16,12, "Karate Strike", "A disciplined karate master."),
        C("Oliva", "Baki", "💪", "#E9C46A", 310,112,94,90,86,14,8, "Bodybuilder Slam", "A massive fighter with unmatched muscle."),

        // Record of Ragnarok
        C("Buddha", "Record of Ragnarok", "🧘", "#FFD166", 295,104,98,96,122,14,16, "Serene Counter", "A calm, composed god who fights with insight."),
        C("Jack the Ripper", "Record of Ragnarok", "🔪", "#343A40", 255,102,76,114,102,22,22, "Gentleman's Blade", "A cunning gentleman who fights with trickery."),
        C("Sasaki Kojiro", "Record of Ragnarok", "🗡️", "#4361EE", 250,106,76,114,100,22,18, "Swallow Reversal", "A swordsman whose skill rivals legends."),
        C("Hades", "Record of Ragnarok", "☠️", "#3A0CA3", 300,108,96,92,116,14,10, "Underworld Slam", "A powerful, stoic god of the underworld."),

        // Sword Art Online
        C("Leafa", "Sword Art Online", "🍃", "#80ED99", 240,96,74,112,96,16,18, "Wind Slash", "A cheerful swordswoman who loves flying."),
        C("Yuuki", "Sword Art Online", "💜", "#9D4EDD", 245,104,74,120,96,18,20, "Mother's Rosario", "A fast, brave swordswoman with a legendary combo."),
        C("Alice", "Sword Art Online", "👑", "#FFD166", 265,106,92,98,112,16,12, "Integrity Strike", "A noble knight who stays true to her duty."),

        // Gurren Lagann
        C("Rossiu", "Gurren Lagann", "📚", "#6C757D", 250,94,82,94,108,12,12, "Strategic Command", "A disciplined leader with a sharp mind."),
        C("Lordgenome", "Gurren Lagann", "👑", "#6A040F", 320,114,98,88,112,14,8, "Spiral King's Blow", "A mighty spiral king with a heavy hand."),

        // Chainsaw Man
        C("Quanxi", "Chainsaw Man", "🏹", "#9D4EDD", 255,102,80,108,100,18,18, "Crossbow Barrage", "A deadly first devil hunter with a ruthless streak."),
        C("Himeno", "Chainsaw Man", "👻", "#F4ACB7", 240,92,74,100,104,14,16, "Ghost Devil Strike", "A relaxed veteran with a bold ghost partner."),
        C("Beam", "Chainsaw Man", "🦈", "#4CC9F0", 265,98,80,96,96,12,10, "Shark Bite", "A friendly shark devil with sharp teeth."),

        // ======== NEW SERIES ========

        // Seven Deadly Sins
        C("Meliodas", "Seven Deadly Sins", "🐉", "#E63946", 285,110,86,108,114,16,16, "Full Counter", "A cheerful captain who turns every blow back on the attacker."),
        C("Ban", "Seven Deadly Sins", "🐺", "#9C6644", 295,106,90,98,98,14,12, "Snatch", "A boisterous immortal fighter who steals abilities."),
        C("King", "Seven Deadly Sins", "🪄", "#FFD166", 255,92,80,100,122,12,16, "Guardian: Spirit Spear", "A gentle fairy king with ancient power."),
        C("Diane", "Seven Deadly Sins", "🪨", "#52B788", 285,106,88,88,102,12,8, "Giant's Hammer", "A giant with a big heart and a bigger hammer."),
        C("Escanor", "Seven Deadly Sins", "☀️", "#FFB703", 330,126,98,96,130,14,8, "Cruel Sun", "A mild man by night who becomes unstoppable at noon."),
        C("Gowther", "Seven Deadly Sins", "🎭", "#F4ACB7", 260,94,80,100,112,14,16, "Mind Control", "A peculiar doll who controls minds and illusions."),

        // Cowboy Bebop
        C("Spike", "Cowboy Bebop", "🚀", "#4361EE", 255,100,78,112,90,18,20, "Jeet Kune Do", "A laid-back bounty hunter with fast hands."),
        C("Faye", "Cowboy Bebop", "🎲", "#FFD166", 230,88,70,100,90,16,18, "Quick Draw", "A quick-witted gambler with a sharp aim."),
        C("Jet", "Cowboy Bebop", "🛠️", "#6C757D", 270,98,86,86,86,12,8, "Bonsai Brawl", "A steady ex-cop with strong fists and a love for cooking."),
        C("Vicious", "Cowboy Bebop", "🗡️", "#E5E5E5", 255,106,80,108,92,20,16, "Katana Slash", "A cold, ruthless swordsman."),
        C("Ed", "Cowboy Bebop", "💻", "#80ED99", 215,70,60,110,80,10,26, "Hacker Strike", "A quirky genius hacker who dodges everything."),

        // Dr. Stone
        C("Senku", "Dr. Stone", "🧪", "#80ED99", 235,76,70,92,130,10,12, "Science Blast", "A genius scientist who wins by making things."),
        C("Tsukasa", "Dr. Stone", "🦁", "#E63946", 285,112,88,106,92,16,16, "Lion's Strike", "A fierce martial artist and the strongest primate in the Stone World."),
        C("Kohaku", "Dr. Stone", "🏹", "#F4A261", 250,98,76,110,92,16,18, "Warrior Rush", "A capable village warrior with a big heart."),
        C("Chrome", "Dr. Stone", "💎", "#4CC9F0", 240,84,72,98,104,12,14, "Crystal Craft", "A curious inventor with a love for discovery."),
        C("Taiju", "Dr. Stone", "💪", "#FFB703", 280,100,86,84,80,12,6, "Muscle Rush", "A big-hearted, strong young man."),

        // Kill la Kill
        C("Ryuko", "Kill la Kill", "✂️", "#E63946", 255,108,78,108,100,18,16, "Scissor Blade Slash", "A fiery fighter with a giant scissor blade."),
        C("Satsuki", "Kill la Kill", "👑", "#6A040F", 265,108,88,104,106,18,14, "Bakuzan Strike", "A proud student council president and a master swordswoman."),
        C("Nui", "Kill la Kill", "🎀", "#F4ACB7", 250,100,76,108,100,18,20, "Needle Barrage", "A cheerful, dangerous fighter with sharp needles."),
        C("Ragyo", "Kill la Kill", "🕸️", "#7209B7", 290,106,92,100,116,14,14, "Life Fiber Overload", "A cold, commanding villain who lives for control."),
        C("Mako", "Kill la Kill", "🍤", "#FFD166", 245,70,70,90,70,10,14, "Croquette Chaos", "A cheerful friend whose luck seems unlimited."),

        // Akame ga Kill
        C("Akame", "Akame ga Kill", "🗡️", "#D00000", 240,106,74,118,92,24,20, "Murasame", "A swift assassin with a poisoned sword."),
        C("Tatsumi", "Akame ga Kill", "🛡️", "#2A9D8F", 255,98,86,100,98,14,14, "Incursio Charge", "A determined fighter with a powerful armor."),
        C("Esdeath", "Akame ga Kill", "❄️", "#74C0FC", 285,110,88,106,126,16,14, "Mahapadma", "A powerful general who commands ice."),
        C("Leone", "Akame ga Kill", "🦁", "#FFB703", 260,102,80,110,94,16,18, "Lionelle", "A confident brawler with lion-like instincts."),
        C("Mine", "Akame ga Kill", "🎯", "#F77F00", 230,96,68,96,110,22,14, "Pumpkin Blast", "A fierce sniper who hits hard from afar."),

        // Dandadan
        C("Momo Ayase", "Dandadan", "🔮", "#F28482", 245,90,74,100,112,14,16, "Psychic Burst", "A sharp-tongued girl with strong psychic powers."),
        C("Okarun", "Dandadan", "👻", "#4CC9F0", 250,100,76,108,100,16,16, "Turbo Form", "A shy, determined boy who gets a boost from a curse."),
        C("Turbo Granny", "Dandadan", "🧓", "#6D597A", 265,100,80,118,104,16,18, "Turbo Rush", "A fast, fierce yokai with a mean streak."),
        C("Aira", "Dandadan", "🎀", "#E5989B", 240,86,72,96,104,12,14, "Aura Control", "A bold schemer with a talent for trouble."),
        C("Serpo", "Dandadan", "🛸", "#80ED99", 270,100,84,96,108,14,12, "Alien Strike", "A bizarre fighter with a lot of weird tricks."),

        // Kaiju No. 8
        C("Kafka Hibino", "Kaiju No. 8", "🦖", "#6C757D", 295,112,92,98,108,14,10, "Kaiju Fist", "A late-blooming hero who can transform into a kaiju."),
        C("Mina Ashiro", "Kaiju No. 8", "⚔️", "#E63946", 255,106,82,104,100,18,14, "Blade Bloom", "A top-tier captain with elite sword skill."),
        C("Reno Ichikawa", "Kaiju No. 8", "🔫", "#4361EE", 245,98,76,104,100,14,14, "Armor Burst", "A determined fighter with an armored suit."),
        C("Soshiro Hoshina", "Kaiju No. 8", "💥", "#FFB703", 270,106,86,106,106,16,14, "Lightning Strike", "A confident vice-captain."),
        C("Kikoru Shinomiya", "Kaiju No. 8", "🎯", "#9D4EDD", 245,100,76,104,106,16,14, "Pulse Blade", "A gifted young fighter with fast reflexes."),

        // Vinland Saga
        C("Thorfinn", "Vinland Saga", "⚔️", "#8D99AE", 265,106,82,110,92,18,18, "Dual Dagger Flurry", "A once-furious warrior who wants peace."),
        C("Askeladd", "Vinland Saga", "🐺", "#6C757D", 260,104,82,102,96,18,16, "Cunning Strike", "A shrewd mercenary leader."),
        C("Thorkell", "Vinland Saga", "🪓", "#BC6C25", 320,114,92,92,84,14,6, "Giant's Axe", "A giant warrior who loves a good fight."),
        C("Canute", "Vinland Saga", "👑", "#FFD166", 245,88,76,90,104,12,12, "Royal Command", "A prince turned king with sharp political instincts."),
        C("Einar", "Vinland Saga", "🌾", "#52B788", 275,98,90,84,84,12,8, "Farmer's Fury", "A resilient former farmer with a stubborn heart."),

        // Berserk
        C("Guts", "Berserk", "⚔️", "#212529", 305,122,92,96,92,16,10, "Dragon Slayer Swing", "A relentless swordsman wielding an enormous blade."),
        C("Griffith", "Berserk", "🦅", "#F8F9FA", 270,102,86,104,122,14,16, "Femto's Command", "A charismatic leader with immense ambition."),
        C("Casca", "Berserk", "🗡️", "#C1121F", 250,100,78,106,92,16,16, "Falcon Slash", "A fearless swordswoman and captain."),
        C("Zodd", "Berserk", "🦁", "#6A040F", 315,116,100,96,98,14,10, "Apostle Charge", "A mighty apostle who craves strong opponents."),
        C("Skull Knight", "Berserk", "💀", "#ADB5BD", 285,108,96,100,112,16,14, "Mystic Slash", "A mysterious armored knight with ancient power."),

        // Hellsing
        C("Alucard", "Hellsing", "🧛", "#C1121F", 320,114,90,108,126,16,16, "Casull Barrage", "A near-unstoppable vampire with enormous power."),
        C("Seras Victoria", "Hellsing", "🔫", "#E63946", 270,104,82,106,102,16,14, "Harkonnen Shot", "A young vampire with a huge cannon."),
        C("Alexander Anderson", "Hellsing", "⛪", "#E9C46A", 280,106,92,102,98,18,14, "Bayonet Barrage", "A relentless priest with holy blades."),
        C("Integra", "Hellsing", "💼", "#4361EE", 235,86,76,88,96,12,10, "Commander's Order", "A stoic leader who commands the Hellsing house."),
        C("Walter", "Hellsing", "🧵", "#6C757D", 245,92,80,106,106,16,18, "Wire Dance", "A sly butler with deadly wires."),

        // Trigun
        C("Vash", "Trigun", "🔫", "#E63946", 270,100,80,110,106,20,22, "Angel Arm", "A cheerful gunslinger who prefers peace but never misses."),
        C("Wolfwood", "Trigun", "✝️", "#212529", 275,106,88,96,96,16,12, "Punisher Blast", "A laid-back priest with a heavy cross."),
        C("Legato", "Trigun", "👁️", "#6D597A", 255,92,76,98,112,14,14, "Mind Control Strike", "A cold, unnerving mind controller."),
        C("Knives", "Trigun", "🌑", "#4361EE", 290,100,86,100,122,14,14, "Plant Strike", "A cold, hostile plant with enormous power."),
        C("Meryl", "Trigun", "📋", "#FFB703", 240,86,76,90,88,12,12, "Derringer Shot", "A determined insurance agent with tenacity."),

        // Sailor Moon
        C("Sailor Moon", "Sailor Moon", "🌙", "#F4ACB7", 265,92,84,98,126,12,14, "Moon Healing Escalation", "A cheerful hero who protects love and justice."),
        C("Sailor Mars", "Sailor Moon", "🔥", "#E63946", 245,94,78,100,112,14,14, "Fire Soul", "A fierce fighter with a sharp temper and flaming power."),
        C("Sailor Jupiter", "Sailor Moon", "⚡", "#52B788", 265,104,86,92,100,14,10, "Supreme Thunder", "A strong, kind hero with a thunderous attack."),
        C("Sailor Mercury", "Sailor Moon", "💧", "#4CC9F0", 240,82,80,96,108,12,14, "Shine Aqua Illusion", "A calm, clever hero who fights with water and wits."),
        C("Sailor Venus", "Sailor Moon", "💛", "#FFD166", 250,96,78,106,102,14,14, "Crescent Beam", "A confident leader with a quick chain attack."),
        C("Tuxedo Mask", "Sailor Moon", "🌹", "#212529", 245,92,80,100,92,18,16, "Rose Toss", "A mysterious hero with a rose and a cane."),
    };
}