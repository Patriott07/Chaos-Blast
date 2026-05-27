using System.Collections;
using UnityEngine;
using DG.Tweening;

public class Garden : MonoBehaviour
{
    // State mesin untuk mempermudah tracking kondisi tanah
    public enum GardenState { Empty, Growing, ReadyToHarvest }
    [Header("Current Status")]
    public GardenState currentState = GardenState.Empty;

    [Header("Visual Phases (3 Model GameObject)")]
    public GameObject phase0Model; // Default
    public GameObject phase1Model; // Kecambah (Fase Awal)
    public GameObject phase2Model; // Tumbuhan Muda (Fase Tengah)
    public GameObject phase3Model; // Pohon Berbuah (Siap Panen)

    [Header("Timer Settings")]
    public float growthDuration; // Durasi acak (2 - 4 menit)
    public float timeRemaining;
    public bool isHasGetWater;
    public bool hasBeenFertilized = false;

    public SpriteRenderer sp0;
    public SpriteRenderer sp1;
    public SpriteRenderer sp2;
    public SpriteRenderer sp3;

    void Start()
    {
        // sp = GetComponent<SpriteRenderer>();
        ResetToDefault();
    }

    public IEnumerator GardenWatering()
    {
        sp0.color = new Color32(204, 204, 204, 255);
        sp1.color = new Color32(204, 204, 204, 255);
        sp2.color = new Color32(204, 204, 204, 255);
        sp3.color = new Color32(204, 204, 204, 255);
        yield return new WaitForSeconds(15f);
        sp0.color = new Color32(255, 255, 255, 255);
        sp1.color = new Color32(255, 255, 255, 255);
        sp2.color = new Color32(255, 255, 255, 255);
        sp3.color = new Color32(255, 255, 255, 255);
    }

    void Update()
    {
        if (currentState == GardenState.Growing)
        {
            timeRemaining -= Time.deltaTime;

            // Update visual berdasarkan fase pertumbuhan (3 Fase)
            UpdateGrowthVisual();

            if (timeRemaining <= 0 && isHasGetWater)
            {
                ToReadyToHarvestState();
            }
        }
    }

