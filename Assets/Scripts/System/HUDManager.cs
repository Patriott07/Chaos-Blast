using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using DG.Tweening;

public class HUDManager : MonoBehaviour
{
    public TMP_Text scoreText, textStatus, textCountFert, textCountApple, textQuestion;
    public Image fillDelayImage, fillCountDownImage;
    public CanvasGroup canvasGroupContainerBoxs, canvasGroupTimeOut;

    [Header("Timer Configurations")]
    public float delayDuration = 10f;       // Durasi baca soal
    public float countdownDuration = 15f;  // Durasi jawab soal
    public float monitoringValueTimeLeft;

    private int sec, min;
    private float timerCounter;
    public float currentCountdownTime;
    private Coroutine coroutineTimeQuest;

    public static HUDManager Instance;
    void Awake()
    {
        Instance = this;
    }

    void OnEnable()
    {
        GameEvents.OnPlayerGuestTrue += SendMessageTimeLeft;
    }

    void OnDisable()
    {
        GameEvents.OnPlayerGuestTrue -= SendMessageTimeLeft;
    }

    void SendMessageTimeLeft(float leftTime)
    {
        // Pastikan coroutine timer di-stop biar bar-nya ga jalan terus
        if (coroutineTimeQuest != null) StopCoroutine(coroutineTimeQuest);

        GameManager.Instance.currentScore += (int) Mathf.Floor(8 * leftTime);
        AddScoreJuiceEffect();

        // REVISI: Cek dari sisa waktu PALING BANYAK (Jawab super cepat)
        if (leftTime >= 11f)
        {
            // Reward Sempurna: Sisa waktu masih banyak banget (>= 11 detik)
            GameManager.Instance.GetRandVert();
            GameManager.Instance.GetRandSeed();
            StartCoroutine(GameManager.Instance.GetWater());
            Debug.Log($"GG Jawab Cepet Amat! Sisa waktu: {leftTime}s. Dapet Pupuk + Seed + Air!");
        }
        else if (leftTime >= 6f)
        {
            // Reward Sedang: Jawab lumayan cepet (Sisa antara 6 sampai 10.9 detik)
            GameManager.Instance.GetRandSeed();
            StartCoroutine(GameManager.Instance.GetWater());
            Debug.Log($"Lumayan! Sisa waktu: {leftTime}s. Dapet Seed + Air.");
        }
        else if (leftTime > 0f)
        {
            // Reward Minim: Jawabnya mepet banget mau habis (Sisa antara 0.1 sampai 5.9 detik)
            GameManager.Instance.GetRandSeed();
            Debug.Log($"Hampir Telat, Sob! Sisa waktu: {leftTime}s. Cuma dapet Seed acak.");
        }
        else
        {
            // Reward Terburuk / Waktu Habis (leftTime <= 0)
            GameManager.Instance.GetSingleSeed();
            Debug.Log($"Waktu keburu habis / minus! Cuma dapet 1 Seed penghibur.");
        }
    }

    /// <summary>
    /// Panggil fungsi ini setiap kali lo memunculkan soal baru ke player!
    /// </summary>
    public void StartNewQuestionTimer(string questionText)
    {
        if (textQuestion != null) textQuestion.text = questionText;

        // Reset dan jalankan urutan timer dari awal
        // StopAllCoroutines();
        if (coroutineTimeQuest != null) StopCoroutine(coroutineTimeQuest);
        coroutineTimeQuest = StartCoroutine(QuestionTimerRoutine());
    }


