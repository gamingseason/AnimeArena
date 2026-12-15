using AnimeArena.Services;
using Microsoft.Maui.Controls.Shapes;

namespace AnimeArena.Pages;

public class HistoryPage : ContentPage
{
    readonly VerticalStackLayout _stack = new() { Spacing = 8, Padding = new Thickness(16, 12) };

    public HistoryPage()
    {
        Title = "History & Records";
        BackgroundColor = Color.FromArgb("#0F1020");
        Content = new ScrollView { Content = _stack };

        var clear = new ToolbarItem { Text = "Clear" };
        clear.Clicked += async (_, _) =>
        {
            if (await DisplayAlert("Clear everything?", "This deletes all history and win/loss records.", "Clear", "Cancel"))
            {
                PlayerData.ClearHistory();
                Render();
            }
        };
        ToolbarItems.Add(clear);
        Render();
    }

    void Render()
    {
        _stack.Children.Clear();

        _stack.Children.Add(Header("🏅 Top fighters"));
        var top = PlayerData.TopFighters(10);
        if (top.Count == 0)
            _stack.Children.Add(new Label { Text = "No battles yet. Go fight!", TextColor = Colors.Gray });
        int rank = 1;
        foreach (var (name, w, l) in top)
        {
            var c = CharacterData.Find(name);
            _stack.Children.Add(new Label
            {
                Text = $"{rank++}. {c?.Emoji} {name} — {w}W / {l}L",
                TextColor = Colors.White,
                FontSize = 15
            });
        }

        _stack.Children.Add(Header("📜 Recent battles"));
        if (PlayerData.History.Count == 0)
            _stack.Children.Add(new Label { Text = "Nothing here yet.", TextColor = Colors.Gray });
        foreach (var h in PlayerData.History)
        {
            _stack.Children.Add(new Border
            {
                Padding = 10,
                BackgroundColor = Color.FromArgb("#1E2040"),
                Stroke = Colors.Transparent,
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                Content = new Label { Text = h.Display, TextColor = Colors.White, FontSize = 13 }
            });
        }
    }

    static Label Header(string text) => new()
    {
        Text = text,
        FontSize = 20,
        FontAttributes = FontAttributes.Bold,
        TextColor = Color.FromArgb("#FFD60A"),
        Margin = new Thickness(0, 10, 0, 2)
    };
}