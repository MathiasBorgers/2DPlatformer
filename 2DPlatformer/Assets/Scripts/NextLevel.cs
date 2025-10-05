using UnityEngine;

public class NextLevel : MonoBehaviour
{

    public string nextLevelName;

    public void LoadNextLevel()
    {
        // Zorg ervoor dat time scale weer normaal is
        Time.timeScale = 1f;
        
        // Reload de scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextLevelName);
    }
}
