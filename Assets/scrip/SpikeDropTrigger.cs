
using System.Collections;
using UnityEngine;

public class SpikeDropTrigger : MonoBehaviour
{
    [Header("Danh sach gai")]
    [SerializeField] private Rigidbody2D[] spikes;

    [Header("Thoi gian giua cac gai")]
    [SerializeField] private float delayBetweenSpikes = 0.15f;

    private bool hasActivated = false;

    private void Awake()
    {
        // Tat vat ly cua tat ca gai luc dau
        foreach (Rigidbody2D spike in spikes)
        {
            if (spike != null)
            {
                spike.simulated = false;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Chi kich hoat khi xe cham vao vung Trigger
        if (hasActivated) return;

        if (other.CompareTag("Player"))
        {
            hasActivated = true;
            StartCoroutine(DropSpikes());
        }
    }

    private IEnumerator DropSpikes()
    {
        // Cho tung gai roi lan luot
        foreach (Rigidbody2D spike in spikes)
        {
            if (spike != null)
            {
                spike.simulated = true;
            }

            yield return new WaitForSeconds(delayBetweenSpikes);
        }
    }
}
