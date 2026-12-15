using AnimeArena.Models;
using AnimeArena.Services;
using Microsoft.Maui.Controls.Shapes;

namespace AnimeArena.Pages;

// Step 2: pick a character from one series (or from all characters when series is null).
public class SelectPage : ContentPage
{
    static readonly Color Bg = Color.FromArgb("#0F1020");
    static readonly Color Card = Color.FromArgb("#1E2040");

    readonly Character? _first;
    readonly string? _series;
    readonly SearchBar _search;
    readonly CollectionView _list;
    readonly VerticalStackLayout _detail = new() { Spacing = 10, Padding = new Thickness(16, 8) };
    readonly Button _confirm;
    List<Character> _visible = new();
    bool _balanced;
    Character? _selected;

    public SelectPage(Character? first, string? series = null, Character? preselect = null, bool balanced = false)
    {
        _first = first;
        _series = series;
        _balanced = balanced && first != null;
        Title = series ?? "All Characters";
        BackgroundColor = Bg;

        _list = new CollectionView
        {
            SelectionMode = SelectionMode.Single,
            HeightRequest = 120,
            ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Horizontal) { ItemSpacing = 8 },
            ItemTemplate = new DataTemplate(BuildCard),
            Margin = new Thickness(12, 0),
            EmptyView = new Label
            {
                Text = "No characters found",
                TextColor = Colors.Gray,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalOptions = LayoutOptions.Center
            }
        };
        _list.SelectionChanged += (_, e) =>
        {
            _selected = e.CurrentSelection.FirstOrDefault() as Character;
            ShowDetail();
        };

        _confirm = new Button
        {
            Text = "Select a character",
            IsEnabled = false,
            Margin = new Thickness(16, 8, 16, 16),
            BackgroundColor = Color.FromArgb("#E63946"),
            TextColor = Colors.White,
            CornerRadius = 12
        };
        _confirm.Clicked += OnConfirm;

        _search = new SearchBar
        {
            Placeholder = "Search name, move or keyword...",
            TextColor = Colors.White,
            PlaceholderColor = Colors.Gray,
            BackgroundColor = Colors.Transparent
        };
        _search.TextChanged += (_, _) => Refresh();

        var random = new Button
        {
            Text = "🎲 Random",
            BackgroundColor = Color.FromArgb("#7209B7"),
            TextColor = Colors.White,
            CornerRadius = 12,
            HeightRequest = 44,
            Padding = new Thickness(12, 0),
            Margin = new Thickness(0, 0, 12, 0)
        };
        random.Clicked += OnRandom;

