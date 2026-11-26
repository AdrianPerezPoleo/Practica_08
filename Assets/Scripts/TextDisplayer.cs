using UnityEngine;
using TMPro;

public class TextDisplayer : MonoBehaviour
{
    private void Start()
    {
        CarBehaviour.OnObjectCollision += UpdateText;
    }

    private void UpdateText(int points)
    {
        GetComponent<TMPro.TextMeshProUGUI>().text = "Points: " + points;
    }
}
