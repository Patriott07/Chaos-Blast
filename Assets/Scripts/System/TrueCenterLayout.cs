using UnityEngine.UI;
using UnityEngine;

[ExecuteInEditMode]
public class TrueCenterRowLayout : MonoBehaviour
{
    [Header("Padding Settings")]
    public float paddingLeftRight = 50f;
    public float paddingTop = 20f;

    [Header("Cell Settings")]
    public Vector2 cellSize = new Vector2(80f, 80f);
    public float spacingX = 15f;
    public float spacingY = 10f;
    public GameObject PrefabKotakJawaban;

    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    // Otomatis jalan tiap ada perubahan jumlah kotak (ditambah/dihapus)
    void OnTransformChildrenChanged()
    {
        LayoutChildren();
    }

    void OnValidate()
    {
        LayoutChildren();
    }

    void Update()
    {
        // Jalankan di editor biar visualnya langsung kelihatan responsif
        if (!Application.isPlaying)
        {
            LayoutChildren();
        }

        LayoutChildren();
    }

    public void LayoutChildren()
    {
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();

        // 1. Hitung berapa anak objek yang aktif
        int activeChildCount = 0;
        foreach (Transform child in transform)
        {
            if (child.gameObject.activeSelf) activeChildCount++;
        }

        if (activeChildCount == 0) return;

        // 2. Hitung lebar bersih area bermain
        float totalWidth = rectTransform.rect.width;
        float netWidth = totalWidth - (paddingLeftRight * 2f);

        // 3. Tentukan berapa kotak maksimal yang muat dalam 1 baris
        int maxCellsInOneRow = Mathf.FloorToInt((netWidth + spacingX) / (cellSize.x + spacingX));
        if (maxCellsInOneRow <= 0) maxCellsInOneRow = 1;

        // 4. Bagi anak-anak objek ke dalam struktur baris (Rows)
        System.Collections.Generic.List<System.Collections.Generic.List<RectTransform>> rows = new System.Collections.Generic.List<System.Collections.Generic.List<RectTransform>>();
        System.Collections.Generic.List<RectTransform> currentRow = new System.Collections.Generic.List<RectTransform>();

        foreach (Transform child in transform)
        {
            if (!child.gameObject.activeSelf) continue;

            RectTransform childRect = child.GetComponent<RectTransform>();
            if (childRect == null) continue;

            if (currentRow.Count >= maxCellsInOneRow)
            {
                rows.Add(currentRow);
                currentRow = new System.Collections.Generic.List<RectTransform>();
            }
            currentRow.Add(childRect);
        }
        if (currentRow.Count > 0)
        {
            rows.Add(currentRow);
        }

        // 5. Atur posisi koordinat X dan Y per baris (SISTEM TRUE CENTER)
        float currentY = -paddingTop;

        for (int r = 0; r < rows.Count; r++)
        {
            var rowCells = rows[r];
            int cellsInRow = rowCells.Count;

            // Hitung total lebar baris ini spesifik
            float rowWidth = (cellsInRow * cellSize.x) + ((cellsInRow - 1) * spacingX);

            // Cari titik start X agar baris ini bener-bener berada di TENGAH (Center)
            float startX = (totalWidth - rowWidth) / 2f;

            for (int c = 0; c < cellsInRow; c++)
            {
                RectTransform cell = rowCells[c];

                // Set pivot dan anchor ke Pojok Kiri Atas (Upper Left) biar kalkulasi math-nya presisi
                cell.anchorMin = new Vector2(0, 1);
                cell.anchorMax = new Vector2(0, 1);
                cell.pivot = new Vector2(0, 1);

                // Set ukuran kotak sesuai cellSize
                cell.sizeDelta = cellSize;

                // Hitung posisi X dan Y spesifik untuk kotak ini
                float posX = startX + (c * (cellSize.x + spacingX));
                float posY = currentY;

                // Eksekusi posisi baru
                cell.anchoredPosition = new Vector2(posX, posY);
            }

            // Turunkan koordinat Y untuk baris berikutnya
            currentY -= (cellSize.y + spacingY);
        }
    }

