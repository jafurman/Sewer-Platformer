using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal; // Needed for Light2D

public class Enemy : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("Optional Effects")]
    public GameObject deathEffect;
    public float flashDuration = 0.1f;
    private SpriteRenderer sr;
    private Color originalColor;

    [Header("Color Settings")]
    public bool randomPastelColor = true; // Toggle in inspector
    private SpriteRenderer firstChildSR;
    private Light2D light2D; // Reference to Light2D

    public int xpReward = 25; // How much XP this enemy gives when killed

    void Start()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            originalColor = sr.color;

        // Check for Light2D
        light2D = GetComponent<Light2D>();

        // Apply random pastel color if toggle is on
        if (randomPastelColor)
        {
            Color pastel = GetRandomPastelColor();

            if (sr != null)
            {
                sr.color = pastel;
                originalColor = pastel; // Update original for flash reset
            }

            // Apply to first child only if it exists and has a SpriteRenderer
            if (transform.childCount > 0)
            {
                firstChildSR = transform.GetChild(0).GetComponent<SpriteRenderer>();
                if (firstChildSR != null)
                    firstChildSR.color = pastel;
            }

            // Apply to Light2D if it exists
            if (light2D != null)
            {
                light2D.color = pastel;
            }
        }
    }

    // Generates a random pastel color
    private Color GetRandomPastelColor()
    {
        // Pick values from 0.3 to 0.6 for darker tones
        float r = Random.Range(0.3f, 0.6f);
        float g = Random.Range(0.3f, 0.6f);
        float b = Random.Range(0.3f, 0.6f);

        return new Color(r, g, b, 1f);
    }

    // Called by Player attack
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage! Remaining: {currentHealth}");

        // Flash white briefly
        if (sr != null)
            StartCoroutine(FlashRed());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator FlashRed()
    {
        // Flash both SpriteRenderer and Light2D to white
        if (sr != null) sr.color = Color.white;
        if (light2D != null) light2D.color = Color.white;

        yield return new WaitForSeconds(flashDuration);

        // Restore original color
        if (sr != null) sr.color = originalColor;
        if (light2D != null) light2D.color = originalColor;
    }

    private void Die()
    {
        Debug.Log($"{gameObject.name} died!");

        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        // --- XP SYSTEM ---
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddXP(xpReward);
        }
        else
        {
            Debug.LogWarning("GameManager not found — XP not awarded.");
        }

        Destroy(gameObject);
    }
}
