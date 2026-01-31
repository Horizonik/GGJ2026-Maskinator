using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private string menuSceneName;
    [SerializeField] private string gameSceneName;

    public void QuitGame()
    {
        SceneManager.LoadScene(menuSceneName);
    }

    public void ResumeGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}