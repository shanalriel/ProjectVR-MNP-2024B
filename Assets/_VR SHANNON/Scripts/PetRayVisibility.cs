
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;

public class PetRayVisibility : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NearFarInteractor nearFarInteractor;
    [SerializeField] private GameObject lineVisual;

    [Header("Interaction Layer")]
    [SerializeField] private string petInteractionLayer = "PetObjects";

    private int petLayerMask;

    private void Awake()
    {
        petLayerMask = InteractionLayerMask.GetMask(petInteractionLayer);

        if (petLayerMask == 0)
        {
            Debug.LogError("PetObjects interaction layer was not found. Check its name in Project Settings.");
        }
    }

    private void Update()
    {
        if (nearFarInteractor == null || lineVisual == null)
            return;

        bool shouldShowRay = false;

        foreach (var interactable in nearFarInteractor.interactablesHovered)
        {
            if (interactable == null)
                continue;

            int objectMask = interactable.interactionLayers;

            if ((objectMask & petLayerMask) != 0)
            {
                shouldShowRay = true;
                break;
            }
        }

        lineVisual.SetActive(shouldShowRay);
    }
}
