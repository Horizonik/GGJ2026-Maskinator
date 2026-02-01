using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Image livesSprite;
    [SerializeField] private List<Sprite> livesTracker;
    private int lives;
    public int score;
    
    [SerializeField] private TextMeshProUGUI scoreText;
    
    // Update score ui
    public void UpdateScore(int rating)
    {
        score += rating;
        scoreText.text = score.ToString();
    }

    //Temporary, replace with menu logic.
    void Start()
    {
        lives = 3; 
        score = 0;
        UpdateScore(score);
    }
    void OnEnable()
    {
        NPCManager.AngryNPCEvent += LoseLife;
    }
    void OnDisable()
    {
        NPCManager.AngryNPCEvent -= LoseLife;
    }

    void LoseLife()
    {
        if (lives > 1)
        {
            lives--;
            livesSprite.sprite = livesTracker[lives];
        }
        else
        {
            LoseGame();
        }
    }

    public void LoseGame()
    {
        SceneManager.LoadScene("LoseScene");
    }
    
    public void WinGame()
    {
        SceneManager.LoadScene("WinScene");
    }
}
