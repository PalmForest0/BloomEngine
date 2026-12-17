using BloomEngine.Internal;
using BloomEngine.Extensions;
using Il2CppReloaded;
using Il2CppReloaded.Input;
using Il2CppReloaded.UI;
using Il2CppSource.UI;
using Il2CppTekly.PanelViews;
using Il2CppTMPro;
using Il2CppUI.Scripts;
using MelonLoader;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace BloomEngine.UI;

/// <summary>
/// Static helper class that provides methods for creating UI elements.
/// </summary>
public static class UIHelper
{
    /// <summary>
    /// Specifies the prefix to use for all log messages from this static helper.
    /// </summary>
    private const string LogPrefix = $"[{nameof(UIHelper)}] ";

    /// <summary>
    /// Gets the MainMenuPanelView, or null if the Main Menu is currently inactive.
    /// </summary>
    public static MainMenuPanelView? MainMenuPanel { get; private set; }

    /// <summary>
    /// Gets the global PanelView container.
    /// </summary>
    public static PanelViewContainer GlobalPanels { get; private set; } = null!;

    /// <summary>
    /// Gets the zen garden panel container, or null if outside the ZenGarden scene.
    /// This scene does not include the Tree of Wisdom, which is part of the Gameplay scene.
    /// </summary>
    public static PanelViewContainer? ZenGardenPanels { get; internal set; }

    /// <summary>
    /// Gets the gameplay panel container, or null if outside the Gameplay scene.
    /// This scene also includes the Tree of Wisdom for some reason.
    /// </summary>
    public static PanelViewContainer? GameplayPanels { get; internal set; }

    /// <summary>
    /// Gets the Main Menu's achievements UI, or null if the Main Menu is currently inactive.
    /// </summary>
    public static AchievementsUI? AchievementsUI { get; internal set; }

    /// <summary>
    /// Rounded comic-style font that is used in places like the player name, level names, challenge names and the shop button.
    /// </summary>
    public static TMP_FontAsset? FontBrianneTod { get; private set; }

    /// <summary>
    /// Rough, bold font that is used in placed like the title and page label on the help screen and the "Player's House" text.
    /// </summary>
    public static TMP_FontAsset? FontHouseOfTerror { get; private set; }

    /// <summary>
    /// Gets a bool that is true when all UI element templates have been loaded.
    /// </summary>
    internal static bool AllTemplatesLoaded => _templateButton && _templateCheckbox && _templateDropdown && _templateSlider && _templateTextbox;

    private static GameObject? _templateContainer;

    private static GameObject? _templatePopup;
    private static GameObject? _templatePanel;
    
    private static GameObject? _templateTextbox;
    private static GameObject? _templateButton;
    private static GameObject? _templateCheckbox;
    private static GameObject? _templateDropdown;
    private static GameObject? _templateSlider;

    /// <summary>
    /// Attempts to load all necessary game UI screens and panels and performs other functions to initialize the UIHelper.
    /// </summary>
    internal static void InitializeIfReady(MainMenuPanelView? mainMenu, PanelViewContainer? globalPanels)
    {
        if (mainMenu.IsNull() || globalPanels.IsNull())
            return;
        
        MainMenuPanel = mainMenu;
        GlobalPanels = globalPanels;

        // Locate the fonts used in the game UI by finding specific text labels and getting their font assets.
        const string nameLabelPath = "Canvas/Layout/Center/Main/AccountSign/SignTop/NameLabel";
        const string helpPageLabelPath = "P_HelpPanel/Canvas/Layout/Center/PageCount/PageLabel";

        if (MainMenuPanel.transform.TryFindComponent<TextMeshProUGUI>(nameLabelPath, out var label1, LogPrefix))
            FontBrianneTod = label1.font;
        if (MainMenuPanel.transform.parent.TryFindComponent<TextMeshProUGUI>(helpPageLabelPath, out var label2, LogPrefix))
            FontHouseOfTerror = label2.font;

        CreateTemplates();

        BloomLogger.Info("Successfully loaded all UI elements.", LogPrefix);
    }

