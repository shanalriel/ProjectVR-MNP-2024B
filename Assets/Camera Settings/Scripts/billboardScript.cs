using System.Collections.Generic;
using UnityEngine;

public class Billboard : MonoBehaviour
{
    [Header("Player Camera")]
    public Transform playerCamera;

    [Header("Follow Head")]
    public Transform headTarget;
    public float heightOffset = 0.35f;

    [Header("Distance Settings")]
    public float showDistance = 5f;

    [Header("Name UI")]
    public CanvasGroup nameCanvasGroup;

    private static readonly List<Billboard> allBillboards = new List<Billboard>();

    void OnEnable()
    {
        if (!allBillboards.Contains(this))
            allBillboards.Add(this);
    }

    void OnDisable()
    {
        allBillboards.Remove(this);
    }

    void Start()
    {
        if (nameCanvasGroup != null)
        {
            nameCanvasGroup.alpha = 0f;
        }
    }

    void LateUpdate()
    {
        if (playerCamera == null || nameCanvasGroup == null)
            return;

        // Ikutin posisi bone kepala hewan (biar pas berdiri namanya ikut naik)
        if (headTarget != null)
        {
            transform.position = headTarget.position + Vector3.up * heightOffset;
        }

        // Menghitung jarak pemain ke papan nama
        float distance = Vector3.Distance(
            playerCamera.position,
            transform.position
        );

        // Hanya aktif & muter untuk 1 hewan paling dekat di dalam radius 5f
        if (distance <= showDistance && IsClosest(distance))
        {
            nameCanvasGroup.alpha = 1f;

            // Membuat papan nama selalu menghadap pemain
            Vector3 direction = transform.position - playerCamera.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }
        else
        {
            nameCanvasGroup.alpha = 0f;
        }
    }

    private bool IsClosest(float myDistance)
    {
        for (int i = 0; i < allBillboards.Count; i++)
        {
            Billboard other = allBillboards[i];
            if (other == null || other == this || !other.isActiveAndEnabled || other.playerCamera == null)
                continue;

            float otherDistance = Vector3.Distance(other.playerCamera.position, other.transform.position);
            if (otherDistance < myDistance)
                return false;
        }
        return true;
    }
}