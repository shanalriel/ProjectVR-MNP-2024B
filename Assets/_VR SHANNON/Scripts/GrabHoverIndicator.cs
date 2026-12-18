
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GrabHoverIndicator : MonoBehaviour
{
    [Header("Hover Indicator")]
    [SerializeField] private GameObject hoverHint;

    private XRBaseInteractable interactable;
    private int hoverCount = 0;
    private bool isSelected = false;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();

        if (hoverHint != null)
            hoverHint.SetActive(false);
    }

    private void OnEnable()
    {
        if (interactable == null)
            interactable = GetComponent<XRBaseInteractable>();

        if (interactable == null)
        {
            Debug.LogWarning("GrabHoverIndicator needs an XR Interactable on the same GameObject.", this);
            return;
        }

        interactable.hoverEntered.AddListener(OnHoverEntered);
        interactable.hoverExited.AddListener(OnHoverExited);
        interactable.selectEntered.AddListener(OnSelectEntered);
        interactable.selectExited.AddListener(OnSelectExited);
    }

    private void OnDisable()
    {
        if (interactable != null)
        {
            interactable.hoverEntered.RemoveListener(OnHoverEntered);
            interactable.hoverExited.RemoveListener(OnHoverExited);
            interactable.selectEntered.RemoveListener(OnSelectEntered);
            interactable.selectExited.RemoveListener(OnSelectExited);
        }

        hoverCount = 0;
        isSelected = false;
        UpdateHint();
    }

    private void OnHoverEntered(HoverEnterEventArgs args)
    {
        hoverCount++;
        UpdateHint();
    }

    private void OnHoverExited(HoverExitEventArgs args)
    {
        hoverCount = Mathf.Max(0, hoverCount - 1);
        UpdateHint();
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        isSelected = true;
        UpdateHint();
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        isSelected = false;
        UpdateHint();
    }

    private void UpdateHint()
    {
        if (hoverHint != null)
            hoverHint.SetActive(hoverCount > 0 && !isSelected);
    }
}
