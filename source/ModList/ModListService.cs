using System.Collections;
using BloomEngine.Internal;
using BloomEngine.ModList.UI;
using BloomEngine.UI;
using Il2CppUI.Scripts;
using MelonLoader;
using UnityEngine;

namespace BloomEngine.ModList;

/// <summary>
/// A static class responsible for registering mod entries and adding them to the mod list.
/// </summary>
public static class ModListService
{
    /// <summary>
    /// Specifies the prefix to use for all log messages from this service.
    /// </summary>
    internal const string LogPrefix = $"[{nameof(ModListService)}] ";

    /// <summary>
    /// Registry of MelonMods with corresponding mod list entries.
    /// </summary>
    internal static Dictionary<MelonMod, ModListEntry> ModEntries { get; } = new();
    
    /// <summary>
    /// Provides readonly access to all the entries currently registered in the mod list.
    /// </summary>
    public static IReadOnlyList<ModListEntry> Entries => ModEntries.Values.ToList();
    
    /// <summary>
    /// Creates a new mod entry which can be customized to describe how the mod should be displayed in the mod list.
    /// </summary>
    /// <param name="mod">The mod this entry belongs to.</param>
    /// <returns>A new <see cref="ModListEntry"/> for the given mod, or the current one if it already exists.</returns>
    public static ModListEntry CreateEntry(MelonMod mod)
    {
        if (ModEntries.TryGetValue(mod, out var entry))
        {
            BloomLogger.Warn($"Encountered duplicate {nameof(CreateEntry)}() call for {entry.DisplayName}, returning existing entry.", LogPrefix);
            return entry;
        }
            
        entry = new ModListEntry(mod);
        ModEntries[mod] = entry;
        
        BloomLogger.Info($"Successfully added {entry.DisplayName} to the mod list.", ModListService.LogPrefix);
        return entry;
    }

    /// <summary>
    /// Removes an existing mod entry from the mod list.
    /// </summary>
    /// <param name="entry">The mod entry that has already been registered.</param>
    /// <returns><see langword="true"/> if the entry was found and successfully removed.</returns>
    public static bool RemoveEntry(ModListEntry entry)
    {
        return ModEntries.Remove(entry.Mod);
    }

    /// <summary>
    /// Waits for the UIHelper to load all templates, then creates the mod list UI from the existing achievements UI.
    /// </summary>
    internal static IEnumerator Co_CreateModList(AchievementsUI achievementsUI)
    {
        yield return new WaitUntil((Il2CppSystem.Func<bool>)(() => UIHelper.AllTemplatesLoaded));

        BloomLogger.Info("All UI templates loaded, creating mod list.", LogPrefix);
        ModListUI.Create(achievementsUI);
    }
}