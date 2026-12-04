// "<  Value  >" picker used by the settings menu (On/Off, quality, resolution).
// Left/right on keyboard or gamepad changes it, Enter / A steps forward, the arrow buttons work with the mouse.
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingsCycler : Selectable, ISubmitHandler
{
    public TextMeshProUGUI valueText;
    public bool wrap = true;

    /// <summary>Runs with the new index when the player changes the value.</summary>
    public Action<int> onChanged;

    string[] options = new string[0];
    int index;

    public int Index => index;

    public void SetOptions(string[] newOptions, int selected)
    {
        options = newOptions ?? new string[0];
        SetIndexWithoutNotify(selected);
    }

    public void SetIndexWithoutNotify(int i)
    {
        index = options.Length == 0 ? 0 : Mathf.Clamp(i, 0, options.Length - 1);
        if (valueText != null) valueText.text = options.Length > 0 ? options[index] : "-";
    }

    public void Step(int direction)
    {
        if (!IsInteractable() || options.Length < 2) return;

        int i = index + direction;
        if (wrap) i = (i % options.Length + options.Length) % options.Length;
        else i = Mathf.Clamp(i, 0, options.Length - 1);
        if (i == index) return;

        SetIndexWithoutNotify(i);
        onChanged?.Invoke(index);
    }

    public override void OnMove(AxisEventData eventData)
    {
        if (eventData.moveDir == MoveDirection.Left) { Step(-1); eventData.Use(); return; }
        if (eventData.moveDir == MoveDirection.Right) { Step(1); eventData.Use(); return; }
        base.OnMove(eventData); // up/down moves to the next row
    }

    public void OnSubmit(BaseEventData eventData) => Step(1);
}
