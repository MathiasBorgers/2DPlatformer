using UnityEngine;
using TMPro;

public class WinUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI coinDisplay;
    public TextMeshProUGUI totalCoinsText;
    
    void OnEnable()
    {
        // Update coin display wanneer WinUI wordt geactiveerd
        UpdateCoinDisplay();
    }
    
    public void UpdateCoinDisplay()
    {
        int totalCoins = CoinManager.GetCoins();
        
        if (coinDisplay != null)
        {
            coinDisplay.text = "Coins Collected: " + totalCoins;
        }
        
        if (totalCoinsText != null)
        {
            totalCoinsText.text = totalCoins.ToString();
        }
        
        Debug.Log("WinUI showing " + totalCoins + " coins");
    }
    
    // Voor het activeren van WinUI vanuit andere scripts
    public void ShowWinScreen()
    {
        gameObject.SetActive(true);
        UpdateCoinDisplay();
    }
}