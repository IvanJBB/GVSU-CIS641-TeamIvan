using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenuButtons : MonoBehaviour
{
    public GameObject mainMenuCanvas;
    public GameObject optionsPanel;

    public void Play()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level1");
    }

    public void OpenOptions()
    {
        mainMenuCanvas.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        optionsPanel.SetActive(false);
        mainMenuCanvas.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }
}

