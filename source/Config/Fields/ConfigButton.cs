using BloomEngine.UI;
using MelonLoader;
using UnityEngine;

namespace BloomEngine.Config.Fields;

/// <summary>
/// A button that appears in the config and can have a custom on click action.
/// </summary>
/// <param name="name">The name of this button that will appear in the config as a label.</param>
/// <param name="buttonText">The text string of the button UI element.</param>
public sealed class ConfigButton(string name, string buttonText) : ConfigFieldBase(name)
{
    /// <summary>
    /// The text label of this config button.
    /// </summary>
    public string ButtonText { get; } = buttonText;

    /// <summary>
    /// The click action of this config button.
    /// </summary>
    public event Action<ConfigButton>? Clicked;
    
    /// <summary>
    /// Sets the click action of this config button. This should be used to initialize the event with an action upon creation.
    /// </summary>
    public Action<ConfigButton> OnClicked { init => Clicked += value; }
    
    /// <inheritdoc/>
    internal override GameObject CreateInput(RectTransform parent, string name)
    {
        var wrapperRect = UIHelper.CreateUIWrapper(parent, name);
        var buttonObj = UIHelper.CreateButton("Button", wrapperRect, ButtonText, () => Clicked?.Invoke(this));
        
        UIHelper.StretchToParent(buttonObj.GetComponent<RectTransform>());

        return wrapperRect.gameObject;
    }
    
    internal override void CreateMelonEntry(MelonPreferences_Category melonCategory) { }
    internal override void ResetInput() { }
    internal override void ApplyInput() { }
    internal override void UpdateInput() { }
}
