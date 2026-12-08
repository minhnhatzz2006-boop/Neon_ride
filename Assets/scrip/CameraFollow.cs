
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("DOI TUONG CAMERA THEO DOI")]
    public Transform target;

    [Header("VI TRI CAMERA")]
    public Vector3 offset = new Vector3(0f, 2f, -10f);

    [Header("TOC DO DI CHUYEN CAMERA")]
    public float smoothTime = 0.15f;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 targetPosition = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            offset.z
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );
    }
}