    /// <summary>
    /// Attempts to create template UI elements if they have not been created already.
    /// </summary>
    private static void CreateTemplates()
    {
        var optionsTransform = GlobalPanels.transform.Find("P_OptionsPanel/P_OptionsPanel_Canvas/Layout/Center/Panel/Top/NormalOptions/");

        if(_templateContainer.IsNull())
        {
            _templateContainer = new GameObject("BloomEngine_Templates");
            _templateContainer.SetActive(false);
            Object.DontDestroyOnLoad(_templateContainer);
        }

        if (_templatePopup.IsNull())
        {
            var popup = GlobalPanels.transform.Find("P_PopUpMessage02").gameObject;
            _templatePopup = Object.Instantiate(popup, _templateContainer.transform);
            _templatePopup.name = "PopupTemplate";
        }

        if (_templatePanel.IsNull())
        {
            var panel = MainMenuPanel!.transform.parent.Find("P_QuitPanel").gameObject;
            _templatePanel = Object.Instantiate(panel.gameObject, _templateContainer.transform);
            _templatePanel.name = "PanelTemplate";
        }
        
        if(_templateButton.IsNull())
        {
            var quitButton = MainMenuPanel!.transform.parent.Find("P_QuitPanel/Canvas/Layout/Center/Window/Buttons/P_BacicButton_Quit").gameObject;
            
            _templateButton = Object.Instantiate(quitButton, _templateContainer.transform);
            _templateButton.name = "ButtonTemplate";
            Object.DestroyImmediate(_templateButton.GetComponent<ExitGame>());
        }
        
        if(_templateTextbox.IsNull())
        {
            var nameInput = MainMenuPanel!.transform.parent .Find("P_UsersPanel_Rename/Canvas/Layout/Center/Rename/NameInputField").gameObject;
            
            _templateTextbox = Object.Instantiate(nameInput, _templateContainer.transform);
            _templateTextbox.name = "TextboxTemplate";
        }

        if(_templateCheckbox.IsNull())
        {
            _templateCheckbox = Object.Instantiate(optionsTransform.Find("Vibration/VibrationP_CheckBox (1)").gameObject, _templateContainer.transform);
            _templateCheckbox.name = "CheckboxTemplate";
        }

        if(_templateDropdown.IsNull())
        {
            _templateDropdown = Object.Instantiate(optionsTransform.Find("Resolution/Dropdown").gameObject, _templateContainer.transform);
            _templateDropdown.name = "DropdownTemplate";
        }
        
        if(_templateSlider.IsNull())
        {
            _templateSlider = Object.Instantiate(optionsTransform.Find("Music/MusicP_Slider").gameObject, _templateContainer.transform);
            _templateSlider.name = "SliderTemplate";
        }

        _templateContainer.DestroyBindersAndLocalizers();
        BloomLogger.Info("All UI template objects have been successfully created.", LogPrefix);
    }

    /// <summary>
    /// Creates a new Button UI element with the specified name, parent, display text, and click action.
    /// </summary>
    /// <param name="name">The name to assign to the button GameObject.</param>
    /// <param name="parent">The parent RectTransform under which the button will be instantiated.</param>
    /// <param name="text">The text to set the button label to.</param>
    /// <param name="onClick">The action to invoke when the button is clicked.</param>
    /// <returns>A GameObject representing the newly created button, configured with the specified properties.</returns>
    public static GameObject CreateButton(string name, RectTransform parent, string text, Action onClick)
    {
        var button = Object.Instantiate(_templateButton, parent)!;
        ModifyButton(button, name, text, onClick);

        var buttonRect = button.GetComponent<RectTransform>();
        buttonRect.sizeDelta = new Vector2(500f, buttonRect.sizeDelta.y);

        return button;
    }

