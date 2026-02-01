using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // Required for the New Input System

public class SceneLoader : MonoBehaviour
{
    void Update()
    {
        // Keyboard.current checks if a keyboard is connected
        // wasPressedThisFrame is the new equivalent of GetKeyDown
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Debug.Log("Escape key pressed! Attempting to load MainMenu...");
            LoadMainMenu();
        }
    }

    public void LoadMainMenu()
    {
        // Check if the scene exists in Build Settings to avoid a crash
        if (Application.CanStreamedLevelBeLoaded("MainMenu"))
        {
            Debug.Log("Scene 'MainMenu' found. Loading now.");
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            Debug.LogError("Side quest failed: 'MainMenu' scene is missing from Build Settings!");
        }
    }
}