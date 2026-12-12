using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class VictoryButtons : MonoBehaviour
{
    public GameObject victoryPanel;
    public GameObject optionsPanel;

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OpenOptions()
    {
        PauseMenu.returnToPause = false;
        victoryPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void BackToVictory()
    {
        optionsPanel.SetActive(false);
        victoryPanel.SetActive(true);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