    /// <summary>
    /// Creates a new textbox input as a child of the specified parent, with optional placeholder text.
    /// </summary>
    /// <param name="name">The name to assign to the created input GameObject.</param>
    /// <param name="text">The text that should initially be displayed in this textbox.</param>
    /// <param name="parent">The parent RectTransform under which the input will be instantiated.</param>
    /// <param name="placeholderText">The placeholder text to display when the input is empty. If null, the placeholder will be hidden.</param>
    /// <param name="onTextChanged">An optional callback invoked whenever the text in the input object is changed.</param>
    /// <param name="onDeselect">An optional callback invoked when the input object is deselected or submitted.</param>
    /// <returns>The <see cref="ReloadedInputField"/> component on the newly created text input object.</returns>
    public static ReloadedInputField CreateTextbox(string name, string text, RectTransform parent, string? placeholderText = null, Action<string>? onTextChanged = null, Action<string>? onDeselect = null)
    {
        var obj = Object.Instantiate(_templateTextbox, parent)!;
        obj.name = name;

        if (placeholderText is null)
            obj.transform.Find("Text Area").Find("Placeholder").gameObject.SetActive(false);
        else obj.transform.Find("Text Area").Find("Placeholder").GetComponent<TextMeshProUGUI>().text = placeholderText;

        var field = obj.GetComponent<ReloadedInputField>();
        field.navigation = new Navigation { mode = Navigation.Mode.Automatic };
        field.SetTextWithoutNotify(text);
        
        if (_templateDropdown.NotNull() && obj.TryFindComponent<Image>("Background", out var bgImg))
        {
            bgImg.sprite = _templateDropdown.GetComponent<Image>().sprite;
            field.transition = Selectable.Transition.None;
            
            var bgRect = obj.FindComponent<RectTransform>("Background")!;
            bgRect.offsetMin = new Vector2(0, -35);
            bgRect.offsetMax = new Vector2(0, 10);

            var textArea = obj.FindComponent<RectTransform>("Text Area")!;
            textArea.offsetMin = new Vector2(textArea.offsetMin.x + 20, textArea.offsetMin.y);
        }
        
        field.onValueChanged = new TMP_InputField.OnChangeEvent();
        field.onValueChanged.AddListener(_ => onTextChanged?.Invoke(field.text));

        field.onDeselect = new TMP_InputField.SelectionEvent();
        field.onDeselect.AddListener(_ => onDeselect?.Invoke(field.text));

        return field;
    }

    /// <summary>
    /// Creates a new Checkbox UI element as a Toggle under the specified parent.
    /// </summary>
    /// <param name="name">The name to assign to the created checkbox GameObject.</param>
    /// <param name="parent">The RectTransform that will serve as the parent for the checkbox.</param>
    /// <param name="value">The initial checked state of the checkbox, which is <see langword="false"/> by default.</param>
    /// <param name="onValueChanged">An optional callback that is invoked whenever the checkbox value changes.</param>
    /// <returns>A Toggle label representing the created checkbox with the provided default value.</returns>
    public static Toggle CreateCheckbox(string name, RectTransform parent, bool value = false, Action<bool> ?onValueChanged = null)
    {
        var obj = Object.Instantiate(_templateCheckbox, parent)!;
        obj.name = name;

        var toggle = obj.GetComponent<Toggle>();
        toggle.navigation = new Navigation { mode = Navigation.Mode.Automatic };
        toggle.SetIsOnWithoutNotify(value);

        toggle.onValueChanged = new Toggle.ToggleEvent();
        toggle.onValueChanged.AddListener(val => onValueChanged?.Invoke(val));

        return toggle;
    }

