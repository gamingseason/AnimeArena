using AnimeArena.Models;
using AnimeArena.Services;
using Microsoft.Maui.Controls.Shapes;

namespace AnimeArena.Pages;

public class TournamentPage : ContentPage
{
    class Match
    {
        public Character A = null!;
        public Character B = null!;
        public Character? Winner;
    }

    static readonly Color Card = Color.FromArgb("#1E2040");
    static readonly Color Gold = Color.FromArgb("#FFD60A");

    readonly List<List<Match>> _rounds = new();
    readonly VerticalStackLayout _setup = new() { Spacing = 12, Padding = new Thickness(20) };
    readonly Grid _bracket = new() { IsVisible = false };
    readonly VerticalStackLayout _matches = new() { Spacing = 6, Padding = new Thickness(12, 4) };
    readonly Label _status = new() { FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#FFD60A"), HorizontalTextAlignment = TextAlignment.Center, Margin = new Thickness(8) };
    readonly Button _size8 = new() { Text = "8 fighters" };
    readonly Button _size16 = new() { Text = "16 fighters" };
    readonly Label _mineLabel = new() { TextColor = Colors.White, HorizontalTextAlignment = TextAlignment.Center };
    Button _playBtn = null!, _simRoundBtn = null!, _simAllBtn = null!;
    Character? _mine;
    Character? _champion;
    int _size = 8;
    bool _balanced;

    public TournamentPage()
    {
        Title = "Tournament";
        BackgroundColor = Color.FromArgb("#0F1020");

        // ----- setup -----
        _size8.Clicked += (_, _) => { _size = 8; StyleSizes(); };
        _size16.Clicked += (_, _) => { _size = 16; StyleSizes(); };
        foreach (var b in new[] { _size8, _size16 }) { b.TextColor = Colors.White; b.CornerRadius = 10; }

        var pickMine = new Button { Text = "🎯 Pick my fighter (optional)", BackgroundColor = Color.FromArgb("#4361EE"), TextColor = Colors.White, CornerRadius = 12 };
        pickMine.Clicked += async (_, _) =>
            await Navigation.PushAsync(new SeriesPage(null, async c =>
            {
                _mine = c; UpdateMine();
                await NavHelper.PopBackTo(Navigation, this);
            }, "your tournament fighter"));

        var balanceSwitch = new Switch { OnColor = Color.FromArgb("#7209B7") };
        balanceSwitch.Toggled += (_, e) => _balanced = e.Value;

        var start = new Button { Text = "🏆 Start Tournament", BackgroundColor = Color.FromArgb("#E63946"), TextColor = Colors.White, CornerRadius = 12, HeightRequest = 52 };
        start.Clicked += (_, _) => StartBracket();

        _setup.Children.Add(new Label { Text = "🏆 Single-elimination bracket", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = Colors.White, HorizontalTextAlignment = TextAlignment.Center });
        _setup.Children.Add(new HorizontalStackLayout { Spacing = 10, HorizontalOptions = LayoutOptions.Center, Children = { _size8, _size16 } });
        _setup.Children.Add(pickMine);
        _setup.Children.Add(_mineLabel);
        _setup.Children.Add(new HorizontalStackLayout
        {
            Spacing = 10,
            HorizontalOptions = LayoutOptions.Center,
            Children = { new Label { Text = "⚖️ Similar-power bracket", TextColor = Colors.LightGray, VerticalOptions = LayoutOptions.Center }, balanceSwitch }
        });
        _setup.Children.Add(start);
        StyleSizes();
        UpdateMine();

        // ----- bracket -----
        _playBtn = Btn("▶ Play next match", "#E63946", () => PlayNext());
        _simRoundBtn = Btn("⏩ Simulate round", "#4361EE", () => { SimRound(); return Task.CompletedTask; });
        _simAllBtn = Btn("⏩⏩ Simulate rest", "#7209B7", () => { SimAll(); return Task.CompletedTask; });
        var restart = Btn("🔄 New tournament", "#6C757D", () => { Reset(); return Task.CompletedTask; });

        var buttons = new FlexLayout
        {
            Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap,
            JustifyContent = Microsoft.Maui.Layouts.FlexJustify.Center,
            Children = { _playBtn, _simRoundBtn, _simAllBtn, restart }
        };
        _bracket.RowDefinitions = new RowDefinitionCollection
        {
            new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)
        };
        _bracket.Add(_status, 0, 0);
        _bracket.Add(new ScrollView { Content = _matches }, 0, 1);
        _bracket.Add(buttons, 0, 2);

        Content = new Grid { Children = { new ScrollView { Content = _setup }, _bracket } };
        ((Grid)Content).Children[0].SetBinding(IsVisibleProperty, new Binding(nameof(IsVisible), source: _setup));
    }

    Button Btn(string text, string color, Func<Task> action)
    {
        var b = new Button
        {
            Text = text,
            BackgroundColor = Color.FromArgb(color),
            TextColor = Colors.White,
            CornerRadius = 10,
            HeightRequest = 40,
            FontSize = 13,
            Margin = new Thickness(4),
            Padding = new Thickness(12, 0)
        };
        b.Clicked += async (_, _) => await action();
        return b;
    }

    void StyleSizes()
    {
        _size8.BackgroundColor = _size == 8 ? Color.FromArgb("#E63946") : Card;
        _size16.BackgroundColor = _size == 16 ? Color.FromArgb("#E63946") : Card;
    }

