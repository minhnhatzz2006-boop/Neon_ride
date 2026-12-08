using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Cài đặt di chuyển")]
    public float distance = 3f;
    public float speed = 2f;

    private Vector3 startPosition;

    void Start()
    {
        
        startPosition = transform.position;
    }

    void Update()
    {
       
        float t = (Mathf.Sin(Time.time * speed - Mathf.PI / 2) + 1f) / 2f;

        
        transform.position = startPosition + Vector3.up * (t * distance);
    }
}