using AnimeArena.Models;
using AnimeArena.Services;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Layouts;

namespace AnimeArena.Pages;

public class BattlePage : ContentPage
{
    static readonly Color Card = Color.FromArgb("#1E2040");
    static readonly Color Gold = Color.FromArgb("#FFD60A");

    List<Character> _teamA, _teamB;
    readonly string _mode;
    readonly Action<bool>? _onFinished;

    readonly FighterPanel _panelA, _panelB;
    readonly Label _stripA, _stripB, _roundLabel, _winner;
    readonly VerticalStackLayout _log = new() { Spacing = 8, Padding = new Thickness(12, 4) };
    readonly ScrollView _scroll;
    readonly Button _fight, _speedBtn, _skipBtn;
    readonly HorizontalStackLayout _controls;
    readonly FlexLayout _post;

    int _idxA, _idxB;
    int _speed = 1;
    bool _skip, _running;

    public BattlePage(Character a, Character b)
        : this(new List<Character> { a }, new List<Character> { b }, "1v1", null) { }

    public BattlePage(List<Character> teamA, List<Character> teamB, string mode, Action<bool>? onFinished)
    {
        _teamA = teamA; _teamB = teamB; _mode = mode; _onFinished = onFinished;
        Title = mode == "1v1" ? "Battle" : mode == "Tournament" ? "Tournament Match" : "Team Battle";
        BackgroundColor = Color.FromArgb("#0F1020");

        _panelA = new FighterPanel(teamA[0]);
        _panelB = new FighterPanel(teamB[0]);

        var top = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 8,
            Padding = new Thickness(12, 8)
        };
        top.Add(_panelA, 0);
        top.Add(new Label { Text = "VS", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#E63946"), VerticalOptions = LayoutOptions.Center }, 1);
        top.Add(_panelB, 2);

        _stripA = new Label { FontSize = 14, HorizontalTextAlignment = TextAlignment.Center, TextColor = Colors.White };
        _stripB = new Label { FontSize = 14, HorizontalTextAlignment = TextAlignment.Center, TextColor = Colors.White };
        var strips = new Grid
        {
            IsVisible = teamA.Count > 1 || teamB.Count > 1,
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) },
            Padding = new Thickness(12, 0)
        };
        strips.Add(_stripA, 0);
        strips.Add(_stripB, 1);

        _roundLabel = new Label { Text = "Ready?", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Colors.White, HorizontalTextAlignment = TextAlignment.Center };
        _winner = new Label
        {
            IsVisible = false,
            FontSize = 22,
            FontAttributes = FontAttributes.Bold,
            TextColor = Gold,
            HorizontalTextAlignment = TextAlignment.Center,
            Margin = new Thickness(12, 4)
        };

        _speedBtn = SmallButton("⏩ 1x", "#4361EE");
        _speedBtn.Clicked += (_, _) =>
        {
            _speed = _speed == 1 ? 2 : _speed == 2 ? 4 : 1;
            _speedBtn.Text = $"⏩ {_speed}x";
        };
        _skipBtn = SmallButton("⏭ Skip to result", "#6C757D");
        _skipBtn.Clicked += (_, _) => _skip = true;
        _controls = new HorizontalStackLayout
        {
            Spacing = 10,
            HorizontalOptions = LayoutOptions.Center,
            IsVisible = false,
            Children = { _speedBtn, _skipBtn }
        };

        _scroll = new ScrollView { Content = _log };

        _fight = new Button { Text = "⚔️ Start Battle", BackgroundColor = Color.FromArgb("#E63946"), TextColor = Colors.White, CornerRadius = 12 };
        _fight.Clicked += async (_, _) => await RunBattleAsync();

        _post = new FlexLayout { Wrap = FlexWrap.Wrap, JustifyContent = FlexJustify.Center, IsVisible = false };

