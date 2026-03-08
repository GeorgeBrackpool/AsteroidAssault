using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class Scoreboard : MonoBehaviour
{
    [SerializeField] TMP_Text scoreboardText;
    ScoreManager scoreManager;

    private void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
        ResetMainGameScore();
    }
    private void Update()
    {
        scoreboardText.text = scoreManager.GetScore().ToString();
    }
    private void ResetMainGameScore()
    {
        // Used to reset the score and scoreboard to 0 when the main level is loaded. 
        if (SceneManager.GetActiveScene().name == "Main")
        {
            if (scoreManager != null) { scoreManager.ResetScore(); }
        }
    }
   
    
}
