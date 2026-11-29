using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MiraAPI.PluginLoading;
using Reactor;

namespace CatzMod;

[BepInPlugin(Id, "CatzMod", Version)]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency("com.all-of-us.mira-api")]
public class CatzPlugin : BasePlugin, IMiraPlugin
{
    public const string Id = "com.catz.mod";
    public const string Version = "1.0.0";

    public string LicenseFile => "LICENSE";
    public string OptionsTitleText => "CatzMod";
    public ConfigFile? GetConfigFile() => null;

    private Harmony _harmony = null!;

    public override void Load()
    {
        _harmony = new Harmony(Id);
        _harmony.PatchAll();
        Log.LogInfo($"CatzMod {Version} carregado!");
    }
}
