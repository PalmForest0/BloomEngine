using BloomEngine.Config.UI;
using BloomEngine.Internal;
using BloomEngine.Extensions;
using BloomEngine.ModList;
using BloomEngine.UI;
using Il2CppReloaded.UI;
using Il2CppTekly.PanelViews;
using Object = UnityEngine.Object;

namespace BloomEngine.Config;

/// <summary>
/// A static class which provides methods for creating config fields.
/// The currently supported types are: <see cref="string"/>, <see cref="int"/>, <see cref="float"/>, <see cref="bool"/> and <see cref="Enum"/>.
/// </summary>
public static class ConfigService
{
    /// <summary>
    /// Specifies the prefix to use for all log messages from this service.
    /// </summary>
    internal const string LogPrefix = $"[{nameof(ConfigService)}] ";

    /// <summary>
    /// The config panel UI that is currently open.
    /// </summary>
    private static ConfigPanel? _currentPanel;

    /// <summary>
    /// A UI popup used to show config related information.
    /// </summary>
    internal static readonly CustomPopup ConfigPopup = UIHelper.CreatePopup("configPopup", "P_ConfigPopup").SetFirstButton(true, "Close");
    
    private static bool _panelsCreated;

    /// <summary>
    /// A value that indicates whether a mod config is currently open.
    /// </summary>
    internal static bool IsConfigPanelOpen => _currentPanel is not null;
    
    /// <summary>
    /// Displays the config panel for the specified mod if it is registered and no other configuration config is currently open.
    /// If the mod does not have a registered config, a warning is logged.
    /// </summary>
    /// <param name="entry">The mod for which to display the configuration config. Must not be null.</param>
    internal static void ShowConfigPanel(ModListEntry entry)
    {
        // Return if a panel is already open
        if (IsConfigPanelOpen)
            return;
        
        // Warning: no config registered
        if (entry.Config is null)
        {
            BloomLogger.Warn($"Attempted to open mod config panel for {entry.DisplayName} with no config registered.", LogPrefix);
            return;
        }

        // Warning: config panel not created
        if(entry.Config.Panel is null)
        {
            BloomLogger.Error($"Failed to open mod config panel for {entry.DisplayName}: Config UI panel has not been created.", LogPrefix);
            return;
        }

        entry.Config.Panel.ShowPanel();
        _currentPanel = entry.Config.Panel;
    }

    /// <summary>
    /// Hides the currently displayed configuration config, if there is one.
    /// </summary>
    internal static void HideConfigPanel()
    {
        if (_currentPanel is null)
            return;

        _currentPanel.HidePanel();
        _currentPanel = null;
    }

    /// <summary>
    /// Clones an existing panel for every registered mod with a config and creates a new ConfigPanel for it.
    /// Does not run if panels have already been created, or one of the provided parameters is null.
    /// </summary>
    internal static void CreatePanelsIfReady(MainMenuPanelView? mainMenu, PanelViewContainer? globalPanels)
    {
        if (_panelsCreated || mainMenu.IsNull() || globalPanels.IsNull())
            return;

        const string templatePanelId = "quit";
        var template = mainMenu.GetComponentInParent<PanelViewContainer>().m_panels.FirstOrDefault(p => p.m_id == templatePanelId);

        if (template.IsNull())
        {
            BloomLogger.Error($"Failed to create config panels: Unable to find template panel with id \"{templatePanelId}\".", LogPrefix);
            return;
        }

        // Create a config panel for each mod entry with a registered config
        foreach (var config in ModListService.Entries.Where(e => e.Config is not null).Select(e => e.Config))
        {
            var panelObj = Object.Instantiate(template.gameObject, globalPanels.transform);
            config!.Panel = new ConfigPanel(panelObj.GetComponent<PanelView>(), config);
        }

        _panelsCreated = true;
    }
}