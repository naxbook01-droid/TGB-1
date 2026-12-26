using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonController : MonoBehaviour
{
    public Transform cameraTransform;
    public VirtualJoystick moveJoystick;

    public float walkSpeed = 3.5f;
    public float runSpeed = 6f;
    public float rotationSpeed = 12f;
    public float gravity = -20f;

    private CharacterController controller;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector2 input;

        if (moveJoystick != null)
            input = moveJoystick.Direction;
        else
            input = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            );

        Vector3 movement = new Vector3(input.x, 0, input.y);

        if (movement.sqrMagnitude > 1)
            movement.Normalize();

        if (movement.sqrMagnitude > 0.01f)
        {
            Vector3 forward = cameraTransform != null
                ? cameraTransform.forward : Vector3.forward;

            Vector3 right = cameraTransform != null
                ? cameraTransform.right : Vector3.right;

            forward.y = 0;
            right.y = 0;

            movement = (forward.normalized * input.y +
                        right.normalized * input.x).normalized;

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(movement),
                rotationSpeed * Time.deltaTime
            );
        }

        float speed = runSpeed;

        if (movement.sqrMagnitude > 0.01f)
            speed = walkSpeed;

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = movement * speed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }
}
