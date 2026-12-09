// Fletcher Johnson
// 10/23/2026
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Exit gate at the end of a level (needs a trigger collider). When the player walks in it stops the level
// stopwatch, marks the level finished (which unlocks the next one) and loads nextScene. In the last level
// it shows the victory screen instead, with a victory fanfare and then a victory track in place of the level music. The level builders place it and set nextScene for each level.
public class Portal : MonoBehaviour
{
    // Scene name to load; it must be in Build Settings. Every level sets its own; MainMenu is the fallback.
    public string nextScene = "MainMenu";
    // Jingle played as you go through (set by LevelPolish; empty = silent)
    public AudioClip enterSound;
    // Last level only: fanfare as the victory screen opens, then music that loops under it (set by LevelPolish)
    public AudioClip victorySound;
    public AudioClip victoryMusic;

    bool used;   // the player can touch the trigger more than once before the scene changes

    void OnTriggerEnter(Collider other)
    {
        if (used || other.GetComponent<PlayerMovement>() == null) return;
        used = true;

        string level = SceneManager.GetActiveScene().name;
        GameProgress.MarkCompleted(level);

        // Stop the level stopwatch and save the time if it's a new best
        var stopwatch = LevelStopwatch.Current;
        bool timed = stopwatch != null;
        float time = timed ? stopwatch.Elapsed : 0f;
        bool newBest = timed && stopwatch.Finish();

        // Last level: "You win" screen; its Main Menu button leaves the level
        var pauseMenu = FindAnyObjectByType<PauseMenu>();
        if (GameProgress.IsFinalLevel(level) && pauseMenu != null)
        {
            pauseMenu.ShowVictory(level, timed, time, newBest);
            StartCoroutine(PlayVictory());
            return;
        }

        SoundFx.Play(enterSound);   // keeps playing into the next scene
        SceneManager.LoadScene(nextScene);
    }

    // The victory track isn't preloaded with the scene: load it now, so starting it on the victory screen doesn't hitch
    void Start()
    {
        if (victoryMusic != null && GameProgress.IsFinalLevel(SceneManager.GetActiveScene().name))
            victoryMusic.LoadAudioData();
    }

    // The victory screen freezes time (timeScale 0), so everything here runs on unscaled time
    IEnumerator PlayVictory()
    {
        // the level music: the looping 2D sources (3D ones are ambient sounds placed in the level)
        var music = new System.Collections.Generic.List<AudioSource>();
        foreach (var s in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            if (s.loop && s.isPlaying && s.spatialBlend < 0.5f) music.Add(s);
        var startVolumes = music.ConvertAll(s => s.volume);

        // Switch to the victory track, unless the level is already playing it (or there's none): then the level
        // music only dips under the fanfare and comes back
        bool switchTrack = victoryMusic != null && !music.Exists(s => s.clip == victoryMusic);

        // fanfare from this object, so it stops with the level if you leave for the main menu straight away
        AudioClip fanfare = victorySound != null ? victorySound : enterSound;
        if (fanfare != null)
        {
            var fx = gameObject.AddComponent<AudioSource>();
            fx.spatialBlend = 0f;
            fx.PlayOneShot(fanfare);
        }

        const float fadeOut = 0.6f, dip = 0.2f;
        yield return FadeMusic(music, startVolumes, 1f, switchTrack ? 0f : dip, fadeOut);
        if (switchTrack) foreach (var s in music) if (s != null) s.Stop();

        float length = fanfare != null ? fanfare.length : 0f;
        if (length > fadeOut) yield return new WaitForSecondsRealtime(length - fadeOut);

        if (!switchTrack)
        {
            yield return FadeMusic(music, startVolumes, dip, 1f, 1.5f);
            yield break;
        }

        // the victory track fades in and loops until you leave for the main menu
        var track = gameObject.AddComponent<AudioSource>();
        track.clip = victoryMusic;
        track.loop = true;
        track.spatialBlend = 0f;
        track.volume = 0f;
        track.Play();
        const float fadeIn = 1.5f, volume = 0.35f;   // same loudness as the level music
        for (float t = 0f; t < fadeIn; t += Time.unscaledDeltaTime)
        {
            track.volume = volume * t / fadeIn;
            yield return null;
        }
        track.volume = volume;
    }

    // Takes each source from `from` to `to` times its starting volume
    static IEnumerator FadeMusic(System.Collections.Generic.List<AudioSource> music, System.Collections.Generic.List<float> startVolumes,
                                 float from, float to, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.Lerp(from, to, t / seconds);
            for (int i = 0; i < music.Count; i++)
                if (music[i] != null) music[i].volume = startVolumes[i] * k;
            yield return null;
        }
        for (int i = 0; i < music.Count; i++)
            if (music[i] != null) music[i].volume = startVolumes[i] * to;
    }
}
