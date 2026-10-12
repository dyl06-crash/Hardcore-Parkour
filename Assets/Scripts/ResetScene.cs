using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetScene : MonoBehaviour
{
    void Start()
    {
        SceneManager.LoadScene(1);
    }
}
