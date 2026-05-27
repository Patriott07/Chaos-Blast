using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.EventSystems;
public class LetterBlock : MonoBehaviour, IPointerDownHandler
{
    private Rigidbody2D rb;
    public float maxSpeed = 5f;
    public float minSpeed = 1.5f; // Batas kecepatan minimal sebelum diberi dorongan otomatis
    public char charRef;

    [Header("Tap Interaction Settings")]
    public float tapForce = 3f;
    public float flyToBoxDuration = 0.4f; // Kecepatan meluncur ke kotak jawaban
    public bool isFlyingToBox = false;
    private CircleCollider2D circleCollider;
    private SpriteRenderer sp;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sp = GetComponent<SpriteRenderer>();
    }

    public void DestroyMe()
    {
        Destroy(gameObject);
    }

    public void SetupBlock(char letter, Vector2 explodeForce)
    {
        charRef = letter;
        // Lempar balok huruf ke arah acak ke atas dengan gaya ledakan
        rb.AddForce(explodeForce, ForceMode2D.Impulse);

        // Beri efek rotasi acak biar lebih organik pas melayang
        rb.AddTorque(Random.Range(-0.5f, 0.5f), ForceMode2D.Impulse);
    }

    void FixedUpdate()
    {
        // JANGAN jalankan limitasi kalau balok lagi terbang meluncur ke kotak jawaban
        if (isFlyingToBox) return;

        // 1. Batasi Kecepatan Maksimal (Biar ga lebay)
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }

        // ====================================================================
        // 🔥 SOLUSI ANTI-PUYENG: BATASI KECEPATAN ROTASI MAKSIMAL 10 DERADJAT/DETIK
        // ====================================================================
        // Mathf.Clamp bakal mengunci nilai rb.angularVelocity agar tidak pernah 
        // lebih kecil dari -10 (putar kiri) dan tidak pernah lebih besar dari 10 (putar kanan)
        rb.angularVelocity = Mathf.Clamp(rb.angularVelocity, -120f, 120f);
        // ====================================================================

        // 2. SOLUSI ANTI-DIEM: Cek jika balok terlalu lambat atau hampir berhenti di pojokan
        if (rb.linearVelocity.magnitude < minSpeed)
        {
            Vector2 kickDirection = new Vector2(Random.Range(-0.8f, 0.8f), Random.Range(0.5f, 1f)).normalized;
            rb.AddForce(kickDirection * minSpeed, ForceMode2D.Impulse);

            // Tambah sedikit putaran biar estetik (tetap aman karena di-clamp di atas)
            rb.AddTorque(Random.Range(-0.3f, 0.3f), ForceMode2D.Impulse);
        }
    }

    // FUNGSI UTAMA SAAT BALOK DI-KLIK/DI-SENTUH
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Try to pencet..");
        if (isFlyingToBox) return;

        // 1. Tanya ke Game Manager lo, kolom indeks keberapa yang saat ini kosong
        // (Misal lo punya script GameManager yang mencatat progress jawaban player)

        AudioManager.Instance.pop.Stop();
        AudioManager.Instance.pop.pitch = Random.Range(0.95f, 1.05f);
        AudioManager.Instance.pop.Play();

        int targetColumnIndex = GameManager.Instance.GetCurrentEmptyColumnIndex();
        Instantiate(ParticleManager.Instance.Key_part, transform.position, Quaternion.identity);
        Camera.main.DOShakeRotation(0.05f, 0.95f, 5);

        if (targetColumnIndex == -1)
        {
            Debug.Log("Waduh Sob, kolom jawaban udah penuh semua!");
            return;
        }

        // 2. Ambil koordinat dunia dari kotak target tersebut
        TrueCenterRowLayout layoutGroup = FindObjectOfType<TrueCenterRowLayout>();
        Vector3 targetWorldPos = layoutGroup.GetWorldPositionOfBox(targetColumnIndex);

        if (targetWorldPos != Vector3.zero)
        {
            isFlyingToBox = true;

            // 3. JINAKKAN PHYSICS: Matikan simulasi gravitasi dan tabrakan biar meluncurnya mulus
            rb.simulated = false;
            if (circleCollider != null) circleCollider.enabled = false;

            // 4. Update status indeks kolom di Game Manager lo biar keisi (+1)
            GameManager.Instance.FillColumn(targetColumnIndex, charRef.ToString());

            // 5. JUICY TWEEN EFFECT: Terbangkan balok, putar rotasinya jadi tegak lurus (0), 
            // dan paskan ukurannya dengan kotak UI target saat sampai
            transform.DORotate(Vector3.zero, flyToBoxDuration - 0.2f);
            transform.GetComponent<SpriteRenderer>().DOFade(0f, flyToBoxDuration * 0.5f);
            // Opsional: Bikin efek membesar sedikit sebelum pas masuk kotak biar kerasa punchy
            transform.DOScale(transform.localScale * 1.1f, flyToBoxDuration * 0.3f).OnComplete(() =>
            {
                transform.DOScale(Vector3.one, flyToBoxDuration * 0.5f);
            });

            // Jalankan pergerakan utamanya menuju koordinat dunia kotak jawaban
            transform.DOMove(targetWorldPos, flyToBoxDuration * 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                // Begitu sampai di target, jalankan efek sfx atau partikel kecil sebagai konfirmasi
                Debug.Log($"Balok sukses mendarat di kolom {targetColumnIndex}!");
                BoxUI box = layoutGroup.GetBoxUIChild(targetColumnIndex);
                box.imageContainer.color = Color.white;
                box.image.sprite = sp.sprite;
                box.image.color = new Color32(0, 0, 0, 0);
                box.image.DOColor(Color.white, 0.1f);
                // box.canvasGroupContent.DOFade(1, 0.4f);
                // kirim sinyal ke si column buat update UI
                // Opsional: Masukkan objek balok ini menjadi anak dari kotak UI agar posisinya mengunci permanen
            });
        }
    }
}