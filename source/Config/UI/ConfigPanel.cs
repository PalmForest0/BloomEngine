using BloomEngine.Config.Fields;
using BloomEngine.Internal;
using BloomEngine.Extensions;
using BloomEngine.UI;
using BloomEngine.Helpers;
using Il2CppReloaded.Input;
using Il2CppTekly.Localizations;
using Il2CppTekly.PanelViews;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace BloomEngine.Config.UI;

internal sealed class ConfigPanel
{
    /// <summary>
    /// Gets the amount of UI inputs successfully shown in this config panel.
    /// </summary>
    public int InputCount { get; private set; }
    
    /// <summary>
    /// Gets the GameObject which this ConfigPanel is keeping track of.
    /// </summary>
    public GameObject GameObject { get; }
    
    private readonly ModConfig config;
    
    private const int InputsPerPage = 7;
    private readonly int pageCount;
    private int pageIndex;
    
    private readonly RectTransform window;
    private readonly List<RectTransform> pages = [];

    // Page controls UI is only created if there are multiple pages
    private RectTransform? pageControlsRect;
    private GameObject? pageCountLabel;
    private GameObject? pageBackButton;
    private GameObject? pageNextButton;
    
    private static readonly Sprite ResetButtonSprite            = ResourceHelper.LoadSprite<BloomEngineMod>("BloomEngine.Resources.Config.ResetButton.png");
    private static readonly Sprite ResetButtonSpriteSelected    = ResourceHelper.LoadSprite<BloomEngineMod>("BloomEngine.Resources.Config.ResetButtonSelected.png");
    private static readonly Sprite InfoButtonSprite             = ResourceHelper.LoadSprite<BloomEngineMod>("BloomEngine.Resources.Config.InfoButton.png");
    private static readonly Sprite InfoButtonSpriteSelected     = ResourceHelper.LoadSprite<BloomEngineMod>("BloomEngine.Resources.Config.InfoButtonSelected.png");

    internal ConfigPanel(PanelView panel, ModConfig config)
    {
        this.config = config;
        pageCount = (int)Math.Ceiling((double)config.FieldCount / InputsPerPage);

        GameObject = panel.gameObject;
        window = InitializePanel(panel);

        SetupHeader();
        SetupButtons();
        SetupPages();
        
        // Create page controls if there are multiple pages
        if (pageCount > 1)
            CreatePageControls(window.parent.GetComponent<RectTransform>());

        // Add click blocker background
        if (UIHelper.MainMenuPanel.NotNull())
        {
            var clickBlockerTemplate = UIHelper.MainMenuPanel.transform.parent.Find("P_UsersPanel/Canvas/P_Scrim").gameObject;
            Object.Instantiate(clickBlockerTemplate, window.parent).transform.SetAsFirstSibling();
        }
        else BloomLogger.Error($"Cannot create config panel for {config.ModEntry.DisplayName} due to the MainMenuPanel being null.", ConfigService.LogPrefix);

        // Destroy all localizer components
        foreach (var localizer in panel.GetComponentsInChildren<TextLocalizer>(true))
            Object.Destroy(localizer);

        BloomLogger.Info(
            $"Successfully created config panel for {config.ModEntry.DisplayName}" +
            $"with {config.FieldCount} fields across {pageCount} page{(pageCount > 1 ? "s" : "")}.");
    }

    private RectTransform InitializePanel(PanelView panelView)
    {
        panelView.m_id = $"modConfig_{config.ModEntry.Id}";
        panelView.gameObject.name = $"P_ModConfig_{config.ModEntry.Id}";

        var windowRect = panelView.transform.Find("Canvas/Layout/Center/Window").GetComponent<RectTransform>();

        // Make panel size static if there are multiple pages
        if (pageCount > 1)
        {
            Object.Destroy(windowRect.GetComponent<ContentSizeFitter>());
            windowRect.sizeDelta = new Vector2(2800, 1900);
            windowRect.anchoredPosition = new Vector2(0, -75);
        }
        else windowRect.sizeDelta = new Vector2(2800, 0);

        windowRect.GetComponent<VerticalLayoutGroup>().childForceExpandHeight = false;

        return windowRect;
    }

    private void SetupButtons()
    {
        // Setup apply and cancel buttons
        UIHelper.ModifyButton(window.Find("Buttons").GetChild(0).gameObject, "P_ConfigButton_Apply", "Apply", () =>
        {
            config.ApplyInputAll();
            config.WriteToFile(true);
            ConfigService.HideConfigPanel();
        });

        UIHelper.ModifyButton(window.Find("Buttons").GetChild(1).gameObject, "P_ConfigButton_Cancel", "Cancel", ConfigService.HideConfigPanel);
    }

