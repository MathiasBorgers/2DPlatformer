using UnityEngine;

public class QuitGame : MonoBehaviour
{
    public void QuitApplication()
    {
        // Voor development in Unity Editor
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            Debug.Log("Game quit in editor");
        #else
            // Voor gebouwde applicatie
            Application.Quit();
            Debug.Log("Game quit");
        #endif
    }
    
    // Als je wilt dat de applicatie na een vertraging sluit
    public void QuitWithDelay(float delay)
    {
        Invoke("QuitApplication", delay);
    }
    
    // Voor als je een confirmatie dialog wilt
    public void QuitWithConfirmation()
    {
        // Simpele bevestiging (je kunt dit uitbreiden met een proper UI dialog)
        if (Application.isEditor)
        {
            QuitApplication();
        }
        else
        {
            // In een echte build zou je hier een confirmation dialog kunnen tonen
            QuitApplication();
        }
    }
}