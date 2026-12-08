
using UnityEngine;

public class HazardLose : MonoBehaviour
{
    [Header("WIN MANAGER")]
    public WinManager winManager;

    private bool daThua = false;

    [Header("DIEU KIEN XE LAT")]
    public Transform carTransform;
    public float gocLatThua = 120f;
    public float thoiGianLatThua = 0.5f;

    private float thoiGianDangLat = 0f;

    // Them bien kiem tra xe da lat du dieu kien
    private bool daLatDuDieuKien = false;

    private void Awake()
    {
        if (winManager == null)
        {
            winManager = FindFirstObjectByType<WinManager>();
        }

        if (carTransform == null)
        {
            carTransform = transform;
        }
    }

    private void Update()
    {
        if (daThua || carTransform == null)
            return;

        float gocHienTai = Mathf.Abs(
            Mathf.DeltaAngle(carTransform.eulerAngles.z, 0f)
        );

        if (gocHienTai >= gocLatThua)
        {
            thoiGianDangLat += Time.deltaTime;

            // Xe lat du 120 do lien tuc 0.5 giay
            if (thoiGianDangLat >= thoiGianLatThua)
            {
                daLatDuDieuKien = true;
            }
        }
        else
        {
            thoiGianDangLat = 0f;
            daLatDuDieuKien = false;
        }
    }

    // VA CHAM TRIGGER
    private void OnTriggerEnter2D(Collider2D other)
    {
        KiemTraHazard(other);
    }

    // KIEM TRA LIEN TUC KHI TRIGGER
    private void OnTriggerStay2D(Collider2D other)
    {
        KiemTraHazard(other);
    }

    // VA CHAM VAT LY
    private void OnCollisionEnter2D(Collision2D collision)
    {
        KiemTraHazard(collision.collider);
    }

    // KIEM TRA LIEN TUC KHI VA CHAM
    private void OnCollisionStay2D(Collision2D collision)
    {
        KiemTraHazard(collision.collider);
    }

    // KIEM TRA TAG CUA OBJECT VA CAC OBJECT CHA
    private void KiemTraHazard(Collider2D vatCham)
    {
        if (daThua || vatCham == null)
            return;

        Transform current = vatCham.transform;

        while (current != null)
        {
            if (current.CompareTag("Hazzards"))
            {
                // Cham gai thi thua ngay
                XuLyThua();
                return;
            }

            current = current.parent;
        }

        // Neu xe da lat du dieu kien va co va cham thi thua
        if (daLatDuDieuKien)
        {
            XuLyThua();
        }
    }

    // XU LY KHI THUA
    private void XuLyThua()
    {
        if (daThua)
            return;

        if (winManager == null)
        {
            winManager = FindFirstObjectByType<WinManager>();
        }

        if (winManager == null)
        {
            Debug.LogError("HazardLose khong tim thay WinManager!");
            return;
        }

        daThua = true;
        winManager.ThuaGame();

        Debug.Log("NGUOI CHOI DA THUA!");
    }
}