        var bottom = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(16, 8, 16, 16), Children = { _fight, _post } };

        var root = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Auto)
            }
        };
        root.Add(top, 0, 0);
        root.Add(strips, 0, 1);
        root.Add(_roundLabel, 0, 2);
        root.Add(_winner, 0, 3);
        root.Add(_controls, 0, 4);
        root.Add(_scroll, 0, 5);
        root.Add(bottom, 0, 6);
        Content = root;

        BuildPostButtons();
        ResetArena();
    }

    // ---------- setup / compare ----------

    static Button SmallButton(string text, string color) => new()
    {
        Text = text,
        BackgroundColor = Color.FromArgb(color),
        TextColor = Colors.White,
        CornerRadius = 10,
        HeightRequest = 38,
        Padding = new Thickness(14, 0),
        FontSize = 13
    };

    void ResetArena()
    {
        _idxA = _idxB = 0;
        _panelA.SetFighter(_teamA[0]);
        _panelB.SetFighter(_teamB[0]);
        UpdateStrips();
        _roundLabel.Text = "Ready?";
        _winner.IsVisible = false;
        _controls.IsVisible = false;
        _post.IsVisible = false;
        _fight.IsVisible = true;
        _fight.IsEnabled = true;
        _fight.Text = "⚔️ Start Battle";
        _log.Children.Clear();
        _log.Children.Add(BuildCompare());
    }

    View BuildCompare()
    {
        bool team = _teamA.Count > 1 || _teamB.Count > 1;
        var stats = new (string Name, Func<Character, double> Get)[]
        {
            ("HP", c => c.Hp), ("Attack", c => c.Attack), ("Defense", c => c.Defense),
            ("Speed", c => c.Speed), ("Special", c => c.Special), ("Crit %", c => c.Crit),
            ("Evasion %", c => c.Evasion), ("Power", c => c.Power)
        };

        var grid = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) },
            RowSpacing = 6,
            ColumnSpacing = 8
        };

        string Head(List<Character> t) => t.Count == 1
            ? $"{t[0].Emoji} {t[0].Name}\nTier {t[0].Tier}"
            : string.Join(" ", t.Select(c => c.Emoji)) + "\n" + string.Join(", ", t.Select(c => c.Name));

        grid.Add(new Label { Text = Head(_teamA), TextColor = Colors.White, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center }, 0, 0);
        grid.Add(new Label { Text = "", WidthRequest = 70 }, 1, 0);
        grid.Add(new Label { Text = Head(_teamB), TextColor = Colors.White, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center }, 2, 0);

        int row = 1;
        foreach (var (name, get) in stats)
        {
            double va = _teamA.Average(get), vb = _teamB.Average(get);
            bool aBetter = va > vb, bBetter = vb > va;
            grid.Add(new Label
            {
                Text = Math.Round(va).ToString(),
                HorizontalTextAlignment = TextAlignment.Center,
                TextColor = aBetter ? Gold : Colors.LightGray,
                FontAttributes = aBetter ? FontAttributes.Bold : FontAttributes.None
            }, 0, row);
            grid.Add(new Label { Text = name, TextColor = Colors.Gray, FontSize = 12, HorizontalTextAlignment = TextAlignment.Center }, 1, row);
            grid.Add(new Label
            {
                Text = Math.Round(vb).ToString(),
                HorizontalTextAlignment = TextAlignment.Center,
                TextColor = bBetter ? Gold : Colors.LightGray,
                FontAttributes = bBetter ? FontAttributes.Bold : FontAttributes.None
            }, 2, row);
            row++;
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        }
        grid.RowDefinitions.Insert(0, new RowDefinition(GridLength.Auto));

        return new Border
        {
            Padding = 12,
            BackgroundColor = Card,
            Stroke = Colors.Transparent,
            StrokeShape = new RoundRectangle { CornerRadius = 12 },
            Content = new VerticalStackLayout
            {
                Spacing = 8,
                Children =
                {
                    new Label
                    {
                        Text = team ? "📊 Team comparison (averages)" : "📊 Matchup preview",
                        TextColor = Gold, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center
                    },
                    grid
                }
            }
        };
    }

    void BuildPostButtons()
    {
        _post.Children.Clear();
        void Add(string text, string color, Func<Task> action)
        {
            var b = SmallButton(text, color);
            b.Margin = new Thickness(4);
            b.Clicked += async (_, _) => await action();
            _post.Children.Add(b);
        }

        if (_mode == "Tournament")
        {
            Add("✅ Back to bracket", "#2A9D8F", () => Navigation.PopAsync());
            return;
        }

        Add("🔁 Rematch", "#E63946", RunBattleAsync);
        Add("🔄 Swap sides", "#4361EE", () => { SwapSides(); return Task.CompletedTask; });
        if (_teamA.Count == 1 && _teamB.Count == 1)
        {
            Add("🎯 New opponent for A", "#7209B7", () => Navigation.PushAsync(new SeriesPage(_teamA[0])));
            Add("🎯 New opponent for B", "#7209B7", () => Navigation.PushAsync(new SeriesPage(_teamB[0])));
        }
        Add("🏠 Home", "#6C757D", () => Navigation.PopToRootAsync());
    }

    void SwapSides()
    {
        (_teamA, _teamB) = (_teamB, _teamA);
        BuildPostButtons();
        ResetArena();
    }

    void UpdateStrips()
    {
        _stripA.Text = Strip(_teamA, _idxA);
        _stripB.Text = Strip(_teamB, _idxB);
    }

    static string Strip(List<Character> team, int active)
        => string.Join(" ", team.Select((c, i) => i < active ? "💀" : i == active ? $"[{c.Emoji}]" : c.Emoji));

    // ---------- battle playback ----------

    async Task Pause(int ms)
    {
        if (_skip) return;
        await Task.Delay(Math.Max(1, ms / _speed));
    }

    static void Buzz()
    {
        try { HapticFeedback.Default.Perform(HapticFeedbackType.LongPress); } catch { }
    }

    async Task RunBattleAsync()
    {
        if (_running) return;
        _running = true;
        _skip = false;

        _fight.IsVisible = false;
        _post.IsVisible = false;
        _winner.IsVisible = false;
        _controls.IsVisible = true;
        _log.Children.Clear();
        _idxA = _idxB = 0;
        _panelA.SetFighter(_teamA[0]);
        _panelB.SetFighter(_teamB[0]);
        UpdateStrips();

        var result = BattleEngine.Run(_teamA, _teamB);
        await Pause(400);

        foreach (var round in result.Rounds)
        {
            _roundLabel.Text = $"Round {round.Number}";
            await Pause(500);

            var card = new VerticalStackLayout { Spacing = 3 };
            card.Children.Add(new Label { Text = $"Round {round.Number}", FontAttributes = FontAttributes.Bold, TextColor = Gold });
            _log.Children.Add(new Border
            {
                Padding = 10,
                BackgroundColor = Card,
                Stroke = Colors.Transparent,
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                Content = card
            });

            foreach (var ev in round.Events)
            {
                var defender = ev.AttackerIsA ? _panelB : _panelA;
                card.Children.Add(new Label { Text = ev.Text, TextColor = Colors.White, FontSize = 14 });

                if (ev.Dodged)
                {
                    _ = defender.FloatAsync("MISS", Colors.LightGray, 22, !_skip);
                }
                else
                {
                    _ = defender.FloatAsync(ev.Crit ? $"CRIT -{ev.Damage}!" : $"-{ev.Damage}",
                        ev.Crit ? Gold : Colors.White, ev.Crit ? 26 : 20, !_skip);
                    if (!_skip)
                    {
                        _ = defender.ShakeAsync();
                        if (ev.Crit) _ = defender.FlashAsync();
                        if (ev.Crit || ev.Damage >= 70) Buzz();
                    }
                }

                await Task.WhenAll(_panelA.SetHpAsync(ev.HpA, !_skip), _panelB.SetHpAsync(ev.HpB, !_skip));
                await Pause(550);
            }

            card.Children.Add(new Label
            {
                Text = $"❤️ {round.ActiveA.Name}: {round.HpA}/{round.ActiveA.Hp}   |   {round.ActiveB.Name}: {round.HpB}/{round.ActiveB.Hp}",
                TextColor = Colors.LightGray,
                FontSize = 12
            });
            foreach (var note in round.Notes)
                card.Children.Add(new Label { Text = note, TextColor = Color.FromArgb("#FF8FAB"), FontAttributes = FontAttributes.Bold });

            if (round.NextA != null) { _idxA++; _panelA.SetFighter(round.NextA); }
            if (round.NextB != null) { _idxB++; _panelB.SetFighter(round.NextB); }
            if (round.Notes.Count > 0)
            {
                if (round.NextA == null && round.HpA <= 0) _idxA = _teamA.Count;
                if (round.NextB == null && round.HpB <= 0) _idxB = _teamB.Count;
                UpdateStrips();
            }

            await _scroll.ScrollToAsync(_log, ScrollToPosition.End, !_skip);
            await Pause(500);
        }

        // ----- finish -----
        var winners = result.Winners;
        string winnerName = winners.Count == 1 ? winners[0].Name : (result.WinnerIsA ? "Team A" : "Team B");
        _roundLabel.Text = "Battle over!";
        _winner.Text = winners.Count == 1
            ? $"🏆 {winners[0].Emoji} {winners[0].Name} wins!"
            : $"🏆 {winnerName} wins!\n{string.Join(", ", winners.Select(c => c.Name))}";
        if (result.WonByDecision) _winner.Text += "\n(by decision)";
        _winner.IsVisible = true;

        string sideA = _teamA.Count == 1 ? _teamA[0].Name : "Team " + string.Join("/", _teamA.Select(c => c.Name));
        string sideB = _teamB.Count == 1 ? _teamB[0].Name : "Team " + string.Join("/", _teamB.Select(c => c.Name));
        string summary = $"{sideA} vs {sideB} — {winnerName} wins ({result.Rounds.Count} rounds)";
        PlayerData.RecordResult(result.Winners.Select(c => c.Name), result.Losers.Select(c => c.Name), _mode, summary);

        _controls.IsVisible = false;
        _post.IsVisible = true;
        _running = false;
        _onFinished?.Invoke(result.WinnerIsA);
    }

    // ---------- fighter panel with floating numbers / shake / flash ----------

    class FighterPanel : Grid
    {
        readonly Border _card;
        readonly Grid _overlay = new() { InputTransparent = true, CascadeInputTransparent = true };
        readonly Label _emoji, _name, _hp;
        readonly ProgressBar _bar;
        Character _c;

        public FighterPanel(Character c)
        {
            _c = c;
            _emoji = new Label { FontSize = 40, HorizontalTextAlignment = TextAlignment.Center };
            _name = new Label { FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center, LineBreakMode = LineBreakMode.TailTruncation };
            _bar = new ProgressBar { Progress = 1, ProgressColor = Color.FromArgb("#2EC4B6") };
            _hp = new Label { TextColor = Colors.White, FontSize = 12, HorizontalTextAlignment = TextAlignment.Center };

            _card = new Border
            {
                Padding = 10,
                BackgroundColor = Card,
                StrokeThickness = 2,
                StrokeShape = new RoundRectangle { CornerRadius = 12 },
                Content = new VerticalStackLayout { Spacing = 4, Children = { _emoji, _name, _bar, _hp } }
            };
            Children.Add(_card);
            Children.Add(_overlay);
            SetFighter(c);
        }

        public void SetFighter(Character c)
        {
            _c = c;
            _emoji.Text = c.Emoji;
            _name.Text = c.Name;
            _name.TextColor = Color.FromArgb(c.Color);
            _card.Stroke = Color.FromArgb(c.Color);
            _bar.Progress = 1;
            _bar.ProgressColor = Color.FromArgb("#2EC4B6");
            _hp.Text = $"{c.Hp}/{c.Hp}";
        }

        public async Task SetHpAsync(int hp, bool animate)
        {
            double pct = Math.Clamp((double)hp / _c.Hp, 0, 1);
            _bar.ProgressColor = Color.FromArgb(pct > 0.5 ? "#2EC4B6" : pct > 0.25 ? "#FFD60A" : "#E63946");
            _hp.Text = $"{hp}/{_c.Hp}";
            if (animate) await _bar.ProgressTo(pct, 350, Easing.CubicOut);
            else _bar.Progress = pct;
        }

        public async Task FloatAsync(string text, Color color, double size, bool animate)
        {
            if (!animate) return;
            try
            {
                var l = new Label
                {
                    Text = text,
                    TextColor = color,
                    FontSize = size,
                    FontAttributes = FontAttributes.Bold,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    InputTransparent = true
                };
                _overlay.Children.Add(l);
                await Task.WhenAll(l.TranslateTo(0, -70, 700, Easing.CubicOut), l.FadeTo(0, 700));
                _overlay.Children.Remove(l);
            }
            catch { }
        }

        public async Task ShakeAsync()
        {
            try
            {
                await _card.TranslateTo(-8, 0, 40);
                await _card.TranslateTo(8, 0, 40);
                await _card.TranslateTo(-5, 0, 40);
                await _card.TranslateTo(0, 0, 40);
            }
            catch { }
        }

        public async Task FlashAsync()
        {
            try
            {
                var original = _card.BackgroundColor;
                _card.BackgroundColor = Color.FromArgb("#FFF3B0");
                await Task.Delay(90);
                _card.BackgroundColor = original;
            }
            catch { }
        }
    }
}