    /// <summary>
    /// Creates a PvZ-style Dropdown UI element as a child of the specified parent, and sets its options to the values of an enum.
    /// </summary>
    /// <param name="name">The name to assign to the newly created Dropdown GameObject.</param>
    /// <param name="parent">The RectTransform that will serve as the parent for the Dropdown.</param>
    /// <param name="selectedIndex">The index of the default selected option. If the index is out of range, it is set to 0.</param>
    /// <param name="textSelector">A selector that specifies the display string (or null to use the default via ToString) for a given enum option.</param>
    /// <param name="onValueChanged">An optional callback that is invoked whenever the Dropdowns's selection changes.</param>
    /// <returns>A ReloadedDropdown label with the newly added enum options.</returns>
    public static ReloadedDropdown CreateDropdown<TEnum>(string name, RectTransform parent, int selectedIndex = 0, Func<TEnum, string?>? textSelector = null, Action<TEnum>? onValueChanged = null) where TEnum : Enum
    {
        var values = Enum.GetValues(typeof(TEnum)).Cast<TEnum>().ToArray();
        string[] strings = values.Select(v => textSelector?.Invoke(v) ?? v.ToString()).ToArray();
        
        return CreateDropdown(name, parent, strings, selectedIndex, (i, _) => onValueChanged?.Invoke(values[i]));
    }

    /// <summary>
    /// Creates a PvZ-style Dropdown UI element as a child of the specified parent, and sets its options to the values of a string array.
    /// </summary>
    /// <param name="name">The name to assign to the newly created Dropdown GameObject.</param>
    /// <param name="parent">The RectTransform that will serve as the parent for the Dropdown.</param>
    /// <param name="options">The array of string options to add to the Dropdown.</param>
    /// <param name="selectedIndex">The index of the default selected option. If the index is out of range, it is set to 0.</param>
    /// <param name="onValueChanged">An optional callback that is invoked whenever the Dropdowns's selection changes.</param>
    /// <returns>A ReloadedDropdown label with the newly added enum options.</returns>
    public static ReloadedDropdown CreateDropdown(string name, RectTransform parent, string[] options, int selectedIndex = 0, Action<int, string>? onValueChanged = null)
    {
        var obj = Object.Instantiate(_templateDropdown, parent)!;
        obj.name = name;
        
        var dropdown = obj.GetComponent<ReloadedDropdown>();
        dropdown.navigation = new Navigation { mode = Navigation.Mode.Automatic };
        dropdown.ClearOptions();

        // Update the width and overflow settings on the main label
        var labelRect = dropdown.captionText.GetComponent<RectTransform>();
        labelRect.anchoredPosition = Vector2.zero;
        labelRect.sizeDelta = new Vector2(-210, labelRect.sizeDelta.y);
        labelRect.offsetMin = new Vector2(60, labelRect.offsetMin.y);
        dropdown.captionText.alignment = TextAlignmentOptions.BaselineLeft;
        dropdown.captionText.overflowMode = TextOverflowModes.Ellipsis;
        
        // Update width and overflow settings on the options labels
        var optionRect = dropdown.itemText.GetComponent<RectTransform>();
        optionRect.sizeDelta = new Vector2(1000, optionRect.sizeDelta.y);
        dropdown.itemText.alignment = TextAlignmentOptions.Center;
        dropdown.itemText.overflowMode = TextOverflowModes.Ellipsis;
        
        if (selectedIndex > options.Length - 1 || selectedIndex < 0)
            selectedIndex = 0;

        dropdown.AddOptions(options.ToIl2CppList());
        dropdown.SetValueWithoutNotify(selectedIndex);
        dropdown.RefreshShownValue();

        dropdown.onValueChanged = new TMP_Dropdown.DropdownEvent();
        dropdown.onValueChanged.AddListener(selection =>
        {
            onValueChanged?.Invoke(selection, options[selection]);
            dropdown.Hide(); // Force hide dropdown after selection
        });

        return dropdown;
    }

