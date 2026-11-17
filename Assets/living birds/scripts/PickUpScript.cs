
using UnityEngine;
using UnityEngine.InputSystem;

public class EnvelopePickup : MonoBehaviour
{
    [Header("Envelope Settings")]
    public GameObject envelope;
    public Transform holdPoint;

    [Header("Interaction Settings")]
    public float pickupRange = 15f;

    [Header("Drop Settings")]
    public float dropDistance = 2f;
    public float dropForce = 2f;
    public float upwardForce = 1f;

    private Rigidbody envelopeRb;
    private Collider envelopeCollider;

    private bool isHolding = false;

    void Start()
    {
        if (envelope == null || holdPoint == null)
        {
            Debug.LogError("Envelope or Hold Point is missing!");
            enabled = false;
            return;
        }

        envelopeRb = envelope.GetComponent<Rigidbody>();
        envelopeCollider = envelope.GetComponent<Collider>();

        if (envelopeRb == null || envelopeCollider == null)
        {
            Debug.LogError("Envelope needs a Rigidbody and Collider!");
            enabled = false;
            return;
        }
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (!isHolding)
        {
            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                TryPickupEnvelope();
            }
        }
        else
        {
            if (Keyboard.current.gKey.wasPressedThisFrame)
            {
                DropEnvelope();
            }
        }
    }

    void TryPickupEnvelope()
    {
        float distance = Vector3.Distance(
            transform.position,
            envelope.transform.position
        );

        if (distance <= pickupRange)
        {
            PickUpEnvelope();
        }
    }

    void PickUpEnvelope()
    {
        isHolding = true;

        envelopeRb.linearVelocity = Vector3.zero;
        envelopeRb.angularVelocity = Vector3.zero;
        envelopeRb.isKinematic = true;

        envelopeCollider.enabled = false;

        envelope.transform.SetParent(holdPoint);

        envelope.transform.localPosition = Vector3.zero;
        envelope.transform.localRotation = Quaternion.identity;

        Debug.Log("Envelope picked up!");
    }

    void DropEnvelope()
    {
        isHolding = false;

        envelope.transform.SetParent(null);

        envelope.transform.position =
            holdPoint.position +
            transform.forward * dropDistance;

        envelopeRb.isKinematic = false;
        envelopeCollider.enabled = true;

        envelopeRb.AddForce(
            transform.forward * dropForce +
            Vector3.up * upwardForce,
            ForceMode.Impulse
        );

        Debug.Log("Envelope dropped!");
    }
}
