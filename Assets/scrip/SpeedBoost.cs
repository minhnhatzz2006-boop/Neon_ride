using UnityEngine;

public class SpeedBoost : MonoBehaviour
{
    public enum KieuBan
    {
        PhiaTruoc,
        LenTren
    }

    [Header("KIEU BAN")]
    public KieuBan kieuBan = KieuBan.PhiaTruoc;

    [Header("LAUNCH SETTINGS")]
    public float launchSpeed = 25f;
    public float launchDuration = 0.25f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CarController car = other.GetComponent<CarController>();

            if (car != null)
            {
                if (kieuBan == KieuBan.PhiaTruoc)
                {
                    // Ban ve phia truoc theo co che cu
                    car.Launch(launchSpeed, launchDuration);
                }
                else if (kieuBan == KieuBan.LenTren)
                {
                    // Ban thang len tren
                    car.LaunchLenTren(launchSpeed, launchDuration);
                }
            }
        }
    }
}