using System.Reflection;
using HarmonyLib;
using HidePacks.Configuration;
using HidePacks.Services;
using HidePacks.UI.Navigation;
using HidePacks.Utils;
using IPA;
using IPA.Config.Stores;
using IPA.Loader;
using IpaLogger = IPA.Logging.Logger;

namespace HidePacks;

[Plugin(RuntimeOptions.DynamicInit)]
internal class Plugin
{
    private const string HarmonyId = "zjavierf.BeatSaber.HidePacks";

    internal static IpaLogger Log { get; private set; } = null!;
    private static Harmony? _harmony;
    private static bool _patched;

    [Init]
    public Plugin(IpaLogger ipaLogger, PluginMetadata pluginMetadata, IPA.Config.Config config)
    {
        Log = ipaLogger;
        PluginConfig.Instance = config.Generated<PluginConfig>();
        Log.Info($"{pluginMetadata.Name} {pluginMetadata.HVersion} initialized.");
    }

    [OnStart]
    public void OnApplicationStart()
    {
        if (!_patched)
        {
            _harmony ??= new Harmony(HarmonyId);
            _harmony.PatchAll(Assembly.GetExecutingAssembly());
            _patched = true;
        }

        HidePacksMenuManager.Initialize();
    }

    [OnExit]
    public void OnApplicationQuit()
    {
        HidePacksMenuManager.Uninitialize();
        EntitlementService.Shared.ClearCache();
        PackCellFormatter.ClearCache();

        if (_patched && _harmony != null)
        {
            _harmony.UnpatchSelf();
            _patched = false;
        }
    }
}