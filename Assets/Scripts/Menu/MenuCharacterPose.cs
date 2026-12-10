// Dylan Meyer
// 11/19/2026
// Loops one animation on the character standing on the main menu island
using UnityEngine;

/// <summary>
/// Plays an animation clip on loop without needing an Animator Controller.
/// Put it on the root of the imported character model (the object that has the Animator).
/// </summary>
public class MenuCharacterPose : MonoBehaviour
{
    public AnimationClip clip;
    // Playback speed multiplier (1 = normal)
    public float speed = 1f;

    void Update()
    {
        if (clip == null) return;
        // Poses the model directly at the looped time; the minimum length avoids Repeat by zero on an empty clip
        float length = Mathf.Max(clip.length, 0.01f);
        clip.SampleAnimation(gameObject, Mathf.Repeat(Time.time * speed, length));
    }
}