        var searchRow = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
            Margin = new Thickness(4, 0, 0, 0)
        };
        searchRow.Add(_search, 0);
        searchRow.Add(random, 1);

        var balanceSwitch = new Switch { IsToggled = _balanced, OnColor = Color.FromArgb("#7209B7") };
        balanceSwitch.Toggled += (_, e) => { _balanced = e.Value; Refresh(); };
        var balanceRow = new HorizontalStackLayout
        {
            IsVisible = first != null,
            Spacing = 10,
            Margin = new Thickness(16, 0),
            Children =
            {
                new Label { Text = "⚖️ Balanced matchups (similar power)", TextColor = Colors.LightGray, VerticalOptions = LayoutOptions.Center },
                balanceSwitch
            }
        };

        var banner = new Label
        {
            IsVisible = first != null,
            Text = first == null ? "" : $"Your fighter: {first.Emoji} {first.Name}  —  now pick an opponent",
            TextColor = Color.FromArgb("#FFD60A"),
            FontAttributes = FontAttributes.Bold,
            HorizontalTextAlignment = TextAlignment.Center,
            Margin = new Thickness(12, 8, 12, 0)
        };

        var grid = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Auto),
            },
            RowSpacing = 8
        };
        grid.Add(banner, 0, 0);
        grid.Add(searchRow, 0, 1);
        grid.Add(balanceRow, 0, 2);
        grid.Add(_list, 0, 3);
        grid.Add(new ScrollView { Content = _detail }, 0, 4);
        grid.Add(_confirm, 0, 5);
        Content = grid;

        Refresh();

        if (preselect != null)
        {
            Dispatcher.Dispatch(() =>
            {
                _list.SelectedItem = preselect;
                _list.ScrollTo(preselect, position: ScrollToPosition.Center, animate: false);
            });
        }
    }

    View BuildCard()
    {
        var emoji = new Label { FontSize = 34, HorizontalOptions = LayoutOptions.Center };
        emoji.SetBinding(Label.TextProperty, nameof(Character.Emoji));
        var name = new Label { FontSize = 12, TextColor = Colors.White, HorizontalTextAlignment = TextAlignment.Center };
        name.SetBinding(Label.TextProperty, nameof(Character.Name));

        var tier = new Label { FontSize = 11, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center };
        tier.SetBinding(Label.TextProperty, nameof(Character.Tier));
        tier.SetBinding(Label.TextColorProperty, nameof(Character.TierColor));

        return new Border
        {
            WidthRequest = 92,
            Padding = 8,
            BackgroundColor = Card,
            Stroke = Colors.Transparent,
            StrokeShape = new RoundRectangle { CornerRadius = 12 },
            Content = new VerticalStackLayout { Spacing = 2, Children = { emoji, name, tier } }
        };
    }

    void Refresh()
    {
        var q = (_search.Text ?? "").Trim();
        _visible = CharacterData.All
            .Where(c => _series == null || c.Series == _series)
            .Where(c => q.Length == 0
                || c.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                || c.Series.Contains(q, StringComparison.OrdinalIgnoreCase)
                || c.Summary.Contains(q, StringComparison.OrdinalIgnoreCase)
                || c.SpecialMove.Contains(q, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (_balanced && _first != null)
            _visible = CharacterData.Balanced(_first, _visible).ToList();
        _list.SelectedItem = null;
        _list.ItemsSource = _visible;
    }

    void OnRandom(object? sender, EventArgs e)
    {
        var pool = _visible.Where(c => _first == null || c.Name != _first.Name).ToList();
        if (pool.Count == 0) return;
        var pick = pool[Random.Shared.Next(pool.Count)];
        _list.SelectedItem = pick;
        _list.ScrollTo(pick, position: ScrollToPosition.Center, animate: true);
    }

    void ShowDetail()
    {
        _detail.Children.Clear();
        if (_selected == null)
        {
            _confirm.IsEnabled = false;
            _confirm.Text = "Select a character";
            return;
        }

        var c = _selected;
        var accent = Color.FromArgb(c.Color);

        _detail.Children.Add(new Label
        {
            Text = $"{c.Emoji} {c.Name}",
            FontSize = 28,
            FontAttributes = FontAttributes.Bold,
            TextColor = accent
        });
        _detail.Children.Add(new Label { Text = c.Series, FontSize = 13, TextColor = Colors.Gray });
        _detail.Children.Add(new Label
        {
            Text = $"Tier {c.Tier}  •  Power {c.Power}",
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            TextColor = c.TierColor
        });
        _detail.Children.Add(new Label { Text = c.Summary, FontSize = 15, TextColor = Colors.White });
        _detail.Children.Add(new Label
        {
            Text = $"✨ Signature move: {c.SpecialMove}",
            FontSize = 14,
            TextColor = Color.FromArgb("#FFD60A")
        });

        _detail.Children.Add(StatRow("HP", c.Hp, 340, accent));
        _detail.Children.Add(StatRow("Attack", c.Attack, 135, accent));
        _detail.Children.Add(StatRow("Defense", c.Defense, 110, accent));
        _detail.Children.Add(StatRow("Speed", c.Speed, 130, accent));
        _detail.Children.Add(StatRow("Special", c.Special, 140, accent));
        _detail.Children.Add(StatRow("Crit %", c.Crit, 30, accent));
        _detail.Children.Add(StatRow("Evasion %", c.Evasion, 30, accent));

        _confirm.IsEnabled = true;
        _confirm.Text = _first == null ? $"Choose {c.Name} as my fighter" : $"⚔️ Fight {_first.Name} vs {c.Name}!";
    }

    public static View StatRow(string name, int value, int max, Color color)
    {
        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(new GridLength(80)),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(new GridLength(40))
            },
            ColumnSpacing = 8
        };
        grid.Add(new Label { Text = name, TextColor = Colors.LightGray, VerticalOptions = LayoutOptions.Center }, 0);
        grid.Add(new ProgressBar
        {
            Progress = Math.Min(1.0, (double)value / max),
            ProgressColor = color,
            VerticalOptions = LayoutOptions.Center
        }, 1);
        grid.Add(new Label
        {
            Text = value.ToString(),
            TextColor = Colors.White,
            HorizontalTextAlignment = TextAlignment.End,
            VerticalOptions = LayoutOptions.Center
        }, 2);
        return grid;
    }

    async void OnConfirm(object? sender, EventArgs e)
    {
        if (_selected == null) return;

        if (_first == null)
        {
            // Fighter chosen -> go pick the opponent's series.
            await Navigation.PushAsync(new SeriesPage(_selected));
        }
        else if (_first.Name == _selected.Name)
        {
            await DisplayAlert("Pick someone else", "Your opponent can't be the same character.", "OK");
        }
        else
        {
            await Navigation.PushAsync(new BattlePage(_first, _selected));
        }
    }
}