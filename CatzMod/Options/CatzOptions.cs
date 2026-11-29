using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;

namespace CatzMod.Options;

public class CatzOptions : AbstractOptionGroup
{
    public override string GroupName => "🐱 CatzMod";

    [ModdedBoolOption("Ejetar Quem Teve Menos Votos")]
    public bool VotosMinimosCatz { get; set; } = false;

    [ModdedNumberOption("Votos mínimos para expulsão", 1, 10, 1)]
    public float MinimoVotosCatz { get; set; } = 1;
}
