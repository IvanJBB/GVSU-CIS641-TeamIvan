using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class FallDetector : MonoBehaviour
{
    public float fallLimit = -10f;
    public GameObject gameOverPanel;

    private bool gameOver = false;

    void Update()
    {
        if (!gameOver && transform.position.y < fallLimit)
        {
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        gameOver = true;

        PlayerMovement movement = GetComponent<PlayerMovement>();

        if (movement != null)
            movement.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
            rb.velocity = Vector2.zero;

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}
