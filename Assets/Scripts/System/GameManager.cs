using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Keys SO_keys;
    public Questions questions;

    [Header("Inventory Data")]
    public int totalSeeds = 10;
    public int currentScore = 0;
    public int totalFertilizers = 5;
    public int totalApples = 0;

    public Light2D globalLight;

    private int currentLength = 0; // Mencatat jumlah huruf yang sudah terisi
    private string currentTypedAnswer = ""; // Menampung susunan kata saat ini
    private string currentPertanyaan;
    private string jawaban = "";
    public string currentChooseJawaban = "";

    [Header("Reference UI ELements")]
    public CanvasGroup canvasGroupContainerKotakJawaban;

    public GameObject ParticleRain;

    void Awake()
    {
        Instance = this;
        ParticleRain.SetActive(false);
    }
    void Update()
    {

    }

    void Start()
    {
        currentScore =  PlayerPrefs.GetInt("score", 0);
        totalApples =  PlayerPrefs.GetInt("count_apple", 0);
        totalFertilizers =  PlayerPrefs.GetInt("count_fert", 0);
        RenderSoal();
    }

    void RenderSoal()
    {
        // Clear last
        currentLength = 0;
        currentTypedAnswer = "";

        // render new 
        QuestionStructure QS = questions.questions[Random.Range(0, questions.questions.Count)];
        // QuestionStructure QS = questions.questions[13];
        GameEvents.OnListJawabanChange?.Invoke(QS.pilihanGanda);
        currentPertanyaan = QS.pertanyaan;
        jawaban = QS.jawaban;

        HUDManager.Instance.canvasGroupTimeOut.DOFade(1f, 0.2f);

        // prepare HUD
        HUDManager.Instance.textQuestion.text = currentPertanyaan;
        // HUDManager.Instance.textStatus.text = "Thingking..";

        // start time
        HUDManager.Instance.StartNewQuestionTimer(currentPertanyaan);

        // bershkan blokchild
        TrueCenterRowLayout layoutGroup = FindObjectOfType<TrueCenterRowLayout>();
        layoutGroup.DeleteChilds();

        canvasGroupContainerKotakJawaban.interactable = true;
        canvasGroupContainerKotakJawaban.blocksRaycasts = true;
    }
    public int GetCurrentEmptyColumnIndex()
    {
        // Mengembalikan indeks kotak kosong berikutnya (0, lalu 1, lalu 2, dst)
        return currentLength;
    }

    public void FillColumn(int index, string letter)
    {
        currentLength++;
        currentTypedAnswer += letter;

        Debug.Log("Susunan kata saat ini: " + currentTypedAnswer);

        // Lo bisa tambah logika di sini: Jika currentLength == total panjang target kata, 
        // jalankan fungsi cek jawaban benar/salah!

        if (currentLength == currentChooseJawaban.Length)
            StartCoroutine(CheckWord());
    }

    IEnumerator CheckWord()
    {
        yield return new WaitForSeconds(0.35f);

        if (currentTypedAnswer == jawaban)
        {
            StartCoroutine(Correct());
        }
        else
        {

            AudioManager.Instance.wrong.Stop();
            AudioManager.Instance.wrong.pitch = Random.Range(0.95f, 1.05f);
            AudioManager.Instance.wrong.Play();
            Camera.main.DOShakeRotation(0.08f, 1.2f, 5);

            // 2. Ambil koordinat dunia dari kotak target tersebut
            TrueCenterRowLayout layoutGroup = FindObjectOfType<TrueCenterRowLayout>();
            SliderCarouselScroll slider = FindObjectOfType<SliderCarouselScroll>();
            layoutGroup.ClearBoxJawaban();
            currentTypedAnswer = "";
            currentLength = 0;



            if (currentChooseJawaban == jawaban)
            {
                // ckup explode kata lg
                HUDManager.Instance.currentCountdownTime += Mathf.Clamp(10f, 10f, HUDManager.Instance.countdownDuration);
                slider.ExplodeCurrentWord(false);
            }
            else
            {
                // scrool lagi
                // canvasGroupContainerKotakJawaban.interactable = true;
                // canvasGroupContainerKotakJawaban.blocksRaycasts = true;
                layoutGroup.DeleteChilds();
                slider.RerollJawaban();
            }
        }
    }

    public IEnumerator GetWater()
    {
        // spawn vfx
        // giveeffect to all plants


        AudioManager.Instance.rain.UnPause();
        ParticleRain.SetActive(true);
        globalLight.color = new Color32(82, 74, 74, 255);
        Debug.Log("Dapat Water");
        Garden[] gardens = FindObjectsByType<Garden>(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID);
        foreach (var item in gardens)
        {
            item.GiveWater();
            yield return new WaitForSeconds(0.005f);
        }

        if (Random.Range(1, 10) > 6)
        {
            AudioManager.Instance.storm.Stop();
            AudioManager.Instance.storm.pitch = Random.Range(0.95f, 1.05f);
            AudioManager.Instance.storm.Play();
        }

        yield return new WaitForSeconds(12f);
        AudioManager.Instance.rain.Pause();
        ParticleRain.SetActive(false);
        globalLight.color = new Color32(255, 255, 255, 255);
    }

    public void GetRandVert()
    {

        AudioManager.Instance.reward.Stop();
        AudioManager.Instance.reward.pitch = Random.Range(0.95f, 1.05f);
        AudioManager.Instance.reward.Play();

        StartCoroutine(ParticleManager.Instance.ShowFertForXSecond(0.5f));
        totalFertilizers += Random.Range(3, 5);
        PlayerPrefs.SetInt("count_fert", totalFertilizers);
        Debug.Log("Dapat Fert");
    }

    public void GetSingleSeed()
    {
        totalSeeds++;
        Debug.Log("Dapat Single Seed");
    }

    public void GetRandSeed()
    {
        totalSeeds += Random.Range(2, 5);
        Debug.Log("Dapat Rand Seed");
    }

    IEnumerator Correct()
    {
        HUDManager.Instance.textQuestion.text = "";
        GameEvents.OnPlayerGuestTrue?.Invoke(HUDManager.Instance.currentCountdownTime);

        AudioManager.Instance.correct.Stop();
        AudioManager.Instance.correct.pitch = Random.Range(0.95f, 1.05f);
        AudioManager.Instance.correct.Play();

        HUDManager.Instance.canvasGroupContainerBoxs.alpha = 1f;
        yield return new WaitForSeconds(0.5f);
        HUDManager.Instance.canvasGroupTimeOut.DOFade(0f, 0.2f);
        HUDManager.Instance.canvasGroupContainerBoxs.DOFade(0, 0.4f);
        yield return new WaitForSeconds(0.8f);
        PlayerMovement.Instance.StartMove();

        HUDManager.Instance.textStatus.text = "Relaxx..";

        TrueCenterRowLayout layoutGroup = FindObjectOfType<TrueCenterRowLayout>();
        SliderCarouselScroll slider = FindObjectOfType<SliderCarouselScroll>();
        layoutGroup.DeleteChilds();

        LetterBlock[] key = FindObjectsByType<LetterBlock>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (LetterBlock item in key)
        {
            item.DestroyMe();
        }

        yield return new WaitForSeconds(11f);

        RenderSoal();
        slider.CleaningCanvas();
    }

    // Fungsi untuk mengecek keberhasilan penggunaan pupuk (Chance 30%)
    public bool TryUseFertilizer()
    {
        if (totalFertilizers <= 0) return false;

        // Kurangi pupuk terlebih dahulu dari inventory

        // Update HUD display lo setelah pupuk berkurang
        // HUDManager.Instance.UpdateHUDTexts(...); 

        // Acak angka dari 1 - 100, jika <= 30 berarti beruntung (30% Chance)
        float roll = Random.Range(1, 101);
        if (roll <= 30f)
        {
            totalFertilizers--;
            Debug.Log("Hoki Jir! Pupuk berhasil digunakan (30% Chance)!");
            return true;
        }

        Debug.Log("Zonk! Pupuk hangus, tumbuhan ga instan panen.");
        return false;
    }
}
