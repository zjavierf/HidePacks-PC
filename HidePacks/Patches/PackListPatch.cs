using System;
using System.Collections.Generic;
using HarmonyLib;
using HidePacks.Services;

namespace HidePacks.Patches;

[HarmonyPatch(typeof(LevelFilteringNavigationController), "ShowPacksInSecondChildController")]
internal static class PackListPatch
{
    private static IReadOnlyList<BeatmapLevelPack> Filter(IReadOnlyList<BeatmapLevelPack> source)
    {
        int count = source.Count;
        var kept = new List<BeatmapLevelPack>(count);
        for (int i = 0; i < count; i++)
        {
            var pack = source[i];
            if (pack == null)
            {
                return source;
            }

            string id = pack.packID ?? string.Empty;
            if (!PackState.IsCustom(id) && PackState.IsSavedHidden(id))
            {
                continue;
            }

            kept.Add(pack);
        }

        if (kept.Count == count)
        {
            return source;
        }

        if (kept.Count == 0)
        {
            Plugin.Log.Warn("Every pack is hidden, keeping the full list.");
            return source;
        }

        Plugin.Log.Info($"Hid {count - kept.Count} of {count} packs.");
        return kept;
    }

    [HarmonyPrefix]
    private static void Prefix(LevelFilteringNavigationController __instance, ref IReadOnlyList<BeatmapLevelPack> beatmapLevelPacks)
    {
        if (__instance == null || beatmapLevelPacks == null)
        {
            return;
        }

        try
        {
            beatmapLevelPacks = Filter(beatmapLevelPacks);
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"HIDEPACKS ERROR in filter failed: {ex}");
        }
    }
}