    // Masukkan fungsi ini di dalam class TrueCenterRowLayout lo, Sob
    // public Vector3 GetWorldPositionOfBox(int index)
    // {
    //     int activeChildCount = 0;
    //     Transform targetChild = null;

    //     // Cari anak objek aktif berdasarkan indeks urutan kolom jawaban
    //     foreach (Transform child in transform)
    //     {
    //         if (child.gameObject.activeSelf)
    //         {
    //             if (activeChildCount == index)
    //             {
    //                 targetChild = child;
    //                 break;
    //             }
    //             activeChildCount++;
    //         }
    //     }

    //     if (targetChild != null)
    //     {
    //         // RAHASIA UTAMA: Ubah posisi lokal UI menjadi posisi dunia (World Space)
    //         // Biar bisa dibaca dengan akurat oleh GameObject 2D non-UI
    //         return targetChild.position;
    //     }

    //     return Vector3.zero;
    // }

    // GANTI FUNGSI YANG KEMARIN SAMA YANG INI YA, SOB!
    public Vector3 GetWorldPositionOfBox(int index)
    {
        int activeChildCount = 0;
        Transform targetChild = null;

        foreach (Transform child in transform)
        {
            if (child.gameObject.activeSelf)
            {
                if (activeChildCount == index)
                {
                    targetChild = child;
                    break;
                }
                activeChildCount++;
            }
        }

        if (targetChild != null)
        {
            // 1. Ambil posisi RectTransform UI dalam koordinat Screen Space (Layar)
            // Kita pakai RectTransformUtility agar akurat di berbagai resolusi Android
            Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, targetChild.position);

            // 2. Koreksi posisi Z menggunakan jarak kamera ke dunia 2D lo (biasanya Z = 0)
            // Kita ambil selisih mutlak posisi Z Kamera dengan posisi Z area bermain (0)
            float cameraDistance = Mathf.Abs(Camera.main.transform.position.z);

            // 3. Konversi posisi layar tadi ke World Space 2D yang sesungguhnya
            Vector3 worldPosWithDepth = new Vector3(screenPos.x, screenPos.y, cameraDistance);
            Vector3 trueWorldPos = Camera.main.ScreenToWorldPoint(worldPosWithDepth);

            // 4. Kunci nilai Z-nya di angka 0 agar balok huruf tetep sejajar di dunia 2D
            return new Vector3(trueWorldPos.x, trueWorldPos.y, 0f);
        }

        return Vector3.zero;
    }

    public BoxUI GetBoxUIChild(int index)
    {
        int activeChildCount = 0;
        Transform targetChild = null;
        BoxUI val = new BoxUI();

        foreach (Transform child in transform)
        {
            if (child.gameObject.activeSelf)
            {
                if (activeChildCount == index)
                {
                    targetChild = child;
                    val.g = child.gameObject;
                    val.imageContainer = child.GetComponent<Image>();
                    val.image = child.GetChild(0).GetComponent<Image>();
                    // val.canvasGroupContent = child.GetComponent<CanvasGroup>();
                    break;
                }

                activeChildCount++;
            }
        }

        return val;

    }

    public void ClearBoxJawaban()
    {
        foreach (Transform child in transform)
        {
            child.GetComponent<Image>().color = new Color32(140, 140, 140, 255);

            Image childImg = child.GetChild(0).GetComponent<Image>();
            childImg.sprite = null;
            childImg.color = new Color32(255, 255, 255, 0);
        }
    }


    public void DeleteChilds()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }

    public void RenderBoxJawaban(int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject box = Instantiate(PrefabKotakJawaban, transform);
        }

        LayoutChildren();
    }
}

[System.Serializable]
public class BoxUI
{
    public GameObject g;
    // public CanvasGroup canvasGroupContent;
    public Image imageContainer;
    public Image image;
}