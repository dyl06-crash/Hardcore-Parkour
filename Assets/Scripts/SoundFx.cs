// Fletcher Johnson
// 12/4/2026
using UnityEngine;

// Plays one-off 2D sound effects (checkpoint bell, platform crack, shrine and portal jingles).
// Each sound gets its own short-lived object that survives scene loads, so a portal jingle isn't cut off.
// The clips are set on Checkpoint, DisappearingPlatform, AbilityShrine and Portal by LevelPolish when a level is built.
public static class SoundFx
{
    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        var go = new GameObject("SFX " + clip.name);
        Object.DontDestroyOnLoad(go);
        var source = go.AddComponent<AudioSource>();
        source.spatialBlend = 0f;   // 2D: same loudness wherever the camera is
        source.PlayOneShot(clip, volume);   // the Master Volume slider applies through AudioListener.volume
        Object.Destroy(go, clip.length + 0.1f);
    }
}
