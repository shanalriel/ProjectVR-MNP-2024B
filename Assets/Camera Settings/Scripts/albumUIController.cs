
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections;

public class AlbumUIController : MonoBehaviour
{
    [Header("Main Menu")]
    public GameObject mainMenuPanel;

    [Header("Gallery Root")]
    public GameObject galleryRootPanel;

    [Header("Album Manager")]
    public AlbumManager albumManager;

    [Header("Main Panels")]
    public GameObject albumPick;
    public GameObject albumView;

    [Header("Album Name Images")]
    public Image albumNameImage;

    public Sprite[] animalNameSprites;
    public Sprite environmentNameSprite;

    [Header("Review UI")]
    public Image[] photoSlots;

    [Header("Photo Preview")]
    public GameObject photoPreviewPanel;
    public Image previewImage;
    public Button previewCloseButton;

    [Header("Remove Photo")]
    public Button removePhotoButton;

    private string[] animalNames =
    {
        "Tuxedo",
        "Rahmat",
        "Sigit Blender",
        "Kyo Shoma",
        "Kitty",
        "CalicoJun"
    };

    private const string ENVIRONMENT = "Environment";

    private int currentAnimalIndex = 0;
    private int environmentPageIndex = 0;

    private bool isEnvironmentMode = false;

    private int selectedPhotoIndex = -1;

    private Sprite[] loadedSprites = new Sprite[6];
    private string[] currentPhotoPaths = new string[6];

    void Start()
    {
        if (albumPick != null)
            albumPick.SetActive(false);

        if (albumView != null)
            albumView.SetActive(false);

        if (photoPreviewPanel != null)
            photoPreviewPanel.SetActive(false);

        if (previewCloseButton != null)
        {
            previewCloseButton.onClick.RemoveAllListeners();
            previewCloseButton.onClick.AddListener(ClosePhotoPreview);
        }

        if (removePhotoButton != null)
        {
            removePhotoButton.onClick.RemoveAllListeners();
            removePhotoButton.onClick.AddListener(DeleteSelectedPhoto);
            removePhotoButton.interactable = false;
        }
    }

    // =========================
    // OPEN / CLOSE ALBUM
    // =========================
    public void OpenGalleryDirectly()
    {
        // Activate Gallery first
        if (galleryRootPanel != null)
            galleryRootPanel.SetActive(true);

        // Start coroutine AFTER activating Gallery
        StartCoroutine(OpenGalleryRoutine());
    }

    private IEnumerator OpenGalleryRoutine()
    {
        // Wait for Gallery's Start() function to finish
        yield return null;

        isEnvironmentMode = false;
        currentAnimalIndex = 0;

        // Hide Main Menu
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        // Hide animal selection
        if (albumPick != null)
            albumPick.SetActive(false);

        // Show actual album layout
        if (albumView != null)
            albumView.SetActive(true);

        ClosePhotoPreview();

        DisplayCurrentAnimal();

        Debug.Log("Gallery opened successfully!");
    }
    public void CloseAlbum()
    {
        ClosePhotoPreview();

        albumPick.SetActive(false);
        albumView.SetActive(false);
    }

    public void OpenEnvironmentAlbum()
    {
        isEnvironmentMode = true;
        environmentPageIndex = 0;

        if (galleryRootPanel != null)
            galleryRootPanel.SetActive(true);

        if (albumPick != null)
            albumPick.SetActive(false);

        if (albumView != null)
            albumView.SetActive(true);

        ClosePhotoPreview();

        DisplayCurrentEnvironmentPage();

        Debug.Log("Environment Album opened!");
    }

    public void BackToAnimalSelection()
    {
        ClosePhotoPreview();

        albumView.SetActive(false);
        albumPick.SetActive(true);
    }

    // =========================
    // ANIMAL ALBUM
    // =========================

    public void SelectAnimal(int index)
    {
        if (index < 0 || index >= animalNames.Length)
            return;

        isEnvironmentMode = false;
        currentAnimalIndex = index;

        albumPick.SetActive(false);
        albumView.SetActive(true);

        DisplayCurrentAnimal();
    }

