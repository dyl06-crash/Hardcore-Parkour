// Put this next to an AudioSource so the Music or Effects slider in Settings controls it.
// LevelPolish adds one (Music channel) to each level's "Music" object.
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioVolume : MonoBehaviour
{
    public enum Channel { Music, Effects }

    public Channel channel = Channel.Effects;

    AudioSource source;
    float baseVolume; // the volume set in the Inspector

    void Awake()
    {
        source = GetComponent<AudioSource>();
        baseVolume = source.volume;
    }

    void OnEnable()
    {
        GameSettings.Changed += Apply;
        Apply();
    }

    void OnDisable() => GameSettings.Changed -= Apply;

    // Master volume isn't applied here: GameSettings puts it on AudioListener.volume, which scales every source
    void Apply()
    {
        float setting = channel == Channel.Music ? GameSettings.MusicVolume : GameSettings.SfxVolume;
        source.volume = baseVolume * setting;
    }
}
