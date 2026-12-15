# Anime Arena (.NET MAUI)

Pick a fighter -> see stats & summary -> pick an opponent -> watch the round-by-round battle -> winner.

## Setup (2 minutes)
1. Create a fresh project:   dotnet new maui -n AnimeArena   (needs .NET 9 or newer SDK + MAUI workload)
2. In the new project, DELETE: App.xaml, App.xaml.cs, AppShell.xaml, AppShell.xaml.cs, MainPage.xaml, MainPage.xaml.cs
3. Copy this folder's contents into the project (replace MauiProgram.cs): App.cs, MauiProgram.cs, Models/, Services/, Pages/
4. Run:   dotnet build -t:Run -f net9.0-android   (or open in Visual Studio / VS Code and press F5)

## Customizing
- Add characters/series in Services/CharacterData.cs (one line each).
- Tune balance in Services/BattleEngine.cs (damage formula, special-move chance, round limit).
