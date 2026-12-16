
using UnityEngine;
using System.Collections;
using System;

public class PolaroidPrinter : MonoBehaviour
{
    [Header("Polaroid Settings")]
    public GameObject polaroid;

    [Header("Photo Surface")]
    public Renderer photoSurfaceRenderer;

    [Header("Print Animation")]
    public float printDuration = 1.5f;
    public float hiddenHeight = 0.03f;

    [Header("Photo Development")]
    public float fadeInDuration = 2f;

    [Header("Drop Animation")]
    public float dropDuration = 0.8f;
    public float dropDistance = 0.25f;

    [Header("Printing Sound")]
    public AudioSource printingAudio;

    [Header("Landing Sound")]
    public AudioSource landingAudio;

    private Vector3 finalPosition;
    private Coroutine printCoroutine;

    private Material photoMaterial;
    private Texture2D printedTexture;
    private Color originalMaterialColor = Color.white;

    public Texture2D PrintedTexture => printedTexture;

    public event Action OnPrintCompleted;

    void Start()
    {
        if (polaroid == null)
        {
            Debug.LogError("Polaroid belum dihubungkan!");
            return;
        }

        if (photoSurfaceRenderer == null)
        {
            Debug.LogError("Photo Surface Renderer belum dihubungkan!");
            return;
        }

        finalPosition = polaroid.transform.localPosition;

        photoMaterial = photoSurfaceRenderer.material;
        originalMaterialColor = photoMaterial.color;

        polaroid.SetActive(false);
        SetPhotoAlpha(0f);
    }

    public void PrintPhoto(Texture2D capturedPhoto)
    {
        if (polaroid == null ||
            photoMaterial == null ||
            capturedPhoto == null)
        {
            Debug.LogError("Polaroid belum siap untuk mencetak!");
            return;
        }

        if (printCoroutine != null)
        {
            StopCoroutine(printCoroutine);
            printCoroutine = null;
        }

        if (printedTexture != null)
        {
            Destroy(printedTexture);
            printedTexture = null;
        }

        Texture2D newTexture = new Texture2D(
            capturedPhoto.width,
            capturedPhoto.height,
            TextureFormat.RGB24,
            false
        );

        Color[] originalPixels = capturedPhoto.GetPixels();
        Color[] flippedPixels = new Color[originalPixels.Length];

        int width = capturedPhoto.width;
        int height = capturedPhoto.height;

        // Membalik foto secara vertikal
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int originalIndex = y * width + x;
                int flippedIndex = (height - 1 - y) * width + x;

                flippedPixels[flippedIndex] =
                    originalPixels[originalIndex];
            }
        }

        newTexture.SetPixels(flippedPixels);
        newTexture.Apply();

        printedTexture = newTexture;
        photoMaterial.mainTexture = printedTexture;

        SetPhotoAlpha(0f);
        polaroid.transform.localPosition = finalPosition;
        polaroid.SetActive(true);

        printCoroutine = StartCoroutine(PrintSequence());
    }

    IEnumerator PrintSequence()
    {
        Vector3 startPosition =
            finalPosition + Vector3.up * hiddenHeight;

        polaroid.transform.localPosition = startPosition;

        // Tahap 1: Kertas mulai keluar
        if (printingAudio != null)
            printingAudio.Play();

        float elapsedTime = 0f;

        while (elapsedTime < printDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / printDuration
            );

            float smoothProgress = Mathf.SmoothStep(
                0f, 1f, progress
            );

            polaroid.transform.localPosition =
                Vector3.Lerp(
                    startPosition,
                    finalPosition,
                    smoothProgress
                );

            yield return null;
        }

        polaroid.transform.localPosition = finalPosition;

        // Tahap 2: Foto fade-in
        elapsedTime = 0f;

        while (elapsedTime < fadeInDuration)
        {
            elapsedTime += Time.deltaTime;

            float alpha = Mathf.Clamp01(
                elapsedTime / fadeInDuration
            );

            SetPhotoAlpha(alpha);

            yield return null;
        }

        SetPhotoAlpha(1f);
        printCoroutine = null;

        // Memberi tahu Preview bahwa foto sudah siap
        OnPrintCompleted?.Invoke();
    }

    public IEnumerator DropAndClear()
    {
        if (polaroid == null || !polaroid.activeSelf)
            yield break;

        // Hentikan animasi cetak jika masih berjalan
        if (printCoroutine != null)
        {
            StopCoroutine(printCoroutine);
            printCoroutine = null;
        }

        Vector3 startPosition = polaroid.transform.localPosition;

        Vector3 endPosition =
            startPosition + Vector3.down * dropDistance;

        float elapsedTime = 0f;

        // Animasi jatuh semakin cepat
        while (elapsedTime < dropDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / dropDuration
            );

            float fallProgress = progress * progress;

            polaroid.transform.localPosition = Vector3.Lerp(
                startPosition,
                endPosition,
                fallProgress
            );

            yield return null;
        }

        polaroid.transform.localPosition = endPosition;

        // Suara saat Polaroid mendarat
        if (landingAudio != null)
            landingAudio.Play();

        // Hapus setelah kertas selesai jatuh
        ClearPhoto();
    }

    void SetPhotoAlpha(float alpha)
    {
        if (photoMaterial == null)
            return;

        Color color = originalMaterialColor;
        color.a = alpha;

        photoMaterial.color = color;
    }

    public void ClearPhoto()
    {
        if (printCoroutine != null)
        {
            StopCoroutine(printCoroutine);
            printCoroutine = null;
        }

        if (printedTexture != null)
        {
            Destroy(printedTexture);
            printedTexture = null;
        }

        if (photoMaterial != null)
        {
            photoMaterial.mainTexture = null;
            SetPhotoAlpha(0f);
        }

        if (polaroid != null)
        {
            polaroid.SetActive(false);
            polaroid.transform.localPosition = finalPosition;
        }
    }

    void OnDestroy()
    {
        if (printedTexture != null)
            Destroy(printedTexture);
    }
}
