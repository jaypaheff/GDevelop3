using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CrowPerch : MonoBehaviour
{
    [Header("Perch Detection")]
    [Tooltip("Layers the crow can stand/perch on (e.g., Default, Ground).")]
    public LayerMask groundLayers = ~0;
    
    [Tooltip("Distance from the crow's pivot to the bottom of its feet.")]
    public float footOffset = 0.5f;

    [Tooltip("How far below the feet to check for ground.")]
    public float groundCheckDistance = 0.15f;

    [Header("Animation")]
    [Tooltip("Name of the Bool parameter in your Animator (true = perched/grounded, false = flying).")]
    public string isPerchedParam = "IsPerched";

    public bool IsPerched { get; private set; }

    private Rigidbody rb;
    private Animator anim;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
    }

    private void FixedUpdate()
    {
        CheckGround();
    }

    private void CheckGround()
    {
        // Cast a ray straight down from the crow's center to just past its feet
        float rayLength = footOffset + groundCheckDistance;
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, rayLength, groundLayers, QueryTriggerInteraction.Ignore))
        {
            // Only perch if moving downward or already perched (prevents snapping mid-takeoff)
            if (rb.linearVelocity.y <= 0.1f)
            {
                SetPerched(true, hit.point.y);
                return;
            }
        }

        SetPerched(false, 0f);
    }

    private void SetPerched(bool perched, float groundY)
    {
        if (IsPerched == perched) return;
        IsPerched = perched;

        if (perched)
        {
            // Stop falling and lock cleanly onto the perch surface
            rb.linearVelocity = Vector3.zero;
            rb.useGravity = false;

            Vector3 pos = transform.position;
            pos.y = groundY + footOffset;
            transform.position = pos;
        }
        else
        {
            rb.useGravity = true;
        }

        if (anim != null && !string.IsNullOrEmpty(isPerchedParam))
        {
            anim.SetBool(isPerchedParam, perched);
        }
    }

    // Call this from your flight/jump script when the crow takes off
    public void TakeOff(float upwardForce = 5f)
    {
        SetPerched(false, 0f);
        rb.AddForce(Vector3.up * upwardForce, ForceMode.Impulse);
    }

    // Draws a yellow line in the Scene view so you can visually tune Foot Offset to match the crow's claws
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = IsPerched ? Color.green : Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * (footOffset + groundCheckDistance));
    }
}
