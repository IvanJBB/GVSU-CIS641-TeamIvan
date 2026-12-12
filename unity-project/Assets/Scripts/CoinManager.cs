using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    public TMPro.TMP_Text coinText;
    public AudioClip coinSound;

    public GameObject victoryPanel;
    public PlayerMovement playerMovement;

    public int coinsCollected = 0;
    public int totalCoins = 29;

    private AudioSource audioSource;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        victoryPanel.SetActive(false);
        UpdateCoinText();
    }

    public void AddCoin()
    {
        if (coinsCollected >= totalCoins)
            return;

        coinsCollected++;

        if (coinSound != null)
            audioSource.PlayOneShot(coinSound);

        UpdateCoinText();

        if (coinsCollected >= totalCoins)
            CompleteLevel();
    }

    void CompleteLevel()
    {
        if (playerMovement != null)
        {
            playerMovement.enabled = false;

            Rigidbody2D rb = playerMovement.GetComponent<Rigidbody2D>();

            if (rb != null)
                rb.velocity = Vector2.zero;
        }

        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void UpdateCoinText()
    {
        if (coinText != null)
            coinText.text = "Coins: " + coinsCollected + " / " + totalCoins;
    }
}
