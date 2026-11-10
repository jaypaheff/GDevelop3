using UnityEngine;
using UnityEngine.InputSystem;

public class FlyController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 30f;
    [SerializeField] private float sprintSpeed = 55f;
    [SerializeField] private float mouseSensitivity = 0.15f;

    [SerializeField] private Animator animator;

    private float yaw;
    private float pitch;

    private void Start()
    {
        Vector3 angles = transform.eulerAngles;

        yaw = angles.y;
        pitch = angles.x;

        if (pitch > 180f)
            pitch -= 360f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Look();
        Move();
    }

    private void Look()
    {
        if (Mouse.current == null)
            return;

        Vector2 mouse = Mouse.current.delta.ReadValue();

        yaw += mouse.x * mouseSensitivity;
        pitch -= mouse.y * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, -89f, 89f);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void Move()
    {
        if (Keyboard.current == null)
            return;

        Vector3 direction = Vector3.zero;
        float flyingDirectionX = 0f;

        if (Keyboard.current.wKey.isPressed)
            direction += transform.forward;

        if (Keyboard.current.sKey.isPressed)
            direction -= transform.forward;

        if (Keyboard.current.aKey.isPressed)
        {
            direction -= transform.right;
            flyingDirectionX = -1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            direction += transform.right;
            flyingDirectionX = 1f;
        }

        if (Keyboard.current.eKey.isPressed)
            direction += Vector3.up;

        if (Keyboard.current.qKey.isPressed)
            direction -= Vector3.up;

        // Animator
        if (animator != null)
        {
            animator.SetBool("flying", direction.sqrMagnitude > 0f);
            animator.SetFloat("flyingDirectionX", flyingDirectionX);
        }

        if (direction.sqrMagnitude == 0f)
            return;

        direction.Normalize();

        float speed = Keyboard.current.leftShiftKey.isPressed
            ? sprintSpeed
            : moveSpeed;

        transform.position += direction * speed * Time.deltaTime;
    }
}
