
using UnityEngine;
using System.IO;
using System;

public class AlbumManager : MonoBehaviour
{
    [Header("Album Settings")]
    public int maxPhotosPerAnimal = 6;

    private string albumFolder =
        @"D:\Git\ProjectVR-MNP-2024B\Assets\Camera Settings\CameraSystem\AnimalAlbum";

    void Awake()
    {
        Directory.CreateDirectory(albumFolder);

        Debug.Log("Album location: " + albumFolder);
    }

    string GetAnimalFolder(string animalName)
    {
        string folder = Path.Combine(albumFolder, animalName);

        Directory.CreateDirectory(folder);

        return folder;
    }

    public int GetPhotoCount(string animalName)
    {
        string folder = GetAnimalFolder(animalName);

        string[] photos = Directory.GetFiles(folder, "*.png");

        return photos.Length;
    }

    public bool CanAddPhoto(string animalName)
    {
        return GetPhotoCount(animalName) < maxPhotosPerAnimal;
    }

    public bool SaveToAlbum(string animalName, Texture2D photo)
    {
        if (photo == null)
        {
            Debug.LogError("Foto kosong!");
            return false;
        }

        if (!CanAddPhoto(animalName))
        {
            Debug.LogWarning("Album " + animalName + " sudah penuh!");
            return false;
        }

        try
        {
            string folder = GetAnimalFolder(animalName);

            string filename = "Photo_" +
                DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") +
                ".png";

            string path = Path.Combine(folder, filename);

            byte[] imageData = photo.EncodeToPNG();

            File.WriteAllBytes(path, imageData);

            Debug.Log("Foto berhasil masuk album " +
                animalName + ": " + path);

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("Gagal menyimpan foto ke album: " + e.Message);
            return false;
        }
    }

    public string[] GetAnimalPhotos(string animalName)
    {
        string folder = GetAnimalFolder(animalName);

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
