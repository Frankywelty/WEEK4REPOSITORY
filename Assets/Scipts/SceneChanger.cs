using UnityEngine;
using UnityEngine.SceneManagement; //Important

public class SceneChanger : MonoBehaviour
{
    // Load a scene by its build index
    public void LoadSceneIndex (int sceneIndex)
    {
        SceneManager.LoadScene(1);
    }
}
