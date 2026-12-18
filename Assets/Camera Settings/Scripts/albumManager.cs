
using UnityEngine;
using System.IO;
using System;

public class AlbumManager : MonoBehaviour
{
    [Header("Animal Album Settings")]
    public int maxPhotosPerAnimal = 6;

    [Header("Environment Album Settings")]
    public int maxEnvironmentPhotos = 12;

    private const string ENVIRONMENT = "Environment";

    private string albumFolder;

    void Awake()
    {
        albumFolder = Path.Combine(
            Application.persistentDataPath,
            "AnimalAlbum"
        );

        Directory.CreateDirectory(albumFolder);

        Debug.Log("Album location: " + albumFolder);
    }

    string GetAlbumFolder(string albumName)
    {
        string folder = Path.Combine(albumFolder, albumName);

        Directory.CreateDirectory(folder);

        return folder;
    }

    public int GetPhotoCount(string albumName)
    {
        string folder = GetAlbumFolder(albumName);

        string[] photos = Directory.GetFiles(folder, "*.png");

        return photos.Length;
    }

    public bool CanAddPhoto(string albumName)
    {
        int maxPhotos;

        if (albumName == ENVIRONMENT)
        {
            maxPhotos = maxEnvironmentPhotos;
        }
        else
        {
            maxPhotos = maxPhotosPerAnimal;
        }

        return GetPhotoCount(albumName) < maxPhotos;
    }

    public bool SaveToAlbum(string albumName, Texture2D photo)
    {
        if (photo == null)
        {
            Debug.LogError("Foto kosong!");
            return false;
        }

        if (!CanAddPhoto(albumName))
        {
            Debug.LogWarning("Album " + albumName + " sudah penuh!");
            return false;
        }

        try
        {
            string folder = GetAlbumFolder(albumName);

            string filename = "Photo_" +
                DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") +
                ".png";

            string path = Path.Combine(folder, filename);

            byte[] imageData = photo.EncodeToPNG();

            File.WriteAllBytes(path, imageData);

            Debug.Log("Foto berhasil masuk album " +
                albumName + ": " + path);

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("Gagal menyimpan foto ke album: " + e.Message);
            return false;
        }
    }

    public string[] GetAnimalPhotos(string albumName)
    {
        string folder = GetAlbumFolder(albumName);

        string[] photos = Directory.GetFiles(folder, "*.png");

        Array.Sort(photos);

        return photos;
    }

    public bool DeletePhoto(string photoPath)
    {
        if (!File.Exists(photoPath))
        {
            Debug.LogWarning("Foto tidak ditemukan!");
            return false;
        }

        try
        {
            File.Delete(photoPath);

            Debug.Log("Foto berhasil dihapus: " + photoPath);

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("Gagal menghapus foto: " + e.Message);
            return false;
        }
    }
}
