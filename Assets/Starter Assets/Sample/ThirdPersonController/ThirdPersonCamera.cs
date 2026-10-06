using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
  
    public Transform target;

   
    public float distance = 1f;
    public float height = 2.5f;

    
    public float mouseSensitivity = 0.15f;

    
    public float positionSmooth = 10f;
    public float rotationSmooth = 10f;

    private float yaw;
    private float pitch = 15f;

    void Start()
    {
        if (target != null)
        {
            yaw = target.eulerAngles.y;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        HandleMouseLook();
        FollowTarget();
    }

    private void HandleMouseLook()
    {
        if (Mouse.current == null)
            return;

        Vector2 mouse = Mouse.current.delta.ReadValue();

        yaw += mouse.x * mouseSensitivity;

        // Look up/down
        pitch -= mouse.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -30f, 60f);

        
        target.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    private void FollowTarget()
    {
       
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 targetPosition =
            target.position
            + Vector3.up * height
            - rotation * Vector3.forward * distance;

       
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            positionSmooth * Time.deltaTime
        );

       
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotation,
            rotationSmooth * Time.deltaTime
        );
    }

    private void OnDestroy()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}