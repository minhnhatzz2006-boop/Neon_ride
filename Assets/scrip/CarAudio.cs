
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CarAudio : MonoBehaviour
{
    [Header("AM THANH DONG CO")]
    public AudioSource engineAudio;
    public float amLuongDongCo = 0.5f;
    public float pitchToiThieu = 0.8f;
    public float pitchToiDa = 1.4f;
    public float tocDoToiDa = 12f;

    [Header("KIEM TRA CHUYEN DONG")]
    public float tocDoBatDau = 0.2f;

    private Rigidbody2D rb;
    private float amLuongHienTai;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (engineAudio != null)
        {
            engineAudio.loop = true;
            engineAudio.playOnAwake = false;
            engineAudio.volume = 0f;
            engineAudio.Stop();
        }
    }

    void Update()
    {
        XuLyAmThanhDongCo();
    }

    void XuLyAmThanhDongCo()
    {
        if (engineAudio == null) return;

        float tocDo = Mathf.Abs(rb.linearVelocity.x);

        float tiLeTocDo = Mathf.Clamp01(
            tocDo / Mathf.Max(tocDoToiDa, 0.01f)
        );

        // Chi phat khi xe bat dau di chuyen
        if (tocDo > tocDoBatDau)
        {
            if (!engineAudio.isPlaying)
            {
                engineAudio.Play();
            }
        }

        float amLuongMucTieu =
            tocDo > tocDoBatDau
            ? amLuongDongCo * tiLeTocDo
            : 0f;

        amLuongHienTai = Mathf.MoveTowards(
            amLuongHienTai,
            amLuongMucTieu,
            Time.deltaTime * 1.5f
        );

        engineAudio.volume = amLuongHienTai;

        engineAudio.pitch = Mathf.Lerp(
            pitchToiThieu,
            pitchToiDa,
            tiLeTocDo
        );

        // Dung am thanh khi xe da dung han
        if (tocDo <= tocDoBatDau && amLuongHienTai <= 0.001f)
        {
            engineAudio.Stop();
        }
    }
}
