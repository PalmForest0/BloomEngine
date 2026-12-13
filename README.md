<img alt="BloomEngine" src="./assets/banner-slim.png" />

<div align="center">

[![GameBanana](https://img.shields.io/badge/GameBanana-Visit-orange?style=flat&logo=gamebanana&logoColor=white)](https://gamebanana.com/mods/640948)&nbsp;&nbsp;&nbsp;&nbsp;[![Discord](https://img.shields.io/badge/Discord-Join-5865F2?style=flat&logo=discord&logoColor=white)](https://discord.gg/UfBMKTHN5b)&nbsp;&nbsp;&nbsp;&nbsp;[![GitHub tag](https://img.shields.io/github/v/tag/PalmForest0/BloomEngine?style=flat&color=blue&logo=github)](https://github.com/PalmForest0/BloomEngine/releases)

</div>

BloomEngine is a MelonLoader mod for **PvZ Replanted** that adds an in-game mod list and config manager.
It provides a straightforward API that allows developers to add a custom config to their mod and build PvZ-style UI with ease.
To add the mod to your game, install [MelonLoader](https://github.com/LavaGang/MelonLoader), download `BloomEngine.dll` from
the [releases section](https://github.com/PalmForest0/BloomEngine/releases) and place it in your `PVZ Replanted/Mods` folder.

> [!WARNING]
> The API is currently undergoing major changes as part of the upcoming 1.0.0 release of BloomEngine.
> The following developer section targets the latest stable release and won't apply if you're building from source.

## Developer Usage

### 1. Referencing BloomEngine
Download both `BloomEngine.dll` and `BloomEngine.xml` from the latest release version, found in the [releases section](https://github.com/PalmForest0/BloomEngine/releases).
Place both files somewhere in your mod project and add a reference to `BloomEngine.dll`. As long as the xml file is in the same folder, all API documentation should automatically appear when using a supported IDE.

> [!NOTE]
> While downloading `BloomEngine.xml` is technically optional, it is required for library documentation to be visible in your IDE.

### 2. Registering your mod
After referencing BloomEngine, you can now add you mod to the in-game mod menu like this:

```cs
using BloomEngine.ModMenu;
using BloomEngine.Helpers;
using MelonLoader;

internal sealed class YourCoreModClass : MelonMod
{
    public override void OnInitializeMelon()
    {
        ModMenuService.CreateEntry(this)
            .AddDisplayName("YourCoolMod")
            .AddDescription("Your cool mod description.")
            .AddIcon(AssetHelper.LoadSprite("YourModNamespace.YourResourcesFolder.YourModIcon.png"))
            .Register();
    }
}
```

### 3. Creating config inputs
To create config inputs for your mod, you can use the methods provided by `ConfigService`. BloomEngine provides built-in support for the following types: `string`, `int`, `float`, `bool` and `enum`.

Here is an example definition of a simple config input that sets a **display name**, **description** and **default value**.

```cs
public static BoolConfigInput TestBoolInput = ConfigService.CreateBool("Test Bool", "Cool description.", true);
```

Additionally, you can extend your config inputs with additional functionality through the provided methods, for example:

```cs
public static StringConfigInput TestStringInput = ConfigService.CreateString("Test String", "Cooler description.", "ABCDEFG")
    .WithOnValueChanged(val => Melon<YourCoreModClass>.Logger.Msg($"Value of {nameof(TestStringInput)} updated to \"{val}\""))
    .WithOnInputChanged(() => TestStringInput.Textbox.SetTextWithoutNotify(TestStringInput.Textbox.text.ToUpperInvariant()))
    .WithTransform(val => val.ToUpperInvariant())
    .WithValidate(val => !string.IsNullOrWhiteSpace(val));
```

### 4. Registering the config
Finally, to add the config inputs you just created to your mod's config, you must pass them to `AddConfigInputs(StringInput, BoolInput)` when registering your mod:

```cs
ModMenuService.CreateEntry(this)
    .AddDisplayName("YourCoolMod")
    .AddDescription("Your cool mod description.")
    .AddIcon(AssetHelper.LoadSprite("YourModAssembly.YourResourcesFolder.YourModIcon.png"))
    .AddConfigInputs(TestStringInput, TestBoolInput)
    .Register();
```

# Screenshots
<img width="1919" height="1079" alt="ModMenu" src="https://github.com/user-attachments/assets/73a0519e-0565-4cab-bf76-d2a7a2437d04" />
<img width="1919" height="1079" alt="ConfigPanel" src="https://github.com/user-attachments/assets/746f091a-72cf-47c0-9d64-f4649787c2fb" />

<hr>
<div align="center">
    <sub>This is an unofficial Mod permitted under the Plants vs. Zombies Mod Policy. Plant vs. Zombies game materials, copyrights, and trademarks are the property of Electronic Arts Inc. Electronic Arts and PopCap have not  endorsed and are not responsible for the operation or content of this Mod.</sub>
</div>
