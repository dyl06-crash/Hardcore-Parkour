// Dylan Meyer
// 11/19/2026
// Bobbing / spinning for main menu scenery
using UnityEngine;

/// <summary>
/// Makes an object float up and down and (optionally) spin. Used on the floating islands in the main menu.
/// Don't mark the object Static, or it can't move.
/// </summary>
public class MenuFloat : MonoBehaviour
{
    // Bob amplitude in meters, speed in radians per second; phase is in radians
    public float bobHeight = 0.2f;
    public float bobSpeed = 0.6f;
    [Tooltip("Shifts the bob so neighbouring objects don't move in sync")]
    public float phase;
    [Tooltip("Degrees per second around the world up axis")]
    public float spinSpeed;

    Vector3 home;

    void Start()
    {
        home = transform.localPosition;
    }

    void Update()
    {
        float t = Time.time * bobSpeed + phase;
        transform.localPosition = home + Vector3.up * (Mathf.Sin(t) * bobHeight);

        if (spinSpeed != 0f) transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }
}
