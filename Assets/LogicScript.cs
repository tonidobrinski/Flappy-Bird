using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;
    public GameObject gameOverScreen;

    [ContextMenu("Increase Score")]
    public void addScore(int scoreToAdd)
    {
        playerScore = playerScore + scoreToAdd;
        scoreText.text = playerScore.ToString();
    }

    public void restartGame()
    {
       SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
        //SceneManager.LoadScene("SampleScene");
        //UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
        if (gameOverScreen.activeSelf)
        {
            PauseGame();
        }
        else if (true)
        {

        }
    }
    public void Start()
    {
        gameOverScreen.SetActive(false);
    }
    void PauseGame()
    {
        Time.timeScale = 0;
    }
 
}
