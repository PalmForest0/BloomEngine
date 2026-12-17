using BloomEngine.Config.Fields;
using BloomEngine.Config.UI;
using BloomEngine.Internal;
using BloomEngine.ModList;
using BloomEngine.UI;
using Il2CppTekly.PanelViews;
using MelonLoader;

namespace BloomEngine.Config;

/// <summary>
/// Represents the mod config of a BloomEngine <see cref="ModListEntry"/>. When a config is registered,
/// a new MelonPreferences category is created for the mod and this config is bound to it.
/// </summary>
public sealed class ModConfig
{
    /// <summary>
    /// The parent <see cref="ModListEntry"/> which this config instance belongs to.
    /// </summary>
    public ModListEntry ModEntry { get; }

    /// <summary>
    /// A list of all config fields in this config instance.
    /// </summary>
    public IReadOnlyList<ConfigFieldBase> ConfigFields => configFields;

    /// <summary>
    /// Gets the amount of registered fields in this config instance.
    /// </summary>
    public int FieldCount => ConfigFields.Count;

    /// <summary>
    /// The UI panel created for this config.
    /// </summary>
    internal ConfigPanel? Panel { get; private set; }
    
    /// <summary>
    /// Gets a value stating whether this config's panel is currently open.
    /// </summary>
    public bool IsPanelOpen { get; internal set; }
    
    private readonly MelonPreferences_Category melonCategory;
    private readonly List<ConfigFieldBase> configFields = [];

    internal ModConfig(ModListEntry modEntry)
    {
        ModEntry = modEntry;
        melonCategory = MelonPreferences.CreateCategory(ModEntry.Id, ModEntry.DisplayName);
    }

    /// <summary>
    /// Adds an array of config fields to this config, excluding those that are already present.
    /// </summary>
    /// <param name="fields">The config field array to add to this config.</param>
    internal void AddFields(ConfigFieldBase[] fields)
    {
        var added = 0;
        foreach (var field in fields)
        {
            if(configFields.Contains(field))
                continue;
            
            configFields.Add(field);
            field.CreateMelonEntry(melonCategory);
            added++;
        }
        
        if(Panel is not null && added > 0)
            CreatePanel();
    }

    /// <summary>
    /// Creates the config panel for this config, destroying it first if one already exists.
    /// </summary>
    internal void CreatePanel()
    {
        int? pageToReopen = null;

        if (IsPanelOpen)
        {
            pageToReopen = Panel!.PageIndex;
            ConfigService.HideConfigPanel();
        }

        // Destroy existing panel so that it can be recreated
        if (Panel is not null)
            UnityEngine.Object.DestroyImmediate(Panel.GameObject);

        var panelObj = UIHelper.CreatePanel($"mod_config_{ModEntry.Id}", $"P_ModConfig_{ModEntry.Id}");
        Panel = new ConfigPanel(panelObj.GetComponent<PanelView>(), this);

        if (pageToReopen is not null)
        {
            ConfigService.ShowConfigPanel(ModEntry);
            Panel.SetPageIndex(pageToReopen.Value);
        }
    }
    
    /// <summary>
    /// Updates all stored config field values to contain the current values from their corresponding UI input objects.
    /// </summary>
    internal void ApplyInputAll()
    {
        foreach (var field in ConfigFields)
            if(field.InputObjectCreated)
                field.ApplyInput();
    }

    /// <summary>
    /// Updates all UI input objects to display the values currently stored by their corresponding config fields.
    /// </summary>
    internal void RefreshInputAll()
    {
        foreach (var field in ConfigFields)
            if(field.InputObjectCreated)
                field.UpdateInput();
    }

    /// <summary>
    /// Saves this config category to MelonPreferences with an optional message.
    /// </summary>
    /// <param name="logMsg">Whether to log a message to the console.</param>
    internal void WriteToFile(bool logMsg)
    {
        melonCategory.SaveToFile(false);

        if (logMsg)
            BloomLogger.Info($"Updated mod config for {ModEntry.DisplayName} and saved it to MelonPreferences.", ConfigService.LogPrefix);
    }
}