    /// <summary>
    /// Creates a new PvZ-style Slider UI element as a child of the specified parent, with the given name, value range, and
    /// default value. Optionally attaches a callback to handle value changes.
    /// </summary>
    /// <param name="name">The name to assign to the newly created Slider GameObject.</param>
    /// <param name="parent">The RectTransform that will serve as the parent for the Slider.</param>
    /// <param name="defaultValue">The initial value to set for the Slider, which is clamped to fit in the provided range.</param>
    /// <param name="minValue">The minimum value allowed for the Slider.</param>
    /// <param name="maxValue">The maximum value allowed for the Slider.</param>
    /// <param name="onValueChanged">An optional callback that is invoked whenever the Slider's value changes.</param>
    /// <returns>A Slider label configured with the specified range and value.</returns>
    public static Slider CreateSlider(string name, RectTransform parent, float defaultValue, float minValue, float maxValue, Action<float>? onValueChanged = null)
    {
        var obj = Object.Instantiate(_templateSlider, parent)!;
        obj.name = name;

        var slider = obj.GetComponent<Slider>();
        slider.minValue = minValue;
        slider.maxValue = maxValue;
        slider.SetValueWithoutNotify(Math.Clamp(defaultValue, Mathf.Min(minValue, maxValue), Mathf.Max(minValue, maxValue)));

        slider.navigation = new Navigation { mode = Navigation.Mode.Automatic };
        slider.onValueChanged = new Slider.SliderEvent();
        slider.onValueChanged.AddListener(val => onValueChanged?.Invoke(val));

        // Modify anchor and pivot of slider rects to stretch horizontally
        var slideArea = slider.handleRect.parent.GetComponent<RectTransform>();
        slideArea.anchorMin = new Vector2(0f, slideArea.anchorMin.y);
        slideArea.anchorMax = new Vector2(1f, slideArea.anchorMax.y);
        slideArea.offsetMin = new Vector2(18f, slideArea.offsetMin.y);
        slideArea.offsetMax = new Vector2(-40f, slideArea.offsetMax.y);
        slider.handleRect.pivot = new Vector2(0.5f, 0.5f);

        var background = obj.transform.Find("Background").gameObject.GetComponent<RectTransform>();
        background.anchorMin = new Vector2(0f, background.anchorMin.y);
        background.anchorMax = new Vector2(1f, background.anchorMax.y);
        background.offsetMin = new Vector2(15f, background.offsetMin.y);
        background.offsetMax = new Vector2(-35f, background.offsetMax.y);

        // Force a layout rebuild so the UI updates
        LayoutRebuilder.ForceRebuildLayoutImmediate(obj.GetComponent<RectTransform>());

        return slider;
    }


    /// <summary>
    /// Creates a custom popup that can be modified to display any message.
    /// </summary>
    /// <param name="panelId">The internal id of the new panel.</param>
    /// <param name="panelName">The object name of the new panel and the default title.</param>
    /// <returns>A <see cref="CustomPopup"/> instance that can be used to customize the popup.</returns>
    public static CustomPopup CreatePopup(string panelId, string panelName)
    {
        // Create the panel and rename it
        var panelObj = Object.Instantiate(_templatePopup, GlobalPanels.transform)!;
        panelObj.GetComponent<PanelView>().m_id = panelId;
        panelObj.name = panelName;
        
        var popup = panelObj.AddComponent<CustomPopup>();
        popup.SetupDefaults();
        return popup;
    }

    /// <summary>
    /// Creates a new UI panel from a template. This will become publicly usable as part of the API in the future.
    /// </summary>
    /// <param name="panelId">The internal id of the new panel.</param>
    /// <param name="panelName">The object name of the new panel and the default title.</param>
    /// <returns>The GameObject of the newly created panel.</returns>
    internal static GameObject CreatePanel(string panelId, string panelName)
    {
        var panelObj = Object.Instantiate(_templatePanel, GlobalPanels.transform)!;
        panelObj.GetComponent<PanelView>().m_id = panelId;
        panelObj.name = panelName;

        return panelObj;
    }
    
