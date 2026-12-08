
using UnityEngine;
using TMPro;

public class SpeedDisplay : MonoBehaviour
{
    [Header("CAI DAT HIEN THI")]
    public Rigidbody2D carRigidbody;
    public TextMeshProUGUI speedText;

    [Header("TOC DO")]
    public float heSoChuyenDoi = 3.6f;

    void Update()
    {
        if (carRigidbody == null || speedText == null)
            return;

        // Lay toc do thuc te cua xe
        float tocDo = carRigidbody.linearVelocity.magnitude;

        // Doi sang km/h
        float tocDoKmh = tocDo * heSoChuyenDoi;

        // Hien thi toc do
        speedText.text = Mathf.RoundToInt(tocDoKmh) + " km/h";
    }
}
