
using UnityEngine;

public class AnimalDetector : MonoBehaviour
{
    [Header("Camera Detection")]
    public Camera photoCamera;
    public float detectionDistance = 100f;

    public Transform DetectAnimal()
    {
        if (photoCamera == null)
        {
            Debug.LogError("Photo Camera belum dihubungkan!");
            return null;
        }

        // Membuat ray dari tengah pandangan kamera
        Ray ray = photoCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            detectionDistance
        ))
        {
            Transform current = hit.collider.transform;

            // Mencari objek induk yang memiliki Tag Animal
            while (current != null)
            {
                if (current.CompareTag("Animal"))
                {
                    Debug.Log("Hewan terdeteksi: " + current.name);
                    return current;
                }

                current = current.parent;
            }
        }

        Debug.Log("Tidak ada hewan yang terdeteksi.");
        return null;
    }
}
