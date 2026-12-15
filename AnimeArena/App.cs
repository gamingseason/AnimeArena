using AnimeArena.Pages;

namespace AnimeArena;

public class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var nav = new NavigationPage(new SeriesPage(null))
        {
            BarBackgroundColor = Color.FromArgb("#14152B"),
            BarTextColor = Colors.White
        };
        return new Window(nav);
    }
}