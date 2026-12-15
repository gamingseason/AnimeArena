using AnimeArena.Models;
using AnimeArena.Services;
using Microsoft.Maui.Controls.Shapes;

namespace AnimeArena.Pages;

public class SeriesInfo
{
    public string? Key { get; init; }          // null = all characters
    public string Name { get; init; } = "";
    public string Emoji { get; init; } = "";
    public string CountText { get; init; } = "";
}

public class SeriesPage : ContentPage
{
    static readonly Color Bg = Color.FromArgb("#0F1020");
    static readonly Color Card = Color.FromArgb("#1E2040");

    readonly Character? _first;
    readonly SearchBar _search;
    readonly CollectionView _grid;
    bool _balanced;

    public SeriesPage(Character? first)
    {
        _first = first;
        Title = first == null ? "Choose Your Fighter" : "Choose Your Opponent";
        BackgroundColor = Bg;

        var banner = new Label
        {
            IsVisible = first != null,
            Text = first == null ? "" : $"Your fighter: {first.Emoji} {first.Name}  —  now pick an opponent",
            TextColor = Color.FromArgb("#FFD60A"),
            FontAttributes = FontAttributes.Bold,
            HorizontalTextAlignment = TextAlignment.Center,
            Margin = new Thickness(12, 8, 12, 0)
        };

        var hint = new Label
        {
            Text = "Pick a series, or search for a series or character",
            TextColor = Colors.Gray,
            FontSize = 13,
            HorizontalTextAlignment = TextAlignment.Center
        };

        _search = new SearchBar
        {
            Placeholder = "Search series or character...",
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

        var balanceSwitch = new Switch { OnColor = Color.FromArgb("#7209B7") };
        balanceSwitch.Toggled += (_, e) => _balanced = e.Value;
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

        _grid = new CollectionView
        {
            SelectionMode = SelectionMode.Single,
            Margin = new Thickness(12, 0),
            ItemsLayout = new GridItemsLayout(2, ItemsLayoutOrientation.Vertical)
            {
                HorizontalItemSpacing = 10,
                VerticalItemSpacing = 10
            },
            ItemTemplate = new DataTemplate(BuildCard),
            EmptyView = new Label
            {
                Text = "No matches found",
                TextColor = Colors.Gray,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalOptions = LayoutOptions.Center
            }
        };
        _grid.SelectionChanged += async (_, e) =>
        {
            if (e.CurrentSelection.FirstOrDefault() is SeriesInfo si)
            {
                _grid.SelectedItem = null;
                await Navigation.PushAsync(new SelectPage(_first, si.Key, null, _balanced));
            }
        };

        var root = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star),
            },
            RowSpacing = 8
        };
        root.Add(banner, 0, 0);
        root.Add(hint, 0, 1);
        root.Add(searchRow, 0, 2);
        root.Add(balanceRow, 0, 3);
        root.Add(_grid, 0, 4);
        Content = root;

        Refresh();
    }

    View BuildCard()
    {
        var emoji = new Label { FontSize = 36, HorizontalTextAlignment = TextAlignment.Center };
        emoji.SetBinding(Label.TextProperty, nameof(SeriesInfo.Emoji));

        var name = new Label
        {
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.White,
            HorizontalTextAlignment = TextAlignment.Center,
            LineBreakMode = LineBreakMode.WordWrap
        };
        name.SetBinding(Label.TextProperty, nameof(SeriesInfo.Name));

        var count = new Label { FontSize = 11, TextColor = Colors.Gray, HorizontalTextAlignment = TextAlignment.Center };
        count.SetBinding(Label.TextProperty, nameof(SeriesInfo.CountText));

        return new Border
        {
            HeightRequest = 125,
            Padding = 10,
            BackgroundColor = Card,
            Stroke = Colors.Transparent,
            StrokeShape = new RoundRectangle { CornerRadius = 14 },
            Content = new VerticalStackLayout
            {
                Spacing = 4,
                VerticalOptions = LayoutOptions.Center,
                Children = { emoji, name, count }
            }
        };
    }

    void Refresh()
    {
        var q = (_search.Text ?? "").Trim();
        var items = new List<SeriesInfo>();

        if (q.Length == 0)
        {
            items.Add(new SeriesInfo
            {
                Key = null,
                Name = "All Characters",
                Emoji = "🌟",
                CountText = $"{CharacterData.All.Count} characters"
            });
        }

        foreach (var series in CharacterData.SeriesList.OrderBy(s => s))
        {
            var chars = CharacterData.All.Where(c => c.Series == series).ToList();
            bool match = q.Length == 0
                || series.Contains(q, StringComparison.OrdinalIgnoreCase)
                || chars.Any(c => c.Name.Contains(q, StringComparison.OrdinalIgnoreCase));
            if (!match) continue;

            items.Add(new SeriesInfo
            {
                Key = series,
                Name = series,
                Emoji = chars[0].Emoji,
                CountText = $"{chars.Count} characters"
            });
        }

        _grid.ItemsSource = items;
    }

    async void OnRandom(object? sender, EventArgs e)
    {
        var pool = (_balanced && _first != null
            ? CharacterData.Balanced(_first, CharacterData.All)
            : CharacterData.All.Where(c => _first == null || c.Name != _first.Name)).ToList();
        if (pool.Count == 0) return;
        var pick = pool[Random.Shared.Next(pool.Count)];
        await Navigation.PushAsync(new SelectPage(_first, pick.Series, pick, _balanced));
    }
}