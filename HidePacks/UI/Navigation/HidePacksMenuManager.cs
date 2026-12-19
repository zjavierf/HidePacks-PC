#nullable enable
using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.MenuButtons;
using BeatSaberMarkupLanguage.Util;

namespace HidePacks.UI.Navigation;

internal static class HidePacksMenuManager
{
    private static MenuButton? _menuButton;
    private static HidePacksFlowCoordinator? _flowCoordinator;

    internal static void Initialize()
    {
        MainMenuAwaiter.MainMenuInitializing -= RegisterMenuButton;
        MainMenuAwaiter.MainMenuInitializing += RegisterMenuButton;
    }

    internal static void Uninitialize()
    {
        MainMenuAwaiter.MainMenuInitializing -= RegisterMenuButton;

        if (_menuButton != null && MenuButtons.Instance != null)
        {
            MenuButtons.Instance.UnregisterButton(_menuButton);
            _menuButton = null;
        }

        _flowCoordinator = null;
    }

    private static void RegisterMenuButton()
    {
        if (_menuButton != null)
        {
            return;
        }

        _menuButton = new MenuButton("HidePacks", Present);
        MenuButtons.Instance.RegisterButton(_menuButton);
    }

    private static void Present()
    {
        if (BeatSaberUI.MainFlowCoordinator == null)
        {
            return;
        }

        _flowCoordinator ??= BeatSaberUI.CreateFlowCoordinator<HidePacksFlowCoordinator>();
        BeatSaberUI.MainFlowCoordinator.PresentFlowCoordinator(_flowCoordinator);
    }
}