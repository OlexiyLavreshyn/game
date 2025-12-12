using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private bool FacingRight = true;
    private Animator animator;  // Reference to the Animator

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();  // Get the Animator component
    }

    void Update()
    {
        // Get input from keyboard
        movement.x = Input.GetAxis("Horizontal");
        movement.y = Input.GetAxis("Vertical");

        // Calculate overall speed based on both horizontal and vertical input
        animator.SetFloat("Speed", movement.magnitude);

        // Flip character direction based on horizontal input
        if (movement.x < 0 && FacingRight)
        {
            Flip();
        }
        else if (movement.x > 0 && !FacingRight)
        {
            Flip();
        }
    }

    void FixedUpdate()
    {
        // Move character based on input
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    void Flip()
    {
        FacingRight = !FacingRight;
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale; // Apply the new scale to the character
    }
}