    private void SetupHeader()
    {
        // Change header text and sizing options
        var header = window.Find("HeaderText").GetComponent<TextMeshProUGUI>();
        header.text = $"{config.ModEntry.DisplayName} Config";
        header.enableAutoSizing = false;

        var headerLayout = header.gameObject.GetComponent<LayoutElement>();
        headerLayout.minHeight = 130f;
        headerLayout.preferredHeight = 130f;
        headerLayout.flexibleHeight = 0;
        header.GetComponent<RectTransform>().sizeDelta = new Vector2(header.GetComponent<RectTransform>().sizeDelta.x, 130f);
    }

    private void SetupPages()
    {
        var inputPages = config.ConfigFields.Chunk(InputsPerPage).ToList();

        for (int i = 0; i < inputPages.Count; i++)
        {
            // Create layout for this page
            var pageObj = new GameObject($"ConfigPage_{i}");
            var pageRect = pageObj.AddComponent<RectTransform>();
            pageRect.SetParent(window, false);
            pageRect.anchorMin = new Vector2(0, 1);
            pageRect.anchorMax = new Vector2(1, 1);
            pageRect.pivot = new Vector2(0.5f, 1);
            pageRect.offsetMin = Vector2.zero;
            pageRect.offsetMax = Vector2.zero;

            var pageLayout = pageObj.AddComponent<VerticalLayoutGroup>();
            pageLayout.spacing = 10;
            pageLayout.childControlWidth = true;

            var fitter = pageObj.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            foreach (var input in inputPages[i])
                CreateRow(input, pageRect);

            pages.Add(pageRect);
        }

        // Destroy the label used as a template
        Object.Destroy(window.Find("SubheadingText").gameObject);
    }

    private void CreateRow(ConfigFieldBase field, RectTransform parent)
    {
        // Create row GameObject
        var rowObj = new GameObject($"ConfigRow_{field.Identifier}");
        var rowRect = rowObj.AddComponent<RectTransform>();
        rowRect.SetParent(parent, false);

        // Add a HorizontalLayoutGroup to the row to position elements
        var rowGroup = rowObj.AddComponent<HorizontalLayoutGroup>();
        rowGroup.childAlignment = TextAnchor.MiddleLeft;
        rowGroup.childControlWidth = true;
        rowGroup.childControlHeight = false;
        rowGroup.childForceExpandWidth = false;
        rowGroup.childForceExpandHeight = false;
        rowGroup.spacing = 25;

        // Create LayoutElement to fixate height
        var layout = rowObj.AddComponent<LayoutElement>();
        layout.minHeight = 134;
        layout.preferredHeight = 134;
        layout.flexibleHeight = 0;

        // Create all the children in the right order
        CreateLabel(field, rowRect);
        CreateInput(field, rowRect);
        CreateSquareButton("ResetButton", rowRect, field.ResetInput, ResetButtonSprite, ResetButtonSpriteSelected);
        if (!string.IsNullOrWhiteSpace(field.Description))
            CreateSquareButton("InputInfoButton", rowRect, () => ConfigService.ConfigPopup.ShowWithText(field.Name, field.Description), InfoButtonSprite, InfoButtonSpriteSelected);

        InputCount++;
    }

    private void CreateLabel(ConfigFieldBase field, RectTransform parent)
    {
        var labelObj = Object.Instantiate(window.Find("SubheadingText").gameObject, parent);
        labelObj.name = "ConfigLabel";
        labelObj.SetActive(true);

        var layout = labelObj.AddComponent<LayoutElement>();
        layout.minWidth = 900;
        layout.preferredWidth = 900;
        layout.flexibleWidth = 0;

        var labelRect = labelObj.GetComponent<RectTransform>();
        labelRect.sizeDelta = new Vector2(900, 134);

        var text = labelObj.GetComponent<TextMeshProUGUI>();
        text.text = field.Name;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.alignment = TextAlignmentOptions.Left;
        text.enabled = true;
    }

    private static void CreateInput(ConfigFieldBase field, RectTransform parent)
    {
        var inputRect = field.CreateInput(parent, "ConfigInput");
        var layout = inputRect.gameObject.AddComponent<LayoutElement>();
        layout.minWidth = 1200;
        layout.preferredWidth = 1200;
        layout.flexibleWidth = 0;

        layout.minHeight = 134;
        layout.preferredHeight = 134;
        layout.flexibleHeight = 0;

        field.InputObjectCreated = true;
    }

