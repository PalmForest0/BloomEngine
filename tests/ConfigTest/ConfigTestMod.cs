using System.Runtime.InteropServices;
using BloomEngine.ModList;
using ConfigTest;
using MelonLoader;

[assembly: MelonInfo(typeof(ConfigTestMod), "BloomConfigTest", "0.0.1", "PalmForest")]
[assembly: MelonGame("PopCap Games", "PvZ Replanted")]
[assembly: ComVisible(false)]

namespace ConfigTest;

public class ConfigTestMod : MelonMod
{
    public override void OnInitializeMelon()
    {
        LoggerInstance.Warning("BloomEngine Config Test mod loaded successfully. This mod is for development purposes only!");
        
        var entry = ModListService.CreateEntry(this)
            .WithDisplayName("Bloom Config Test")
            .WithDescription("Config test mod for BloomEngine. Developer use only.")
            .Register();
    }
}