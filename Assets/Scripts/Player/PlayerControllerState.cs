using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

internal class PlayerControllerState : IState
{
    [Header("Camera Look Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float mouseSensitivity = 0.2f;
    [SerializeField] private float maxLookAngle = 85f;

    [Header("Movement Settings")]
    [SerializeField] private LayerMask walkableLayer = ~0;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private GameObject walkPromptUI;
    [SerializeField] private float maxClickDistance = 100f;
    [SerializeField] private Transform rotationObject;

    [Header("Click Effect Settings")]
    [SerializeField] private GameObject clickEffectPrefab;
    [SerializeField] private float surfaceOffset = 0.05f;
    [SerializeField] private float effectLifetime = 2f;

    [SerializeField] private NavMeshAgent agent;
    private float verticalRotation = 0f;

    public override void StateUpdate()
    {
        if (Mouse.current == null) return;

        HandleClickToMove();
        HandleCameraLook();
    }

    private void HandleClickToMove()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = playerCamera.ScreenPointToRay(mousePos);
        LayerMask combinedMask = walkableLayer | obstacleLayer;

        bool canWalkHere = false;

        // Continuously cast a ray every frame to check what's under the cursor
        if (Physics.Raycast(ray, out RaycastHit hit, maxClickDistance, combinedMask))
        {
            // Check if the first hit object is on the walkable layer
            if (((1 << hit.collider.gameObject.layer) & walkableLayer) != 0)
            {
                canWalkHere = true;

                // Only move the agent when the left mouse button is clicked
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    agent.SetDestination(hit.point);
                    SpawnClickEffect(hit.point, hit.normal);
                }
            }
         

        }

        // Show or hide the UI prompt based on the hover result
        if (walkPromptUI != null && walkPromptUI.activeSelf != canWalkHere)
        {
            walkPromptUI.SetActive(canWalkHere);
        }
    }

    private void SpawnClickEffect(Vector3 position, Vector3 surfaceNormal)
    {
        if (clickEffectPrefab == null) return;

        Vector3 spawnPosition = position + (surfaceNormal * surfaceOffset);

        Quaternion spawnRotation = Quaternion.LookRotation(Vector3.up);

        GameObject spawnedEffect = Instantiate(clickEffectPrefab, spawnPosition, spawnRotation);

        Destroy(spawnedEffect, effectLifetime);
    }

    private void HandleCameraLook()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * mouseSensitivity;
        float mouseY = mouseDelta.y * mouseSensitivity;

        rotationObject.transform.Rotate(Vector3.up * mouseX);

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);
        playerCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        // if (Mouse.current.rightButton.isPressed)
        {
            // Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            //float mouseX = mouseDelta.x * mouseSensitivity;
            // float mouseY = mouseDelta.y * mouseSensitivity;

            // transform.Rotate(Vector3.up * mouseX);

            // verticalRotation -= mouseY;
            //verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);
            // playerCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }
    }
}
