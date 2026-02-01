using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string mainSceneName = "MainMenu";
    [SerializeField] private string settingsSceneName = "SettingsMenu";
    [SerializeField] private string tutorialSceneName = "TutorialScene";
    [SerializeField] private string gameSceneName = "SampleScene";

    public CustomCursor cm; 
    void Awake()
    {
        // If you forgot to drag it in the inspector, this finds it automatically
        if (cm == null)
        {
            cm = Object.FindFirstObjectByType<CustomCursor>();
        }
    }
    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenTutorialScene()
    {
        Debug.Log("Opening tutorial scene...");
        SceneManager.LoadScene(tutorialSceneName); 
    } 

    public void OpenMainMenuScene()
    {
        Debug.Log("Opening main menu...");

        // Added a "null check" here to prevent the crash if cm is still missing
        if (SceneManager.GetActiveScene().name == "TutorialScene" && cm != null & !cm.is_initial)
        {
            cm.ChangeCursor(); 
        }
        else if (cm == null)
        {
            Debug.LogError("CustomCursor (cm) is still missing from the scene!");
        }

        SceneManager.LoadScene(mainSceneName);
    }

    public void OpenSettings()
    {
        Debug.Log("Opening settings scene...");
        SceneManager.LoadScene(settingsSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Closing the game.");
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}