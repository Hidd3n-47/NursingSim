using UnityEngine;
using UnityEngine.InputSystem;

internal class PlayerClipboardState : IState
{
    [Header("References")]
    [Tooltip("The item you are currently holding")]
    [SerializeField] private Transform heldItem;

    [Tooltip("Empty GameObject where the item normally sits (e.g. hand/hip)")]
    [SerializeField] private Transform holdPosition;

    [Tooltip("Empty GameObject in front of the camera for inspecting")]
    [SerializeField] private Transform viewPosition;

    [Header("Settings")]
    [Tooltip("How fast the item moves between positions")]
    [SerializeField] private float lerpSpeed = 10f;

    [Tooltip("True = Press Space to toggle | False = Hold Space to view")]
    [SerializeField] private bool toggleMode = true;

    [Tooltip("Rotation offset applied when in the view position")]
    [SerializeField] private Vector3 viewRotationOffset = new Vector3(-90f, 0f, 0f);

    private bool isViewing = false;


    public override void StateUpdate()
    {
        if (heldItem == null || holdPosition == null || viewPosition == null)
            return;

        HandleInput();
        MoveItem();
    }

    private void HandleInput()
    {
        if (Keyboard.current == null) return;

        if (toggleMode)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                isViewing = !isViewing;
            }
        }
        else
        {
            isViewing = Keyboard.current.spaceKey.isPressed;
        }
    }

    private void MoveItem()
    {
        Transform target = isViewing ? viewPosition : holdPosition;

        // Calculate target rotation: apply the -90 X offset only when viewing
        Quaternion targetRotation = isViewing
            ? viewPosition.rotation * Quaternion.Euler(viewRotationOffset)
            : holdPosition.rotation;

        // Smoothly interpolate position and rotation
        heldItem.position = Vector3.Lerp(heldItem.position, target.position, Time.deltaTime * lerpSpeed);
        heldItem.rotation = Quaternion.Slerp(heldItem.rotation, targetRotation, Time.deltaTime * lerpSpeed);
    }
}
