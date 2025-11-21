using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreScreen : MonoBehaviour
{
    public Text scoreText;
    public Text bestText;

    // Start is called before the first frame update
    void Start()
    {
        // Loading data
        int bestScore = PlayerPrefs.GetInt("BestScore", GameManager.bestScore);

        if(bestScore <= GameManager.bestScore)
        {
            // Saving new high score
            bestScore = GameManager.bestScore;
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save(); // Writes to disk
        }

        scoreText.text = GameManager.Scores[GameManager.currentScore];
        bestText.text = PlayerPrefs.GetString("BestScore", GameManager.Scores[bestScore]); // Loading data from PlayerPrefs
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
