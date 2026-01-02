using UnityEngine;
using TMPro;

public class ChestHitCounter : MonoBehaviour
{
    public int hitCount = 0;

    // CAMBIADO a TextMeshPro (texto 3D)
    public TextMeshPro counterText;

    public string playerHandTag = "PlayerHand";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerHandTag))
        {
            hitCount++;
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        if (counterText != null)
        {
            counterText.text = hitCount.ToString();
        }
    }
}
