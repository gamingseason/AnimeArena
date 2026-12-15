using AnimeArena.Models;
using static AnimeArena.Services.CharacterData;

namespace AnimeArena.Services;

// Brand-new series.
public static class MegaSeries
{
    public static readonly List<Character> List = new()
    {
        // ---- Boruto ----
        C("Boruto", "Boruto", "🌀", "#FF8500", 265,100,80,102,112,14,14, "Rasengan Strike", "Naruto's son with growing power."),
        C("Kawaki", "Boruto", "🦾", "#6C757D", 285,108,88,104,106,16,14, "Karma Strike", "A hardened fighter with a loyal heart."),
        C("Sarada", "Boruto", "👓", "#E63946", 250,98,78,100,106,16,16, "Chidori Strike", "A determined young Uchiha."),
        C("Mitsuki", "Boruto", "🐍", "#9D4EDD", 255,98,80,102,106,14,16, "Snake Sage Strike", "A calm, curious fighter."),
        C("Isshiki", "Boruto", "🌌", "#F8F9FA", 320,110,96,100,130,14,18, "Sukunahikona", "An otherworldly Otsutsuki."),
        C("Jigen", "Boruto", "🌑", "#212529", 310,112,98,100,124,16,14, "Karma Overdrive", "An imposing Otsutsuki."),
        C("Code", "Boruto", "🟣", "#7209B7", 285,104,90,98,110,14,14, "Shadow Strike", "A dangerous fighter."),
        C("Eida", "Boruto", "🔮", "#4CC9F0", 255,88,80,96,116,12,14, "Truth Strike", "A mysterious fighter."),
        C("Delta", "Boruto", "🛡️", "#E63946", 270,104,86,100,104,14,14, "Delta Strike", "A fierce operative."),
        C("Shikadai", "Boruto", "🌑", "#495057", 245,90,76,94,104,12,14, "Shadow Bind", "A lazy strategist."),

        // ---- Pokémon ----
        C("Ash Ketchum", "Pokémon", "🧢", "#E63946", 255,92,76,98,100,14,14, "Pikachu's Volt Tackle", "A hopeful trainer who never quits."),
        C("Red", "Pokémon", "🎮", "#C1121F", 290,100,90,100,118,14,14, "Champion's Strike", "A silent champion of Mt. Silver."),
        C("Blue", "Pokémon", "🏆", "#4361EE", 275,98,86,100,112,14,14, "Rival's Strike", "A rival who keeps pace."),
        C("Cynthia", "Pokémon", "👑", "#212529", 285,100,88,102,120,14,14, "Garchomp Strike", "A calm champion."),
        C("Lance", "Pokémon", "🐉", "#E63946", 280,100,88,100,116,14,14, "Dragonite Strike", "A dragon master."),
        C("Leon", "Pokémon", "🔥", "#FFB703", 285,102,88,102,116,14,14, "Charizard Strike", "A flashy champion."),
        C("Giovanni", "Pokémon", "🌍", "#6A040F", 275,98,90,92,110,14,12, "Rock Strike", "A ruthless boss."),
        C("Steven Stone", "Pokémon", "💎", "#74C0FC", 280,98,92,94,114,14,12, "Metagross Strike", "A calm gem collector."),

        // ---- Black Lagoon ----
        C("Revy", "Black Lagoon", "🔫", "#E63946", 250,104,72,108,94,20,20, "Dual Pistols", "A hot-tempered gunslinger."),
        C("Rock", "Black Lagoon", "💼", "#4361EE", 235,76,70,90,92,12,16, "Cool Head", "A calm negotiator."),
        C("Balalaika", "Black Lagoon", "🧊", "#ADB5BD", 255,92,78,92,100,14,14, "Commander's Order", "A cold-blooded leader."),
        C("Dutch", "Black Lagoon", "⚓", "#6C757D", 275,98,84,88,92,14,12, "Captain's Aim", "A steady captain."),
        C("Roberta", "Black Lagoon", "🧹", "#F4ACB7", 295,114,92,102,92,16,12, "Maid Strike", "A deadly maid."),
        C("Shenhua", "Black Lagoon", "🗡️", "#9D4EDD", 245,100,72,106,88,20,20, "Twin Blades", "A silent assassin."),

        // ---- Samurai Champloo ----
        C("Mugen", "Samurai Champloo", "🥾", "#E63946", 265,104,76,104,86,18,18, "Breakdance Blades", "A wild, free fighter."),
        C("Jin", "Samurai Champloo", "🗡️", "#4361EE", 255,104,80,100,92,18,14, "Disciplined Slash", "A calm, skilled ronin."),
        C("Fuu", "Samurai Champloo", "🍵", "#F4A261", 215,64,60,90,76,10,16, "Teahouse Trick", "A cheerful traveler."),

        // ---- Code Geass ----
        C("Lelouch", "Code Geass", "👑", "#7209B7", 245,76,72,88,134,10,14, "Geass Command", "A brilliant, cunning leader."),
        C("Suzaku", "Code Geass", "🛡️", "#2A9D8F", 265,104,84,106,96,16,16, "Lancelot Strike", "A fast, loyal knight."),
        C("Kallen", "Code Geass", "🔴", "#E63946", 255,100,78,104,96,16,16, "Guren Strike", "A fierce pilot."),
        C("C.C.", "Code Geass", "🍕", "#7B2CBF", 285,86,86,90,110,10,12, "Immortal Strike", "An immortal witch."),
        C("Schneizel", "Code Geass", "♟️", "#E9ECEF", 260,82,80,90,128,10,14, "Chess Master", "A clever prince."),
        C("Charles zi Britannia", "Code Geass", "👁️", "#6A040F", 295,98,88,92,128,12,12, "Emperor's Will", "A towering emperor."),

        // ---- Neon Genesis Evangelion ----
        C("Shinji Ikari", "Neon Genesis Evangelion", "🤖", "#7209B7", 270,98,82,98,112,12,12, "Unit-01 Strike", "A reluctant pilot."),
        C("Rei Ayanami", "Neon Genesis Evangelion", "💙", "#74C0FC", 255,96,80,98,114,12,14, "Unit-00 Strike", "A quiet pilot."),
        C("Asuka", "Neon Genesis Evangelion", "🔥", "#E63946", 255,102,78,104,100,16,16, "Unit-02 Strike", "A fierce, proud pilot."),
        C("Kaworu", "Neon Genesis Evangelion", "🌙", "#CAF0F8", 275,98,90,100,122,12,16, "AT Field Strike", "A calm, mysterious pilot."),
        C("Misato", "Neon Genesis Evangelion", "🚗", "#8D99AE", 245,86,76,96,92,14,14, "Commander Shot", "A bold commander."),
        C("Gendo Ikari", "Neon Genesis Evangelion", "🕶️", "#212529", 255,84,82,86,114,12,14, "Cold Plan", "A cold, scheming commander."),

        // ---- Slayers ----
        C("Lina Inverse", "Slayers", "🔥", "#E63946", 245,76,72,96,128,14,14, "Dragon Slave", "A fiery sorceress."),
        C("Gourry", "Slayers", "⚔️", "#FFD166", 265,104,84,98,84,14,14, "Sword of Light", "A swordsman with a huge sword."),
        C("Zelgadis", "Slayers", "🪨", "#6C757D", 255,98,92,94,106,12,12, "Astral Vine", "A stoic swordsman."),
        C("Amelia", "Slayers", "⚖️", "#F4ACB7", 240,88,74,96,106,12,14, "Justice Strike", "A passionate young fighter."),
        C("Xellos", "Slayers", "🌑", "#7209B7", 285,94,88,98,126,12,20, "Astral Strike", "A mysterious priest."),
        C("Naga", "Slayers", "👑", "#9D4EDD", 245,84,72,92,110,10,14, "Laughing Spell", "A loud sorceress."),

        // ---- Magi ----
        C("Aladdin", "Magi", "🪄", "#4CC9F0", 255,84,78,98,122,12,14, "Magoi Strike", "A young magi with huge power."),
        C("Alibaba", "Magi", "⚔️", "#FFD166", 255,100,80,100,98,14,14, "Amon Strike", "A brave swordsman."),
        C("Morgiana", "Magi", "🦵", "#E63946", 245,100,76,112,86,18,20, "Kick Strike", "A fast, strong fighter."),
        C("Judar", "Magi", "🔮", "#7209B7", 275,98,84,100,122,14,14, "Black Rukh Strike", "A dark magi."),
        C("Sinbad", "Magi", "🌊", "#FFB703", 285,108,88,104,112,14,14, "Seven Seas Strike", "A charismatic king."),
        C("Hakuryuu", "Magi", "🐉", "#C1121F", 265,102,84,100,104,14,14, "Dragon Strike", "A determined prince."),
        C("Kouen", "Magi", "🔥", "#E63946", 285,108,90,100,110,14,12, "Flame Strike", "A proud emperor."),

        // ---- Blue Exorcist ----
        C("Rin Okumura", "Blue Exorcist", "🔥", "#4361EE", 275,104,82,100,110,14,14, "Blue Flame Strike", "A hot-headed son of Satan."),
        C("Yukio Okumura", "Blue Exorcist", "🔫", "#6C757D", 245,90,76,100,100,18,16, "Holy Bullet", "A calm exorcist."),
        C("Mephisto", "Blue Exorcist", "🎩", "#E63946", 285,96,88,96,126,12,16, "Demon King Trick", "A trickster demon."),
        C("Shura", "Blue Exorcist", "🗡️", "#F77F00", 255,98,78,104,94,16,16, "Blade Strike", "A free-spirited exorcist."),
        C("Shiemi", "Blue Exorcist", "🌿", "#80ED99", 225,70,66,92,96,10,14, "Green Man Strike", "A gentle plant user."),
        C("Amaimon", "Blue Exorcist", "🌍", "#6D597A", 295,106,90,100,102,14,12, "Earth King Strike", "A playful earth king."),
        C("Lucifer", "Blue Exorcist", "👼", "#FFD60A", 310,108,96,100,130,14,14, "Light Strike", "An imposing archdemon."),

        // ---- Noragami ----
        C("Yato", "Noragami", "🧣", "#4361EE", 255,102,78,106,102,16,18, "Sekki Strike", "A stray god who wants worshippers."),
        C("Yukine", "Noragami", "🗡️", "#E5E5E5", 240,92,74,98,96,14,14, "Sacred Blade", "A growing regalia."),
        C("Bishamon", "Noragami", "🛡️", "#C1121F", 275,104,88,100,110,14,14, "War Goddess Strike", "A fierce war goddess."),
        C("Kazuma", "Noragami", "🦊", "#F4A261", 255,98,80,100,96,14,14, "Regalia Strike", "A loyal regalia."),
        C("Nora", "Noragami", "👻", "#6C757D", 250,96,76,102,98,14,16, "Shadow Strike", "A shadowy regalia."),

        // ---- Bungo Stray Dogs ----
        C("Atsushi Nakajima", "Bungo Stray Dogs", "🐯", "#F4A261", 265,102,80,106,96,14,14, "Beast Beneath the Moonlight", "A young tiger-form fighter."),
        C("Osamu Dazai", "Bungo Stray Dogs", "🩹", "#8D99AE", 255,86,78,96,114,12,18, "No Longer Human", "A wily detective who cancels abilities."),
        C("Chuuya Nakahara", "Bungo Stray Dogs", "🎩", "#C1121F", 275,106,84,106,112,16,16, "Corruption", "A gravity-controlling mafia member."),
        C("Ryunosuke Akutagawa", "Bungo Stray Dogs", "⚫", "#212529", 260,102,80,102,104,16,16, "Rashomon", "A ruthless mafia enforcer."),
        C("Doppo Kunikida", "Bungo Stray Dogs", "📓", "#3A86FF", 245,92,78,94,100,12,14, "Ideal Notebook", "A strict agent."),
        C("Ranpo Edogawa", "Bungo Stray Dogs", "🔍", "#FFD166", 235,72,70,90,116,10,16, "Super Deduction", "A genius detective."),
        C("Yukichi Fukuzawa", "Bungo Stray Dogs", "🗡️", "#6C757D", 275,104,88,98,102,16,14, "Sword Strike", "A stoic leader."),
        C("Fyodor Dostoevsky", "Bungo Stray Dogs", "❄️", "#E9ECEF", 255,80,76,90,124,10,16, "Mastermind", "A scheming mastermind."),
        C("Ogai Mori", "Bungo Stray Dogs", "🩺", "#C1121F", 265,86,82,92,118,12,14, "Strategic Strike", "A cunning mafia boss."),
        C("Kyouka Izumi", "Bungo Stray Dogs", "🌙", "#F4ACB7", 245,98,74,106,96,18,18, "Demon Snow", "A quiet assassin."),

        // ---- Gintama ----
        C("Gintoki Sakata", "Gintama", "🍓", "#CAF0F8", 280,108,82,102,98,16,14, "Wooden Sword Slash", "A lazy samurai with real skill."),
        C("Kagura", "Gintama", "🥢", "#E63946", 285,104,86,100,92,14,14, "Umbrella Smash", "A strong alien girl."),
        C("Sougo Okita", "Gintama", "🗡️", "#4361EE", 255,102,78,106,92,18,16, "Quick Slash", "A sadistic swordsman."),
        C("Toshiro Hijikata", "Gintama", "🚬", "#212529", 260,102,80,100,92,16,14, "Mayo Strike", "A strict vice-commander."),
        C("Shinsuke Takasugi", "Gintama", "🪭", "#7209B7", 260,102,80,104,98,16,16, "One-Eyed Strike", "A dangerous rebel."),
        C("Kotaro Katsura", "Gintama", "🦆", "#52B788", 250,96,78,100,90,14,14, "Elizabeth Strike", "An eccentric terrorist."),
        C("Isao Kondo", "Gintama", "🦍", "#BC6C25", 295,106,92,86,80,12,8, "Gorilla Strike", "A big-hearted leader."),
        C("Umibozu", "Gintama", "🕶️", "#6C757D", 300,112,96,92,90,14,10, "Amanto Strike", "A towering ex-warrior."),

        // ---- Re:Zero ----
        C("Subaru", "Re:Zero", "🔁", "#4361EE", 240,76,72,88,92,10,14, "Return by Death", "A stubborn hero who rewinds time."),
        C("Emilia", "Re:Zero", "❄️", "#CAF0F8", 255,84,80,94,122,12,14, "Ice Dragon Strike", "A half-elf with ice magic."),
        C("Rem", "Re:Zero", "🔨", "#4CC9F0", 265,106,82,102,100,16,14, "Morning Star Strike", "A fierce, devoted maid."),
        C("Ram", "Re:Zero", "🌸", "#F4ACB7", 235,80,74,92,110,12,14, "Wind Strike", "A proud maid."),
        C("Reinhard", "Re:Zero", "🗡️", "#E63946", 330,118,100,102,120,16,14, "Sword Saint Strike", "The Sword Saint."),
        C("Beatrice", "Re:Zero", "📚", "#FFB703", 245,76,72,90,124,10,14, "Minya Strike", "A quiet librarian."),
        C("Roswaal", "Re:Zero", "🃏", "#7209B7", 270,84,80,92,122,10,14, "Mana Strike", "A mysterious magician."),
        C("Garfiel", "Re:Zero", "🐯", "#F77F00", 285,106,92,100,92,14,14, "Tiger Strike", "A fierce young knight."),
        C("Wilhelm", "Re:Zero", "🗡️", "#6C757D", 280,108,84,102,96,18,14, "Old Sword Strike", "A devoted veteran."),

        // ---- Konosuba ----
        C("Kazuma Satou", "Konosuba", "🥷", "#4361EE", 235,76,70,94,86,14,18, "Steal Strike", "A cunning adventurer."),
        C("Aqua", "Konosuba", "💧", "#4CC9F0", 255,70,76,88,112,10,12, "Water Strike", "A loud goddess."),
        C("Megumin", "Konosuba", "💥", "#6D597A", 225,60,62,86,148,10,12, "Explosion", "A one-spell wonder."),
        C("Darkness", "Konosuba", "🛡️", "#F4ACB7", 290,76,106,74,70,6,6, "Crusader Strike", "A tanky crusader."),
        C("Wiz", "Konosuba", "🧙", "#9D4EDD", 240,70,70,90,110,10,12, "Lich Strike", "A kind lich."),
        C("Yunyun", "Konosuba", "⚡", "#4361EE", 230,70,68,92,110,10,12, "Lightning Strike", "A shy mage."),
        C("Vanir", "Konosuba", "😈", "#212529", 275,88,80,94,114,10,16, "Demon Strike", "A cheerful demon."),

        // ---- That Time I Got Reincarnated as a Slime ----
        C("Rimuru", "That Time I Got Reincarnated as a Slime", "💧", "#4CC9F0", 330,112,100,106,128,14,18, "Gluttony Strike", "A kind slime who became a demon lord."),
        C("Benimaru", "That Time I Got Reincarnated as a Slime", "🔥", "#E63946", 285,108,88,104,112,14,14, "Hell Flare", "A loyal samurai."),
        C("Shion", "That Time I Got Reincarnated as a Slime", "⚔️", "#7209B7", 295,114,92,96,88,14,12, "Heavy Strike", "A strong, loyal secretary."),
        C("Diablo", "That Time I Got Reincarnated as a Slime", "😈", "#212529", 310,110,94,104,124,16,16, "Demon Strike", "A devoted demon."),
        C("Veldora", "That Time I Got Reincarnated as a Slime", "🐉", "#4361EE", 335,116,98,100,128,14,10, "Storm Dragon Strike", "A mighty storm dragon."),
        C("Milim", "That Time I Got Reincarnated as a Slime", "💗", "#F4ACB7", 335,120,98,106,126,14,12, "Dragon Nuke", "A childlike demon lord."),
        C("Guy Crimson", "That Time I Got Reincarnated as a Slime", "👑", "#C1121F", 330,116,98,102,124,14,12, "Crimson Strike", "A powerful demon lord."),
        C("Souei", "That Time I Got Reincarnated as a Slime", "🌑", "#495057", 260,100,76,112,100,20,22, "Shadow Strike", "A silent ninja."),
        C("Gobta", "That Time I Got Reincarnated as a Slime", "🛡️", "#80ED99", 235,76,76,92,78,10,14, "Lucky Strike", "A cheerful goblin."),
        C("Hakurou", "That Time I Got Reincarnated as a Slime", "🗡️", "#6C757D", 265,104,80,106,92,18,16, "Old Master Strike", "A seasoned swordsman."),

        // ---- Mushoku Tensei ----
        C("Rudeus", "Mushoku Tensei", "🪄", "#4361EE", 260,84,76,94,122,12,14, "Mage Strike", "A powerful mage."),
        C("Roxy", "Mushoku Tensei", "💧", "#4CC9F0", 245,76,72,92,118,10,14, "Water Strike", "A gentle water mage."),
        C("Eris", "Mushoku Tensei", "🔥", "#E63946", 265,106,78,104,86,16,16, "Sword Strike", "A fierce swordswoman."),
        C("Ghislaine", "Mushoku Tensei", "🐺", "#F4A261", 275,110,84,108,84,18,16, "Sword King Strike", "A strong beastkin."),
        C("Orsted", "Mushoku Tensei", "🐉", "#212529", 335,118,100,104,126,14,14, "Dragon God Strike", "An overwhelming dragon god."),
        C("Ruijerd", "Mushoku Tensei", "🛡️", "#80ED99", 285,106,92,100,94,14,14, "Spear Strike", "A fearsome warrior."),
        C("Paul Greyrat", "Mushoku Tensei", "🍺", "#BC6C25", 255,98,80,98,86,14,14, "Sword Strike", "A tough father."),

        // ---- Cyberpunk: Edgerunners ----
        C("David Martinez", "Cyberpunk: Edgerunners", "⚡", "#FFD60A", 270,104,82,112,100,16,16, "Sandevistan Strike", "A street kid turned legend."),
        C("Lucyna Kushinada", "Cyberpunk: Edgerunners", "🌙", "#CAF0F8", 235,80,70,100,110,12,18, "Netrunner Strike", "A top netrunner."),
        C("Maine", "Cyberpunk: Edgerunners", "🦾", "#6C757D", 295,110,92,88,84,12,8, "Cyberpsycho Strike", "A strong crew leader."),
        C("Rebecca", "Cyberpunk: Edgerunners", "🔫", "#E63946", 250,100,72,106,86,18,18, "Shotgun Strike", "A tiny but fierce gunner."),
        C("Adam Smasher", "Cyberpunk: Edgerunners", "🤖", "#C1121F", 330,116,100,96,104,16,8, "Heavy Weapon Strike", "A massive cyborg."),
        C("Kiwi", "Cyberpunk: Edgerunners", "🥝", "#80ED99", 245,90,72,100,94,14,16, "Quick Strike", "A swift edgerunner."),

        // ---- Castlevania ----
        C("Trevor Belmont", "Castlevania", "⛓️", "#BC6C25", 280,106,86,98,92,16,12, "Vampire Killer Whip", "A hard-drinking monster hunter."),
        C("Sypha Belnades", "Castlevania", "❄️", "#4CC9F0", 245,80,74,92,118,12,14, "Ice Spell", "A skilled speaker."),
        C("Adrian Tepes", "Castlevania", "🦇", "#212529", 295,108,90,108,116,16,16, "Dhampir Strike", "A half-vampire with great power."),
        C("Dracula", "Castlevania", "🧛", "#6A040F", 325,112,98,98,130,14,14, "Blood Strike", "The lord of vampires."),
        C("Isaac", "Castlevania", "👹", "#9D4EDD", 270,100,86,96,106,14,14, "Forgemaster Strike", "A devoted forgemaster."),
        C("Hector", "Castlevania", "🔥", "#E63946", 270,98,84,96,112,14,14, "Devil Strike", "A skilled forgemaster."),
        C("Carmilla", "Castlevania", "🩸", "#C1121F", 275,100,84,100,116,14,14, "Blood Strike", "A cold vampire."),

        // ---- Arcane ----
        C("Jinx", "Arcane", "💥", "#4CC9F0", 245,98,70,108,104,18,20, "Zap Strike", "A chaotic inventor."),
        C("Vi", "Arcane", "👊", "#F72585", 285,108,88,98,86,14,12, "Gauntlet Strike", "A tough brawler."),
        C("Caitlyn", "Arcane", "🔫", "#4361EE", 245,96,76,98,96,22,14, "Rifle Strike", "A sharp enforcer."),
        C("Jayce", "Arcane", "🔨", "#FFD166", 265,100,84,98,104,14,12, "Hextech Strike", "A talented inventor."),
        C("Viktor", "Arcane", "🦾", "#6C757D", 255,86,80,92,120,10,14, "Machine Strike", "A visionary scientist."),
        C("Silco", "Arcane", "🕶️", "#212529", 265,92,82,90,104,12,14, "Crime Lord Strike", "A calculating crime boss."),
        C("Ekko", "Arcane", "⏱️", "#2A9D8F", 245,94,72,108,106,14,18, "Time Strike", "A quick-witted inventor."),
        C("Mel", "Arcane", "🌟", "#FFB703", 240,78,76,92,110,10,14, "Council Strike", "A graceful strategist."),

        // ---- Avatar: The Last Airbender ----
        C("Aang", "Avatar: The Last Airbender", "🌬️", "#FFB703", 265,92,80,114,126,12,22, "Avatar State", "A cheerful airbender and Avatar."),
        C("Katara", "Avatar: The Last Airbender", "💧", "#4CC9F0", 250,86,76,98,112,12,16, "Waterbending Strike", "A strong waterbender."),
        C("Sokka", "Avatar: The Last Airbender", "🪃", "#4361EE", 245,94,78,96,90,14,14, "Boomerang Strike", "A clever warrior."),
        C("Toph", "Avatar: The Last Airbender", "🪨", "#80ED99", 270,98,92,96,108,14,16, "Earthbending Strike", "A blind earthbending master."),
        C("Zuko", "Avatar: The Last Airbender", "🔥", "#E63946", 265,100,80,100,104,16,14, "Firebending Strike", "A prince seeking redemption."),
        C("Azula", "Avatar: The Last Airbender", "💙", "#4361EE", 255,98,78,102,114,16,16, "Blue Fire Strike", "A ruthless princess."),
        C("Iroh", "Avatar: The Last Airbender", "🍵", "#F77F00", 290,102,92,92,122,14,14, "Dragon of the West Strike", "A wise firebending master."),
        C("Ozai", "Avatar: The Last Airbender", "👑", "#6A040F", 285,104,86,96,120,14,14, "Phoenix King Strike", "A cruel Fire Lord."),
        C("Suki", "Avatar: The Last Airbender", "🌸", "#FFD166", 245,96,76,102,88,14,16, "Kyoshi Strike", "A skilled warrior."),

        // ---- Sakamoto Days ----
        C("Taro Sakamoto", "Sakamoto Days", "🏪", "#4361EE", 295,112,86,112,90,18,16, "Legendary Assassin Strike", "A retired legendary assassin."),
        C("Shin Asakura", "Sakamoto Days", "🔮", "#4CC9F0", 245,86,72,100,100,16,18, "Mind Strike", "A mind-reading ally."),
        C("Lu Xiaotang", "Sakamoto Days", "🥋", "#E63946", 245,100,74,106,90,16,16, "Kung Fu Strike", "A skilled martial artist."),
        C("Nagumo", "Sakamoto Days", "🔪", "#212529", 260,100,78,106,96,18,18, "Knife Strike", "A sly assassin."),

        // ---- Spy x Family ----
        C("Yor Forger", "Spy x Family", "🗡️", "#E63946", 270,108,80,116,92,20,20, "Thorn Princess Strike", "A gentle assassin."),
        C("Loid Forger", "Spy x Family", "🕶️", "#4361EE", 265,104,82,108,98,18,18, "Twilight Strike", "An elite spy."),
        C("Anya Forger", "Spy x Family", "🥜", "#F4ACB7", 200,50,50,86,90,8,24, "Mind Reading", "A mind-reading kid."),
        C("Fiona Frost", "Spy x Family", "🎯", "#6C757D", 250,98,76,104,92,18,16, "Night Strike", "A sharp agent."),
        C("Sylvia Sherwood", "Spy x Family", "🕶️", "#9D4EDD", 250,96,76,98,100,14,16, "Handler Strike", "A veteran handler."),
        C("Yuri Briar", "Spy x Family", "👮", "#BC4749", 260,100,78,98,90,14,14, "Secret Police Strike", "A protective brother."),

        // ---- Frieren ----
        C("Frieren", "Frieren", "🧝", "#CAF0F8", 290,88,88,98,138,12,18, "Zoltraak", "A thousand-year-old mage."),
        C("Fern", "Frieren", "🔮", "#7209B7", 255,86,78,100,118,14,16, "Zoltraak Barrage", "A skilled apprentice."),
        C("Stark", "Frieren", "🛡️", "#E63946", 285,106,92,92,86,14,10, "Axe Strike", "A brave warrior."),
        C("Himmel", "Frieren", "🗡️", "#4CC9F0", 275,104,86,100,100,16,14, "Hero Strike", "The legendary hero."),
        C("Heiter", "Frieren", "🍶", "#FFD166", 255,86,80,88,106,12,12, "Healing Strike", "A cheerful priest."),
        C("Eisen", "Frieren", "🪓", "#6C757D", 295,104,98,84,86,12,8, "Dwarven Strike", "A sturdy warrior."),
        C("Serie", "Frieren", "🧝‍♀️", "#9D4EDD", 305,92,94,98,140,12,18, "Great Mage Strike", "An ancient, powerful mage."),
        C("Lugner", "Frieren", "🌑", "#212529", 270,90,84,96,122,12,16, "Illusion Strike", "A clever demon mage."),
        C("Ubel", "Frieren", "🔪", "#F4A261", 250,92,74,100,114,16,18, "Cutting Strike", "A sharp mage."),

        // ---- Hajime no Ippo ----
        C("Ippo Makunouchi", "Hajime no Ippo", "🥊", "#E63946", 290,108,88,94,86,16,10, "Dempsey Roll", "A relentless boxer."),
        C("Takamura", "Hajime no Ippo", "💪", "#FFD166", 310,114,92,94,86,18,10, "Brutal Strike", "A powerful champion."),
        C("Miyata", "Hajime no Ippo", "🥊", "#4361EE", 255,98,76,110,88,18,20, "Counter Strike", "A skilled counter-puncher."),
        C("Sendo", "Hajime no Ippo", "🌊", "#4CC9F0", 275,104,82,106,86,16,16, "Smash Strike", "A relentless fighter."),
        C("Kimura", "Hajime no Ippo", "🤼", "#F4A261", 260,98,80,94,82,14,12, "Heart Strike", "A tough fighter."),
        C("Aoki", "Hajime no Ippo", "😅", "#52B788", 250,94,78,96,80,14,14, "Brawl Strike", "A loud, loyal friend."),
        C("Mashiba", "Hajime no Ippo", "🥋", "#6C757D", 265,102,80,102,88,16,16, "Flicker Strike", "A skilled boxer."),
        C("Date", "Hajime no Ippo", "🥊", "#7209B7", 285,106,88,96,86,16,12, "Heartbreak Shot", "A calm champion."),

        // ---- Mashle ----
        C("Mash Burnedead", "Mashle", "💪", "#FFD166", 310,118,96,104,70,14,14, "Muscle Strike", "A muscle-powered student."),
        C("Lance Crown", "Mashle", "⚡", "#4361EE", 265,92,80,98,116,14,14, "Lightning Strike", "A proud, powerful wizard."),
        C("Dot Barrett", "Mashle", "🔥", "#E63946", 255,94,76,98,110,14,14, "Flame Strike", "A hot-headed wizard."),
        C("Finn Ames", "Mashle", "😭", "#4CC9F0", 235,76,72,94,104,10,14, "Tears Strike", "A kind wizard."),
        C("Lemon Irvine", "Mashle", "🍋", "#FFD60A", 240,76,72,96,106,10,14, "Heal Strike", "A cheerful friend."),
        C("Abel Walker", "Mashle", "🌑", "#6C757D", 260,92,80,96,112,12,14, "Dark Strike", "A cool wizard."),
        C("Innocent Zero", "Mashle", "👁️", "#212529", 300,102,90,98,128,14,14, "Zero Strike", "A powerful dark wizard."),

        // ---- Blue Lock ----
        C("Yoichi Isagi", "Blue Lock", "⚽", "#4361EE", 255,92,76,102,100,14,14, "Metavision Strike", "A rising striker."),
        C("Bachira", "Blue Lock", "🌀", "#FFD166", 245,92,72,106,92,16,18, "Dribble Strike", "A creative dribbler."),
        C("Rin Itoshi", "Blue Lock", "🕶️", "#4CC9F0", 265,100,80,108,98,16,16, "Elite Strike", "An elite striker."),
        C("Sae Itoshi", "Blue Lock", "🌑", "#212529", 275,102,82,108,104,16,16, "World Class Strike", "A world-class prodigy."),
        C("Nagi", "Blue Lock", "💤", "#CAF0F8", 250,92,74,100,104,14,14, "Trap Strike", "A natural talent."),
        C("Barou", "Blue Lock", "👑", "#E63946", 280,104,84,98,92,14,12, "King Strike", "A proud striker."),
        C("Chigiri", "Blue Lock", "💨", "#F4ACB7", 235,86,70,118,86,14,18, "Speed Strike", "A lightning-fast winger."),
        C("Reo", "Blue Lock", "🎩", "#9D4EDD", 255,90,76,98,98,12,14, "Chameleon Strike", "A smart playmaker."),
        C("Kunigami", "Blue Lock", "🥊", "#BC6C25", 275,100,84,94,86,14,12, "Heroic Strike", "A strong forward."),

        // ---- Tokyo Revengers ----
        C("Mikey", "Tokyo Revengers", "👊", "#FFD166", 285,110,84,110,92,18,16, "Invincible Kick", "The invincible leader."),
        C("Draken", "Tokyo Revengers", "🐉", "#E63946", 295,108,90,98,88,14,12, "Dragon Strike", "A loyal, strong second-in-command."),
        C("Takemichi", "Tokyo Revengers", "🔁", "#4361EE", 240,70,70,84,86,10,12, "Time Leap", "A stubborn hero."),
        C("Baji", "Tokyo Revengers", "🔥", "#6C757D", 270,102,80,102,86,16,14, "Fierce Strike", "A brave fighter."),
        C("Kisaki", "Tokyo Revengers", "♟️", "#212529", 235,74,70,88,108,10,14, "Mind Strike", "A cunning manipulator."),
        C("Hanma", "Tokyo Revengers", "🎲", "#C1121F", 280,104,80,100,92,14,14, "Chaos Strike", "A reckless fighter."),
        C("Izana", "Tokyo Revengers", "🕶️", "#F8F9FA", 280,106,82,106,92,16,16, "Kick Strike", "A powerful leader."),
        C("Kakucho", "Tokyo Revengers", "👁️", "#6D597A", 270,100,82,98,86,14,12, "Loyal Strike", "A loyal fighter."),
        C("Chifuyu", "Tokyo Revengers", "🐱", "#4CC9F0", 250,92,76,100,88,14,14, "Quick Strike", "A loyal friend."),
        C("Mitsuya", "Tokyo Revengers", "🧵", "#9D4EDD", 255,92,78,98,88,14,14, "Stitch Strike", "A calm, creative fighter."),
    };
}