using UnityEngine;
using TMPro;

public class LetterBlock : MonoBehaviour
{
    private Rigidbody2D rb;
    public float maxSpeed = 5f;
    public float minSpeed = 1.5f; // Batas kecepatan minimal sebelum diberi dorongan otomatis
    public char charRef;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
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
        // 1. Batasi Kecepatan Maksimal (Biar ga lebay)
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }

        // 2. SOLUSI ANTI-DIEM: Cek jika balok terlalu lambat atau hampir berhenti di pojokan
        if (rb.linearVelocity.magnitude < minSpeed)
        {
            // Buat arah dorongan acak baru (dominan ke atas dan menyebar ke kanan/kiri)
            Vector2 kickDirection = new Vector2(Random.Range(-0.8f, 0.8f), Random.Range(0.5f, 1f)).normalized;
            
            // Beri sentikan gaya kecil secara gaib agar kembali meluncur
            rb.AddForce(kickDirection * minSpeed, ForceMode2D.Impulse);
            
            // Tambah sedikit putaran biar estetik
            rb.AddTorque(Random.Range(-0.3f, 0.3f), ForceMode2D.Impulse);
        }
    }
}