using BepInEx;
using BepInEx.Logging;
using Zorro.Core.CLI;

namespace ConsoleEnabler;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private new static ManualLogSource Logger;
    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo("balls -desu");
        DebugUIHandler.AllowOpen = true;
    }
}