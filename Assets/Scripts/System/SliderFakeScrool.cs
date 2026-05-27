using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using TMPro;
using DG.Tweening;

public class SliderCarouselScroll : MonoBehaviour, IDragHandler, IEndDragHandler
{
    [Header("UI Elements")]
    public Slider slider;
    public CanvasGroup containerCanvasGroup;
    public RectTransform containerRectTransform;

    [Header("TextMeshPro Text Elements")]
    public TextMeshProUGUI teksSebelumnnya;
    public TextMeshProUGUI teksFokus;
    public TextMeshProUGUI teksSelanjutnya;

    [Header("Daftar Pilihan Jawaban")]
    public List<string> listJawaban = new List<string>() { "HENS", "COWS", "HORSES", "TRACTOR", "CORN" };

    [Header("Tween Settings")]
    public float moveDistance = 150f;
    public float duration = 0.15f;

    [Header("Explode Settings")]
    // public Transform spawnArea; // Tempat spawn huruf-huruf berterbangan
    public float swipeUpThreshold = 100f; // Jarak minimal drag ke atas untuk trigger meledak
    public float explodePower = 8f; // Kekuatan ledakan balok huruf
    public Transform locationExplodeTransform;

    public int currentIndex = 0;
    private Vector2 originalParentPos;
    private bool isTweening = false;
    private bool isExploded = false; // Lock input jika kata sudah meledak

    void Start()
    {
        if (slider == null) slider = GetComponent<Slider>();
        originalParentPos = containerRectTransform.anchoredPosition;

        slider.minValue = 0;
        slider.maxValue = 2;
        slider.wholeNumbers = true;
        slider.value = 1;

        UpdateTeksCarousel();
        teksSebelumnnya.text = "";
        slider.onValueChanged.AddListener(SlideHand);
    }

    void OnEnable()
    {
        GameEvents.OnListJawabanChange += ChangeListJawaban;
    }

    void OnDisable()
    {
        GameEvents.OnListJawabanChange -= ChangeListJawaban;
    }

    void ChangeListJawaban(List<string> j)
    {
        listJawaban = j;
        UpdateTeksCarousel();
        OnSliderMoved(2);
        OnSliderMoved(0);
    }

    void SlideHand(float value)
    {
        // play audio

        OnSliderMoved(value);
    }

    void OnSliderMoved(float value)
    {
        if (isTweening || isExploded || value == 1) return;

        AudioManager.Instance.slide.Stop();
        AudioManager.Instance.slide.pitch = Random.Range(0.95f, 1.05f);
        AudioManager.Instance.slide.Play();

        isTweening = true;

        if (value == 0)
        {
            currentIndex++;
            if (currentIndex >= listJawaban.Count) currentIndex = 0;
            TriggerCarouselTween(moveToLeft: true);
        }
        else if (value == 2)
        {
            currentIndex--;
            if (currentIndex < 0) currentIndex = listJawaban.Count - 1;
            TriggerCarouselTween(moveToLeft: false);
        }
    }

