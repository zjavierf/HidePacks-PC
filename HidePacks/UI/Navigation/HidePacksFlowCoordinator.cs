#nullable enable
using BeatSaberMarkupLanguage;
using HidePacks.UI.ViewControllers;
using HMUI;

namespace HidePacks.UI.Navigation;

public class HidePacksFlowCoordinator : FlowCoordinator
{
    private HidePacksSettingsViewController? _settingsViewController;

    protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
    {
        if (!firstActivation)
        {
            return;
        }

        showBackButton = false;
        _settingsViewController = BeatSaberUI.CreateViewController<HidePacksSettingsViewController>();
        _settingsViewController.SetFlowCoordinator(this);
        ProvideInitialViewControllers(_settingsViewController);
    }

    public void DismissSelf() => BeatSaberUI.MainFlowCoordinator.DismissFlowCoordinator(this);

    protected override void BackButtonWasPressed(ViewController _) => DismissSelf();
}