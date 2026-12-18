
using UnityEngine;

public class VRFoodBowl : MonoBehaviour
{
    [Header("Referensi AI Hewan")]
    public DogController dogAI;
    public CatController catAI;
    public CatController[] catAIs;

    [Tooltip("Batas maksimal kucing yang boleh menghampiri bowl ini sekaligus")]
    public int maxCatsPerBowl = 2;

    public bool notifyAllCats = false;
    public bool isWaterBowl = false;

    [Header("Posisi Berdiri & Arah Hadap")]
    public Transform eatStandPoint;
    public Transform eatLookPoint;

    [Header("Visual Makanan di Dalam Bowl")]
    public Transform foodVisual;
    public float emptyScaleY = 0.01f;
    public float fullScaleY = 0.6f;

    [Header("Batas Minimum Makanan/Minuman")]
    [Range(0f, 1f)]
    [Tooltip("Hewan boleh mulai makan/minum ketika isi bowl mencapai batas ini.")]
    public float minimumFillToEat = 0.25f;

    [Header("Bowl Status Message")]
    public GameObject notFullMessage;

        private void UpdateBowlMessage()
    {
        if (notFullMessage != null)
        {
            bool shouldShow = currentFill > 0.01f && !IsFull;
            notFullMessage.SetActive(shouldShow);
        }
    }

    [Range(0f, 1f)]
    public float currentFill = 0f;

    public bool IsFull => currentFill >= 1f;

    public bool HasEnoughFood => currentFill >= minimumFillToEat;

    private Vector3 baseScale;

    public Vector3 GetApproachPosition()
    {
        return eatStandPoint != null ? eatStandPoint.position : transform.position;
    }

    public Vector3 GetLookPosition()
    {
        return eatLookPoint != null ? eatLookPoint.position : transform.position;
    }

    void Awake()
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
            baseScale = foodVisual.localScale;

        UpdateFoodVisual();
        UpdateBowlMessage();
    }


    public void AddFood(float amount)
    {
        if (IsFull) return;

        bool wasEnoughBefore = HasEnoughFood;

        currentFill = Mathf.Clamp01(currentFill + amount);
        UpdateFoodVisual();
        UpdateBowlMessage();

        bool justReachedEnough = !wasEnoughBefore && HasEnoughFood;

        if (dogAI != null)
        {
            dogAI.NotifyFoodPouring(transform, this);

            if (justReachedEnough)
                dogAI.NotifyFoodFull();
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

                NotifySingleCat(c, justReachedEnough);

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

                NotifySingleCat(c, justReachedEnough);

                if (c.IsUsingBowl(this))
                    notifiedCount++;
            }
        }
        else if (catAI != null)
        {
            NotifySingleCat(catAI, justReachedEnough);
        }

    }

    private void NotifySingleCat(CatController targetCat, bool justReachedEnough)
    {
        if (isWaterBowl)
        {
            targetCat.NotifyWaterPouring(transform, this);

            if (justReachedEnough)
                targetCat.NotifyWaterFull();
        }
        else
        {
            targetCat.NotifyFoodPouring(transform, this);

            if (justReachedEnough)
                targetCat.NotifyFoodFull();
        }
    }

    public void ResetBowl()
    {
        currentFill = 0f;
        UpdateFoodVisual();
        UpdateBowlMessage();

        Debug.Log($"{gameObject.name} has been reset to empty.");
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
}
