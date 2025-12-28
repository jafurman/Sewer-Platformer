using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FishMover : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 1f;         // horizontal speed
    public float range = 5f;             // horizontal movement range from spawn
    public float bobAmplitude = 0.5f;    // vertical sine wave height
    public float bobFrequency = 1f;      // speed of vertical sine wave

    private Vector3 startPosition;
    private bool movingRight = true;
    private float timeOffset;            // offset for sine wave

    void Start()
    {
        startPosition = transform.position;

        timeOffset = Random.Range(0f, 2f * Mathf.PI);
    }

    void Update()
    {
        // --- Horizontal Movement ---
        float step = moveSpeed * Time.deltaTime * (movingRight ? 1 : -1);
        transform.position += new Vector3(step, 0f, 0f);

        // --- Check Bounds and Flip ---
        if (movingRight && transform.position.x >= startPosition.x + range)
        {
            movingRight = false;
            Flip();
        }
        else if (!movingRight && transform.position.x <= startPosition.x - range)
        {
            movingRight = true;
            Flip();
        }

        // --- Vertical Sine Wave with offset ---
        float newY = startPosition.y + Mathf.Sin(Time.time * bobFrequency + timeOffset) * bobAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
