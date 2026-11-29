using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;

namespace CatzMod.Options;

public class CatzOptions : AbstractOptionGroup
{
    public override string GroupName => "🐱 CatzMod";

    [ModdedToggleOption("Ejetar Quem Teve Menos Votos")]
    public bool VotosMinimosCatz { get; set; } = false;

    [ModdedNumberOption("Votos mínimos para expulsão", 1f, 10f, 1f)]
    public float MinimoVotosCatz { get; set; } = 1f;
}
