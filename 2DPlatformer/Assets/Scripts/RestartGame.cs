using UnityEngine;

public class RestartGame : MonoBehaviour
{
    public void LoadCurrentScene()
    {
        // Reset coins bij restart
        CoinManager.ResetCoins();
        
        // Zorg ervoor dat time scale weer normaal is
        Time.timeScale = 1f;
        
        // Reload de scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level1");
    }
    
    // Voor als je alleen coins wilt resetten zonder scene reload
    public void ResetCoinsOnly()
    {
        CoinManager.ResetCoins();
    }
    
    // Quit game functionaliteit
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
