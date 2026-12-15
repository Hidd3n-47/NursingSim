using System.Collections;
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

    private PlayerInfo _playerInfo;

    public bool IsSolution { get; set; } = false;
    public bool ChangeState =>  !_playerInfo.ViewingClipboard && !IsSolution;

    public void SetInSolution()
    {
        IsSolution = true;
    }

    private void Start()
    {
        _playerInfo = GetComponentInParent<PlayerInfo>();
    }

    public override void OnStateEnter()
    {
        isViewing = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public override void OnStateExit()
    {
        isViewing = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public override void StateUpdate()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !IsSolution)
        {
            isViewing = false;
        }

        MoveItem();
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

        if (Vector3.Distance(heldItem.transform.position, holdPosition.position) < 0.01f && Quaternion.Angle(heldItem.transform.rotation, holdPosition.rotation) < 1.0f)
        {
            _playerInfo.ViewingClipboard = false;
        }
    }
}
