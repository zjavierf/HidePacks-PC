#nullable enable
using System.Collections.Generic;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Components;
using BeatSaberMarkupLanguage.ViewControllers;
using HidePacks.Services;
using HidePacks.UI.Navigation;
using HidePacks.Utils;
using HMUI;
using JetBrains.Annotations;

namespace HidePacks.UI.ViewControllers;

[HotReload(RelativePathToLayout = @"../BSML/Panel.bsml")]
[ViewDefinition("HidePacks.UI.BSML.Panel.bsml")]
[UsedImplicitly]
public class HidePacksSettingsViewController : BSMLAutomaticViewController
{
    internal static HidePacksSettingsViewController? ActiveInstance { get; private set; }

    private readonly PackSelectionState _selection = new();
    private readonly StatusMessageController _statusMessage = new();

    private HidePacksFlowCoordinator? _flowCoordinator;

    [UIValue("UnownedButtonText")]
    private string UnownedButtonText => _selection.UnownedButtonText;

#pragma warning disable CS0649
    [UIComponent("packs-list")]
    private CustomListTableData? _packsList;
#pragma warning restore CS0649

    [UIValue("PackCells")]
    private List<CustomListTableData.CustomCellInfo> PackCells { get; } = new();

    [UIValue("CounterText")]
    private string CounterText => _selection.FormatCounter(_statusMessage.IsShown);

    public void SetFlowCoordinator(HidePacksFlowCoordinator flowCoordinator) => _flowCoordinator = flowCoordinator;

    private bool IsStillActive() => ActiveInstance == this;

    protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
    {
        base.DidActivate(firstActivation, addedToHierarchy, screenSystemEnabling);
        ActiveInstance = this;
        PackCatalogService.RefreshFromGame();
        ResetPendingFromConfig();
        RebuildCells();
        _ = EntitlementService.Shared.RefreshAsync(
            IsStillActive,
            () =>
            {
                RebuildCells(keepScrollPosition: true);
                NotifyPropertyChanged(nameof(UnownedButtonText));
            });
    }

    protected override void DidDeactivate(bool removedFromHierarchy, bool screenSystemDisabling)
    {
        EntitlementService.Shared.Cancel();
        _statusMessage.Clear();

        if (ActiveInstance == this)
        {
            ActiveInstance = null;
        }

        base.DidDeactivate(removedFromHierarchy, screenSystemDisabling);
    }

    protected override void OnDestroy()
    {
        EntitlementService.Shared.Cancel();
        _statusMessage.Dispose();

        if (ActiveInstance == this)
        {
            ActiveInstance = null;
        }

        base.OnDestroy();
    }

    private void ResetPendingFromConfig()
    {
        _selection.ResetFromConfig();
        _statusMessage.Clear();
        NotifyPropertyChanged(nameof(UnownedButtonText));
    }

    private void RebuildCells(bool keepScrollPosition = false)
    {
        _selection.VisibleEntries.Clear();
        PackCells.Clear();

        var entries = PackState.Entries;
        for (int i = 0; i < entries.Count; i++)
        {
            var entry = entries[i];
            if (_selection.OnlyDlc && !entry.Dlc)
            {
                continue;
            }

            _selection.VisibleEntries.Add(entry);
            string subtitle = PackCellFormatter.FormatPlainSubtitle(entry, _selection.IsPendingHidden(entry.Id));
            PackCells.Add(new CustomListTableData.CustomCellInfo(entry.Name, subtitle, entry.Cover));
        }

        if (_packsList?.TableView != null)
        {
            var tableView = _packsList.TableView;
            float savedPosition = keepScrollPosition ? tableView.scrollView.position : 0f;

            _packsList.Data = PackCells;
            tableView.ReloadData();
            tableView.ClearSelection();

            if (keepScrollPosition)
            {
                tableView.ScrollToPosition(savedPosition, false);
            }
        }

        NotifyPropertyChanged(nameof(PackCells));
        NotifyPropertyChanged(nameof(CounterText));
    }

    internal void ApplyColorToCell(CustomListTableData listData, int idx, TableCell cell)
    {
        if (_packsList == null || listData != _packsList || idx < 0 || idx >= _selection.VisibleEntries.Count)
        {
            return;
        }

        var entry = _selection.VisibleEntries[idx];
        PackCellFormatter.TryApplyRichColor(cell, entry, _selection.IsPendingHidden(entry.Id));
    }

    [UIAction("OnPackCellSelected")]
    private void OnPackCellSelected(TableView tableView, int row)
    {
        if (!_selection.ToggleRow(row))
        {
            return;
        }

        _statusMessage.Clear();
        tableView?.ClearSelection();
        NotifyPropertyChanged(nameof(UnownedButtonText));
        RebuildCells(keepScrollPosition: true);
    }

    [UIAction("FilterAll")]
    private void FilterAll()
    {
        _selection.OnlyDlc = false;
        RebuildCells();
    }

    [UIAction("FilterOnlyDlc")]
    private void FilterOnlyDlc()
    {
        _selection.OnlyDlc = true;
        RebuildCells();
    }

    [UIAction("ToggleUnownedPacks")]
    private void ToggleUnownedPacks()
    {
        bool changed = _selection.ToggleUnowned();
        if (!changed)
        {
            if (_selection.Blocked)
            {
                NotifyPropertyChanged(nameof(CounterText));
            }

            return;
        }

        _statusMessage.Clear();
        NotifyPropertyChanged(nameof(UnownedButtonText));
        RebuildCells(keepScrollPosition: true);
    }

    [UIAction("ResetPacks")]
    private void ResetPacks()
    {
        _selection.ResetAll();
        _statusMessage.Clear();
        NotifyPropertyChanged(nameof(UnownedButtonText));
        RebuildCells(keepScrollPosition: true);
    }

    [UIAction("CancelPacks")]
    private void CancelPacks()
    {
        ResetPendingFromConfig();
        RebuildCells();
        _flowCoordinator?.DismissSelf();
    }

    [UIAction("ApplyPacks")]
    private void ApplyPacks()
    {
        if (!_selection.TryApplyToConfig())
        {
            NotifyPropertyChanged(nameof(CounterText));
            return;
        }

        _ = _statusMessage.ShowAppliedAsync(
            IsStillActive,
            () => NotifyPropertyChanged(nameof(CounterText)));
    }

    [UIAction("BackButton")]
    private void OnBackPressed() => _flowCoordinator?.DismissSelf();
}