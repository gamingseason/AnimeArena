using AnimeArena.Services;
using Microsoft.Maui.Controls.Shapes;

namespace AnimeArena.Pages;

public class HomePage : ContentPage
{
    bool _balanced;

    public HomePage()
    {
        Title = "Anime Arena";
        BackgroundColor = Color.FromArgb("#0F1020");

        var balanceSwitch = new Switch { OnColor = Color.FromArgb("#7209B7") };
        balanceSwitch.Toggled += (_, e) => _balanced = e.Value;

        var stack = new VerticalStackLayout
        {
            Spacing = 12,
            Padding = new Thickness(20, 24),
            Children =
            {
                new Label
                {
                    Text = "⚔️ ANIME ARENA", FontSize = 32, FontAttributes = FontAttributes.Bold,
                    TextColor = Colors.White, HorizontalTextAlignment = TextAlignment.Center
                },
                new Label
                {
                    Text = $"{CharacterData.All.Count} fighters  •  {CharacterData.SeriesList.Count} series",
                    TextColor = Colors.Gray, HorizontalTextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 12)
                },
                MenuButton("⚔️  1v1 Duel", "#E63946", () => Navigation.PushAsync(new SeriesPage(null))),
                MenuButton("👥  3v3 Team Battle", "#4361EE", () => Navigation.PushAsync(new TeamBuilderPage())),
                MenuButton("🏆  Tournament", "#FFB703", () => Navigation.PushAsync(new TournamentPage())),
                MenuButton("⚡  Quick Fight", "#7209B7", QuickFight),
                new HorizontalStackLayout
                {
                    Spacing = 10, HorizontalOptions = LayoutOptions.Center,
                    Children =
                    {
                        new Label { Text = "⚖️ Balanced Quick Fight", TextColor = Colors.LightGray, VerticalOptions = LayoutOptions.Center },
                        balanceSwitch
                    }
                },
                MenuButton("📜  History & Records", "#2A9D8F", () => Navigation.PushAsync(new HistoryPage())),
            }
        };
        Content = new ScrollView { Content = stack };
    }

    Button MenuButton(string text, string color, Func<Task> action)
    {
        var b = new Button
        {
            Text = text,
            FontSize = 18,
            HeightRequest = 56,
            CornerRadius = 14,
            BackgroundColor = Color.FromArgb(color),
            TextColor = Colors.White
        };
        b.Clicked += async (_, _) => await action();
        return b;
    }

    async Task QuickFight()
    {
        var all = CharacterData.All;
        var a = all[Random.Shared.Next(all.Count)];
        var pool = _balanced
            ? CharacterData.Balanced(a, all).ToList()
            : all.Where(c => c.Name != a.Name).ToList();
        var b = pool[Random.Shared.Next(pool.Count)];
        await Navigation.PushAsync(new BattlePage(a, b));
    }
}