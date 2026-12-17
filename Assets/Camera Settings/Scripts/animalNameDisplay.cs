
using UnityEngine;
using UnityEngine.UI;
using System;

public class AnimalNameDisplay : MonoBehaviour
{
    [Header("Camera")]
    public Camera viewCamera;
    public float detectionDistance = 100f;

    [Header("Name UI")]
    public Canvas nameCanvas;
    public Image nameImage;

    [Header("Animal Name Images")]
    public Sprite[] animalNameSprites;

    [Header("Position")]
    public float heightOffset = 0.3f;

    private string[] animalNames =
    {
        "Tuxedo",
        "Rahmat",
        "Sigit Blender",
        "Kyo Sohma",
        "Kitty",
        "CalicoJun"
    };

    void Start()
    {
        nameImage.gameObject.SetActive(false);
    }

    void Update()
    {
        if (viewCamera == null || nameCanvas == null || nameImage == null)
            return;

        Ray ray = viewCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, detectionDistance))
        {
            Transform animal = hit.collider.transform;

            while (animal != null && !animal.CompareTag("Animal"))
            {
                animal = animal.parent;
            }

            if (animal != null)
            {
                ShowAnimalName(animal);
                return;
            }
        }

        HideAnimalName();
    }

    void ShowAnimalName(Transform animal)
    {
        int index = Array.IndexOf(animalNames, animal.name);

        if (index < 0 || index >= animalNameSprites.Length)
        {
            HideAnimalName();
            return;
        }

        if (animalNameSprites[index] == null)
        {
            HideAnimalName();
            return;
        }

        nameImage.sprite = animalNameSprites[index];

        Collider animalCollider =
            animal.GetComponentInChildren<Collider>();

        if (animalCollider != null)
        {
            nameCanvas.transform.position = new Vector3(
                animalCollider.bounds.center.x,
                animalCollider.bounds.max.y + heightOffset,
                animalCollider.bounds.center.z
            );
        }
        else
        {
            nameCanvas.transform.position =
                animal.position + Vector3.up * heightOffset;
        }

        nameCanvas.transform.rotation = Quaternion.LookRotation(
            nameCanvas.transform.position - viewCamera.transform.position
        );

        nameImage.gameObject.SetActive(true);
    }

    void HideAnimalName()
    {
        nameImage.gameObject.SetActive(false);
    }
}
