namespace Questionable;

// porting-note(api13): upstream's QuestionablePlugin is an IAsyncDalamudPlugin, which API13 does not have. This class is the
// IDalamudPlugin that Dalamud creates; it starts and stops upstream's class, so that file can follow upstream.
// The manifest sets CanUnloadAsync: Dispose waits for work that needs the framework thread and must not run on it.
public sealed class TcEntry : IDalamudPlugin
{
    private static readonly TimeSpan UnloadTimeout = TimeSpan.FromSeconds(15);
    private readonly QuestionablePlugin _plugin;
    private readonly IPluginLog _log;

    public TcEntry(
    IDalamudPluginInterface pluginInterface,
    IClientState clientState,
    IDutyState dutyState,
    ITargetManager targetManager,
    IFramework framework,
    IGameGui gameGui,
    IDataManager dataManager,
    ISigScanner sigScanner,
    IObjectTable objectTable,
    IPluginLog pluginLog,
    ICondition condition,
    IChatGui chatGui,
    ICommandManager commandManager,
    IAddonLifecycle addonLifecycle,
    IContextMenu contextMenu,
    IToastGui toastGui,
    IGameInteropProvider gameInteropProvider,
    ITextureProvider textureProvider,
    ISeStringEvaluator seStringEvaluator)
    {
        _log = pluginLog;
        _plugin = new QuestionablePlugin(pluginInterface, clientState, dutyState, targetManager, framework, gameGui, dataManager, sigScanner, objectTable, pluginLog, condition, chatGui, commandManager, addonLifecycle, contextMenu, toastGui, gameInteropProvider, textureProvider, seStringEvaluator) { Host = this };
        _ = _plugin.LoadAsync(CancellationToken.None);
    }

    public void Dispose()
    {
        // Task.Run: no continuation may wait for the calling thread.
        if (!Task.Run(async () => await _plugin.DisposeAsync().ConfigureAwait(false)).Wait(UnloadTimeout))
            _log.Error("Questionable did not finish unloading in time");
    }
}
