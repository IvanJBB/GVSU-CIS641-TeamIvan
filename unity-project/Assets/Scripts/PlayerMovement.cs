using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float jumpForce = 8f;
    public int maxJumps = 2;
    public float minPlayerX = -8f;

    public AudioClip jumpSound;

    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource audioSource;

    private int jumpsRemaining;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        jumpsRemaining = maxJumps;

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");
        if (move != 0)
        {
            GetComponent<SpriteRenderer>().flipX = move < 0;
        }

        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);

        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (jumpsRemaining > 0)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumpsRemaining--;
                isGrounded = false;

                if (jumpSound != null)
                    audioSource.PlayOneShot(jumpSound);
            }
        }

        if (transform.position.x < minPlayerX)
        {
            transform.position = new Vector3(
                minPlayerX,
                transform.position.y,
                transform.position.z
            );

            rb.velocity = new Vector2(0f, rb.velocity.y);
        }

        animator.SetFloat("VerticalVelocity", rb.velocity.y);
        animator.SetBool("IsMoving", move != 0);
        animator.SetBool("IsGrounded", isGrounded);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = maxJumps;
            isGrounded = true;
        }
    }
}
