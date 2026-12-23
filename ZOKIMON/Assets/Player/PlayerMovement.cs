using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;

    public float walk = 3f;
    public float sprint = 1.5f;
    private float speed;
    public float gravity = -9.81f;
    public float jumpHeight = 3;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    Vector3 velocity;
    bool isGrounded;

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if(isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        Keyboard kb = Keyboard.current;
        float x = (kb.dKey.isPressed ? walk : 0f) - (kb.aKey.isPressed ? walk : 0f);
        float z = (kb.wKey.isPressed ? walk : 0f) - (kb.sKey.isPressed ? walk : 0f);

        Vector3 move = transform.right * x + transform.forward * z;

        speed = kb.leftShiftKey.isPressed ? walk * sprint : walk;
        
        controller.Move(move * speed * Time.deltaTime);

        if(kb.spaceKey.wasPressedThisFrame && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2 * gravity);
        }
        
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }
}
