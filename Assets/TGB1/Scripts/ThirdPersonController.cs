using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonController : MonoBehaviour
{
    public Transform cameraTransform;
    public float walkSpeed = 3.5f;
    public float runSpeed = 6f;
    public float rotationSpeed = 12f;
    public float gravity = -20f;

    private CharacterController controller;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 input = new Vector3(x, 0, z).normalized;
        Vector3 movement = Vector3.zero;

        if (input.magnitude > 0.01f)
        {
            Vector3 forward = cameraTransform != null
                ? cameraTransform.forward
                : Vector3.forward;

            Vector3 right = cameraTransform != null
                ? cameraTransform.right
                : Vector3.right;

            forward.y = 0;
            right.y = 0;

            movement = (forward.normalized * input.z +
                        right.normalized * input.x).normalized;

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(movement),
                rotationSpeed * Time.deltaTime
            );
        }

        float speed = Input.GetKey(KeyCode.LeftShift)
            ? runSpeed : walkSpeed;

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = movement * speed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }
}
