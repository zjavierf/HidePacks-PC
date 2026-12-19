using System;
using System.Collections.Generic;
using HidePacks.Configuration;
using UnityEngine;

namespace HidePacks.Services;

internal static class PackState
{
    internal const string CustomPrefix = "custom_levelPack_";

    internal sealed class Entry
    {
        public string Id = string.Empty;
        public string Name = string.Empty;
        public bool Dlc = true;
        public Sprite? Cover;
        public EntitlementStatus? Entitlement;
    }

    private static readonly List<Entry> EntriesList = new();
    private static readonly HashSet<string> SavedHiddenSet = new(StringComparer.Ordinal);
    private static List<string>? _syncedHiddenRef;
    private static int _syncedHiddenHash;

    internal static IReadOnlyList<Entry> Entries => EntriesList;

    internal static bool IsCustom(string id) => id.StartsWith(CustomPrefix, StringComparison.Ordinal);

    internal static void SyncSavedHiddenCache()
    {
        var list = PluginConfig.Instance?.Hidden;
        if (list == null)
        {
            if (_syncedHiddenRef != null || SavedHiddenSet.Count > 0)
            {
                SavedHiddenSet.Clear();
                _syncedHiddenRef = null;
                _syncedHiddenHash = 0;
            }

            return;
        }

        int hash = ComputeListHash(list);
        if (ReferenceEquals(list, _syncedHiddenRef) && hash == _syncedHiddenHash)
        {
            return;
        }

        SavedHiddenSet.Clear();
        for (int i = 0; i < list.Count; i++)
        {
            string id = list[i];
            if (id != null)
            {
                SavedHiddenSet.Add(id);
            }
        }

        _syncedHiddenRef = list;
        _syncedHiddenHash = hash;
    }

    private static int ComputeListHash(IList<string> list)
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + list.Count;
            for (int i = 0; i < list.Count; i++)
            {
                string id = list[i];
                hash = hash * 31 + (id != null ? StringComparer.Ordinal.GetHashCode(id) : 0);
            }

            return hash;
        }
    }

    internal static bool IsSavedHidden(string packId)
    {
        SyncSavedHiddenCache();
        return SavedHiddenSet.Contains(packId);
    }

    internal static void CopySavedHiddenTo(HashSet<string> target)
    {
        SyncSavedHiddenCache();
        target.Clear();
        foreach (string id in SavedHiddenSet)
        {
            target.Add(id);
        }
    }

    private static bool IsBase(string id) =>
        id.StartsWith("OstVol", StringComparison.Ordinal) || id is "Extras" or "Camellia";

    internal static void Load(IEnumerable<BeatmapLevelPack>? officialPacks)
    {
        if (officialPacks == null)
        {
            return;
        }

        var previousEntitlements = new Dictionary<string, EntitlementStatus>(EntriesList.Count, StringComparer.Ordinal);
        for (int i = 0; i < EntriesList.Count; i++)
        {
            var existing = EntriesList[i];
            if (!string.IsNullOrEmpty(existing.Id) && existing.Entitlement.HasValue)
            {
                previousEntitlements[existing.Id] = existing.Entitlement.Value;
            }
        }

        var found = new List<Entry>();
        foreach (var pack in officialPacks)
        {
            if (pack == null)
            {
                continue;
            }

            string id = pack.packID ?? string.Empty;
            bool isBase = IsBase(id);
            EntitlementStatus? entitlement = isBase
                ? EntitlementStatus.Owned
                : previousEntitlements.TryGetValue(id, out var cached)
                    ? cached
                    : null;

            found.Add(new Entry
            {
                Id = id,
                Name = pack.packName ?? string.Empty,
                Dlc = !isBase,
                Cover = pack.coverImage != null ? pack.coverImage : pack.smallCoverImage,
                Entitlement = entitlement
            });
        }

        if (found.Count > 0)
        {
            EntriesList.Clear();
            EntriesList.AddRange(found);
        }
    }
}