    void TriggerCarouselTween(bool moveToLeft)
    {
        float targetX = moveToLeft ? -moveDistance : moveDistance;

        containerRectTransform.DOKill();
        containerCanvasGroup.DOKill();

        containerRectTransform.DOAnchorPosY(originalParentPos.y, duration); // Jaga Y tetap aman
        containerRectTransform.DOAnchorPosX(originalParentPos.x + targetX, duration).SetEase(Ease.InQuad);
        containerCanvasGroup.DOFade(0.3f, duration).SetEase(Ease.InQuad).OnComplete(() =>
        {
            UpdateTeksCarousel();
            containerRectTransform.anchoredPosition = originalParentPos;

            containerCanvasGroup.DOFade(1f, duration).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                slider.value = 1;
                isTweening = false;
            });
        });
    }

    void UpdateTeksCarousel()
    {
        teksFokus.text = listJawaban[currentIndex];

        int prevIndex = currentIndex - 1;
        if (prevIndex < 0) prevIndex = listJawaban.Count - 1;
        teksSebelumnnya.text = listJawaban[prevIndex];

        int nextIndex = currentIndex + 1;
        if (nextIndex >= listJawaban.Count) nextIndex = 0;
        teksSelanjutnya.text = listJawaban[nextIndex];
    }

    // --- MEKANIK DRAG UP & EXPLODE (MOBILE FRIENDLY) ---

    // Dipanggil secara real-time pas player narik teks fokus ke atas
    public void OnDrag(PointerEventData eventData)
    {
        if (isTweening || isExploded) return;

        // Jika pergeseran Y positif (ke atas), ikuti gerakan jari player
        if (eventData.position.y > eventData.pressPosition.y)
        {
            float draggedY = eventData.position.y - eventData.pressPosition.y;
            // Beri efek elastisitas (tahanan) biar ga bablas ke atas layar
            float elasticY = Mathf.Min(draggedY, swipeUpThreshold * 1.5f);
            containerRectTransform.anchoredPosition = new Vector2(originalParentPos.x, originalParentPos.y + elasticY);
        }
    }

    // Dipanggil pas player lepas jari dari layar
    public void OnEndDrag(PointerEventData eventData)
    {
        if (isTweening || isExploded) return;

        float totalDragY = eventData.position.y - eventData.pressPosition.y;

        // Jika tarikan ke atas melebihi batas (Threshold), langsung MELEDAK!
        if (totalDragY >= swipeUpThreshold)
        {
            ExplodeCurrentWord();
        }
        else
        {
            // Jika ga cukup tinggi tarikannya, balikin container ke posisi awal dengan smooth
            isTweening = true;
            containerRectTransform.DOAnchorPosY(originalParentPos.y, 0.2f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                isTweening = false;
            });
        }
    }

    public void CleaningCanvas()
    {
        isTweening = true;
        isExploded = false;
        slider.interactable = true;

        Sequence seq = DOTween.Sequence();
        seq.Join(containerRectTransform.DOScale(Vector3.one, 0.1f));
        seq.Join(containerCanvasGroup.DOFade(1, 0.1f));

        seq.OnComplete(() =>
     {
         containerCanvasGroup.interactable = true;
         containerCanvasGroup.blocksRaycasts = true;
     });

        currentIndex = 0;
        OnSliderMoved(2);
        OnSliderMoved(0);

        containerRectTransform.DOAnchorPosY(originalParentPos.y, 0.2f).SetEase(Ease.OutBack).OnComplete(() =>
       {
           isTweening = false;
           HUDManager.Instance.fillCountDownImage.color = Color.white;
       });
    }

    public void RerollJawaban()
    {
        isTweening = true;
        isExploded = false;
        slider.interactable = true;

        Sequence seq = DOTween.Sequence();
        seq.Join(containerRectTransform.DOScale(Vector3.one, 0.1f));
        seq.Join(containerCanvasGroup.DOFade(1, 0.1f));

        seq.OnComplete(() =>
        {
            containerCanvasGroup.interactable = true;
            containerCanvasGroup.blocksRaycasts = true;
        });

        currentIndex = 0;
        OnSliderMoved(2);
        OnSliderMoved(0);

        containerRectTransform.DOAnchorPosY(originalParentPos.y, 0.2f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            isTweening = false;
        });

    }

    public void SimulateSlide()
    {
        OnSliderMoved(2);
        OnSliderMoved(0);
    }

    public void ExplodeCurrentWord(bool renderNewBox = true)
    {
        isExploded = true;
        string wordToExplode = listJawaban[currentIndex];
        GameManager.Instance.currentChooseJawaban = wordToExplode;

        TrueCenterRowLayout layoutGroup = FindObjectOfType<TrueCenterRowLayout>();

        if (renderNewBox)
            layoutGroup.RenderBoxJawaban(wordToExplode.Length);

        // 1. Efek DOTween: Hilangkan container utama dengan cepat (Fade out + Scale Down)
        containerRectTransform.DOScale(Vector3.zero, 0.1f);
        containerCanvasGroup.DOFade(0, 0.1f).OnComplete(() =>
        {
            // Matikan slider biar player ga bisa geser-geser lagi pas huruf berhamburan
            containerCanvasGroup.interactable = false;
            containerCanvasGroup.blocksRaycasts = false;
            slider.interactable = false;
        });

        // 2. FASE SPAWN BANYAK KEY (Ledakan Huruf)
        AudioManager.Instance.juice_splash.Stop();
        AudioManager.Instance.juice_splash.pitch = Random.Range(0.95f, 1.05f);
        AudioManager.Instance.juice_splash.Play();
        Camera.main.DOShakeRotation(0.08f, 0.4f, 5);

        Vector2 spawnPos = locationExplodeTransform.position;
        Instantiate(ParticleManager.Instance.Key_part, spawnPos, Quaternion.identity);
        Debug.Log(wordToExplode);

        foreach (char letter in wordToExplode)
        {
            char c = letter;
            GameObject go = GameManager.Instance.SO_keys.keys.Find(v => v.key == c).PrefabKey;
            Vector2 offset = new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 1.5f));
            // Spawn prefab balok huruf di posisi teks fokus
            GameObject blockObj = Instantiate(go, spawnPos + offset, Quaternion.identity);
            LetterBlock blockScript = blockObj.GetComponent<LetterBlock>();

            // Kalkulasi arah dorongan ledakan (menyebar ke atas, kiri, dan kanan)
            Vector2 randomDirection = new Vector2(Random.Range(-0.6f, 0.6f), Random.Range(0.8f, 1.2f)).normalized;
            Vector2 finalForce = randomDirection * explodePower;

            // Eksekusi ledakan physics per huruf
            blockScript.SetupBlock(letter, finalForce);
        }

        Debug.Log($"BOOM! Kata {wordToExplode} sukses meledak jadi kepingan huruf!");
    }
}