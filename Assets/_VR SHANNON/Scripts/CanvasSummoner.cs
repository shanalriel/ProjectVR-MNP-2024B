
using UnityEngine;
using UnityEngine.InputSystem;

public class CanvasSummoner : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;
    public Transform menuCanvas;
    public InputActionReference leftMenuButton;

    [Header("Canvas Position")]
    public float distanceFromPlayer = 1.5f;
    public float heightOffset = -0.1f;

    private void OnEnable()
    {
        if (leftMenuButton != null)
            leftMenuButton.action.performed += OnMenuPressed;
    }

    private void OnDisable()
    {
        if (leftMenuButton != null)
            leftMenuButton.action.performed -= OnMenuPressed;
    }

    private void OnMenuPressed(InputAction.CallbackContext context)
    {
        if (playerCamera == null || menuCanvas == null)
            return;

        Vector3 spawnPosition =
            playerCamera.position +
            playerCamera.forward * distanceFromPlayer +
            playerCamera.up * heightOffset;

        menuCanvas.position = spawnPosition;

        Vector3 directionToPlayer =
            playerCamera.position - menuCanvas.position;

        menuCanvas.rotation = Quaternion.LookRotation(
            directionToPlayer,
            Vector3.up
        );

        menuCanvas.gameObject.SetActive(true);
    }
}
