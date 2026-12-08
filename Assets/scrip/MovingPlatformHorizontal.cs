using UnityEngine;

public class MovingPlatformHorizontal : MonoBehaviour
{
    [Header("CAI DAT DI CHUYEN")]
    public float distance = 1f;
    public float speed = 1.5f;

    private Vector3 viTriBanDau;
    private Vector3 huongDiChuyen;

    void Start()
    {
        viTriBanDau = transform.position;

        // Lay huong di chuyen theo goc xoay cua dia hinh
        huongDiChuyen = transform.right.normalized;
    }

    void Update()
    {
        float dichuyen = Mathf.PingPong(
            Time.time * speed,
            distance
        );

        transform.position =
            viTriBanDau + huongDiChuyen * dichuyen;
    }
}