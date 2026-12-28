namespace Questionable.Windows.ConfigComponents;

/// <summary>
/// porting-note: TC-only. The plugins that have a TC build on lilasrepo are installed from there; the international
/// builds upstream links to do not load on this client.
/// </summary>
internal static class LilasRepo
{
    internal static readonly Uri PluginMaster =
        new("https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json");

    /// <summary>Other addresses of the same list, in case the player added it with one of these.</summary>
    internal static readonly string[] Mirrors =
    [
        "https://github.com/lilasrepo/DalamudPlugins/raw/main/pluginmaster.json",
        "https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/refs/heads/main/pluginmaster.json",
        "https://github.com/lilasrepo/DalamudPlugins/raw/refs/heads/main/pluginmaster.json"
    ];

    /// <summary>InternalName to the name of the GitHub repository.</summary>
    private static readonly Dictionary<string, string> Repositories = new()
    {
        ["Artisan"] = "Artisan",
        ["AutoDuty"] = "AutoDuty",
        ["AutoRetainer"] = "AutoRetainer",
        ["BossMod"] = "ffxiv_bossmod",
        ["GatherChill"] = "Gather-Chill",
        ["Lifestream"] = "Lifestream",
        ["MappingTheRealm"] = "MappingTheRealm",
        ["NotificationMaster"] = "NotificationMaster",
        ["Stylist"] = "Stylist",
        ["TextAdvance"] = "TextAdvance",
        ["vsatisfy"] = "ffxiv_satisfy",
        ["WrathCombo"] = "WrathCombo"
    };

    internal static bool Has(string internalName) => Repositories.ContainsKey(internalName);

    internal static Uri? Website(string internalName)
        => Repositories.TryGetValue(internalName, out string? name) ? new Uri($"https://github.com/lilasrepo/{name}") : null;
}
