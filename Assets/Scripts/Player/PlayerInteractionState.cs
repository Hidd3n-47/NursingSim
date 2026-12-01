using UnityEngine;
using UnityEngine.InputSystem;

internal class PlayerInteractionState : IState
{
    //todo refactor these references when we fix up the functions.
    private enum InspectState { Idle, Inspecting, Returning }

    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform inspectPoint;
    [SerializeField] private Canvas canvas;

    [Header("Settings")]
    [SerializeField] private float reachDistance = 3f;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float rotationSpeed = 0.5f;

    private InspectState currentState = InspectState.Idle;
    private Rigidbody propRb;
    private Vector3 originalPos;
    private Quaternion originalRot;
    private Transform originalParent;

    private PlayerInfo _playerInfo;

    private void Start()
    {
        _playerInfo = GetComponentInParent<PlayerInfo>();
    }

    public override void OnStateEnter()
    {
        TryPickUp();
    }

    // todo refactor start. ====================================

    public override void StateUpdate()
    {
        // Smoothly move prop to the inspection point
        _playerInfo.InpsectedItem.transform.position = Vector3.Lerp(
                _playerInfo.InpsectedItem.transform.position,
                inspectPoint.position,
                Time.deltaTime * moveSpeed
            );

        // Rotate prop freely with mouse movement
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float rotX = mouseDelta.x * rotationSpeed;
        float rotY = mouseDelta.y * rotationSpeed;

        _playerInfo.InpsectedItem.transform.Rotate(playerCamera.transform.up, -rotX, Space.World);
        _playerInfo.InpsectedItem.transform.Rotate(playerCamera.transform.right, rotY, Space.World);

        // todo clicking and holding should be used for dragging the object.
        // todo need a way to stop the state if we can click and rotate.
        // todo need to animate this.
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartPutDown();
            FinishPutDown();
        }
        //else if (currentState == InspectState.Returning)
        //{
        //    // Smoothly move and rotate prop back to its original transform
        //    currentProp.transform.position = Vector3.Lerp(
        //        currentProp.transform.position,
        //        originalPos,
        //        Time.deltaTime * moveSpeed
        //    );

        //    currentProp.transform.rotation = Quaternion.Slerp(
        //        currentProp.transform.rotation,
        //        originalRot,
        //        Time.deltaTime * moveSpeed
        //    );

        //    // Snap and finish once it is close enough to its original spot
        //    if (Vector3.Distance(currentProp.transform.position, originalPos) < 0.01f &&
        //        Quaternion.Angle(currentProp.transform.rotation, originalRot) < 1f)
        //    {
        //        FinishPutDown();
        //    }
        //}
    }

    private void TryPickUp()
    {
        propRb = _playerInfo.InpsectedItem.GetComponent<Rigidbody>();

        originalPos = _playerInfo.InpsectedItem.transform.position;
        originalRot = _playerInfo.InpsectedItem.transform.rotation;
        originalParent = _playerInfo.InpsectedItem.transform.parent;

        if (propRb != null)
        {
            propRb.isKinematic = true;
            propRb.detectCollisions = false;
        }

        _playerInfo.InpsectedItem.transform.SetParent(inspectPoint);
    }

    private void StartPutDown()
    {
        // Unparent immediately so moving the camera won't drag the returning prop
        _playerInfo.InpsectedItem.transform.SetParent(originalParent);
        currentState = InspectState.Returning;

        canvas.gameObject.SetActive(true);
    }

    private void FinishPutDown()
    {
        // Snap exact final values and re-enable physics
        _playerInfo.InpsectedItem.transform.position = originalPos;
        _playerInfo.InpsectedItem.transform.rotation = originalRot;

        if (propRb != null)
        {
            propRb.isKinematic = false;
            propRb.detectCollisions = true;
        }

        _playerInfo.InpsectedItem = null;
        currentState = InspectState.Idle;
    }
    // todo refactor end. ====================================
}
