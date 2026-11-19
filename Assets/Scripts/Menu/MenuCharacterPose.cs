// Loops one animation on the character standing on the main menu island
using UnityEngine;

/// <summary>
/// Plays an animation clip on loop without needing an Animator Controller.
/// Put it on the root of the imported character model (the object that has the Animator).
/// </summary>
public class MenuCharacterPose : MonoBehaviour
{
    public AnimationClip clip;
    public float speed = 1f;

    void Update()
    {
        if (clip == null) return;
        float length = Mathf.Max(clip.length, 0.01f);
        clip.SampleAnimation(gameObject, Mathf.Repeat(Time.time * speed, length));
    }
}
