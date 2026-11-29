using System;
using System.Collections.Generic;
using System.Linq;
using CatzMod.Options;
using HarmonyLib;
using MiraAPI.Voting;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Voting;

namespace CatzMod.Patches;

/// <summary>
/// Patch de Votos Mínimos do CatzMod.
///
/// Regra: ao fim da votação, em vez de ejetar quem recebeu MAIS votos,
/// ejeta quem recebeu MENOS votos.
///
/// Casos especiais:
///  - Nenhum voto → ninguém sai
///  - Menor número abaixo do mínimo configurado → ninguém sai
///  - Empate no menor número → ninguém sai
/// </summary>
[HarmonyPatch]
public static class VotosMinimosPatch
{
    /// <summary>
    /// Registra o handler do evento de votação via MiraAPI.
    /// Chamado pelo Plugin.Load().
    /// </summary>
    public static void RegisterEvents()
    {
        MiraEventManager.RegisterEventHandler<ProcessVotesEvent>(OnProcessVotes);
    }

    private static void OnProcessVotes(ProcessVotesEvent e)
    {
        // Só age se o mod estiver ativado pelo host
        var opts = MiraAPI.GameOptions.OptionsManager.GetOptions<CatzOptions>();
        if (opts == null || !opts.VotosMinimosCatz) return;

        try
        {
            // Calcula votos por jogador (utilitário do MiraAPI)
            Dictionary<byte, float> votos = VotingUtils.CalculateNumVotes(e.Votes);

            // Candidatos: jogadores com >= 1 voto; ignora pulo (ID 253)
            var candidatos = votos
                .Where(x => x.Key != 253 && x.Value >= 1f)
                .ToList();

            if (candidatos.Count == 0)
            {
                // Ninguém votou em ninguém → ninguém sai
                e.ExiledPlayer = null;
                return;
            }

            float menor = candidatos.Min(x => x.Value);
            int minimo = (int)opts.MinimoVotosCatz;

            if (menor < minimo)
            {
                // Menor número abaixo do mínimo configurado → ninguém sai
                e.ExiledPlayer = null;
                return;
            }

            var comMenos = candidatos.Where(x => x.Value == menor).ToList();

            if (comMenos.Count > 1)
            {
                // Empate no menor número → ninguém sai
                e.ExiledPlayer = null;
                return;
            }

            // Um único jogador com menos votos → ele sai
            byte alvoId = comMenos[0].Key;
            e.ExiledPlayer = GameData.Instance?.GetPlayerById(alvoId);
        }
        catch (Exception ex)
        {
            BepInEx.Unity.IL2CPP.UnityEngine.Debug.LogError($"[CatzMod] VotosMinimosPatch erro: {ex}");
        }
    }
}
