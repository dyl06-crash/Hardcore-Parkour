using UnityEngine;
using UnityEngine.SceneManagement;

// Old bootstrap script from ResetScene.unity: as soon as that scene starts it loads build index 1.
// MainMenuBuilder has since taken ResetScene.unity out of Build Settings, and index 1 is now LV-ParkourTest.
public class ResetScene : MonoBehaviour
{
    void Start()
    {
        SceneManager.LoadScene(1);
    }
}
