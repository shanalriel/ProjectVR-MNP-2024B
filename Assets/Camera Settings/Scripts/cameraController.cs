
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.IO;
using System.Collections;

public class CameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    public Camera photoCamera;
    public RenderTexture photoRenderTexture;

    [Header("Camera Appearance")]
    public GameObject cameraVisualRoot;

    [Header("Controller Input")]
    public InputActionReference toggleCameraAction;

    [Header("Camera UI")]
    public GameObject cameraUI;

    [Header("Save Notification")]
    public GameObject saveSuccessUI;

    [Header("Album Full Notification")]
    public GameObject albumFullUI;
    public TMP_Text albumFullText;

    [Header("Photo Save Location")]
    private string saveFolder =
        @"D:\Git\ProjectVR-MNP-2024B\Assets\Camera Settings\CameraSystem\Capture";

    [Header("Album Manager")]
    public AlbumManager albumManager;

    [Header("Polaroid Printer")]
    public PolaroidPrinter polaroidPrinter;

    [Header("Animal Detection")]
    public AnimalDetector animalDetector;

    private bool isCameraActive = false;
    private bool isCapturing = false;

    private Renderer[] cameraRenderers;

    private Coroutine notificationCoroutine;
    private Coroutine albumFullCoroutine;

    void Awake()
    {
        if (cameraVisualRoot != null)
        {
            cameraRenderers =
                cameraVisualRoot.GetComponentsInChildren<Renderer>(true);
        }
    }

    void OnEnable()
    {
        if (toggleCameraAction != null)
        {
            toggleCameraAction.action.performed += OnToggleCamera;
            toggleCameraAction.action.Enable();
        }
    }

    void OnDisable()
    {
        if (toggleCameraAction != null)
        {
            toggleCameraAction.action.performed -= OnToggleCamera;
            toggleCameraAction.action.Disable();
        }
    }

    void Start()
    {
        SetCameraVisible(false);

        if (photoCamera != null && photoRenderTexture != null)
        {
            photoCamera.targetTexture = photoRenderTexture;
            photoCamera.enabled = true;
        }

        if (cameraUI != null)
            cameraUI.SetActive(false);

        if (saveSuccessUI != null)
            saveSuccessUI.SetActive(false);

        if (albumFullUI != null)
            albumFullUI.SetActive(false);
    }

    void OnToggleCamera(InputAction.CallbackContext context)
    {
        if (isCameraActive)
            CloseCamera();
        else
            OpenCamera();
    }

    void SetCameraVisible(bool visible)
    {
        if (cameraRenderers == null)
            return;

        foreach (Renderer item in cameraRenderers)
        {
            item.enabled = visible;
        }
    }

    public void OpenCamera()
    {
        isCameraActive = true;
        SetCameraVisible(true);

        if (cameraUI != null)
            cameraUI.SetActive(true);
    }

    public void CloseCamera()
    {
        isCameraActive = false;
        SetCameraVisible(false);

        if (cameraUI != null)
            cameraUI.SetActive(false);
    }

    public void CapturePhoto()
    {
        if (!isCameraActive || isCapturing)
            return;

        if (photoCamera == null || photoRenderTexture == null)
        {
            Debug.LogError(
                "Photo Camera atau Render Texture belum diatur!"
            );
            return;
        }

        if (animalDetector == null)
        {
            Debug.LogError(
                "Animal Detector belum dihubungkan!"
            );
            return;
        }

        if (albumManager == null)
        {
            Debug.LogError(
                "Album Manager belum dihubungkan!"
            );
            return;
        }

        // Deteksi hewan di tengah bidikan kamera
        Transform targetAnimal = animalDetector.DetectAnimal();

        if (targetAnimal == null)
        {
            Debug.Log("Tidak ada hewan yang dibidik!");
            return;
        }

        string animalName = targetAnimal.name;

        Debug.Log("Mengambil foto: " + animalName);

        // Periksa kapasitas album hewan
        if (!albumManager.CanAddPhoto(animalName))
        {
            ShowAlbumFullNotification(animalName);
            return;
        }

        isCapturing = true;
        StartCoroutine(SavePhoto(targetAnimal));
    }

    IEnumerator SavePhoto(Transform targetAnimal)
    {
        yield return new WaitForEndOfFrame();

        Texture2D photo = new Texture2D(
            photoRenderTexture.width,
            photoRenderTexture.height,
            TextureFormat.RGB24,
            false
        );

        RenderTexture previous = RenderTexture.active;

        try
        {
            RenderTexture.active = photoRenderTexture;

            photo.ReadPixels(
                new Rect(
                    0,
                    0,
                    photoRenderTexture.width,
                    photoRenderTexture.height
                ),
                0,
                0
            );

            photo.Apply();

            RenderTexture.active = previous;

            string animalName = targetAnimal.name;

            // Simpan foto ke folder Capture
            Directory.CreateDirectory(saveFolder);

            string filename = animalName + "_" +
                System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") +
                ".png";

            string path = Path.Combine(saveFolder, filename);

            File.WriteAllBytes(path, photo.EncodeToPNG());

            Debug.Log("Photo saved: " + path);

            // Simpan foto ke album hewan
            bool albumSaved =
                albumManager.SaveToAlbum(animalName, photo);

            if (!albumSaved)
            {
                Debug.LogWarning(
                    "Foto tidak berhasil disimpan ke album " + animalName
                );
                yield break;
            }

            Debug.Log(
                "Foto berhasil masuk album " + animalName
            );

            // Cetak foto menggunakan Polaroid Printer
            if (polaroidPrinter != null)
            {
                polaroidPrinter.PrintPhoto(photo);
            }
            else
            {
                Debug.LogWarning(
                    "Polaroid Printer belum dihubungkan!"
                );
            }

            ShowSaveNotification();
        }
        catch (System.Exception e)
        {
            Debug.LogError(
                "Gagal mengambil atau menyimpan foto: " + e.Message
            );
        }
        finally
        {
            RenderTexture.active = previous;
            Destroy(photo);
            isCapturing = false;
        }
    }

    // NOTIFIKASI FOTO BERHASIL
    void ShowSaveNotification()
    {
        if (saveSuccessUI == null)
            return;

        if (notificationCoroutine != null)
            StopCoroutine(notificationCoroutine);

        notificationCoroutine =
            StartCoroutine(SaveNotificationRoutine());
    }

    IEnumerator SaveNotificationRoutine()
    {
        saveSuccessUI.SetActive(true);

        yield return new WaitForSeconds(2f);

        saveSuccessUI.SetActive(false);
        notificationCoroutine = null;
    }

    // NOTIFIKASI ALBUM PENUH
    void ShowAlbumFullNotification(string animalName)
    {
        if (albumFullUI == null || albumFullText == null)
        {
            Debug.LogWarning(
                "Album Full UI atau Album Full Text belum dihubungkan!"
            );
            return;
        }

        if (albumFullCoroutine != null)
            StopCoroutine(albumFullCoroutine);

        // Nama hewan berubah otomatis sesuai hewan yang dibidik
        albumFullText.text =
            "6/6\nAlbum " + animalName.ToUpper() + " penuh.";

        albumFullCoroutine =
            StartCoroutine(AlbumFullNotificationRoutine());
    }

    IEnumerator AlbumFullNotificationRoutine()
    {
        albumFullUI.SetActive(true);

        yield return new WaitForSeconds(3f);

        albumFullUI.SetActive(false);
        albumFullCoroutine = null;
    }
}
