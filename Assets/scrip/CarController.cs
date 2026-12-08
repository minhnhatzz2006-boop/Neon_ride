using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CarController : MonoBehaviour
{
    [Header("DI CHUYEN")]
    public float giaToc = 35f;
    public float tocDoToiDa = 12f;
    public float lucPhanh = 10f;

    [Header("LAUNCH / SPEED BOOST")]
    public float tocDoBan = 25f;
    public float thoiGianBan = 0.25f;

    private bool dangBiBan = false;
    private float boDemBan = 0f;
    private Vector2 huongBan = Vector2.right;

    [Header("NITRO")]
    public Image thanhNitro;
    public int soGemDeDayNitro = 5;
    public float tocDoNitro = 25f;
    public float thoiGianNitro = 0.3f;

    [Range(0f, 1f)]
    public float mucNitro = 0f;

    private int soGemDaAn = 0;
    private bool dangDungNitro = false;
    private float boDemNitro = 0f;
    private Vector2 huongNitro = Vector2.right;

    [Header("AIR CONTROL")]
    public float dieuKhienTrenKhong = 0.2f;

    [Header("TAKE OFF")]
    public float lucCatKhoi = 4f;

    [Header("GROUND CHECK")]
    public Transform diemKiemTraMatDat;
    public float banKinhKiemTra = 0.15f;
    public LayerMask lopMatDat;
    public float khoangCachRayMatDat = 0.8f;

    [Header("HUONG XE VA HIEU UNG")]
    public string tagDoc = "Doc";
    public float heSoTocDoDoc = 2f;

    public SpriteRenderer spriteRenderer;
    public bool spriteGocHuongSangPhai = true;
    public ParticleSystem hieuUngKhiChay;
    public float nguongTocDoHienHieuUng = 0.5f;
    public float gocHieuUngDiSangPhai = 90f;
    public float gocHieuUngDiSangTrai = -90f;

    private Vector3 viTriHieuUngBanDau;
    private bool dangHuongSangTrai = false;

    private Rigidbody2D rb;
    private bool dangTrenMatDat;
    private bool truocDoTrenMatDat;
    private float tocDoHienTai = 0f;

    void Start()
    {
        // Script nay duoc gan truc tiep tren Khung_Xe.
        // Rigidbody2D cua Khung_Xe la than xe ma code dieu khien.
        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError("CarController can duoc gan tren Khung_Xe, noi co Rigidbody2D.", this);
            enabled = false;
            return;
        }

        CapNhatThanhNitro();

        // Tim SpriteRenderer cua Vo_Xe la object con cua Khung_Xe.
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (hieuUngKhiChay != null)
        {
            viTriHieuUngBanDau = hieuUngKhiChay.transform.localPosition;
            hieuUngKhiChay.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    void Update()
    {
        if (rb == null)
            return;

        truocDoTrenMatDat = dangTrenMatDat;
        CheckGround();

        // Vua roi khoi mat dat thi tao luc cat khoi nhu code cu.
        if (truocDoTrenMatDat && !dangTrenMatDat)
        {
            rb.AddForce(Vector2.up * lucCatKhoi, ForceMode2D.Impulse);
        }

        // Space su dung Nitro khi da nhat du gem.
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame &&
            mucNitro >= 1f && !dangDungNitro && !dangBiBan)
        {
            KichHoatNitro();
        }

        CapNhatThanhNitro();
        CapNhatHuongXeVaHieuUng();
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        if (dangDungNitro)
            CapNhatNitro();
        else if (dangBiBan)
            UpdateLaunch();
        else
            Move();
    }

    // Nhan gem qua collider dang Is Trigger.
    void OnTriggerEnter2D(Collider2D other)
    {
        XuLyAnGem(other.transform);
    }

    // Nhan gem qua va cham vat ly neu Collider khong bat Is Trigger.
    void OnCollisionEnter2D(Collision2D collision)
    {
        XuLyAnGem(collision.collider.transform);
    }

    void XuLyAnGem(Transform vatCham)
    {
        if (vatCham == null)
            return;

        Transform gemTransform = vatCham;
        while (gemTransform != null && !gemTransform.CompareTag("gem"))
            gemTransform = gemTransform.parent;

        if (gemTransform == null)
            return;

        if (soGemDaAn < Mathf.Max(1, soGemDeDayNitro))
        {
            soGemDaAn++;
            mucNitro = (float)soGemDaAn / Mathf.Max(1, soGemDeDayNitro);
            mucNitro = Mathf.Clamp01(mucNitro);
            CapNhatThanhNitro();
        }

        Destroy(gemTransform.gameObject);
    }

    void KichHoatNitro()
    {
        mucNitro = 0f;
        soGemDaAn = 0;
        dangDungNitro = true;
        boDemNitro = thoiGianNitro;

        huongNitro = dangTrenMatDat ? GetGroundDirection() : Vector2.right;

        if (rb.linearVelocity.x < -0.1f)
            huongNitro = -huongNitro;

        rb.linearVelocity = huongNitro * tocDoNitro;
        CapNhatThanhNitro();
    }

    void CapNhatNitro()
    {
        boDemNitro -= Time.fixedDeltaTime;
        rb.linearVelocity = huongNitro * tocDoNitro;

        if (boDemNitro <= 0f)
        {
            dangDungNitro = false;
            boDemNitro = 0f;
        }
    }

    void CapNhatThanhNitro()
    {
        if (thanhNitro != null)
            thanhNitro.fillAmount = mucNitro;
    }

    public void Launch(float tocDo, float thoiGian)
    {
        if (dangBiBan)
            return;

        dangBiBan = true;
        tocDoBan = tocDo;
        thoiGianBan = thoiGian;
        boDemBan = thoiGian;

        huongBan = dangTrenMatDat ? GetGroundDirection() : Vector2.right;

        if (rb.linearVelocity.x < -0.1f)
            huongBan = -huongBan;

        rb.linearVelocity = huongBan * tocDoBan;
    }

    // Ban xe thang len tren theo truc Y cua World.
    public void LaunchLenTren(float tocDo, float thoiGian)
    {
        if (dangBiBan || rb == null)
            return;

        dangBiBan = true;
        tocDoBan = tocDo;
        thoiGianBan = thoiGian;
        boDemBan = thoiGian;

        // Khong phu thuoc goc xoay cua xe hay dia hinh.
        huongBan = Vector2.up;

        rb.linearVelocity = huongBan * tocDoBan;
    }

    void UpdateLaunch()
    {
        boDemBan -= Time.fixedDeltaTime;
        rb.linearVelocity = huongBan * tocDoBan;

        if (boDemBan <= 0f)
        {
            dangBiBan = false;
            boDemBan = 0f;
        }
    }

    // DIEU KHIEN MOI: A/D, tang toc giam toc muot va giu toc do tren doc.
    void Move()
    {
        float dauVao = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                dauVao = -1f;

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                dauVao = 1f;
        }

        RaycastHit2D ketQuaRaycast = new RaycastHit2D();
        if (diemKiemTraMatDat != null)
        {
            ketQuaRaycast = Physics2D.Raycast(
                diemKiemTraMatDat.position,
                Vector2.down,
                Mathf.Max(khoangCachRayMatDat, banKinhKiemTra + 0.12f),
                lopMatDat
            );
        }

        bool rayChamMatDat = false;
        if (ketQuaRaycast.collider != null)
        {
            float tocDoTheoPhapTuyen = Vector2.Dot(rb.linearVelocity, ketQuaRaycast.normal);
            // Khong coi la dang bam mat dat neu xe dang bay len ro rang.
            rayChamMatDat = tocDoTheoPhapTuyen <= 0.5f;
        }

        bool dangCoMatDat = dangTrenMatDat || rayChamMatDat;

        if (dangCoMatDat)
        {
            // Lay tiep tuyen cua mat duong. Vector nay giup xe chay theo do doc,
            // thay vi chi dieu khien truc X nhu code cu.
            Vector2 huongMatDuong = GetGroundDirection();

            if (ketQuaRaycast.collider != null)
            {
                Vector2 phapTuyen = ketQuaRaycast.normal;
                huongMatDuong = new Vector2(phapTuyen.y, -phapTuyen.x).normalized;
            }

            // Chuan hoa de huongMatDuong luon la huong sang phai.
            if (huongMatDuong.x < 0f)
                huongMatDuong = -huongMatDuong;

            bool dangTrenDoc = ketQuaRaycast.collider != null &&
                               ketQuaRaycast.collider.CompareTag(tagDoc);

            float heSoTocDo = dangTrenDoc ? heSoTocDoDoc : 1f;
            float tocDoMucTieu = dauVao * tocDoToiDa * heSoTocDo;

            // Tinh toc do theo mat doc, khong tinh rieng truc X.
            // Vi vay khi len/xuong doc, toc do doc van muot va on dinh.
            float tocDoTheoMatDuong = Vector2.Dot(rb.linearVelocity, huongMatDuong);
            float lucThayDoiTocDo = dauVao == 0f ? lucPhanh : giaToc;

            tocDoHienTai = Mathf.MoveTowards(
                tocDoTheoMatDuong,
                tocDoMucTieu,
                lucThayDoiTocDo * Time.fixedDeltaTime
            );

            // Chi dieu khien van toc doc; khi bam mat dat, bo thanh phan
            // van toc vuong goc voi mat duong de xe khong bi hut/tut toc tren doc.
            rb.linearVelocity = huongMatDuong * tocDoHienTai;
        }
        else
        {
            // Tren khong: giu vat ly roi tu do, chi cho phep A/D dieu chinh ngang nhe.
            if (dauVao != 0f)
            {
                float vanTocXMucTieu = dauVao * tocDoToiDa;
                float vanTocXMoi = Mathf.MoveTowards(
                    rb.linearVelocity.x,
                    vanTocXMucTieu,
                    giaToc * dieuKhienTrenKhong * Time.fixedDeltaTime
                );

                rb.linearVelocity = new Vector2(vanTocXMoi, rb.linearVelocity.y);
            }

            float gioiHanBay = tocDoToiDa * Mathf.Max(1f, heSoTocDoDoc);
            float vanTocXGioiHan = Mathf.Clamp(rb.linearVelocity.x, -gioiHanBay, gioiHanBay);
            rb.linearVelocity = new Vector2(vanTocXGioiHan, rb.linearVelocity.y);
            tocDoHienTai = rb.linearVelocity.x;
        }
    }

    // DOI HUONG XE VA BAT/TAT HIEU UNG.
    void CapNhatHuongXeVaHieuUng()
    {
        if (rb == null)
            return;

        if (rb.linearVelocity.x < -0.05f)
            dangHuongSangTrai = true;
        else if (rb.linearVelocity.x > 0.05f)
            dangHuongSangTrai = false;

        if (spriteRenderer != null)
        {
            if (spriteGocHuongSangPhai)
                spriteRenderer.flipX = dangHuongSangTrai;
            else
                spriteRenderer.flipX = !dangHuongSangTrai;
        }

        if (hieuUngKhiChay == null)
            return;

        Transform effectTransform = hieuUngKhiChay.transform;
        Vector3 viTri = viTriHieuUngBanDau;
        viTri.x = Mathf.Abs(viTriHieuUngBanDau.x) * (dangHuongSangTrai ? 1f : -1f);
        effectTransform.localPosition = viTri;

        float goc = dangHuongSangTrai ? gocHieuUngDiSangTrai : gocHieuUngDiSangPhai;
        effectTransform.localRotation = Quaternion.Euler(0f, 0f, goc);

        bool dangChay = Mathf.Abs(rb.linearVelocity.x) > nguongTocDoHienHieuUng && Time.timeScale > 0f;

        if (dangChay)
        {
            if (!hieuUngKhiChay.isPlaying)
                hieuUngKhiChay.Play();
        }
        else
        {
            if (hieuUngKhiChay.isPlaying)
                hieuUngKhiChay.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    Vector2 GetGroundDirection()
    {
        if (diemKiemTraMatDat == null)
            return Vector2.right;

        RaycastHit2D ketQuaRaycast = Physics2D.Raycast(
            diemKiemTraMatDat.position,
            Vector2.down,
            Mathf.Max(1.5f, khoangCachRayMatDat),
            lopMatDat
        );

        if (ketQuaRaycast.collider != null)
        {
            Vector2 phapTuyen = ketQuaRaycast.normal;
            Vector2 huong = new Vector2(phapTuyen.y, -phapTuyen.x).normalized;

            if (huong.x < 0f)
                huong = -huong;

            return huong;
        }

        return Vector2.right;
    }

    void CheckGround()
    {
        if (diemKiemTraMatDat == null)
        {
            dangTrenMatDat = false;
            return;
        }

        Collider2D ketQuaVaCham = Physics2D.OverlapCircle(
            diemKiemTraMatDat.position,
            banKinhKiemTra,
            lopMatDat
        );

        dangTrenMatDat = ketQuaVaCham != null;
    }

    void OnDrawGizmos()
    {
        if (diemKiemTraMatDat == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(diemKiemTraMatDat.position, banKinhKiemTra);

        Gizmos.color = Color.green;
        Gizmos.DrawLine(
            diemKiemTraMatDat.position,
            diemKiemTraMatDat.position + Vector3.down * Mathf.Max(1.5f, khoangCachRayMatDat)
        );
    }
}
