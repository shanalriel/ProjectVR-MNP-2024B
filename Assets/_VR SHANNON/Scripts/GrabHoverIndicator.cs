
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GrabHoverIndicator : MonoBehaviour
{
    [Header("Hover Indicator")]
    [SerializeField] private GameObject hoverHint;

    [Header("Player Camera")]
    [SerializeField] private Transform playerCamera;

    [Header("Canvas Position")]
    [SerializeField] private float heightOffset = 0.3f;
    [SerializeField] private float forwardOffset = 0.0f;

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
            Debug.LogWarning(
                "GrabHoverIndicator needs an XR Interactable on the same GameObject.",
                this
            );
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

    private void LateUpdate()
    {
        if (hoverHint == null || playerCamera == null)
            return;

        if (!hoverHint.activeSelf)
            return;

        // Position the canvas above the object.
        Vector3 targetPosition = transform.position
            + Vector3.up * heightOffset
            + playerCamera.forward * forwardOffset;

        hoverHint.transform.position = targetPosition;

        // Make the canvas face the player's camera.
        Vector3 directionToCamera =
            playerCamera.position - hoverHint.transform.position;

        if (directionToCamera.sqrMagnitude > 0.001f)
        {
            hoverHint.transform.rotation =
                Quaternion.LookRotation(-directionToCamera, Vector3.up);
        }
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
