using AnimeArena.Models;
using static AnimeArena.Services.CharacterData;

namespace AnimeArena.Services;

public static class ExtraCharacters
{
    public static readonly List<Character> List = new()
    {
        // ======== MORE FOR EXISTING SERIES ========

        // Dragon Ball Z
        C("Trunks", "Dragon Ball Z", "🗡️", "#9B5DE5", 255,106,82,104,108,16,14, "Burning Attack", "A time-traveling swordsman who mixes Saiyan power with sharp blade work."),
        C("Majin Buu", "Dragon Ball Z", "🍬", "#F28482", 325,106,96,96,112,10,10, "Planet Burst", "A childlike, rubbery menace who regenerates from almost anything."),
        C("Android 18", "Dragon Ball Z", "🤖", "#FFD166", 255,104,88,106,100,14,14, "Power Blitz", "A cool, efficient android with endless energy and a sharp attitude."),
        C("Broly", "Dragon Ball Z", "💢", "#2D6A4F", 330,118,92,96,112,12,6, "Eraser Cannon", "A Saiyan whose raw, uncontrolled power grows when he is pushed."),

        // Naruto
        C("Minato", "Naruto", "⚡", "#FFD60A", 245,100,80,124,112,18,20, "Flying Raijin", "A legendary Hokage whose speed and teleportation make him hard to hit."),
        C("Gaara", "Naruto", "🏜️", "#E5989B", 260,92,98,84,108,10,10, "Sand Coffin", "A calm Kazekage who controls sand as a shield and a weapon."),
        C("Madara", "Naruto", "🔥", "#6A040F", 300,110,94,104,124,16,16, "Susanoo Strike", "A feared Uchiha legend who battles with overwhelming power and cunning."),
        C("Hinata", "Naruto", "🌸", "#B5179E", 235,90,76,100,100,14,16, "Gentle Fist", "A kind, determined Hyuga whose precise strikes disrupt the opponent."),

        // One Piece
        C("Mihawk", "One Piece", "🦅", "#D4A373", 270,114,90,100,100,20,14, "Black Blade Slash", "The world's greatest swordsman. Calm, precise and rarely impressed."),
        C("Whitebeard", "One Piece", "🌊", "#E9ECEF", 335,118,96,76,112,12,4, "Quake Quake Impact", "A giant pirate emperor whose tremor power can shake the world."),
        C("Robin", "One Piece", "🌺", "#7B2CBF", 235,86,74,100,104,12,16, "Hundred Fleurs", "A clever scholar who sprouts limbs anywhere and fights with grappling tricks."),
        C("Kaido", "One Piece", "🐲", "#3A86FF", 335,118,98,82,114,12,6, "Thunder Bagua", "A mighty beast pirate with a dragon form and an iron club."),

        // My Hero Academia
        C("Hawks", "My Hero Academia", "🪶", "#E63946", 245,98,76,122,102,16,20, "Fierce Wings", "A fast, quick-witted pro hero who steers fights from the air."),
        C("Mirio", "My Hero Academia", "👻", "#FFD166", 255,102,80,108,98,14,22, "Permeation Strike", "A cheerful hero who phases through attacks before striking back."),
        C("Dabi", "My Hero Academia", "🔥", "#4CC9F0", 245,98,72,96,114,14,10, "Blue Flame Burst", "A dangerous villain whose blue flames burn hot and burn his own body."),
        C("Uraraka", "My Hero Academia", "🌌", "#F4A261", 225,86,68,96,94,12,14, "Meteor Shower", "A determined hero-in-training who makes things float and then drops them."),

        // Demon Slayer
        C("Inosuke", "Demon Slayer", "🐗", "#6D597A", 260,102,80,104,96,16,12, "Beast Breathing", "A wild, boar-masked fighter with instinct, speed and a competitive streak."),
        C("Sanemi", "Demon Slayer", "🌪️", "#E5E5E5", 255,104,80,102,98,18,12, "Wind Breathing", "A hot-headed Wind Hashira who hits hard and takes risks."),
        C("Akaza", "Demon Slayer", "👊", "#EF476F", 285,110,90,108,98,18,14, "Compass Needle", "A hard-hitting upper-rank demon who lives for a good duel."),
        C("Mitsuri", "Demon Slayer", "💗", "#FF8FAB", 255,98,78,104,96,16,16, "Love Breathing", "A cheerful Love Hashira whose whip-like sword has surprising range."),

        // Jujutsu Kaisen
        C("Maki Zenin", "Jujutsu Kaisen", "🗡️", "#2A9D8F", 260,108,84,110,84,20,18, "Cursed Tool Barrage", "A skilled weapons master who fights with sheer physical talent."),
        C("Yuta", "Jujutsu Kaisen", "💍", "#F8F9FA", 265,102,86,104,120,16,16, "Rika's Unleashed Power", "A talented sorcerer with huge cursed energy and a powerful protective spirit."),
        C("Nanami", "Jujutsu Kaisen", "🕒", "#C9A227", 255,104,86,96,98,18,12, "Ratio Technique", "A calm, methodical sorcerer who strikes at weak points with a dull blade."),
        C("Mahito", "Jujutsu Kaisen", "🧪", "#8D99AE", 265,98,80,100,116,14,18, "Idle Transfiguration", "A twisted curse who reshapes bodies for fun."),

        // Attack on Titan
        C("Annie", "Attack on Titan", "🥊", "#E9C46A", 245,102,84,106,92,18,16, "Crystal Hardening", "A precise, composed fighter who relies on sharp technique and crystal armor."),
        C("Zeke", "Attack on Titan", "🐒", "#6B705C", 280,102,86,90,118,12,10, "Beast Titan Throw", "A calm strategist with a beastly titan form and an unnerving plan."),
        C("Jean", "Attack on Titan", "🐴", "#A98467", 235,92,76,100,90,12,14, "Maneuver Strike", "A level-headed soldier who has grown into a dependable leader."),
        C("Hange", "Attack on Titan", "🔭", "#8D6E63", 230,92,72,96,104,12,14, "Blade Whirlwind", "A curious, inventive commander who loves studying the enemy."),

        // Black Clover
        C("Luck", "Black Clover", "⚡", "#FFD60A", 255,104,76,110,108,16,16, "Lightning Rush", "A cheerful, battle-loving mage who wields fast lightning magic."),
        C("Zora", "Black Clover", "🗡️", "#6D597A", 260,102,82,100,100,16,14, "Ideal Blade", "A confident fighter whose cursed-blade technique is as sharp as his attitude."),
        C("Charlotte", "Black Clover", "🌹", "#E63946", 255,92,86,94,112,12,14, "Thorn Barrage", "A strong-willed captain who controls thorns with grace and precision."),
        C("Nacht", "Black Clover", "🦇", "#3A0CA3", 255,98,82,98,112,14,16, "Shadow Magic", "A quiet, strategic captain who works from the dark and surprises opponents."),

        // Fullmetal Alchemist
        C("Olivier Armstrong", "Fullmetal Alchemist", "❄️", "#74C0FC", 255,102,92,94,98,16,12, "Frostbitten Charge", "A fierce commanding general with a cold temper and a sharp blade."),
        C("Riza Hawkeye", "Fullmetal Alchemist", "🎯", "#B08968", 230,96,72,100,96,24,16, "Perfect Shot", "A cool, precise marksman who rarely misses."),
        C("Izumi Curtis", "Fullmetal Alchemist", "🍳", "#C9ADA7", 265,102,88,98,100,14,12, "Alchemic Palm Strike", "A tough alchemist-teacher whose martial skill matches her alchemy."),
        C("Father", "Fullmetal Alchemist", "👁️", "#2B2D42", 295,100,90,92,130,12,12, "Philosopher's Surge", "A calculating homunculus who plays the long game with enormous power."),

        // JoJo's Bizarre Adventure
        C("Jolyne", "JoJo's Bizarre Adventure", "🧵", "#4CC9F0", 245,96,78,102,100,14,16, "Stone Free Threads", "A fierce, clever fighter who unravels herself into strings."),
        C("Caesar", "JoJo's Bizarre Adventure", "🫧", "#4895EF", 240,94,76,100,104,16,16, "Sunlight Bubble", "A proud, determined Hamon user who fights with bubble tricks."),
        C("Polnareff", "JoJo's Bizarre Adventure", "🗡️", "#ADB5BD", 245,100,78,108,96,18,16, "Silver Chariot Fencing", "A swift, loyal swordsman whose rapier stand moves like lightning."),
        C("Pucci", "JoJo's Bizarre Adventure", "⛪", "#8338EC", 275,100,90,100,124,14,14, "Made in Heaven", "A devoted priest who accelerates time itself and makes himself nearly untouchable."),

        // Bleach
        C("Toshiro", "Bleach", "🐉", "#90E0EF", 245,98,80,104,112,16,16, "Hyorinmaru Freeze", "A prodigy captain who commands the ice dragon blade."),
        C("Ulquiorra", "Bleach", "🦉", "#D8E2DC", 265,102,92,100,112,16,18, "Cero Oscuras", "A cold, composed Espada who fights without emotion."),
        C("Grimmjow", "Bleach", "🐆", "#4CC9F0", 265,108,80,110,100,18,14, "Desgarron", "A wild, battle-hungry Espada who attacks at full speed."),
        C("Yoruichi", "Bleach", "🐈", "#7B2CBF", 235,98,74,128,98,20,24, "Shunko", "A flash-step master, who strikes faster than most can follow."),

        // Hunter x Hunter
        C("Leorio", "Hunter x Hunter", "💼", "#6C757D", 255,92,78,90,92,12,10, "Remote Punch", "A hot-headed future doctor with surprising grit and a strong right hook."),
        C("Meruem", "Hunter x Hunter", "🐝", "#FFB703", 315,112,96,114,120,16,16, "Royal Blow", "A genius king with extraordinary power who keeps getting stronger."),
        C("Feitan", "Hunter x Hunter", "🔥", "#D00000", 240,98,74,114,108,18,20, "Pain Packer", "A small but dangerous fighter with speed, fire and a fondness for pain."),
        C("Illumi", "Hunter x Hunter", "📌", "#2B2D42", 250,96,80,106,108,16,18, "Needle Manipulation", "A quiet, creepy assassin who controls others with needles."),

        // One Punch Man
        C("Bang", "One Punch Man", "🥋", "#CAF0F8", 270,106,94,98,108,14,16, "Water Stream Rock Smashing Fist", "A veteran martial artist whose fluid technique redirects any attack."),
        C("Atomic Samurai", "One Punch Man", "⚔️", "#ADB5BD", 250,106,80,110,94,20,16, "Iai Slash", "A disciplined swordsman whose lightning draw is deadly accurate."),
        C("Metal Bat", "One Punch Man", "🏏", "#F77F00", 260,104,84,100,92,16,12, "Bat Barrage", "A tough street fighter with a metal bat and an unshakeable sense of justice."),
        C("Mumen Rider", "One Punch Man", "🚲", "#4361EE", 235,78,70,80,70,10,10, "Justice Crash", "A brave bicycle-riding hero with no powers and nothing but heart."),

        // Fairy Tail
        C("Wendy", "Fairy Tail", "🌬️", "#74C0FC", 235,84,72,100,106,10,14, "Sky Dragon's Roar", "A young Sky Dragon Slayer who heals and fights with wind magic."),
        C("Mirajane", "Fairy Tail", "😈", "#B5179E", 250,98,82,98,112,14,14, "Satan Soul", "A kindly mage with a ferocious demon form."),
        C("Jellal", "Fairy Tail", "🌠", "#3A86FF", 250,96,80,102,118,14,16, "Meteor", "A powerful mage who moves at lightning speed with ancient magic."),
        C("Gildarts", "Fairy Tail", "💥", "#E76F51", 295,108,94,96,116,14,10, "Crash Magic", "A laid-back, immensely powerful mage who shatters nearly anything he touches."),

        // Yu Yu Hakusho
        C("Genkai", "Yu Yu Hakusho", "🧓", "#DDB892", 245,98,84,98,116,16,16, "Reigan Wave", "A wise, ruthless old master with deep spirit energy."),
        C("Sensui", "Yu Yu Hakusho", "🧿", "#0077B6", 265,102,84,100,114,16,14, "Shinigami Blast", "A conflicted ex-detective with huge spirit power and a darker agenda."),
        C("Karasu", "Yu Yu Hakusho", "🕊️", "#6C757D", 240,96,74,104,112,16,16, "Bomb Feather", "A theatrical demon whose explosive feathers make every fight a show."),

        // Solo Leveling
        C("Go Gun-Hee", "Solo Leveling", "🧓", "#8D99AE", 270,100,90,92,108,14,12, "Chairman's Fury", "A veteran hunter-chief with experience, resolve and a surprising punch."),
        C("Baek Yoonho", "Solo Leveling", "🐯", "#F4A261", 285,106,90,98,96,16,12, "Tiger Fang", "A fierce S-Rank hunter with a wild fighting style and sheer power."),

        // Mob Psycho 100
        C("Dimple", "Mob Psycho 100", "👻", "#E5989B", 235,84,60,100,110,12,20, "Spirit Possession", "A scheming ghost with power, charisma and a habit of causing trouble."),
        C("Serizawa", "Mob Psycho 100", "⚡", "#4361EE", 260,96,80,98,108,14,12, "Psychic Overdrive", "A sincere, hard-working fighter who is stronger than he looks."),
        C("Sho", "Mob Psycho 100", "😤", "#F28482", 250,98,76,100,110,14,14, "Psychic Rush", "A cocky esper with plenty of talent and plenty to prove."),

        // Fate
        C("Artoria Alter", "Fate", "🖤", "#212529", 285,112,94,100,122,16,12, "Excalibur Morgan", "A darker, harder-hitting version of the king, fueled by corrupted power."),
        C("Jeanne d'Arc", "Fate", "🚩", "#CAF0F8", 265,98,96,96,108,12,12, "Luminosite Eternelle", "A saintly, steadfast Servant whose banner shields allies."),
        C("Scathach", "Fate", "🔱", "#D00000", 260,110,86,116,106,18,20, "Gae Bolg Alternative", "A legendary spear master from the Land of Shadows."),
        C("Hassan", "Fate", "🗡️", "#343A40", 235,100,72,120,94,22,24, "Zabaniya", "A silent, nimble assassin who strikes before you notice."),

        // ======== NEW SERIES ========

        // Rurouni Kenshin
        C("Kenshin", "Rurouni Kenshin", "🗡️", "#E63946", 250,106,80,118,102,18,20, "Ryusosen", "A wandering swordsman with a gentle manner and a legendary past."),
        C("Sanosuke", "Rurouni Kenshin", "👊", "#F77F00", 275,104,88,90,92,14,8, "Futae no Kiwami", "A brash street brawler with hard fists and a tougher heart."),
        C("Saito", "Rurouni Kenshin", "🚬", "#2B2D42", 255,104,82,104,96,20,14, "Gatotsu", "A cold, relentless swordsman with a deadly thrusting technique."),
        C("Shishio", "Rurouni Kenshin", "🔥", "#6A040F", 280,106,90,100,112,16,12, "Guren Kaina", "A ruthless, ambitious swordsman who burns everything he touches."),
        C("Aoshi", "Rurouni Kenshin", "🌑", "#495057", 250,102,82,106,96,18,16, "Kaiten Kenbu", "A stoic, skilled warrior of the Oniwabanshu."),
        C("Soujiro", "Rurouni Kenshin", "😊", "#FFD166", 235,100,70,128,92,20,24, "Shukuchi", "A smiling prodigy whose speed is unreal."),

        // Fire Force
        C("Shinra", "Fire Force", "🔥", "#E63946", 255,102,80,108,106,14,14, "Ignition Kick", "A determined fire soldier who kicks with devilish speed."),
        C("Arthur", "Fire Force", "🗡️", "#4CC9F0", 250,104,82,100,104,14,12, "Excalibur Plasma Blade", "A self-declared knight with a plasma sword and a loud sense of honor."),
        C("Maki Oze", "Fire Force", "🌊", "#FFB703", 235,92,74,98,98,14,14, "Fire Control", "A skilled, resourceful fire soldier who controls flames with great precision."),
        C("Obi", "Fire Force", "🎯", "#F4A261", 245,96,76,102,94,16,14, "Flame Strike", "A cool, confident soldier who stays focused in a fight."),
        C("Hinawa", "Fire Force", "💨", "#8D99AE", 245,98,78,96,100,16,14, "Pistol Burst", "A disciplined veteran with a sharp eye."),

        // Soul Eater
        C("Maka", "Soul Eater", "📘", "#FFD166", 245,98,76,104,104,14,16, "Witch Hunter", "A capable meister with a strong will and a scythe partner."),
        C("Black Star", "Soul Eater", "⭐", "#3A86FF", 260,104,78,116,96,18,16, "Soul Wavelength", "A boastful, ambitious assassin who wants to surpass the gods."),
        C("Death the Kid", "Soul Eater", "💀", "#212529", 255,100,84,104,114,14,14, "Death Cannon", "A grim, symmetry-obsessed son of Death with serious power."),
        C("Crona", "Soul Eater", "🩸", "#C77DFF", 245,98,74,96,106,16,12, "Screech Alpha", "A shy, anxious fighter with the strength of a nightmare."),

        // Tokyo Ghoul
        C("Kaneki", "Tokyo Ghoul", "🕷️", "#6C757D", 265,102,82,104,104,16,14, "Kagune Barrage", "A bookish student turned half-ghoul whose power grows with every hardship."),
        C("Touka", "Tokyo Ghoul", "🐦", "#4361EE", 245,96,78,108,98,16,18, "Rabbit Kagune", "A fierce, fast ghoul who fights to protect her café."),
        C("Arima", "Tokyo Ghoul", "🎩", "#E9ECEF", 275,110,92,108,100,18,18, "Quinque Slash", "A calm CCG legend with exceptional skill and uncanny control."),
        C("Ayato", "Tokyo Ghoul", "🐇", "#A8DADC", 250,100,78,106,98,16,16, "Rabbit Strike", "A sharp, cocky ghoul with plenty of attitude and speed."),
        C("Eto", "Tokyo Ghoul", "🦉", "#2B2D42", 275,98,92,96,116,14,14, "Kakuja Strike", "A mysterious figure with a playful side and a lot of destructive power."),

        // Overlord
        C("Ainz", "Overlord", "💀", "#7209B7", 280,92,90,90,140,10,10, "Fallen Down", "A skeletal sorcerer king who commands massive magic from his tomb."),
        C("Albedo", "Overlord", "👿", "#E5E5E5", 285,100,108,90,112,12,10, "Halberd Barrage", "A devoted guardian with a strong defensive stance and a powerful halberd."),
        C("Shalltear", "Overlord", "🩸", "#D00000", 275,108,88,104,108,14,16, "Blood Frenzy", "A deadly vampire guardian with fast attacks and fierce confidence."),
        C("Cocytus", "Overlord", "❄️", "#74C0FC", 295,110,100,82,100,12,6, "Frost Lance", "A heavy-hitting warrior of ice who fights with honor."),
        C("Demiurge", "Overlord", "😈", "#6A040F", 270,96,88,94,124,14,14, "Hellfire Wall", "A calculating strategist who plans every move."),

        // Fist of the North Star
        C("Kenshiro", "Fist of the North Star", "👊", "#E63946", 285,114,90,106,100,18,14, "Hokuto Hyakuretsu Ken", "A calm martial artist whose pressure-point strikes can end a fight quickly."),
        C("Raoh", "Fist of the North Star", "👑", "#212529", 335,120,100,92,106,16,8, "Tenha Kōken", "An iron-willed conqueror who seeks ultimate power."),
        C("Toki", "Fist of the North Star", "🕊️", "#CAF0F8", 255,100,82,100,114,16,16, "Hokuto Healing", "A gentle master of the art, as skilled in healing as in combat."),
        C("Rei", "Fist of the North Star", "💧", "#4895EF", 245,100,76,118,96,18,20, "Nanto Suichō Ken", "A graceful, lightning-quick Nanto fighter."),
        C("Souther", "Fist of the North Star", "🔺", "#9D4EDD", 275,106,92,102,104,16,14, "Nanto Hōō Ken", "An imposing Nanto master with ruthless confidence."),

        // Baki
        C("Baki", "Baki", "🥊", "#E63946", 280,110,86,108,92,18,14, "Demon Back", "A relentless young fighter who trains to surpass his father."),
        C("Yujiro", "Baki", "👹", "#6A040F", 340,125,100,100,96,18,8, "Ogre Strike", "The strongest creature on earth, who fights simply because he can."),
        C("Jack Hanma", "Baki", "🏋️", "#BC6C25", 310,116,92,86,88,12,6, "Jaw Crusher", "A massively built fighter with an incredible physique."),
        C("Retsu Kaioh", "Baki", "🐉", "#2A9D8F", 250,102,80,104,98,16,18, "Chinese Boxing Finisher", "A disciplined master of Chinese martial arts with a quick wit."),
        C("Pickle", "Baki", "🦖", "#A98467", 320,114,94,96,86,14,10, "Prehistoric Bite", "A prehistoric man with unmatched survival instincts and raw force."),

        // Record of Ragnarok
        C("Zeus", "Record of Ragnarok", "⚡", "#FFD60A", 330,118,96,92,120,14,8, "Thunder Blast", "The king of the gods, who is still eager to fight like a young man."),
        C("Thor", "Record of Ragnarok", "🔨", "#4361EE", 320,120,96,94,108,14,8, "Hammer Slam", "A proud god of thunder whose hammer cracks the ground."),
        C("Lu Bu", "Record of Ragnarok", "🐎", "#D00000", 310,120,94,96,100,18,10, "Halberd Storm", "A legendary warrior who treats battle as a calling."),
        C("Adam", "Record of Ragnarok", "🧔", "#E9C46A", 285,110,88,104,112,16,16, "Divine Mimicry", "The first human, who copies and counters any technique."),
        C("Heracles", "Record of Ragnarok", "🦁", "#F4A261", 310,112,96,90,96,12,8, "Fist of Twelve Labors", "A noble god-hero whose strength and kindness are famous."),
        C("Poseidon", "Record of Ragnarok", "🔱", "#3A86FF", 290,106,92,96,118,14,12, "Trident Tide", "A god of the sea who commands waves and storms."),

        // Sword Art Online
        C("Kirito", "Sword Art Online", "🗡️", "#212529", 255,104,78,118,98,18,20, "Starburst Stream", "A dual-wielding swordsman with lightning reflexes."),
        C("Asuna", "Sword Art Online", "⚡", "#E63946", 245,98,76,122,96,16,20, "Flash Rapier", "A quick rapier fighter with sharp skill and a steady nerve."),
        C("Sinon", "Sword Art Online", "🎯", "#2A9D8F", 230,98,70,100,96,24,16, "Sniper Shot", "A cool, precise sharpshooter who stays calm under pressure."),
        C("Klein", "Sword Art Online", "🎌", "#F77F00", 250,98,78,98,88,14,12, "Katana Draw", "A friendly, dependable katana fighter."),
        C("Eugeo", "Sword Art Online", "🌿", "#80ED99", 250,100,82,100,98,14,14, "Blue Rose Slash", "A loyal swordsman with an unyielding sense of purpose."),

        // Gurren Lagann
        C("Simon", "Gurren Lagann", "🌀", "#2A9D8F", 285,106,88,100,128,16,14, "Giga Drill Breaker", "A shy digger who grows into a hero with a spiral spirit."),
        C("Kamina", "Gurren Lagann", "🕶️", "#E63946", 275,108,84,100,108,16,12, "Who the Hell Do You Think I Am", "A fearless, loud leader who believes in his team more than himself."),
        C("Yoko", "Gurren Lagann", "🔫", "#FFB703", 235,96,70,100,94,20,16, "Rifle Barrage", "A sharp sniper who is fiercely loyal."),
        C("Viral", "Gurren Lagann", "🔥", "#6A040F", 265,104,84,106,92,16,14, "Gunmen Charge", "A proud, driven rival who fights with honor."),
        C("Nia", "Gurren Lagann", "💫", "#F4ACB7", 220,70,60,80,100,10,10, "Spiral Wish", "A gentle princess with a quiet strength."),
    };
}