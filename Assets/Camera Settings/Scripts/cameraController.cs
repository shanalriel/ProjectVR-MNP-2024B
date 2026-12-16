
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

    [Header("Shutter Sound")]
    private AudioSource shutterAudio;

    [Header("Easter Egg - Sigit")]
    public Animator sigitAnimator;

    private int shutterClickCount = 0;

    private const string ENVIRONMENT = "Environment";

    private bool isCameraActive = false;
    private bool isCapturing = false;

    private Renderer[] cameraRenderers;

    private Coroutine notificationCoroutine;
    private Coroutine albumFullCoroutine;

    void Awake()
    {
        shutterAudio = GetComponent<AudioSource>();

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
        Debug.Log("TES: CapturePhoto terpanggil!");

        if (!isCameraActive || isCapturing)
        {
            Debug.LogWarning(
                "TES: Kamera belum aktif atau masih mengambil foto."
            );
            return;
        }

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

        Transform targetAnimal = animalDetector.DetectAnimal();

        string albumName;

        if (targetAnimal != null)
        {
            albumName = targetAnimal.name;
            Debug.Log("Hewan terdeteksi: " + albumName);
        }
        else
        {
            albumName = ENVIRONMENT;
            Debug.Log("Mengambil foto Environment.");
        }

        bool canAdd = albumManager.CanAddPhoto(albumName);

        Debug.Log(
            "TES: Album " + albumName +
            " bisa menerima foto: " + canAdd
        );

        if (!canAdd)
        {
            ShowAlbumFullNotification(albumName);
            return;
        }

        Debug.Log("TES: Memulai proses foto!");

        isCapturing = true;

        // Memainkan suara shutter
        if (shutterAudio != null)
        {
            shutterAudio.Play();
        }
        else
        {
            Debug.LogWarning(
                "Audio Source belum ditemukan di CameraController!"
            );
        }

        StartCoroutine(SavePhoto(albumName));
    }

    IEnumerator SavePhoto(string albumName)
    {
        Debug.Log("TES: SavePhoto dimulai!");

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

            Directory.CreateDirectory(saveFolder);

            string filename = albumName + "_" +
                System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") +
                ".png";

            string path = Path.Combine(saveFolder, filename);

            File.WriteAllBytes(path, photo.EncodeToPNG());

            Debug.Log("Photo saved: " + path);

            bool albumSaved =
                albumManager.SaveToAlbum(albumName, photo);

            Debug.Log(
                "TES: Hasil penyimpanan album = " + albumSaved
            );

            if (!albumSaved)
            {
                Debug.LogWarning(
                    "Foto tidak berhasil disimpan ke album " + albumName
                );
                yield break;
            }

            // Hitung foto yang berhasil masuk album
            TriggerSigitEasterEgg();

            Debug.Log("Foto berhasil masuk album " + albumName);

            if (polaroidPrinter != null)
            {
                Debug.Log("TES: Memanggil Polaroid Printer!");
                polaroidPrinter.PrintPhoto(photo);
            }
            else
            {
                Debug.LogWarning(
                    "Polaroid Printer belum dihubungkan!"
                );
            }

            ShowSaveNotification();
            Debug.Log("TES: Notifikasi berhasil dipanggil!");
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

    void TriggerSigitEasterEgg()
    {
        shutterClickCount++;

        Debug.Log("Shutter count: " + shutterClickCount);

        if (shutterClickCount >= 3)
        {
            shutterClickCount = 0;

            if (sigitAnimator != null)
            {
                sigitAnimator.Play("SPECIAL_ANIMATION", 0, 0f);

                Debug.Log("EASTER EGG! Sigit berdiri!");
            }
            else
            {
                Debug.LogWarning(
                    "Animator Sigit belum dihubungkan!"
                );
            }
        }
    }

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

    void ShowAlbumFullNotification(string albumName)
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

        if (albumName == ENVIRONMENT)
        {
            albumFullText.text =
                "12/12\nAlbum Environment penuh.";
        }
        else
        {
            albumFullText.text =
                "6/6\nAlbum " + albumName + " penuh.";
        }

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
