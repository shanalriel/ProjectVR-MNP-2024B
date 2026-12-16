
using UnityEngine;

public class kittyEasterEgg : MonoBehaviour
{
    [Header("Kitty Animator")]
    public Animator kittyAnimator;

    private int kittyPhotoCount = 0;

    public void RegisterPhoto(string animalName)
    {
        Debug.Log("Nama hewan diterima: " + animalName);

        if (animalName != "Kitty")
            return;

        kittyPhotoCount++;

        Debug.Log("Kitty photo count: " + kittyPhotoCount);

        if (kittyPhotoCount >= 3)
        {
            kittyPhotoCount = 0;

            if (kittyAnimator != null)
            {
                kittyAnimator.Play("CAT_SHADOWBOX", 0, 0f);
                Debug.Log("EASTER EGG KITTY!");
            }
            else
            {
                Debug.LogWarning("Animator Kitty belum dihubungkan!");
            }
        }
    }
}
