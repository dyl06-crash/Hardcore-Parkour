// Dylan Meyer
// 11/23/2026
// One line of the settings menu. Hovering anywhere on it selects its control,
// and the background lights up while that control is selected (so keyboard/gamepad users can see where they are).
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingsRow : MonoBehaviour, IPointerEnterHandler
{
    // All four are filled in by SettingsMenu.Row / AddSlider / AddCycler when the menu is built
    public Image background;
    public Selectable control;
    public Color normalColor = Color.clear;
    public Color selectedColor = new Color(1f, 1f, 1f, 0.1f);

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (control != null && control.IsInteractable() && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(control.gameObject);
    }

    void OnEnable()
    {
        if (background != null) background.color = normalColor; // no fade-out flash when the menu reopens
    }

    void Update()
    {
        if (background == null || control == null) return;

        bool selected = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == control.gameObject;
        // Frame-rate independent fade (about 90% of the way in 0.15 s); unscaled so it works while the game is paused
        float k = 1f - Mathf.Exp(-16f * Time.unscaledDeltaTime);
        background.color = Color.Lerp(background.color, selected ? selectedColor : normalColor, k);
    }
}
