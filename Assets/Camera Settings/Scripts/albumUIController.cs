
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class AlbumUIController : MonoBehaviour
{
    [Header("Album Manager")]
    public AlbumManager albumManager;

    [Header("Main Panels")]
    public GameObject albumPick;
    public GameObject albumView;

    [Header("Review UI")]
    public TMP_Text animalNameText;
    public Image[] photoSlots;

    [Header("Photo Preview")]
    public GameObject photoPreviewPanel;
    public Image previewImage;
    public Button previewCloseButton;

    [Header("Remove Photo")]
    public Button removePhotoButton;

    private string[] animalNames =
    {
        "duck", "Fox", "Furseal",
        "goose", "sheep", "rabbit"
    };

    private string[] displayNames =
    {
        "Bebek", "Rubah", "Anjing Laut",
        "Angsa", "Domba", "Kelinci"
    };

    private int currentAnimalIndex = 0;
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

    public void OpenAlbumMenu()
    {
        albumPick.SetActive(true);
        albumView.SetActive(false);
        ClosePhotoPreview();
    }

    public void CloseAlbum()
    {
        ClosePhotoPreview();

        albumPick.SetActive(false);
        albumView.SetActive(false);
    }

    public void BackToAnimalSelection()
    {
        ClosePhotoPreview();

        albumView.SetActive(false);
        albumPick.SetActive(true);
    }

    public void SelectAnimal(int index)
    {
        if (index < 0 || index >= animalNames.Length)
            return;

        currentAnimalIndex = index;

        albumPick.SetActive(false);
        albumView.SetActive(true);

        DisplayCurrentAnimal();
    }

    public void SelectDuck() { SelectAnimal(0); }
    public void SelectFox() { SelectAnimal(1); }
    public void SelectFurseal() { SelectAnimal(2); }
    public void SelectGoose() { SelectAnimal(3); }
    public void SelectSheep() { SelectAnimal(4); }
    public void SelectRabbit() { SelectAnimal(5); }

    public void PreviousAnimal()
    {
        currentAnimalIndex--;

        if (currentAnimalIndex < 0)
            currentAnimalIndex = animalNames.Length - 1;

        DisplayCurrentAnimal();
    }

    public void NextAnimal()
    {
        currentAnimalIndex++;

        if (currentAnimalIndex >= animalNames.Length)
            currentAnimalIndex = 0;

        DisplayCurrentAnimal();
    }

    void DisplayCurrentAnimal()
    {
        ClearPhotoSlots();

        string animal = animalNames[currentAnimalIndex];

        if (animalNameText != null)
            animalNameText.text = displayNames[currentAnimalIndex];

        if (albumManager == null)
        {
            Debug.LogError("Album Manager belum dihubungkan!");
            return;
        }

        string[] photos = albumManager.GetAnimalPhotos(animal);

        for (int i = 0; i < photoSlots.Length && i < 6; i++)
        {
            if (photoSlots[i] == null)
                continue;

            Button slotButton = photoSlots[i].GetComponent<Button>();

            if (i >= photos.Length)
            {
                if (slotButton != null)
                    slotButton.interactable = false;

                continue;
            }

            byte[] imageData = File.ReadAllBytes(photos[i]);
            Texture2D texture = new Texture2D(2, 2);

            if (texture.LoadImage(imageData))
            {
                Sprite newSprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );

                loadedSprites[i] = newSprite;
                currentPhotoPaths[i] = photos[i];

                photoSlots[i].sprite = newSprite;
                photoSlots[i].enabled = true;
                photoSlots[i].preserveAspect = true;

                if (slotButton != null)
                {
                    int slotIndex = i;

                    slotButton.onClick.RemoveAllListeners();

                    slotButton.onClick.AddListener(
                        () => OpenPhotoPreview(slotIndex)
                    );

                    slotButton.interactable = true;
                }
            }
            else
            {
                Destroy(texture);
                Debug.LogWarning("Gagal membaca foto: " + photos[i]);
            }
        }

        Debug.Log(
            "Album " + displayNames[currentAnimalIndex] +
            " menampilkan " + photos.Length + "/6 foto."
        );
    }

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

        Debug.Log("Foto nomor " + (index + 1) + " dipilih.");
    }

    // HAPUS FOTO YANG SEDANG DIPILIH
    public void DeleteSelectedPhoto()
    {
        if (selectedPhotoIndex < 0 ||
            selectedPhotoIndex >= currentPhotoPaths.Length)
        {
            Debug.LogWarning("Belum ada foto yang dipilih!");
            return;
        }

        string photoPath = currentPhotoPaths[selectedPhotoIndex];

        if (string.IsNullOrEmpty(photoPath))
        {
            Debug.LogWarning("Lokasi foto tidak ditemukan!");
            return;
        }

        if (albumManager == null)
        {
            Debug.LogError("Album Manager belum dihubungkan!");
            return;
        }

        bool deleted = albumManager.DeletePhoto(photoPath);

        if (deleted)
        {
            Debug.Log("Foto berhasil dihapus!");

            selectedPhotoIndex = -1;

            // Perbarui tampilan album setelah foto dihapus
            DisplayCurrentAnimal();
        }
    }

    public void ClosePhotoPreview()
    {
        if (photoPreviewPanel != null)
            photoPreviewPanel.SetActive(false);

        if (previewImage != null)
            previewImage.sprite = null;
    }

    void ClearPhotoSlots()
    {
        ClosePhotoPreview();

        selectedPhotoIndex = -1;

        if (removePhotoButton != null)
            removePhotoButton.interactable = false;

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

            currentPhotoPaths[i] = null;

            if (loadedSprites[i] != null)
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