    private static void CreateSquareButton(string name, RectTransform parent, Action onClick, Sprite normalSprite, Sprite? hoverSprite = null)
    {
        // Create the button using a wrapper and destroy unnecessary parts
        var wrapperRect = UIHelper.CreateUIWrapper(parent, name);
        var buttonObj = UIHelper.CreateButton("Button_Internal", wrapperRect, "", onClick);
        Object.Destroy(buttonObj.transform.Find("Label").gameObject);
        Object.Destroy(buttonObj.transform.Find("Background/ImageSelected").gameObject);

        UIHelper.StretchToParent(buttonObj.GetComponent<RectTransform>());

        // Modify and clean up the image component
        var buttonImg = buttonObj.FindComponent<Image>("Background/Image");
        buttonImg!.type = Image.Type.Simple;
        buttonImg.sprite = normalSprite;
        buttonImg.preserveAspect = true;

        // Make the sprite change on hover if needed
        if (hoverSprite.NotNull())
        {
            UIHelper.AddEventTrigger(buttonObj, EventTriggerType.PointerEnter, _ => buttonImg.sprite = hoverSprite);
            UIHelper.AddEventTrigger(buttonObj, EventTriggerType.PointerExit, _ => buttonImg.sprite = normalSprite);
        }

        var buttonLayout = wrapperRect.gameObject.AddComponent<LayoutElement>();
        buttonLayout.preferredWidth = 105;
        buttonLayout.preferredHeight = 105;

        var buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchoredPosition += new Vector2(0, 12);
    }

    private void CreatePageControls(RectTransform parent)
    {
        var pageControls = new GameObject("PageControls");
        pageControlsRect = pageControls.AddComponent<RectTransform>();
        pageControlsRect.SetParent(parent);

        pageControlsRect.anchorMin = new Vector2(0.5f, 0);
        pageControlsRect.anchorMax = new Vector2(0.5f, 0);
        pageControlsRect.pivot = new Vector2(0.5f, 0.5f);
        pageControlsRect.anchoredPosition = new Vector2(-420, 510);

        var horizontalLayout = pageControls.AddComponent<HorizontalLayoutGroup>();
        horizontalLayout.childAlignment = TextAnchor.MiddleCenter;
        horizontalLayout.spacing = 100;
        horizontalLayout.childControlHeight = false;
        horizontalLayout.childControlWidth = false;
        horizontalLayout.childForceExpandWidth = false;
        horizontalLayout.childForceExpandHeight = false;

        if(UIHelper.MainMenuPanel.IsNull())
        {
            BloomLogger.Error($"Cannot create config panel page controls for {config.ModEntry.DisplayName} due to the MainMenuPanel being null.", ConfigService.LogPrefix);
            return;
        }

        // Create previous page button
        pageBackButton = Object.Instantiate(UIHelper.MainMenuPanel.transform.parent.FindChild("P_HelpPanel/Canvas/Layout/Center/Arrows/NavArrow_Back").gameObject, pageControlsRect);
        Object.Destroy(pageBackButton.GetComponent<NavigationCheck>());
        pageBackButton.GetComponent<RectTransform>().sizeDelta = new Vector2(220, 200);
        var backButton = pageBackButton.GetComponent<Button>();
        backButton.onClick.RemoveAllListeners();
        backButton.onClick.AddListener(() => SetPageIndex(pageIndex - 1));

        // Create page count label
        pageCountLabel = Object.Instantiate(UIHelper.MainMenuPanel.transform.parent.FindChild("P_HelpPanel/Canvas/Layout/Center/PageCount").gameObject, pageControlsRect);

        // Create next page button
        pageNextButton = Object.Instantiate(UIHelper.MainMenuPanel.transform.parent.FindChild("P_HelpPanel/Canvas/Layout/Center/Arrows/NavArrow_Next").gameObject, pageControlsRect);
        Object.Destroy(pageNextButton.GetComponent<NavigationCheck>());
        pageNextButton.GetComponent<RectTransform>().sizeDelta = new Vector2(220, 200);
        var nextButton = pageNextButton.GetComponent<Button>();
        nextButton.onClick.RemoveAllListeners();
        nextButton.onClick.AddListener(() => SetPageIndex(pageIndex + 1));

        SetPageIndex(0);
    }


    /// <summary>
    /// Displays the panel and populates its UI input objects with the currently stored values of the associated fields.
    /// </summary>
    public void ShowPanel()
    {
        config.RefreshInputAll();

        SetPageIndex(0);
        GameObject.SetActive(true);

        if (pageCount > 1)
        {
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(pageControlsRect);
        }
    }

    /// <summary>
    /// Hides this panel.
    /// </summary>
    public void HidePanel()
    {
        ConfigService.ConfigPopup.Hide();
        GameObject.SetActive(false);
    }

    /// <summary>
    /// Sets the current page index, updating the displayed page and related UI elements accordingly.
    /// </summary>
    /// <param name="index">The index of the page to display.</param>
    private void SetPageIndex(int index)
    {
        // Page controls exist if there are multiple pages
        if (pageCount == 1)
            return;

        // Clamp and update page index and label
        pageIndex = Mathf.Clamp(index, 0, pageCount - 1);
        pageCountLabel!.transform.FindChild("Count").GetComponent<TextMeshProUGUI>().text = $"{pageIndex + 1}/{pageCount}";

        // Active the correct page
        for (int i = 0; i < pages.Count; i++)
            pages[i].gameObject.SetActive(i == index);

        // Update button interactability
        pageBackButton!.GetComponent<Button>().interactable = pageIndex > 0;
        pageNextButton!.GetComponent<Button>().interactable = pageIndex < pageCount - 1;
    }
}