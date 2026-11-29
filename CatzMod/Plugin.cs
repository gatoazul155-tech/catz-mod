using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MiraAPI.PluginLoading;
using Reactor;
using Reactor.Utilities;

namespace CatzMod;

/// <summary>
/// Plugin principal do CatzMod.
/// Baseado em MiraAPI (LGPL-2.1) + BepInEx + Reactor.
/// </summary>
[BepInPlugin(Id, "CatzMod", Version)]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency(MiraApiPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]
public class CatzPlugin : BasePlugin, IMiraPlugin
{
    public const string Id = "com.catz.mod";
    public const string Version = "1.0.0";

    // Cor principal do mod (rosa CatzLauncher)
    public string LicenseFile => "LICENSE";

    private Harmony _harmony = null!;

    public override void Load()
    {
        _harmony = new Harmony(Id);
        _harmony.PatchAll();

        Log.LogInfo($"CatzMod {Version} carregado!");
    }
}
