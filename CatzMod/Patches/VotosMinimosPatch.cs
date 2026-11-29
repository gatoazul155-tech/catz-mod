using System;
using System.Collections.Generic;
using System.Linq;
using CatzMod.Options;
using HarmonyLib;
using MiraAPI.GameOptions;

namespace CatzMod.Patches;

/// <summary>
/// Patch de Votos Mínimos do CatzMod.
/// Ejeta quem recebeu MENOS votos em vez de mais.
/// Empate no menor → ninguém sai.
/// Menor menor que o mínimo configurado → ninguém sai.
/// </summary>
[HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.CheckForEndVoting))]
public static class VotosMinimosPatch
{
    public static bool Prefix(MeetingHud __instance)
    {
        // Só o host roda essa lógica
        if (!AmongUsClient.Instance.AmHost) return true;

        var opts = OptionGroupSingleton<CatzOptions>.Instance;
        if (opts == null || !opts.VotosMinimosCatz) return true;

        // Verifica se todos já votaram (igual ao vanilla)
        if (!__instance.playerStates.ToArray().All(ps => ps.AmDead || ps.DidVote))
            return true;

        try
        {
            // Conta votos por jogador (ignora pulo = 253 e byte.MaxValue)
            var votingData = new Dictionary<byte, int>();
            foreach (var ps in __instance.playerStates.ToArray())
            {
                if (!ps.DidVote || ps.VotedForId >= 253) continue;
                if (!votingData.ContainsKey(ps.VotedForId))
                    votingData[ps.VotedForId] = 0;
                votingData[ps.VotedForId]++;
            }

            // Candidatos: jogadores com >= 1 voto
            var candidatos = votingData.Where(x => x.Value >= 1).ToList();

            NetworkedPlayerInfo? exiledPlayer = null;
            var tie = false;

            if (candidatos.Count == 0)
            {
                // Ninguém recebeu voto → ninguém sai
                exiledPlayer = null;
            }
            else
            {
                int menor = candidatos.Min(x => x.Value);
                int minimo = (int)opts.MinimoVotosCatz;

                if (menor < minimo)
                {
                    // Abaixo do mínimo → ninguém sai
                    exiledPlayer = null;
                }
                else
                {
                    var comMenos = candidatos.Where(x => x.Value == menor).ToList();
                    if (comMenos.Count > 1)
                    {
                        // Empate → ninguém sai
                        tie = true;
                        exiledPlayer = null;
                    }
                    else
                    {
                        byte alvoId = comMenos[0].Key;
                        exiledPlayer = GameData.Instance?.GetPlayerById(alvoId);
                    }
                }
            }

            var states = __instance.playerStates.ToArray()
                .Select(ps => new MeetingHud.VoterState { VoterId = ps.PlayerId, VotedForId = ps.VotedForId })
                .ToArray();
            ushort exiledId = exiledPlayer != null ? (ushort)exiledPlayer.PlayerId : ushort.MaxValue;

            __instance.RpcVotingComplete(states, exiledPlayer, false, tie, exiledId);

            return false; // cancela o processamento vanilla
        }
        catch (Exception ex)
        {
            BepInEx.Logging.Logger.CreateLogSource("CatzMod").LogError($"VotosMinimosPatch erro: {ex}");
            return true; // em caso de erro, deixa o vanilla agir
        }
    }
}
