
using UnityEngine;
using System;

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

        Ray ray = photoCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            detectionDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        Array.Sort(hits, (a, b) =>
            a.distance.CompareTo(b.distance)
        );

        Debug.Log("Jumlah collider terkena: " + hits.Length);

        foreach (RaycastHit hit in hits)
        {
            Debug.Log("Collider terkena: " + hit.collider.name);

            Transform current = hit.collider.transform;

            while (current != null)
            {
                if (current.CompareTag("Animal"))
                {
                    Debug.Log("HEWAN TERDETEKSI: " + current.name);
                    return current;
                }

                current = current.parent;
            }
        }

        Debug.LogWarning("Tidak ada hewan yang terdeteksi. Foto akan masuk Environment.");
        return null;
    }
}
