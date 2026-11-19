// Hover / select animation for main menu buttons
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Hovering with the mouse selects the button, so mouse and keyboard/gamepad share one highlight.
/// The selected button grows a little, its label slides right, its accent stripe fades in, and it ticks.
/// </summary>
[RequireComponent(typeof(Button))]
public class MenuButtonFx : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    public RectTransform label;
    public Graphic accent;
    public float hoverScale = 1.04f;
    public float labelSlide = 14f;
    public float speed = 14f;

    [Header("Sound")]
    public AudioSource sfx;
    public AudioClip hoverSound;
    [Range(0f, 1f)] public float hoverVolume = 0.6f;

    [Tooltip("Optional. Faded when the button can't be pressed (e.g. Continue with no save)")]
    public CanvasGroup group;
    [Range(0f, 1f)] public float disabledAlpha = 0.55f;

    Button button;
    bool selected;
    Vector2 labelHome;
    float quietUntil;

    void Awake()
    {
        button = GetComponent<Button>();
        if (label != null) labelHome = label.anchoredPosition;
        if (group == null) group = GetComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        // Don't tick for the selection the menu makes by itself when it opens
        quietUntil = Time.unscaledTime + 0.3f;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button.IsInteractable() && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (!selected && sfx != null && hoverSound != null && Time.unscaledTime > quietUntil)
            sfx.PlayOneShot(hoverSound, hoverVolume);
        selected = true;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        selected = false;
    }

    void Update()
    {
        bool on = selected && button.IsInteractable();
        float k = 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime);

        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * (on ? hoverScale : 1f), k);

        if (label != null)
        {
            Vector2 target = labelHome + (on ? new Vector2(labelSlide, 0f) : Vector2.zero);
            label.anchoredPosition = Vector2.Lerp(label.anchoredPosition, target, k);
        }

        if (accent != null)
        {
            Color c = accent.color;
            c.a = Mathf.Lerp(c.a, on ? 1f : 0f, k);
            accent.color = c;
        }

        if (group != null) group.alpha = button.IsInteractable() ? 1f : disabledAlpha;
    }
}
