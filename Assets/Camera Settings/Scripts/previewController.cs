
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class PreviewController : MonoBehaviour
{
    [Header("References")]
    public PolaroidPrinter polaroidPrinter;
    public InputActionReference previewTriggerAction;

    [Header("Preview UI")]
    public GameObject previewUI;
    public Image previewImage;
    public Button closeButton;

    [Header("Hold UI")]
    public GameObject holdPreviewUI;

    [Header("Hold Settings")]
    public float holdDuration = 1f;

    private float holdTimer = 0f;

    private bool canPreview = false;
    private bool isPreviewOpen = false;
    private bool isDropping = false;

    private Sprite previewSprite;
    private Texture2D previewTexture;

    private Coroutine dropCoroutine;

    void OnEnable()
    {
        if (previewTriggerAction != null)
            previewTriggerAction.action.Enable();

        if (polaroidPrinter != null)
            polaroidPrinter.OnPrintCompleted += OnPhotoReady;

        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePreview);
    }

    void Start()
    {
        if (previewUI != null)
            previewUI.SetActive(false);

        if (holdPreviewUI != null)
            holdPreviewUI.SetActive(false);

        if (polaroidPrinter == null)
            Debug.LogError("Polaroid Printer belum dihubungkan!");

        if (previewTriggerAction == null)
            Debug.LogError("Preview Trigger Action belum dihubungkan!");
    }

    void Update()
    {
        if (!canPreview ||
            isPreviewOpen ||
            isDropping ||
            previewTriggerAction == null)
            return;

        if (previewTriggerAction.action.IsPressed())
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdDuration)
            {
                OpenPreview();
                holdTimer = 0f;
            }
        }
        else
        {
            holdTimer = 0f;
        }
    }

    void OnPhotoReady()
    {
        canPreview = true;
        isPreviewOpen = false;
        isDropping = false;
        holdTimer = 0f;

        if (dropCoroutine != null)
        {
            StopCoroutine(dropCoroutine);
            dropCoroutine = null;
        }

        if (holdPreviewUI != null)
            holdPreviewUI.SetActive(true);
    }

    void OpenPreview()
    {
        if (polaroidPrinter == null ||
            polaroidPrinter.PrintedTexture == null)
            return;

        if (previewImage == null || previewUI == null)
        {
            Debug.LogError(
                "Preview UI atau Preview Image belum dihubungkan!"
            );
            return;
        }

        ClearPreviewTexture();

        Texture2D printedTexture =
            polaroidPrinter.PrintedTexture;

        int width = printedTexture.width;
        int height = printedTexture.height;

        // Membuat texture khusus Preview
        previewTexture = new Texture2D(
            width,
            height,
            TextureFormat.RGB24,
            false
        );

        Color[] originalPixels = printedTexture.GetPixels();
        Color[] correctedPixels =
            new Color[originalPixels.Length];

        // Membalik kembali foto secara vertikal khusus Preview
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int sourceIndex = y * width + x;

                int targetIndex =
                    (height - 1 - y) * width + x;

                correctedPixels[targetIndex] =
                    originalPixels[sourceIndex];
            }
        }

        previewTexture.SetPixels(correctedPixels);
        previewTexture.Apply();

        previewSprite = Sprite.Create(
            previewTexture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f)
        );

        previewImage.sprite = previewSprite;

        previewUI.SetActive(true);
        isPreviewOpen = true;

        if (holdPreviewUI != null)
            holdPreviewUI.SetActive(false);
    }

    public void ClosePreview()
    {
        if (!isPreviewOpen || isDropping)
            return;

        // Tutup Preview
        previewUI.SetActive(false);
        isPreviewOpen = false;

        // Sembunyikan petunjuk Hold
        if (holdPreviewUI != null)
            holdPreviewUI.SetActive(false);

        // Mulai animasi jatuh langsung
        isDropping = true;
        canPreview = false;
        holdTimer = 0f;

        if (dropCoroutine != null)
            StopCoroutine(dropCoroutine);

        dropCoroutine = StartCoroutine(DropPolaroid());
    }

    IEnumerator DropPolaroid()
    {
        if (polaroidPrinter != null)
        {
            yield return StartCoroutine(
                polaroidPrinter.DropAndClear()
            );
        }

        // Bersihkan foto Preview
        ClearPreviewTexture();

        // Reset status
        canPreview = false;
        isPreviewOpen = false;
        isDropping = false;

        if (holdPreviewUI != null)
            holdPreviewUI.SetActive(false);

        dropCoroutine = null;
    }

    void ClearPreviewTexture()
    {
        if (previewImage != null)
            previewImage.sprite = null;

        if (previewSprite != null)
        {
            Destroy(previewSprite);
            previewSprite = null;
        }

        if (previewTexture != null)
        {
            Destroy(previewTexture);
            previewTexture = null;
        }
    }

    void OnDisable()
    {
        if (polaroidPrinter != null)
            polaroidPrinter.OnPrintCompleted -= OnPhotoReady;

        if (closeButton != null)
            closeButton.onClick.RemoveListener(ClosePreview);

        if (previewTriggerAction != null)
            previewTriggerAction.action.Disable();
    }

    void OnDestroy()
    {
        if (dropCoroutine != null)
            StopCoroutine(dropCoroutine);

        ClearPreviewTexture();
    }
}