    // --- 3. FUNGSI UNTUK DETEKSI NPC (TRIGGER) ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Pastikan NPC lo dikasih Tag "NPC" di Inspector Unity
        if (collision.CompareTag("Player"))
        {
            if (currentState == GardenState.Growing)
            {
                StartCoroutine(GivePupuk());
            }


            // Jika tanah kosong dan GameManager punya seed, langsung tanam!
            if (currentState == GardenState.Empty && GameManager.Instance.totalSeeds > 0)
            {
                GameManager.Instance.totalSeeds--;
                PlantSeed();
            }

            if (currentState == GardenState.ReadyToHarvest)
                StartCoroutine(Harvest());
        }
    }

    // --- 4 & 5. PROSES MENANAM & TIMER ACAK ---
    public void PlantSeed()
    {
        currentState = GardenState.Growing;
        isHasGetWater = false;
        hasBeenFertilized = false; // WAJIB DI-RESET setiap kali tanam baru!

        Instantiate(ParticleManager.Instance.Dust_part, transform.position, Quaternion.identity);
        Camera.main.DOShakeRotation(0.02f, 0.4f, 5);

        AudioManager.Instance.pop.Stop();
        AudioManager.Instance.pop.pitch = Random.Range(0.95f, 1.05f);
        AudioManager.Instance.pop.Play();

        sp0.color = new Color32(255, 255, 255, 255);
        sp1.color = new Color32(255, 255, 255, 255);
        sp2.color = new Color32(255, 255, 255, 255);
        sp3.color = new Color32(255, 255, 255, 255);

        // Acak durasi antara 2 menit (120s) sampai 4 menit (240s)
        growthDuration = Random.Range(120f, 240f);
        timeRemaining = growthDuration;

        UpdateGrowthVisual();
        Debug.Log($"Biji ditanam! Waktu tumbuh: {growthDuration / 60f:F2} menit.");
    }

    void UpdateGrowthVisual()
    {
        // Hitung persentase pertumbuhan saat ini (0.0 sampai 1.0)
        float progress = 1f - (timeRemaining / growthDuration);

        if (progress <= 0.01f)
        {
            phase0Model.SetActive(true);
            phase1Model.SetActive(false);
            phase2Model.SetActive(false);
            phase3Model.SetActive(false);
        }
        // Fase 1: 0% - 33%
        else if (progress <= 0.53f)
        {
            phase0Model.SetActive(false);
            phase1Model.SetActive(true);
            phase2Model.SetActive(false);
            phase3Model.SetActive(false);
        }
        // Fase 2: 34% - 66%
        else if (progress <= 0.98f)
        {
            phase0Model.SetActive(false);
            phase1Model.SetActive(false);
            phase2Model.SetActive(true);
            phase3Model.SetActive(false);
        }
        // Fase 3: 67% - 99%
        else
        {
            phase0Model.SetActive(false);
            phase1Model.SetActive(false);
            phase2Model.SetActive(false);
            phase3Model.SetActive(true);
        }
    }

    void ToReadyToHarvestState()
    {
        currentState = GardenState.ReadyToHarvest;
        timeRemaining = 0;

        // Pastikan visual fase terakhir (berbuah) aktif penuh
        phase0Model.SetActive(false);
        phase1Model.SetActive(false);
        phase2Model.SetActive(false);
        phase3Model.SetActive(true);

        Debug.Log("Tumbuhan matang! Siap di-harvest oleh player.");
    }

    // --- 7. FUNGSI GIVE WATER (KURANGI 1 DETIK) ---
    public void GiveWater()
    {
        StartCoroutine(GardenWatering());
        if (currentState == GardenState.Growing)
        {
            timeRemaining -= Random.Range(0.8f, 1.3f); // Potong durasi 1 detik dunia nyata
            isHasGetWater = true;
            Debug.Log("Tanah disiram! Waktu dipotong 1 detik.");
        }
    }

    // --- 8 & 9. FUNGSI GIVE PUPUK (CHANCE 30% INSTAN PANEN) ---
    public IEnumerator GivePupuk()
    {
        if (currentState != GardenState.Growing) yield break;
        if (hasBeenFertilized) yield break;

        // Panggil fungsi hoki-hokian di GameManager
        bool isSuccess = GameManager.Instance.TryUseFertilizer();

        if (isSuccess)
        {
            // Jika sukses, langsung jebloskan ke state siap panen
            // GameManager.Instance.totalFertilizers--;

            Instantiate(ParticleManager.Instance.Spark_part, transform.position, Quaternion.identity);
            Camera.main.DOShakeRotation(0.1f, 0.4f, 5);

            AudioManager.Instance.pupuk.Stop();
            AudioManager.Instance.pupuk.pitch = Random.Range(0.95f, 1.05f);
            AudioManager.Instance.pupuk.Play();

            timeRemaining -= 10f;
            hasBeenFertilized = true; // Langsung kunci!
            isHasGetWater = true;
            yield return new WaitForSeconds(0.6f);
            ToReadyToHarvestState();
        }
    }

    // --- 6 & 10. EKSEKUSI HARVEST PLAYER ---
    // Fungsi ini dipanggil saat player nge-klik petak tanah yang udah ReadyToHarvest
    private void OnMouseDown()
    {
        StartCoroutine(Harvest());
    }

    private IEnumerator Harvest()
    {
        if (currentState == GardenState.ReadyToHarvest)
        {
            // KUNCI STATE-NYA SEKARANG JUGA!
            // Mencegah player spam tombol/klik sebelum 0.3 detik selesai
            currentState = GardenState.Empty;

            AudioManager.Instance.pop.Stop();
            AudioManager.Instance.pop.pitch = Random.Range(0.95f, 1.05f);
            AudioManager.Instance.pop.Play();

            Instantiate(ParticleManager.Instance.Apple_part, transform.position, Quaternion.identity);
            Camera.main.DOShakeRotation(0.08f, 0.4f, 5);

            int rewardApple = Random.Range(1, 4);
            GameManager.Instance.currentScore += Random.Range(20, 40) * rewardApple;
            GameManager.Instance.totalApples += rewardApple;
            PlayerPrefs.SetInt("count_apple", GameManager.Instance.totalApples);
            PlayerPrefs.SetInt("score", GameManager.Instance.currentScore);

            Debug.Log($"Sukses Harvest! Dapat {rewardApple} Apel. Total Apel: {GameManager.Instance.totalApples}");

            yield return new WaitForSeconds(0.3f);
            ResetToDefault();
        }
    }

    public void ResetToDefault()
    {
        currentState = GardenState.Empty;
        timeRemaining = 0;

        // Matikan semua model visual tumbuhan biar tanahnya kelihatan kosong polos
        phase0Model.SetActive(true);
        phase1Model.SetActive(false);
        phase2Model.SetActive(false);
        phase3Model.SetActive(false);
    }
}