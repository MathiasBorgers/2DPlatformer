using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;
    public TextMeshProUGUI coinText;
    
    [Header("Settings")]
    public bool resetCoinsOnStart = false; // Voor levels die altijd met 0 coins moeten starten
    
    void Awake()
    {
        Instance = this;
        
        // Check of we vanuit main menu komen
        if (resetCoinsOnStart || IsComingFromMainMenu())
        {
            ResetCoins();
        }
    }
    
    void Start()
    {
        UpdateCoinDisplay();
    }
    
    // Check of de vorige scene een main menu was
    private bool IsComingFromMainMenu()
    {
        string currentScene = SceneManager.GetActiveScene().name.ToLower();
        
        // Als dit de eerste game level is, reset coins
        return currentScene.Contains("level1") || currentScene.Contains("gamelevel") || currentScene.Contains("game");
    }
    
    public static int GetCoins()
    {
        return PlayerPrefs.GetInt("PlayerCoins", 0);
    }
    
    public static void AddCoin()
    {
        int currentCoins = GetCoins();
        PlayerPrefs.SetInt("PlayerCoins", currentCoins + 1);
        PlayerPrefs.Save();
        
        // Update UI direct
        if (Instance != null)
        {
            Instance.UpdateCoinDisplay();
        }
        
        Debug.Log("Coins: " + (currentCoins + 1));
    }
    
    public static void ResetCoins()
    {
        PlayerPrefs.SetInt("PlayerCoins", 0);
        PlayerPrefs.Save();
        
        if (Instance != null)
        {
            Instance.UpdateCoinDisplay();
        }
    }
    
    public void UpdateCoinDisplay()
    {
        if (coinText != null)
        {
            coinText.text = "Coins: " + GetCoins();
        }
    }
}