    void UpdateMine()
        => _mineLabel.Text = _mine == null ? "No fighter picked — you'll watch a random bracket." : $"Your fighter: {_mine.Emoji} {_mine.Name} (Tier {_mine.Tier})";

    // ---------- bracket logic ----------

    void StartBracket()
    {
        var all = CharacterData.All;
        var rng = Random.Shared;
        Character anchor = _mine ?? all[rng.Next(all.Count)];
        var pool = new List<Character> { anchor };

        IEnumerable<Character> src = _balanced
            ? CharacterData.Balanced(anchor, all, 30, _size)
            : all.Where(c => c.Name != anchor.Name);

        foreach (var c in src.OrderBy(_ => rng.Next()))
        {
            if (pool.Count >= _size) break;
            if (pool.All(p => p.Name != c.Name)) pool.Add(c);
        }

        pool = pool.OrderBy(_ => rng.Next()).ToList();
        _rounds.Clear();
        _champion = null;
        _rounds.Add(MakeRound(pool));

        _setup.IsVisible = false;
        _bracket.IsVisible = true;
        Render();
    }

    static List<Match> MakeRound(List<Character> fighters)
    {
        var list = new List<Match>();
        for (int i = 0; i + 1 < fighters.Count; i += 2)
            list.Add(new Match { A = fighters[i], B = fighters[i + 1] });
        return list;
    }

    void Reset()
    {
        _rounds.Clear();
        _champion = null;
        _bracket.IsVisible = false;
        _setup.IsVisible = true;
    }

    static string RoundName(int matchCount) => matchCount switch
    {
        1 => "Final",
        2 => "Semifinals",
        4 => "Quarterfinals",
        8 => "Round of 16",
        _ => $"Round ({matchCount} matches)"
    };

    bool Involves(Match m) => _mine != null && (m.A.Name == _mine.Name || m.B.Name == _mine.Name);

    void TryAdvance()
    {
        while (_champion == null && _rounds.Count > 0 && _rounds[^1].All(m => m.Winner != null))
        {
            var winners = _rounds[^1].Select(m => m.Winner!).ToList();
            if (winners.Count == 1)
            {
                _champion = winners[0];
                PlayerData.AddHistory("Tournament", $"🏆 {_champion.Name} won a {_rounds[0].Count * 2}-fighter tournament");
            }
            else _rounds.Add(MakeRound(winners));
        }
    }

    async Task PlayNext()
    {
        if (_champion != null || _rounds.Count == 0) return;
        var round = _rounds[^1];
        var m = round.FirstOrDefault(x => x.Winner == null && Involves(x)) ?? round.FirstOrDefault(x => x.Winner == null);
        if (m == null) { TryAdvance(); Render(); return; }

        await Navigation.PushAsync(new BattlePage(new List<Character> { m.A }, new List<Character> { m.B }, "Tournament",
            winnerIsA => m.Winner = winnerIsA ? m.A : m.B));
    }

    void SimMatch(Match m)
    {
        var res = BattleEngine.Run(m.A, m.B);
        m.Winner = res.WinnerIsA ? m.A : m.B;
        PlayerData.RecordResult(res.Winners.Select(c => c.Name), res.Losers.Select(c => c.Name),
            "Tournament", $"{m.A.Name} vs {m.B.Name}", addHistory: false);
    }

    void SimRound()
    {
        if (_champion != null || _rounds.Count == 0) return;
        foreach (var m in _rounds[^1].Where(x => x.Winner == null)) SimMatch(m);
        TryAdvance();
        Render();
    }

    void SimAll()
    {
        int guard = 0;
        while (_champion == null && _rounds.Count > 0 && guard++ < 10)
        {
            foreach (var m in _rounds[^1].Where(x => x.Winner == null)) SimMatch(m);
            TryAdvance();
        }
        Render();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_bracket.IsVisible)
        {
            TryAdvance();
            Render();
        }
    }

    void Render()
    {
        _matches.Children.Clear();
        _status.Text = _champion != null
            ? $"🏆 Champion: {_champion.Emoji} {_champion.Name}!"
            : $"{RoundName(_rounds[^1].Count)}";

        for (int r = 0; r < _rounds.Count; r++)
        {
            _matches.Children.Add(new Label
            {
                Text = RoundName(_rounds[r].Count),
                FontAttributes = FontAttributes.Bold,
                TextColor = Gold,
                Margin = new Thickness(0, 8, 0, 0)
            });
            foreach (var m in _rounds[r])
            {
                string star(Character c) => _mine != null && c.Name == _mine.Name ? "⭐ " : "";
                string line = $"{star(m.A)}{m.A.Emoji} {m.A.Name}  vs  {star(m.B)}{m.B.Emoji} {m.B.Name}";
                var stack = new VerticalStackLayout { Spacing = 2 };
                stack.Children.Add(new Label { Text = line, TextColor = Colors.White, FontSize = 14 });
                stack.Children.Add(new Label
                {
                    Text = m.Winner == null ? "⏳ Not played" : $"✅ Winner: {m.Winner.Name}",
                    TextColor = m.Winner == null ? Colors.Gray : Color.FromArgb("#2EC4B6"),
                    FontSize = 12
                });
                _matches.Children.Add(new Border
                {
                    Padding = 10,
                    BackgroundColor = Card,
                    Stroke = Colors.Transparent,
                    StrokeShape = new RoundRectangle { CornerRadius = 10 },
                    Content = stack
                });
            }
        }

        bool over = _champion != null;
        _playBtn.IsEnabled = !over;
        _simRoundBtn.IsEnabled = !over;
        _simAllBtn.IsEnabled = !over;
    }
}