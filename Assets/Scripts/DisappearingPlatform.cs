//Forest world platforms that vanish. Does not touch player movement.
using UnityEngine;

/// <summary>
/// Put on a platform that has a BoxCollider (on the Ground layer) and its visuals as children.
///
/// OnTouch: once the player stands on it, it shakes for warnTime, disappears for goneTime, then comes back.
/// Timed:   it blinks on its own: visible for visibleTime, gone for hiddenTime. timeOffset lets a row of
///          platforms blink in a wave. It shakes during the last warnTime seconds before it vanishes.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class DisappearingPlatform : MonoBehaviour
{
    public enum Mode { OnTouch, Timed }

    public Mode mode = Mode.OnTouch;

    [Header("On Touch")]
    [Tooltip("How long it shakes after the player lands before it disappears")]
    public float warnTime = 0.5f;
    [Tooltip("How long it stays gone before coming back")]
    public float goneTime = 2.5f;

    [Header("Timed")]
    public float visibleTime = 2f;
    public float hiddenTime = 1.5f;
    [Tooltip("Shifts this platform's cycle so a row of them can blink in a wave")]
    public float timeOffset = 0f;

    [Header("Look")]
    public float shakeAmount = 0.06f;
    public Color warnColor = new Color(1f, 0.45f, 0.35f);

    BoxCollider box;
    Renderer[] renderers;
    Transform visual;
    Vector3 visualHome;
    MaterialPropertyBlock block;
    readonly Collider[] hits = new Collider[8];

    float timer;
    State state = State.Solid;
    enum State { Solid, Warning, Gone }

    void Awake()
    {
        box = GetComponent<BoxCollider>();
        renderers = GetComponentsInChildren<Renderer>();
        visual = transform.childCount > 0 ? transform.GetChild(0) : null;
        if (visual != null) visualHome = visual.localPosition;
        block = new MaterialPropertyBlock();
    }

    void Update()
    {
        if (mode == Mode.Timed) UpdateTimed();
        else UpdateOnTouch();
    }

    void UpdateOnTouch()
    {
        switch (state)
        {
            case State.Solid:
                if (PlayerOnTop())
                {
                    state = State.Warning;
                    timer = warnTime;
                }
                break;

            case State.Warning:
                timer -= Time.deltaTime;
                Shake(1f - Mathf.Clamp01(timer / Mathf.Max(warnTime, 0.01f)));
                if (timer <= 0f)
                {
                    SetSolid(false);
                    state = State.Gone;
                    timer = goneTime;
                }
                break;

            case State.Gone:
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    SetSolid(true);
                    state = State.Solid;
                }
                break;
        }
    }

    void UpdateTimed()
    {
        float period = visibleTime + hiddenTime;
        if (period <= 0f) return;

        float t = Mathf.Repeat(Time.time + timeOffset, period);
        bool visible = t < visibleTime;

        if (visible != box.enabled) SetSolid(visible);

        if (visible)
        {
            float untilGone = visibleTime - t;
            if (untilGone < warnTime) Shake(1f - untilGone / Mathf.Max(warnTime, 0.01f));
            else ClearShake();
        }
    }

    bool PlayerOnTop()
    {
        Bounds b = box.bounds;
        Vector3 center = new Vector3(b.center.x, b.max.y + 0.15f, b.center.z);
        Vector3 half = new Vector3(Mathf.Max(b.extents.x - 0.05f, 0.05f), 0.2f, Mathf.Max(b.extents.z - 0.05f, 0.05f));

        int count = Physics.OverlapBoxNonAlloc(center, half, hits, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            if (hits[i].GetComponentInParent<PlayerMovement>() != null) return true;
        }
        return false;
    }

    void SetSolid(bool solid)
    {
        box.enabled = solid;
        foreach (var r in renderers) r.enabled = solid;
        ClearShake();
    }

    void Shake(float amount01)
    {
        if (visual != null)
        {
            Vector3 jitter = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)) * shakeAmount * amount01;
            visual.localPosition = visualHome + jitter;
        }

        Color c = Color.Lerp(Color.white, warnColor, amount01);
        block.SetColor("_BaseColor", c);
        block.SetColor("_Color", c);
        foreach (var r in renderers) r.SetPropertyBlock(block);
    }

    void ClearShake()
    {
        if (visual != null) visual.localPosition = visualHome;
        foreach (var r in renderers) r.SetPropertyBlock(null);
    }
}
