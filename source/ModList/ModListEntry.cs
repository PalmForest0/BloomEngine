using System.Reflection;
using BloomEngine.Config;
using BloomEngine.Config.Fields;
using BloomEngine.Helpers;
using MelonLoader;
using UnityEngine;

namespace BloomEngine.ModList;

/// <summary>
/// A mod entry that describes how a mod should be displayed in the mod list.
/// </summary>
public sealed class ModListEntry(MelonMod mod)
{
    /// <summary>
    /// The MelonLoader mod this entry belongs to.
    /// </summary>
    public MelonMod Mod { get; } = mod;

    /// <summary>
    /// A string that represents the unique identifier for this mod entry.
    /// </summary>
    public string Id { get; } = mod.Info.Name.Trim().Replace(" ", "");

    /// <summary>
    /// The display name that shows up in the mod list for this entry.
    /// </summary>
    public string DisplayName { get; private set; } = GetDefaultModName(mod);

    /// <summary>
    /// The description that shows up under the mod name in the mod list.
    /// </summary>
    public string Description { get; private set; } = GetDefaultModDescription(mod);

    /// <summary>
    /// Sprite that shows up as the icon for this mod in the mod list.
    /// </summary>
    public Sprite? Icon { get; private set; }

    /// <summary>
    /// This mod's config that will be available in-game. To add a config, use <see cref="AddConfigFields"/> or <see cref="AddConfigClass(Type)"/>.
    /// </summary>
    public ModConfig? Config { get; private set; }
    
    /// <summary>
    /// Adds a custom display name that will replace this entry's mod name in the mod list.
    /// </summary>
    /// <param name="displayName">The string containing the custom display name.</param>
    /// <returns>This mod entry with the custom display name.</returns>
    public ModListEntry WithDisplayName(string displayName)
    {
        DisplayName = displayName;
        return this;
    }

    /// <summary>
    /// Adds a description to this mod entry in the mod list, displaying it under the mod's name.
    /// If no description is provided, it will be replaced by the author and version number of the mod.
    /// </summary>
    /// <param name="description">A string containing the description of this mod.</param>
    /// <returns>This mod entry with the new description.</returns>
    public ModListEntry WithDescription(string description)
    {
        Description = description;
        return this;
    }

    /// <summary>
    /// Adds a custom icon to this entry in the mod list.
    /// </summary>
    /// <param name="iconSprite">
    /// The <see cref="Sprite"/> to replace the default icon with. To load a <see cref="Sprite"/>,
    /// you can add it to your mod as an embedded resource and load it with <see cref="ResourceHelper.LoadSprite{TMarker}(string, float)"/>.
    /// </param>
    /// <returns>This mod entry with the new icon.</returns>
    public ModListEntry WithIcon(Sprite iconSprite)
    {
        Icon = iconSprite;
        return this;
    }

    /// <summary>
    /// Creates a config for this mod and adds all the provided fields, appending them to the existing ones if a config already exists.<br/>
    /// To create a config field, use the static methods provided by the <see cref="ConfigService"/>.
    /// </summary>
    /// <param name="fields">An array of fields to create the config with.</param>
    /// <returns>This mod entry with the added config fields.</returns>
    public ModListEntry AddConfigFields(params ConfigFieldBase[] fields)
    {
        Config ??= new ModConfig(this);
        
        foreach (var field in fields)
            Config.AddConfigField(field);

        Config.WriteToFile(false);
        return this;
    }

    /// <summary>
    /// Adds a config to this mod using a static config class. To add config fields,
    /// use the static methods provided by the <see cref="ConfigService"/> and make the config fields publicly accessible.
    /// </summary>
    /// <param name="configType">The static class type containing public config fields.</param>
    /// <returns>This mod entry with the config fields added.</returns>
    public ModListEntry AddConfigClass(Type configType)
    {
        Config ??= new ModConfig(this);

        // Use reflection to find all public fields and properties containing config fields
        foreach (var field in configType.GetFields(BindingFlags.Static | BindingFlags.Public))
            if (field.GetValue(null) is ConfigFieldBase configField)
                Config.AddConfigField(configField);

        foreach (var property in configType.GetProperties(BindingFlags.Static | BindingFlags.Public))
            if (property.GetValue(null) is ConfigFieldBase configField)
                Config.AddConfigField(configField);
        
        Config.WriteToFile(false);
        return this;
    }

    /// <summary>
    /// Provides a string for the mod's name if it does not have a registered entry.
    /// </summary>
    /// <param name="mod">The mod to fetch the name from, if available.</param>
    /// <returns>A string that can be used for display name of an unregistered mod.</returns>
    internal static string GetDefaultModName(MelonMod mod)
        => mod.Info?.Name ?? "Unknown mod";

    /// <summary>
    /// Provides a string for the mod's description if it does not have a registered entry.
    /// </summary>
    /// <param name="mod">The mod to fetch info such as the author and version from, if available.</param>
    /// <returns>A string that can be used for the description of an unregistered mod.</returns>
    internal static string GetDefaultModDescription(MelonMod mod)
        => $"By {mod.Info?.Author ?? "???"}\nVersion {mod.Info?.Version ?? "???"}";
}