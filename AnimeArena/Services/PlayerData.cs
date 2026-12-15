using System.Text.Json;
using Microsoft.Maui.Storage;

namespace AnimeArena.Services;

public class WinLoss
{
    public int W { get; set; }
    public int L { get; set; }
    public string Text => $"{W}W - {L}L";
}

public class HistoryEntry
{
    public DateTime When { get; set; }
    public string Mode { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Display => $"{When:MMM d, HH:mm}  •  {Mode}\n{Summary}";
}

// Favorites, recents, win/loss records and battle history, saved between launches.
public static class PlayerData
{
    static readonly List<string> _favs;
    static readonly List<string> _recents;
    static readonly Dictionary<string, WinLoss> _records;
    static readonly List<HistoryEntry> _history;

    static PlayerData()
    {
        _favs = Load<List<string>>("favs") ?? new();
        _recents = Load<List<string>>("recents") ?? new();
        _records = Load<Dictionary<string, WinLoss>>("records") ?? new();
        _history = Load<List<HistoryEntry>>("history") ?? new();
    }

    static T? Load<T>(string key)
    {
        try
        {
            var s = Preferences.Default.Get(key, "");
            return string.IsNullOrEmpty(s) ? default : JsonSerializer.Deserialize<T>(s);
        }
        catch { return default; }
    }

    static void Save(string key, object value)
    {
        try { Preferences.Default.Set(key, JsonSerializer.Serialize(value)); } catch { }
    }

    // ---- Favorites ----
    public static IReadOnlyList<string> Favorites => _favs;
    public static bool IsFavorite(string name) => _favs.Contains(name);

    public static void ToggleFavorite(string name)
    {
        if (!_favs.Remove(name)) _favs.Add(name);
        Save("favs", _favs);
    }

    // ---- Recents ----
    public static IReadOnlyList<string> Recents => _recents;

    public static void AddRecent(string name)
    {
        _recents.Remove(name);
        _recents.Insert(0, name);
        if (_recents.Count > 12) _recents.RemoveRange(12, _recents.Count - 12);
        Save("recents", _recents);
    }

    // ---- Records & history ----
    public static WinLoss GetRecord(string name)
        => _records.TryGetValue(name, out var r) ? r : new WinLoss();

    public static void RecordResult(IEnumerable<string> winners, IEnumerable<string> losers,
        string mode, string summary, bool addHistory = true)
    {
        foreach (var w in winners)
        {
            if (!_records.TryGetValue(w, out var r)) _records[w] = r = new WinLoss();
            r.W++;
        }
        foreach (var l in losers)
        {
            if (!_records.TryGetValue(l, out var r)) _records[l] = r = new WinLoss();
            r.L++;
        }
        Save("records", _records);
        if (addHistory) AddHistory(mode, summary);
    }

    public static void AddHistory(string mode, string summary)
    {
        _history.Insert(0, new HistoryEntry { When = DateTime.Now, Mode = mode, Summary = summary });
        if (_history.Count > 100) _history.RemoveRange(100, _history.Count - 100);
        Save("history", _history);
    }

    public static IReadOnlyList<HistoryEntry> History => _history;

    public static List<(string Name, int W, int L)> TopFighters(int count)
        => _records.Select(kv => (kv.Key, kv.Value.W, kv.Value.L))
                   .OrderByDescending(x => x.W).ThenBy(x => x.L)
                   .Take(count).ToList();

    public static void ClearHistory()
    {
        _history.Clear();
        _records.Clear();
        Save("history", _history);
        Save("records", _records);
    }
}