    /// <summary>
    /// Creates a new <see cref="GameObject"/> with a <see cref="RectTransform"/> and returns it.
    /// Useful for quickly creating a UI container object.
    /// </summary>
    /// <param name="parent">UI parent rect transform.</param>
    /// <param name="name">The string to set as the name of the created object.</param>
    /// <returns>The UI <see cref="RectTransform"/> label on the created wrapper object.</returns>
    public static RectTransform CreateUIWrapper(RectTransform parent, string name)
    {
        var obj = new GameObject(name) { layer = parent.gameObject.layer };
        var rect = obj.AddComponent<RectTransform>();
        rect.SetParent(parent, false);
        
        return rect;
    }

    /// <summary>
    ///  Resets the anchors, offsets and pivot of a given RectTransform and optionally gives it a new parent beforehand.
    /// </summary>
    /// <param name="child">The UI rect to place under the parent and modify.</param>
    /// <param name="parent">The parent UI rect to attach the child to.</param>
    public static void StretchToParent(RectTransform child, RectTransform? parent = null)
    {
        if(parent.NotNull())
            child.SetParent(parent, false);
        
        child.anchorMin = Vector2.zero;
        child.anchorMax = Vector2.one;
        child.offsetMin = Vector2.zero;
        child.offsetMax = Vector2.zero;
        child.pivot = new Vector2(0.5f, 0.5f);
    }

    /// <summary>
    /// Automatically adds an <see cref="EventTrigger"/> to an object and adds an action of the provided type.
    /// </summary>
    /// <param name="obj">The <see cref="GameObject"/> to add an event trigger to.</param>
    /// <param name="type">Type of event to add the action to.</param>
    /// <param name="action">The code to execute on this event.</param>
    public static void AddEventTrigger(GameObject obj, EventTriggerType type, Action<BaseEventData> action)
    {
        var entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(action);

        var trigger = obj.GetComponent<EventTrigger>() ?? obj.AddComponent<EventTrigger>();
        trigger.triggers ??= new Il2CppSystem.Collections.Generic.List<EventTrigger.Entry>();
        trigger.triggers.Add(entry);
    }

    /// <summary>
    /// Starts a coroutine to fade the alpha of a UI element over time.
    /// Calling this method again on the same UI element will stop previous fade coroutines.
    /// </summary>
    /// <param name="uiRect">The UI element to apply the fade to.</param>
    /// <param name="target">Target alpha value by the end of the fade.</param>
    /// <param name="duration">The duration of the fade in seconds.</param>
    public static void FadeUIAlpha(RectTransform uiRect, float target, float duration)
    {
        if (!uiRect) return;

        if (FadeCoroutines.TryGetValue(uiRect, out object? fadeCoToken))
            MelonCoroutines.Stop(fadeCoToken);

        FadeCoroutines[uiRect] = MelonCoroutines.Start(CoFadeAlphaTo(uiRect, target, duration));
    }

    private static IEnumerator CoFadeAlphaTo(RectTransform uiRect, float target, float duration)
    {
        var group = uiRect.GetComponent<CanvasGroup>() ?? uiRect.gameObject.AddComponent<CanvasGroup>();

        float start = group.alpha;
        float time = 0f;

        while (time < duration)
        {
            if (!group)
            {
                FadeCoroutines.Remove(uiRect, out _);
                yield break;
            }
            
            time += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(start, target, time / duration);
            yield return null;
        }

        group.alpha = target;
        FadeCoroutines.Remove(uiRect, out _);
    }

    private static readonly Dictionary<RectTransform, object> FadeCoroutines = new();


    /// <summary>
    /// Cleans up a PvZ Button and updates it with custom values.
    /// </summary>
    internal static GameObject ModifyButton(GameObject buttonObj, string newName, string newText, Action onClick)
    {
        // Update name and text
        buttonObj.name = newName;
        buttonObj.GetComponentInChildren<TextMeshProUGUI>().SetText(newText);

        // Remove garbage components
        if (buttonObj.TryGetComponent<ExitGame>(out var exit))
            Object.DestroyImmediate(exit);
        
        buttonObj.DestroyBindersAndLocalizers();

        var button = buttonObj.GetComponent<Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.Automatic };
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(onClick);

        return buttonObj;
    }
}