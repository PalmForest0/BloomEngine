using BloomEngine.Internal;
using BloomEngine.Helpers;
using BloomEngine.ModList;
using Il2CppInterop.Runtime.Injection;
using MelonLoader;

namespace BloomEngine;

internal sealed class BloomEngineMod : MelonMod
{
    public const string Name = "BloomEngine";
    public const string Version = "1.0.0-dev";
    public const string Author = "PalmForest";
    private const string Description = "Flexible mod list and config manager for PvZ Replanted.";
    private const string ModIconPath = "BloomEngine.Resources.ModList.BloomEngineIcon.png";
    
    public override void OnInitializeMelon()
    {
        ClassInjector.RegisterTypeInIl2Cpp<UI.CustomPopup>();
        
        BloomLogger.Initialize(LoggerInstance);
        
        ModListService.CreateEntry(this)
            .WithDisplayName(Name)
            .WithDescription(Description)
            .WithIcon(ResourceHelper.LoadSprite<BloomEngineMod>(ModIconPath))
            .Register();
    }
}