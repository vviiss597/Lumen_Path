using UnityEngine;
using UnityEngine.SceneManagement; // for scene changing

public class GameManager : MonoBehaviour
{
    void Update()
    {
        // R key for restart
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartLevel();
        }
    }

    // 1. Restart (R key or die)
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // 2. next level (touching the open door)
    public void LoadNextLevel()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        // if there is new level --> transfer ; if not --> return bak to menu
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("You Win! Back to menu.");
            SceneManager.LoadScene(0);
        }
    }

    // 3. Start game button in menu
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    // 4.Exit button in menu
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Exit the game.");
    }

    // 5. level index button --> loading into selected level
    public void LoadLevelByIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    // 6. MENU button in each level
    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }

}
