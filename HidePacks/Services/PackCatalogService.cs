#nullable enable
using System;
using System.Collections.Generic;
using BeatSaberMarkupLanguage;

namespace HidePacks.Services;

internal static class PackCatalogService
{
    private static int _lastRepositorySignature;
    private static bool _hasSignature;

    internal static void RefreshFromGame(bool force = false)
    {
        BeatmapLevelsModel? levelsModel;
        try
        {
            levelsModel = BeatSaberUI.DiContainer?.TryResolve<BeatmapLevelsModel>();
        }
        catch (Exception ex)
        {
            Plugin.Log.Warn($"Could not resolve BeatmapLevelsModel: {ex.Message}");
            return;
        }

        if (levelsModel == null)
        {
            return;
        }

        var ost = levelsModel.ostAndExtrasBeatmapLevelsRepository?.beatmapLevelPacks;
        var dlc = levelsModel.dlcBeatmapLevelsRepository?.beatmapLevelPacks;
        int repoSignature = ComputeSignature(ost, dlc);

        if (!force && _hasSignature && PackState.Entries.Count > 0 && repoSignature == _lastRepositorySignature)
        {
            return;
        }

        var officialPacks = new List<BeatmapLevelPack>();
        var seenIds = new HashSet<string>(StringComparer.Ordinal);

        if (ost != null)
        {
            AddUniqueOfficialPacks(ost, officialPacks, seenIds);
        }

        if (dlc != null)
        {
            AddUniqueOfficialPacksReversed(dlc, officialPacks, seenIds);
        }

        PackState.Load(officialPacks);
        _lastRepositorySignature = repoSignature;
        _hasSignature = true;
    }

    private static int ComputeSignature(
        IEnumerable<BeatmapLevelPack>? ost,
        IEnumerable<BeatmapLevelPack>? dlc)
    {
        unchecked
        {
            int hash = 17;
            hash = MixEnumerableIds(hash, ost);
            hash = MixEnumerableIds(hash, dlc);
            return hash;
        }
    }

    private static int MixEnumerableIds(int hash, IEnumerable<BeatmapLevelPack>? source)
    {
        unchecked
        {
            if (source == null)
            {
                return hash * 31;
            }

            int count = 0;
            foreach (var pack in source)
            {
                count++;
                string id = pack?.packID ?? string.Empty;
                hash = hash * 31 + StringComparer.Ordinal.GetHashCode(id);
            }

            return hash * 31 + count;
        }
    }

    private static void AddUniqueOfficialPacks(
        IEnumerable<BeatmapLevelPack> source,
        List<BeatmapLevelPack> dest,
        HashSet<string> seenIds)
    {
        foreach (var pack in source)
        {
            AddOfficialPack(pack, dest, seenIds);
        }
    }

    private static void AddUniqueOfficialPacksReversed(
        IEnumerable<BeatmapLevelPack> source,
        List<BeatmapLevelPack> dest,
        HashSet<string> seenIds)
    {
        if (source is IList<BeatmapLevelPack> list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                AddOfficialPack(list[i], dest, seenIds);
            }

            return;
        }

        var temp = new List<BeatmapLevelPack>();
        foreach (var pack in source)
        {
            temp.Add(pack);
        }

        for (int i = temp.Count - 1; i >= 0; i--)
        {
            AddOfficialPack(temp[i], dest, seenIds);
        }
    }

    private static void AddOfficialPack(BeatmapLevelPack? pack, List<BeatmapLevelPack> dest, HashSet<string> seenIds)
    {
        if (pack == null)
        {
            return;
        }

        string id = pack.packID ?? string.Empty;
        if (PackState.IsCustom(id) || !seenIds.Add(id))
        {
            return;
        }

        dest.Add(pack);
    }
}