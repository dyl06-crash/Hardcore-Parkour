// Dylan Meyer
// 11/19/2026
// Slow camera drift around the main menu island
using UnityEngine;

/// <summary>
/// Circles the camera slowly around a target, with a gentle up/down float.
/// screenOffset turns the view a few degrees so the target sits right of center, leaving room for the menu.
/// MainMenuBuilder puts it on the main menu camera.
/// </summary>
public class MenuCameraOrbit : MonoBehaviour
{
    public Transform target;
    // Distance from the target and height above it, in meters
    public float radius = 17f;
    public float height = 5.5f;
    [Tooltip("Degrees per second. Negative goes the other way.")]
    public float orbitSpeed = 3f;
    // Degrees around the target at t = 0
    public float startAngle = 210f;
    [Tooltip("Turns the camera left so the target appears right of center")]
    public float screenOffset = 14f;
    // Up/down float: amplitude in meters, speed in radians per second
    public float floatAmount = 0.35f;
    public float floatSpeed = 0.4f;

    void LateUpdate()
    {
        Apply(Time.time);
    }

    /// <summary>Places the camera where it would be at time t. The builder calls this with t = 0.</summary>
    public void Apply(float t)
    {
        Vector3 center = target != null ? target.position : Vector3.zero;
        float angle = (startAngle + t * orbitSpeed) * Mathf.Deg2Rad;
        float y = height + Mathf.Sin(t * floatSpeed) * floatAmount;

        Vector3 pos = center + new Vector3(Mathf.Sin(angle) * radius, y, Mathf.Cos(angle) * radius);
        Quaternion look = Quaternion.LookRotation(center - pos);

        transform.SetPositionAndRotation(pos, Quaternion.AngleAxis(-screenOffset, Vector3.up) * look);
    }
}
