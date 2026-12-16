using BloomEngine.Config.Fields;
using BloomEngine.Config.UI;
using BloomEngine.Internal;
using BloomEngine.ModList;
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
    internal ConfigPanel? Panel { get; set; }

    /// <summary>
    /// Create the config panel if it doesn't exist yet, or it is missing new fields.
    /// </summary>
    internal bool ShouldCreatePanel => Panel is null || FieldCount != Panel.InputCount;

    private readonly MelonPreferences_Category melonCategory;
    private readonly List<ConfigFieldBase> configFields = [];

    internal ModConfig(ModListEntry modEntry)
    {
        ModEntry = modEntry;
        melonCategory = MelonPreferences.CreateCategory(ModEntry.Id, ModEntry.DisplayName);
    }

    /// <summary>
    /// Adds a config field to this config field if it is not present already.
    /// </summary>
    /// <param name="field">The config field to add to this config.</param>
    internal void AddConfigField(ConfigFieldBase field)
    {
        if(configFields.Contains(field))
            return;
        
        configFields.Add(field);
        field.CreateMelonEntry(melonCategory);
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