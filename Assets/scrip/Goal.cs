
using UnityEngine;

public class Goal : MonoBehaviour
{
    [Header("WIN MANAGER")]
    public WinManager winManager;

    private bool daThang = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (daThang)
            return;

        Transform playerRoot = other.transform.root;

        if (playerRoot.CompareTag("Player"))
        {
            if (winManager == null)
            {
                Debug.LogError("Goal chua duoc gan WinManager!");
                return;
            }

            daThang = true;
            winManager.ThangGame();

            Debug.Log("PLAYER DA VE DICH!");
        }
    }
}
