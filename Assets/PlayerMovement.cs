using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public Animator anim; // Drag your character's Animator here

    public float speed = 8f;
    public float gravity = -19.81f;
    public float jumpHeight = 2.5f;

    Vector3 velocity;
    bool isGrounded;

    void Update()
    {
        isGrounded = controller.isGrounded;

        // Tell Animator if we are on the ground
        anim.SetBool("isGrounded", isGrounded);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // WASD Movement
      // Use GetAxisRaw instead of GetAxis
float x = Input.GetAxisRaw("Horizontal");
float z = Input.GetAxisRaw("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        
        controller.Move(move * speed * Time.deltaTime);

        // --- ANIMATION: SPEED ---
        // We use Magnitude to see how fast we are moving
        float currentMoveSpeed = new Vector2(x, z).sqrMagnitude;
        anim.SetFloat("Speed", currentMoveSpeed);

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            // --- ANIMATION: JUMP ---
            anim.SetTrigger("Jump");
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}