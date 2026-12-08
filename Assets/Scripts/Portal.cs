using UnityEngine;
using UnityEngine.SceneManagement;

// Exit gate at the end of a level (needs a trigger collider). When the player walks in it stops the level
// stopwatch and loads nextScene. The level builders place it and set nextScene for each level.
public class Portal : MonoBehaviour
{
    // Scene name to load; it must be in Build Settings. Every level sets its own; MainMenu is the fallback.
    public string nextScene = "MainMenu";
    // Jingle played as you go through (set by LevelPolish; empty = silent)
    public AudioClip enterSound;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            // Stop the level stopwatch and save the time if it's a new best
            if (LevelStopwatch.Current != null) LevelStopwatch.Current.Finish();

            SoundFx.Play(enterSound);   // keeps playing into the next scene
            SceneManager.LoadScene(nextScene);
        }
    }
}
