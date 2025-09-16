using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ball : MonoBehaviour
{
    public Rigidbody2D rb;
    public float startingSpeed;
    public float bounceRandomness = 0.3f;

    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        // Launch ball at random direction
        bool isRight = UnityEngine.Random.value >= 0.5f;
        float xVelocity = isRight ? 1f : -1f;
        float yVelocity = UnityEngine.Random.Range(-1f, 1f);

        rb.velocity = new Vector2(xVelocity * startingSpeed, yVelocity * startingSpeed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 🎨 Change color on impact
        spriteRenderer.color = new Color(Random.value, Random.value, Random.value);

        // 🔊 Play impact sound
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
        }

        // 🌀 Optional: Add random bounce
        Vector2 vel = rb.velocity;
        vel.y += Random.Range(-bounceRandomness, bounceRandomness);
        rb.velocity = vel.normalized * startingSpeed;
    }
}