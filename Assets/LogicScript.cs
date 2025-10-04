using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerScore; // assumes 0
    public Text scoreText;
    public GameObject gameOverScreen;

    [ContextMenu("Increase Score")] // allows to manually add the score in Unity, handy for testing
    public void addScore(int scoreToAdd) // set public for other scripts to use this function
    {
        playerScore += scoreToAdd;
        scoreText.text = playerScore.ToString();
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // restarts the same scene when restarting, grabbing its active scene's name
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
    }
}
