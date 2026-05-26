using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode] // Biar lo bisa langsung liat hasilnya di tab Scene tanpa klik Play
public class DynamicGridCenter : MonoBehaviour
{
    public GridLayoutGroup gridLayout;
    public RectTransform rectTransform;

    [Header("Revisi Settings")]
    public int lockedPadding = 50; // Kunci padding kiri & kanan di angka 50 sesuai mau lo
    public float defaultSpacingX = 15f; // Jarak default antar kotak

    void Awake()
    {
        gridLayout = GetComponent<GridLayoutGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    void OnTransformChildrenChanged()
    {
        RecalculatePadding();
    }

    void OnValidate()
    {
        RecalculatePadding();
    }

    void Start()
    {
        RecalculatePadding();
    }

    public void RecalculatePadding()
    {
        if (gridLayout == null || rectTransform == null) return;

        int childCount = 0;
        foreach (Transform child in transform)
        {
            if (child.gameObject.activeSelf) childCount++;
        }

        if (childCount == 0) return;

        // 1. Paksa padding kiri & kanan selalu 50
        gridLayout.padding.left = lockedPadding;
        gridLayout.padding.right = lockedPadding;

        // 2. Hitung lebar bersih area yang bisa dipakai kotak (Lebar container dikurangi total padding)
        float totalWidth = rectTransform.rect.width;
        float netWidth = totalWidth - (lockedPadding * 2);

        float cellWidth = gridLayout.cellSize.x;

        // 3. Hitung maksimal kotak yang muat dalam 1 baris menggunakan default spacing
        int maxCellsInOneRow = Mathf.FloorToInt((netWidth + defaultSpacingX) / (cellWidth + defaultSpacingX));

        // Jaga-jaga agar tidak pembagian dengan nol jika layar kekecilan
        if (maxCellsInOneRow <= 0) maxCellsInOneRow = 1;

        // Tentukan jumlah kolom asli di baris pertama
        int actualColumns = Mathf.Min(childCount, maxCellsInOneRow);

        // 4. Jika cuma ada 1 kotak, ga butuh spacing dinamis, balikin ke default
        if (actualColumns <= 1)
        {
            gridLayout.spacing = new Vector2(defaultSpacingX, gridLayout.spacing.y);
            return;
        }

        // 5. LOGIKA REVISI: Hitung sisa space kosong, lalu bagi rata ke Spacing X biar AUTO-CENTER
        float totalCellsWidth = actualColumns * cellWidth;
        float remainingSpace = netWidth - totalCellsWidth;

        // Jarak antar kotak adalah (jumlah kolom - 1)
        float dynamicSpacingX = remainingSpace / (actualColumns - 1);

        // 6. Masukkan nilai Spacing X baru yang udah presisi dan nengah ke Grid Layout
        gridLayout.spacing = new Vector2(15, 10);
    }


    
}