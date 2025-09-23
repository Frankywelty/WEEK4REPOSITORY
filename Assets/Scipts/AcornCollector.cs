using UnityEngine;
using UnityEngine.SceneManagement;

public class AcornCollector : MonoBehaviour
{
    public int acornsCollected = 0; //tracks how many acorns the player has collected
    public int acornsToWin = 7; //number needed to win
    public string WinSceneName = "WinScene";

    private void OnTriggerEnter(Collider other)
    {
        // check if the object collided with has the tag "Acorn"
        if (other.CompareTag("Acorn"))
        {
            acornsCollected++; // Increase count
            Destroy(other.gameObject); //removes acorn from scene

            // If enough acorns are collected, trigger win condition
            if (acornsCollected >= acornsToWin)
            {
                WinGame();
            }
        }
    }

    void WinGame()
    {
        Debug.Log("You collected 10 acorns!");
        SceneManager.LoadScene(WinSceneName);
    }
}
