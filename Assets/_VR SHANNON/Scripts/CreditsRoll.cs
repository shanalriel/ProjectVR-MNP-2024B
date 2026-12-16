
using UnityEngine;

public class CreditsRoll : MonoBehaviour
{
    public RectTransform creditsContent;
    public float scrollSpeed = 40f;

    private void OnEnable()
    {
        if (creditsContent != null)
        {
            creditsContent.anchoredPosition =
                new Vector2(creditsContent.anchoredPosition.x, 0f);
        }
    }

    void Update()
    {
        if (creditsContent != null)
        {
            creditsContent.anchoredPosition +=
                Vector2.up * scrollSpeed * Time.deltaTime;
        }
    }
}