    private IEnumerator QuestionTimerRoutine()
    {
        // canvasGroupContainerBoxs.alpha = 0;
        canvasGroupContainerBoxs.DOFade(1, 0.3f);
        currentCountdownTime = countdownDuration;
        // =================================================================
        // FASE 1: DELAY TIME (3 DETIK - BACA SOAL)
        // =================================================================
        if (textStatus != null) textStatus.text = "Read the Question!";

        // Setup awal visual bar
        fillDelayImage.fillAmount = 1f;       // Mulai dari penuh, lalu berkurang
        fillCountDownImage.fillAmount = 1f;   // Jaga bar utama tetep penuh dulu

        float currentDelayTime = delayDuration;
        while (currentDelayTime > 0)
        {
            currentDelayTime -= Time.deltaTime;

            // Hitung persentase fillAmount dari 1 menuju 0
            fillDelayImage.fillAmount = Mathf.Clamp01(currentDelayTime / delayDuration);

            // Tampilkan sisa waktu delay di teks HUD
            // UpdateTimerText(currentDelayTime);

            yield return null; // Tunggu ke frame berikutnya
        }

        // Pastikan bar delay benar-benar habis kosong
        fillDelayImage.fillAmount = 0f;


        // =================================================================
        // FASE 2: COUNTDOWN TIME (15 DETIK - WAKTU ASLI JAWAB)
        // =================================================================
        if (textStatus != null) textStatus.text = "Answer It!";

        
        while (currentCountdownTime > 0)
        {
            currentCountdownTime -= Time.deltaTime;
            monitoringValueTimeLeft = currentCountdownTime;

            // Mengurangi bar utama dari 1 menuju 0
            fillCountDownImage.fillAmount = Mathf.Clamp01(currentCountdownTime / countdownDuration);

            // Tampilkan sisa waktu asli di teks HUD
            // UpdateTimerText(currentCountdownTime);

            // Trik Visual Opsional: Kalau waktu sisa 3 detik terakhir, warnanya bisa lo ubah jadi merah pekat
            if (currentCountdownTime <= 3f)
            {
                fillCountDownImage.color = Color.red;
            }
            else
            {
                fillCountDownImage.color = Color.white; // Kembalikan ke warna default asal di atas 3 detik
            }

            yield return null;
        }

        // =================================================================
        // FASE 3: WAKTU HABIS
        // =================================================================
        fillCountDownImage.fillAmount = 0f;
        // UpdateTimerText(0f);
        if (textStatus != null) textStatus.text = "Time Out!";

        Debug.Log("Waktu habis, Sob! Trigger logika salah/game over di sini.");
        // Lo bisa panggil fungsi dari GameManager lo di sini, misal: GameManager.Instance.WrongAnswer();
    }

    void Update()
    {
        UpdateTimeDisplay();
        textCountApple.text = $"{GameManager.Instance.totalApples}x";
        textCountFert.text = $"{GameManager.Instance.totalFertilizers}x";

        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        // "D8" akan otomatis membuat angka 190 menjadi "00000190"
        scoreText.text = GameManager.Instance.currentScore.ToString("D8");
    }

    public void AddScoreJuiceEffect()
    {
        // currentScore += amount;
        UpdateScoreUI();

        // Efek "Juicy": Teks membesar sedikit lalu kembali normal saat skor bertambah
        scoreText.transform.DOKill(); // Matikan animasi sebelumnya kalau player spam
        scoreText.transform.DOScale(Vector3.one * 1.2f, 0.1f).SetLoops(2, LoopType.Yoyo);
    }


    void UpdateTimeDisplay()
    {
        // 1. Akumulasikan delta time (waktu riil per frame) ke timer pencatat
        timerCounter += Time.deltaTime;

        // 2. Jika timerCounter sudah mencapai 1 detik atau lebih
        if (timerCounter >= 1f)
        {
            sec++; // Tambah detik asli game
            timerCounter -= 1f; // Kurangi 1 detik, sisa milidetiknya tetep disimpen biar akurat
        }

        // 3. Logika Reset Detik & Tambah Menit (Sesuai kode lo)
        if (sec >= 60)
        {
            sec = 0;
            min++;
        }


        // 4. FORMAT VISUAL (MM:SS): Cetak ke textTime agar tampil estetik "00:14" seperti di mockup lo!
        // textTime.text = string.Format("{0:00}:{1:00}", min, sec);
    }
}
