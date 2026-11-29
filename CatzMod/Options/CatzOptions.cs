using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using UnityEngine;

namespace CatzMod.Options;

/// <summary>
/// Opções globais do CatzMod, visíveis apenas para o host.
/// </summary>
[MiraHeader("🐱 CatzMod")]
public class CatzOptions : AbstractOptionGroup
{
    // ─── Mod de Votos Mínimos ─────────────────────────────────────────────────

    [MiraHeader("Votos Mínimos")]
    [ModdedBoolOption("Ejetar Quem Teve Menos Votos", false)]
    public bool VotosMinimosCatz { get; set; } = false;

    [ModdedNumberOption("Votos mínimos para expulsão", 1, 10, 1, "%")]
    public float MinimoVotosCatz { get; set; } = 1;
}
