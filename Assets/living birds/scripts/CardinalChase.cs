
using UnityEngine;

public class CardinalChase : MonoBehaviour
{
    public Transform crow;
    public Collider safer;

    public float speed = 5f;

    void Update()
    {
        if (crow == null || safer == null)
            return;

        // Stop chasing when the crow enters safer
        if (safer.bounds.Contains(crow.position))
            return;

        // Chase the crow
        transform.position = Vector3.MoveTowards(
            transform.position,
            crow.position,
            speed * Time.deltaTime
        );
    }
}
