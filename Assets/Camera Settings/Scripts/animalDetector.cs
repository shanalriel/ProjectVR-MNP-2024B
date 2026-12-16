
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

        // Memeriksa collider pertama yang terkena ray
        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            detectionDistance
        ))
        {
            Debug.Log("Collider terkena: " + hit.collider.name);
            Debug.Log("Tag collider: " + hit.collider.tag);

            Transform current = hit.collider.transform;

            // Mencari objek induk yang memiliki Tag Animal
            while (current != null)
            {
                Debug.Log(
                    "Memeriksa objek: " + current.name +
                    " | Tag: " + current.tag
                );

                if (current.CompareTag("Animal"))
                {
                    Debug.Log(
                        "HEWAN TERDETEKSI: " + current.name
                    );

                    return current;
                }

                current = current.parent;
            }

            Debug.LogWarning(
                "Collider terkena, tetapi tidak menemukan Tag Animal di parent-nya."
            );
        }
        else
        {
            Debug.LogWarning(
                "Raycast tidak mengenai collider apa pun!"
            );
        }

        Debug.Log("Tidak ada hewan yang terdeteksi.");
        return null;
    }
}
