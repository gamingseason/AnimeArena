namespace AnimeArena.Pages;

public static class NavHelper
{
    // Pops pages until `target` is on top.
    public static async Task PopBackTo(INavigation nav, Page target)
    {
        while (nav.NavigationStack.Count > 1 && nav.NavigationStack.LastOrDefault() != target)
            await nav.PopAsync();
    }
}