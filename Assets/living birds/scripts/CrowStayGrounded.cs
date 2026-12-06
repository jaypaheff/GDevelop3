using UnityEngine;

public class CrowStayGrounded : MonoBehaviour
{
    [Tooltip("Exact name of your Idle/Standing animation state in the Animator.")]
    public string idleAnimationName = "Idle";

    [Tooltip("Distance from the crow's pivot to the bottom of its feet.")]
    public float footOffset = 0.5f;

    public LayerMask groundLayers = ~0;

    private Animator anim;
    private Animation legacyAnim;
    private Rigidbody rb;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        legacyAnim = GetComponentInChildren<Animation>();
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        SnapToGround();

        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    private void LateUpdate()
    {
        // Keep the crow completely stationary on the ground
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Force Animator into Idle every frame (overrides any other flight scripts)
        if (anim != null && !string.IsNullOrEmpty(idleAnimationName))
        {
            if (!anim.GetCurrentAnimatorStateInfo(0).IsName(idleAnimationName))
            {
                anim.Play(idleAnimationName, 0);
            }
        }

        // Also handle Legacy Animation component if the model uses one
        if (legacyAnim != null && !string.IsNullOrEmpty(idleAnimationName))
        {
            if (!legacyAnim.IsPlaying(idleAnimationName))
            {
                legacyAnim.Play(idleAnimationName);
            }
        }
    }

    private void SnapToGround()
    {
        if (Physics.Raycast(transform.position + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 10f, groundLayers, QueryTriggerInteraction.Ignore))
        {
            Vector3 pos = transform.position;
            pos.y = hit.point.y + footOffset;
            transform.position = pos;
        }
    }
}
