#nullable enable
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using HidePacks.Services;
using HMUI;
using TMPro;

namespace HidePacks.Utils;

internal static class PackCellFormatter
{
    private const string VisHex = "4ADE80";
    private const string HidHex = "F87171";
    private const string OwnHex = "FACC15";
    private const string NotOwnHex = "CBD5E1";

    private static readonly FieldInfo? SongAuthorTextField =
        AccessTools.Field(typeof(LevelListTableCell), "_songAuthorText");

    private static readonly Dictionary<int, TextMeshProUGUI> AuthorTextCache = new();

    internal static void ClearCache() => AuthorTextCache.Clear();

    internal static void GetLabels(
        PackState.Entry entry,
        bool isHidden,
        out string visLabel,
        out string ownLabel)
    {
        visLabel = isHidden ? "[HIDDEN]" : "[VISIBLE]";
        ownLabel = entry.Entitlement switch
        {
            EntitlementStatus.Owned => "[OWNED]",
            EntitlementStatus.NotOwned => "[NOT OWNED]",
            _ => "[CHECKING]"
        };
    }

    internal static string FormatPlainSubtitle(PackState.Entry entry, bool isHidden)
    {
        GetLabels(entry, isHidden, out string visLabel, out string ownLabel);
        return $"{visLabel} • {ownLabel}";
    }

    internal static void TryApplyRichColor(TableCell cell, PackState.Entry entry, bool isHidden)
    {
        if (cell is not LevelListTableCell levelCell)
        {
            return;
        }

        TextMeshProUGUI? subtext = GetSubtext(levelCell);
        if (subtext == null)
        {
            return;
        }

        GetLabels(entry, isHidden, out string visLabel, out string ownLabel);
        string visHex = isHidden ? HidHex : VisHex;
        string ownHex = entry.Entitlement == EntitlementStatus.Owned ? OwnHex : NotOwnHex;

        subtext.richText = true;
        subtext.text =
            $"<color=#{visHex}>{visLabel}</color> <color=#E2E8F0>•</color> <color=#{ownHex}>{ownLabel}</color>";
    }

    private static TextMeshProUGUI? GetSubtext(LevelListTableCell levelCell)
    {
        int key = levelCell.GetInstanceID();
        if (AuthorTextCache.TryGetValue(key, out var cached))
        {
            if (cached != null)
            {
                return cached;
            }

            AuthorTextCache.Remove(key);
        }

        if (SongAuthorTextField?.GetValue(levelCell) is not TextMeshProUGUI subtext)
        {
            return null;
        }

        AuthorTextCache[key] = subtext;
        return subtext;
    }
}