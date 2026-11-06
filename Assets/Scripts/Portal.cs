using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    public string nextScene = "MovementTest";

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            // Stop the level stopwatch and save the time if it's a new best
            if (LevelStopwatch.Current != null) LevelStopwatch.Current.Finish();

            SceneManager.LoadScene(nextScene);
        }
    }
}
