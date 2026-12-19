#nullable enable
using System;
using System.Collections.Generic;
using HidePacks.Configuration;

namespace HidePacks.Services;

internal sealed class PackSelectionState
{
    private readonly HashSet<string> _pending = new(StringComparer.Ordinal);

    internal List<PackState.Entry> VisibleEntries { get; } = new();

    internal bool OnlyDlc { get; set; }

    internal bool Blocked { get; set; }

    internal int PendingCount => _pending.Count;

    internal bool AreAllUnownedHidden()
    {
        var entries = PackState.Entries;
        bool foundUnowned = false;

        foreach (var entry in entries)
        {
            if (entry.Entitlement != EntitlementStatus.NotOwned || string.IsNullOrEmpty(entry.Id))
            {
                continue;
            }

            foundUnowned = true;
            if (!_pending.Contains(entry.Id))
            {
                return false;
            }
        }

        return foundUnowned;
    }

    internal string UnownedButtonText => AreAllUnownedHidden() ? "Show Unowned" : "Hide Unowned";

    internal bool IsPendingHidden(string id) => _pending.Contains(id);

    internal void ResetFromConfig()
    {
        PackState.CopySavedHiddenTo(_pending);
        Blocked = false;
    }

    internal void ResetAll()
    {
        _pending.Clear();
        Blocked = false;
    }

    internal bool ToggleRow(int row)
    {
        if (row < 0 || row >= VisibleEntries.Count)
        {
            return false;
        }

        string id = VisibleEntries[row].Id;
        if (!_pending.Remove(id))
        {
            _pending.Add(id);
        }

        Blocked = false;
        return true;
    }

    internal bool ToggleUnowned()
    {
        var entries = PackState.Entries;
        int total = entries.Count;
        if (total == 0)
        {
            return false;
        }

        if (AreAllUnownedHidden())
        {
            foreach (var entry in entries)
            {
                if (entry.Entitlement == EntitlementStatus.NotOwned && !string.IsNullOrEmpty(entry.Id))
                {
                    _pending.Remove(entry.Id);
                }
            }

            Blocked = false;
            return true;
        }

        int unownedCount = 0;
        foreach (var entry in entries)
        {
            if (entry.Entitlement == EntitlementStatus.NotOwned)
            {
                unownedCount++;
            }
        }

        if (unownedCount == 0)
        {
            return false;
        }

        if (unownedCount >= total)
        {
            Blocked = true;
            return false;
        }

        foreach (var entry in entries)
        {
            if (entry.Entitlement == EntitlementStatus.NotOwned && !string.IsNullOrEmpty(entry.Id))
            {
                _pending.Add(entry.Id);
            }
        }

        Blocked = false;
        return true;
    }

    internal bool TryApplyToConfig()
    {
        int total = PackState.Entries.Count;
        if (total > 0 && _pending.Count >= total)
        {
            Blocked = true;
            return false;
        }

        Blocked = false;
        if (PluginConfig.Instance != null)
        {
            var sorted = new List<string>(_pending);
            sorted.Sort(StringComparer.Ordinal);
            PluginConfig.Instance.Hidden = sorted;
        }

        return true;
    }

    internal string FormatCounter(bool messageShown)
    {
        int hidden = _pending.Count;
        int total = PackState.Entries.Count;
        if (Blocked && hidden >= total)
        {
            return "<color=#F87171>Keep 1 visible</color>";
        }

        return messageShown ? $"Applied: {hidden} hidden" : $"{hidden}/{total} hidden";
    }
}