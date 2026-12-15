using AnimeArena.Models;
using AnimeArena.Services;
using Microsoft.Maui.Controls.Shapes;

namespace AnimeArena.Pages;

public class TeamBuilderPage : ContentPage
{
    const int TeamSize = 3;
    readonly Character?[] _a = new Character?[TeamSize];
    readonly Character?[] _b = new Character?[TeamSize];
    readonly VerticalStackLayout _teamAStack = new() { Spacing = 8 };
    readonly VerticalStackLayout _teamBStack = new() { Spacing = 8 };
    readonly Button _fight;
    bool _balanced;

    public TeamBuilderPage()
    {
        Title = "3v3 Team Battle";
        BackgroundColor = Color.FromArgb("#0F1020");

        var columns = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) },
            ColumnSpacing = 12,
            Padding = new Thickness(12)
        };
        columns.Add(new VerticalStackLayout
        {
            Spacing = 8,
            Children = { new Label { Text = "🔵 Team A", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Colors.White, HorizontalTextAlignment = TextAlignment.Center }, _teamAStack }
        }, 0);
        columns.Add(new VerticalStackLayout
        {
            Spacing = 8,
            Children = { new Label { Text = "🔴 Team B", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Colors.White, HorizontalTextAlignment = TextAlignment.Center }, _teamBStack }
        }, 1);

        var balanceSwitch = new Switch { OnColor = Color.FromArgb("#7209B7") };
        balanceSwitch.Toggled += (_, e) => _balanced = e.Value;

        var fill = new Button { Text = "🎲 Fill empty slots randomly", BackgroundColor = Color.FromArgb("#7209B7"), TextColor = Colors.White, CornerRadius = 12 };
        fill.Clicked += (_, _) => FillRandom();
        var clear = new Button { Text = "🗑 Clear teams", BackgroundColor = Color.FromArgb("#6C757D"), TextColor = Colors.White, CornerRadius = 12 };
        clear.Clicked += (_, _) =>
        {
            Array.Clear(_a); Array.Clear(_b); Rebuild();
        };
        _fight = new Button { Text = "⚔️ Fight!", BackgroundColor = Color.FromArgb("#E63946"), TextColor = Colors.White, CornerRadius = 12, IsEnabled = false };
        _fight.Clicked += async (_, _) =>
            await Navigation.PushAsync(new BattlePage(_a.Select(c => c!).ToList(), _b.Select(c => c!).ToList(), "3v3", null));

        var controls = new VerticalStackLayout
        {
            Spacing = 8,
            Padding = new Thickness(16, 0, 16, 16),
            Children =
            {
                new HorizontalStackLayout
                {
                    Spacing = 10, HorizontalOptions = LayoutOptions.Center,
                    Children = { new Label { Text = "⚖️ Balanced random fill", TextColor = Colors.LightGray, VerticalOptions = LayoutOptions.Center }, balanceSwitch }
                },
                fill, clear, _fight
            }
        };

        Content = new ScrollView { Content = new VerticalStackLayout { Children = { columns, controls } } };
        Rebuild();
    }

    void Rebuild()
    {
        Fill(_teamAStack, _a, true);
        Fill(_teamBStack, _b, false);
        _fight.IsEnabled = _a.All(c => c != null) && _b.All(c => c != null);
    }

    void Fill(VerticalStackLayout stack, Character?[] team, bool isA)
    {
        stack.Children.Clear();
        for (int i = 0; i < TeamSize; i++)
        {
            int idx = i;
            var c = team[i];
            var btn = new Button
            {
                Text = c == null ? $"+ Pick #{i + 1}" : $"{c.Emoji} {c.Name}\n{c.Series}",
                HeightRequest = 70,
                CornerRadius = 12,
                FontSize = 13,
                BackgroundColor = c == null ? Color.FromArgb("#1E2040") : Color.FromArgb(c.Color).WithAlpha(0.35f),
                TextColor = Colors.White
            };
            btn.Clicked += async (_, _) => await PickSlot(isA, idx);
            stack.Children.Add(btn);
        }
    }

    async Task PickSlot(bool isA, int idx)
    {
        string label = $"Team {(isA ? "A" : "B")} — slot {idx + 1}";
        await Navigation.PushAsync(new SeriesPage(null, async c =>
        {
            var used = _a.Concat(_b).OfType<Character>().Select(x => x.Name).ToHashSet();
            var current = (isA ? _a : _b)[idx];
            if (used.Contains(c.Name) && current?.Name != c.Name)
            {
                await DisplayAlert("Already on a team", $"{c.Name} is already picked.", "OK");
                return;
            }
            (isA ? _a : _b)[idx] = c;
            Rebuild();
            await NavHelper.PopBackTo(Navigation, this);
        }, label));
    }

    void FillRandom()
    {
        var all = CharacterData.All;
        var used = _a.Concat(_b).OfType<Character>().Select(x => x.Name).ToHashSet();
        var rng = Random.Shared;

        for (int i = 0; i < TeamSize; i++)
            if (_a[i] == null)
            {
                var pool = all.Where(c => !used.Contains(c.Name)).ToList();
                _a[i] = pool[rng.Next(pool.Count)];
                used.Add(_a[i]!.Name);
            }

        for (int i = 0; i < TeamSize; i++)
            if (_b[i] == null)
            {
                var pool = all.Where(c => !used.Contains(c.Name)).ToList();
                if (_balanced && _a[i] != null)
                    pool = CharacterData.Balanced(_a[i]!, pool, 40, 6).ToList();
                _b[i] = pool[rng.Next(pool.Count)];
                used.Add(_b[i]!.Name);
            }
        Rebuild();
    }
}