    public void SelectTuxedo() { SelectAnimal(0); }
    public void SelectRahmat() { SelectAnimal(1); }
    public void SelectSigitBlender() { SelectAnimal(2); }
    public void SelectKyoSohma() { SelectAnimal(3); }
    public void SelectKitty() { SelectAnimal(4); }
    public void SelectCalicoJun() { SelectAnimal(5); }

    public void PreviousAnimal()
    {
        if (isEnvironmentMode)
        {
            PreviousEnvironmentPage();
            return;
        }

        currentAnimalIndex--;

        if (currentAnimalIndex < 0)
            currentAnimalIndex = animalNames.Length - 1;

        DisplayCurrentAnimal();
    }

    public void NextAnimal()
    {
        if (isEnvironmentMode)
        {
            NextEnvironmentPage();
            return;
        }

        currentAnimalIndex++;

        if (currentAnimalIndex >= animalNames.Length)
            currentAnimalIndex = 0;

        DisplayCurrentAnimal();
    }

    void DisplayCurrentAnimal()
    {
        ClearPhotoSlots();

        string animal = animalNames[currentAnimalIndex];

        if (albumNameImage != null &&
            animalNameSprites != null &&
            currentAnimalIndex < animalNameSprites.Length)
        {
            albumNameImage.sprite = animalNameSprites[currentAnimalIndex];
            albumNameImage.enabled = true;
            albumNameImage.preserveAspect = true;
        }

        if (albumManager == null)
        {
            Debug.LogError("Album Manager belum dihubungkan!");
            return;
        }

        string[] photos = albumManager.GetAnimalPhotos(animal);

        for (int i = 0; i < photoSlots.Length && i < 6; i++)
        {
            if (i >= photos.Length)
                continue;

            LoadPhotoIntoSlot(i, photos[i]);
        }

        Debug.Log(
            "Album " + animal +
            " menampilkan " + photos.Length + "/6 foto."
        );
    }

    // =========================
    // ENVIRONMENT ALBUM
    // =========================

    public void DisplayCurrentEnvironmentPage()
    {
        ClearPhotoSlots();

        if (albumNameImage != null)
        {
            albumNameImage.sprite = environmentNameSprite;
            albumNameImage.enabled = environmentNameSprite != null;
            albumNameImage.preserveAspect = true;
        }

        if (albumManager == null)
        {
            Debug.LogError("Album Manager belum dihubungkan!");
            return;
        }

        string[] photos = albumManager.GetAnimalPhotos(ENVIRONMENT);

        int startIndex = environmentPageIndex * 6;

        for (int i = 0; i < photoSlots.Length && i < 6; i++)
        {
            int photoIndex = startIndex + i;

            if (photoIndex >= photos.Length)
                continue;

            LoadPhotoIntoSlot(i, photos[photoIndex]);
        }

        Debug.Log(
            "Environment Page " + (environmentPageIndex + 1) +
            " menampilkan " +
            Mathf.Max(0, Mathf.Min(6, photos.Length - startIndex)) +
            "/6 foto."
        );
    }

    public void PreviousEnvironmentPage()
    {
        if (!isEnvironmentMode)
            return;

        if (environmentPageIndex > 0)
        {
            environmentPageIndex--;
            DisplayCurrentEnvironmentPage();
        }
    }

    public void NextEnvironmentPage()
    {
        if (!isEnvironmentMode || albumManager == null)
            return;

        string[] photos = albumManager.GetAnimalPhotos(ENVIRONMENT);

        int totalPages = Mathf.Max(1, Mathf.CeilToInt(photos.Length / 6f));

        if (environmentPageIndex < totalPages - 1)
        {
            environmentPageIndex++;
            DisplayCurrentEnvironmentPage();
        }
    }

    // =========================
    // LOAD PHOTO
    // =========================


