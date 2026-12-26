using System.Runtime.InteropServices;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.UI.Info;
using Achievement = FFXIVClientStructs.FFXIV.Client.Game.UI.Achievement;

namespace Questionable.Functions;

// porting-note(api13): functions CS 6966 does not name. The signatures are upstream ClientStructs' own; each has one hit in the
// TC client (2026.11.05) and the function there has the same instructions as the international one.
internal static unsafe class TcGameFunctions
{
    private delegate byte InstanceCall(void* self);
    private delegate byte StaticCall();

    private static readonly Lazy<InstanceCall?> RaceChocoboRequest =
        Find<InstanceCall>("48 83 EC 38 C7 41 04 01 00 00 00 45 33 C9 B9 6C 07 00 00");
    private static readonly Lazy<InstanceCall?> AchievementRequest =
        Find<InstanceCall>("E8 ?? ?? ?? ?? 8B C3 48 8B 5C 24 ?? 48 8B 74 24 ?? 48 83 C4 20 5F C3 83 F8 02");
    private static readonly Lazy<InstanceCall?> PartyLeave =
        Find<InstanceCall>("48 89 5C 24 ?? 56 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 48 8B F1 48 8B 0D");
    private static readonly Lazy<InstanceCall?> PartyDisband =
        Find<InstanceCall>("E8 ?? ?? ?? ?? 40 88 B7 ?? ?? ?? ?? EB 0B C6 87 ?? ?? ?? ?? ??");
    private static readonly Lazy<StaticCall?> InParty = Find<StaticCall>("E8 ?? ?? ?? ?? 88 9F ?? ?? ?? ?? 0F B6 F0");
    private static readonly Lazy<StaticCall?> PartyLeader = Find<StaticCall>("E8 ?? ?? ?? ?? 84 C0 75 3F 33 D2");

    private static Lazy<T?> Find<T>(string signature) where T : Delegate => new(() =>
    {
        if (Svc.SigScanner.TryScanText(signature, out nint address))
            return Marshal.GetDelegateForFunctionPointer<T>(address);
        Svc.Log.Warning($"Game function not found: {signature}");
        return null;
    });

    // RaceChocoboManager.State (+0x4) is 0 until the data was requested.
    internal static void RequestRaceChocobo(RaceChocoboManager* manager)
    {
        if (*(int*)((byte*)manager + 0x4) == 0)
            RaceChocoboRequest.Value?.Invoke(manager);
    }

    internal static void RequestCompletedAchievements() => AchievementRequest.Value?.Invoke(Achievement.Instance());

    internal static bool IsInParty() => InParty.Value is { } call && call() != 0;
    internal static bool IsPartyLeader() => PartyLeader.Value is { } call && call() != 0;
    internal static bool LeaveParty() => PartyLeave.Value is { } call && call(InfoProxyPartyMember.Instance()) != 0;
    internal static bool DisbandParty() => PartyDisband.Value is { } call && call(InfoProxyPartyMember.Instance()) != 0;

    // CS 6966 does not map QuestTodoList: a vector of tracked quests at +0x2B8 (upstream: Todo +0xA8, TrackedQuests +0x210).
    // The class size is the same, and the element size appears equally often in the TC client.
    internal static List<(ushort QuestId, uint IconId)> TrackedQuestIcons()
    {
        const int entrySize = 0x2FC8;
        List<(ushort, uint)> icons = [];
        byte* list = (byte*)&FFXIVClientStructs.FFXIV.Client.Game.UI.UIState.Instance()->QuestTodoList;
        byte* first = *(byte**)(list + 0x2B8);
        byte* last = *(byte**)(list + 0x2C0);
        long length = last - first;
        if (first == null || length <= 0 || length % entrySize != 0 || length / entrySize > 64)
            return icons;

        for (byte* entry = first; entry < last; entry += entrySize)
            icons.Add((*(ushort*)(entry + 0xD2), *(uint*)(entry + 0xD8)));
        return icons;
    }

    // API13 has only the MapLinkPayload overload.
    internal static bool OpenMapWithMapLink(this IGameGui gameGui, uint territoryId, uint mapId, Vector3 position) =>
        gameGui.OpenMapWithMapLink(new MapLinkPayload(territoryId, mapId, (int)(position.X * 1000f), (int)(position.Z * 1000f)));
}
