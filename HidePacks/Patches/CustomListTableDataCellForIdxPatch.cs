using BeatSaberMarkupLanguage.Components;
using HarmonyLib;
using HidePacks.UI.ViewControllers;
using HMUI;

namespace HidePacks.Patches;

[HarmonyPatch(typeof(CustomListTableData), nameof(CustomListTableData.CellForIdx))]
internal static class CustomListTableDataCellForIdxPatch
{
    [HarmonyPostfix]
    private static void Postfix(CustomListTableData __instance, int idx, ref TableCell __result)
    {
        if (__instance != null && __result != null)
        {
            HidePacksSettingsViewController.ActiveInstance?.ApplyColorToCell(__instance, idx, __result);
        }
    }
}