    void LoadPhotoIntoSlot(int slotIndex, string photoPath)
    {
        if (slotIndex < 0 || slotIndex >= photoSlots.Length)
        {
            Debug.LogError("Invalid photo slot index: " + slotIndex);
            return;
        }

        if (photoSlots[slotIndex] == null)
        {
            Debug.LogError("Photo Slot " + slotIndex + " is not assigned!");
            return;
        }

        try
        {
            if (!File.Exists(photoPath))
            {
                Debug.LogError("Photo file does not exist: " + photoPath);
                return;
            }

            byte[] imageData = File.ReadAllBytes(photoPath);

            Texture2D texture = new Texture2D(
                2, 2, TextureFormat.RGBA32, false
            );

            if (!texture.LoadImage(imageData))
            {
                Debug.LogError("Failed to load image: " + photoPath);
                Destroy(texture);
                return;
            }

            Sprite newSprite = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );

            loadedSprites[slotIndex] = newSprite;
            currentPhotoPaths[slotIndex] = photoPath;

            Image targetImage = photoSlots[slotIndex];

            targetImage.gameObject.SetActive(true);
            targetImage.sprite = newSprite;
            targetImage.enabled = true;
            targetImage.color = Color.white;
            targetImage.type = Image.Type.Simple;
            targetImage.preserveAspect = true;

            Button slotButton =
                targetImage.GetComponent<Button>();

            if (slotButton != null)
            {
                int capturedIndex = slotIndex;

                slotButton.onClick.RemoveAllListeners();
                slotButton.onClick.AddListener(
                    () => OpenPhotoPreview(capturedIndex)
                );

                slotButton.interactable = true;
            }

            Debug.Log(
                "PHOTO DISPLAY SUCCESS! Slot: " + slotIndex +
                " | Size: " + texture.width + "x" + texture.height +
                " | Path: " + photoPath
            );
        }
        catch (System.Exception e)
        {
            Debug.LogError(
                "PHOTO DISPLAY ERROR: " + photoPath +
                "\n" + e.Message
            );
        }
    }

    // =========================
    // PHOTO PREVIEW
    // =========================

    public void OpenPhotoPreview(int index)
    {
        if (index < 0 || index >= loadedSprites.Length)
            return;

        if (loadedSprites[index] == null)
            return;

        if (photoPreviewPanel == null || previewImage == null)
        {
            Debug.LogError("Photo Preview belum dihubungkan!");
            return;
        }

        selectedPhotoIndex = index;

        previewImage.sprite = loadedSprites[index];
        previewImage.preserveAspect = true;

        photoPreviewPanel.SetActive(true);

        if (removePhotoButton != null)
            removePhotoButton.interactable = true;
    }

    // =========================
    // DELETE PHOTO
    // =========================

    public void DeleteSelectedPhoto()
    {
        if (selectedPhotoIndex < 0 ||
            selectedPhotoIndex >= currentPhotoPaths.Length)
            return;

        string photoPath = currentPhotoPaths[selectedPhotoIndex];

        if (string.IsNullOrEmpty(photoPath))
            return;

        if (albumManager == null)
            return;

        bool deleted = albumManager.DeletePhoto(photoPath);

        if (deleted)
        {
            selectedPhotoIndex = -1;

            if (isEnvironmentMode)
                DisplayCurrentEnvironmentPage();
            else
                DisplayCurrentAnimal();
        }
    }

    // =========================
    // CLEAR UI
    // =========================

    public void ClosePhotoPreview()
    {
        if (photoPreviewPanel != null)
            photoPreviewPanel.SetActive(false);

        if (previewImage != null)
            previewImage.sprite = null;

        selectedPhotoIndex = -1;

        if (removePhotoButton != null)
            removePhotoButton.interactable = false;
    }

    void ClearPhotoSlots()
    {
        ClosePhotoPreview();

        for (int i = 0; i < photoSlots.Length; i++)
        {
            if (photoSlots[i] != null)
            {
                photoSlots[i].sprite = null;

                Button slotButton =
                    photoSlots[i].GetComponent<Button>();

                if (slotButton != null)
                {
                    slotButton.onClick.RemoveAllListeners();
                    slotButton.interactable = false;
                }
            }

            if (i < currentPhotoPaths.Length)
                currentPhotoPaths[i] = null;

            if (i < loadedSprites.Length && loadedSprites[i] != null)
            {
                Destroy(loadedSprites[i].texture);
                Destroy(loadedSprites[i]);
                loadedSprites[i] = null;
            }
        }
    }

    void OnDestroy()
    {
        ClearPhotoSlots();
    }
}
