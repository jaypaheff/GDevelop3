
using UnityEngine;
using TMPro;

public class WarningUI : MonoBehaviour
{
    public TextMeshProUGUI warningText;
    public Transform crow;
    public Collider safer;

    void Start()
    {
        warningText.text =
            "GET TO THE ISLAND\nTHE CARDINALS ARE CHASING YOU!";
    }

    void Update()
    {
        if (crow == null || safer == null)
            return;

        // Hide warning when crow enters safer
        bool isSafe = safer.bounds.Contains(crow.position);

        warningText.gameObject.SetActive(!isSafe);
    }
}
