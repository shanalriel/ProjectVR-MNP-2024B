
using UnityEngine;

public class VRFoodBowl : MonoBehaviour
{
    [Header("Referensi AI Hewan (Isi Salah Satu)")]
    public DogController dogAI;
    public CatController catAI;

    [Tooltip("Daftar kucing khusus untuk bowl ini (disarankan 1-2 kucing per bowl)")]
    public CatController[] catAIs;

    [Tooltip("Batas maksimal kucing yang boleh menghampiri bowl ini sekaligus")]
    public int maxCatsPerBowl = 2;

    [Tooltip("Jika dicentang, saat bowl ini diisi akan memanggil kucing di scene (dibatasi Max Cats Per Bowl)")]
    public bool notifyAllCats = false;

    [Tooltip("Centang jika bowl ini adalah tempat minum (untuk animasi minum CAT_DRINK pada kucing)")]
    public bool isWaterBowl = false;


    [Header("Posisi Berdiri & Arah Hadap Saat Makan/Minum")]
    [Tooltip("Titik berdiri di tepi bowl agar posisi mulut pas di atas makanan/minuman")]
    public Transform eatStandPoint;

    [Tooltip("Titik tengah makanan/minuman yang dihadapi hewan saat makan/minum")]
    public Transform eatLookPoint;


    [Header("Visual Makanan di Dalam Bowl")]
    [Tooltip("Objek visual tumpukan makanan di dalam bowl yang akan naik/membesar saat diisi")]
    public Transform foodVisual;

    public float emptyScaleY = 0.01f;
    public float fullScaleY = 0.6f;


    [Header("Bowl Status Message")]
    [Tooltip("Text object that appears when the bowl has food but is not full")]
    public GameObject notFullMessage;


    [Range(0f, 1f)]
    public float currentFill = 0f;

    public bool IsFull => currentFill >= 1f;

    private Vector3 baseScale;


    public Vector3 GetApproachPosition()
    {
        return eatStandPoint != null ? eatStandPoint.position : transform.position;
    }

    public Vector3 GetLookPosition()
    {
        return eatLookPoint != null ? eatLookPoint.position : transform.position;
    }


    private void Awake()
    {
        if (dogAI == null && catAI == null &&
            (catAIs == null || catAIs.Length == 0) && !notifyAllCats)
        {
            DogController foundDog = FindFirstObjectByType<DogController>();
            CatController foundCat = FindFirstObjectByType<CatController>();

            if (foundDog != null && foundCat == null)
                dogAI = foundDog;
            else if (foundCat != null && foundDog == null)
                catAI = foundCat;
        }

        if (foodVisual != null)
        {
            baseScale = foodVisual.localScale;
        }

        UpdateFoodVisual();
        UpdateBowlMessage();
    }


    public void AddFood(float amount)
    {
        if (IsFull) return;

        currentFill = Mathf.Clamp01(currentFill + amount);

        UpdateFoodVisual();
        UpdateBowlMessage();


        if (dogAI != null)
        {
            // Dog approaches and waits while the bowl is being filled.
            dogAI.NotifyFoodPouring(transform, this);

            // Dog starts eating only when the bowl is 100% full.
            if (IsFull)
            {
                dogAI.NotifyFoodFull();
            }
        }


        int maxAllowed = maxCatsPerBowl > 0 ? maxCatsPerBowl : int.MaxValue;
        int notifiedCount = 0;


        if (catAIs != null && catAIs.Length > 0)
        {
            foreach (CatController c in catAIs)
            {
                if (c == null || !c.isActiveAndEnabled) continue;
                if (!c.CanRespondToBowl(this)) continue;
                if (notifiedCount >= maxAllowed && !c.IsUsingBowl(this)) continue;

                NotifySingleCat(c);

                if (c.IsUsingBowl(this))
                    notifiedCount++;
            }
        }
        else if (notifyAllCats)
        {
            foreach (CatController c in FindObjectsByType<CatController>(FindObjectsSortMode.None))
            {
                if (c == null || !c.isActiveAndEnabled) continue;
                if (!c.CanRespondToBowl(this)) continue;
                if (notifiedCount >= maxAllowed && !c.IsUsingBowl(this)) continue;

                NotifySingleCat(c);

                if (c.IsUsingBowl(this))
                    notifiedCount++;
            }
        }
        else if (catAI != null)
        {
            NotifySingleCat(catAI);
        }
    }


    private void NotifySingleCat(CatController targetCat)
    {
        if (isWaterBowl)
        {
            targetCat.NotifyWaterPouring(transform, this);

            if (IsFull)
            {
                targetCat.NotifyWaterFull();
            }
        }
        else
        {
            // Cat approaches and waits while the bowl is being filled.
            targetCat.NotifyFoodPouring(transform, this);

            // Cat starts eating only when the bowl is 100% full.
            if (IsFull)
            {
                targetCat.NotifyFoodFull();
            }
        }
    }


    public void SetFillLevel(float normalizedFill)
    {
        currentFill = Mathf.Clamp01(normalizedFill);

        UpdateFoodVisual();
        UpdateBowlMessage();
    }


    private void UpdateFoodVisual()
    {
        if (foodVisual == null) return;

        if (baseScale == Vector3.zero)
            baseScale = foodVisual.localScale;

        foodVisual.gameObject.SetActive(currentFill > 0.01f);

        float targetY = Mathf.Lerp(emptyScaleY, fullScaleY, currentFill);

        foodVisual.localScale = new Vector3(
            baseScale.x,
            targetY,
            baseScale.z
        );
    }


    private void UpdateBowlMessage()
    {
        if (notFullMessage == null) return;

        // Show message only when the bowl contains some food
        // but has not reached 100% capacity.
        bool shouldShow = currentFill > 0.01f && !IsFull;

        notFullMessage.SetActive(shouldShow);
    }
}
