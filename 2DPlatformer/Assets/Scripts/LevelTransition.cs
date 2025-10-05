using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTransition : MonoBehaviour
{
    [Header("Level Settings")]
    public string nextLevelName = "Level2";
    
    [Header("Settings")]
    public bool resetCoinsOnLoad = false; // Voor main menu buttons
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            LoadNextLevel();
        }
    }
    
    public void LoadNextLevel()
    {
        // Zorg dat Time.timeScale normaal is
        Time.timeScale = 1f;
        
        // Reset coins alleen als het ingesteld is (voor main menu)
        if (resetCoinsOnLoad)
        {
            CoinManager.ResetCoins();
        }
        
        // Laad volgende level
        SceneManager.LoadScene(nextLevelName);
    }
    
    // Voor UI buttons - behoudt coins (tussen levels)
    public void LoadSpecificLevel(string levelName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelName);
    }
    
    // Voor Main Menu buttons - reset altijd coins
    public void StartNewGame(string levelName)
    {
        CoinManager.ResetCoins();
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelName);
    }
}