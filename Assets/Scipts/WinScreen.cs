using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    public void QuitApp()
    {
        Application.Quit();
        Debug.Log("Application has quit.");
    }
}
