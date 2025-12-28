using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class attackTimingScript : StateMachineBehaviour
{
    [Header("Movement Settings")]
    public float moveStrength = 0.4f;   // Overall horizontal speed
    public float upwardBoost = 0.1f;    // Slight upward component

    // Called when the animation state is entered
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Rigidbody2D rb = animator.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Determine facing direction (assumes localScale.x > 0 is right)
            float facingDirection = Mathf.Sign(animator.transform.localScale.x);

            // Create mostly horizontal vector with small upward boost
            Vector2 movement = new Vector2(facingDirection * moveStrength, upwardBoost);

            // Apply as a small impulse (instant velocity change)
            rb.velocity += movement;
        }
    }
}
