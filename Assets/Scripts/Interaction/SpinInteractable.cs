using System.Collections;

using UnityEngine;
using UnityEngine.InputSystem;

public class SpinInteractable : IInteractable
{
    [Header("Settings")]
    [SerializeField] private float _moveSpeed     = 10f;
    [SerializeField] private float _rotationSpeed = 0.5f;

    private PlayerInfo _playerInfo;

    private Transform  _originalParent;
    private Vector3    _originalPos;
    private Quaternion _originalRot;

    private bool _animating = false;

    public override void StartInteraction(PlayerInfo playerInfo)
    {
        _playerInfo = playerInfo;

        _originalPos    = _playerInfo.InpsectedItem.transform.position;
        _originalRot    = _playerInfo.InpsectedItem.transform.rotation;
        _originalParent = _playerInfo.InpsectedItem.transform.parent;

        _playerInfo.InpsectedItem.transform.SetParent(_playerInfo.InspectionPoint);

        StopAllCoroutines();
        StartCoroutine(AnimatePickup());
    }

    public override void UpdateInteraction()
    {
        // todo clicking and holding should be used for dragging the object.
        // todo need a way to stop the state if we can click and rotate.
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            DropItem();
        }

        if (_animating) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float rotX = mouseDelta.x * _rotationSpeed;
        float rotY = mouseDelta.y * _rotationSpeed;

        _playerInfo.InpsectedItem.transform.Rotate(_playerInfo.PlayerCamera.transform.up, -rotX, Space.World);
        _playerInfo.InpsectedItem.transform.Rotate(_playerInfo.PlayerCamera.transform.right, rotY, Space.World);
    }

    public override void EndInteraction()
    {
    }

    private void DropItem()
    {
        _playerInfo.InpsectedItem.transform.SetParent(_originalParent);

        StopAllCoroutines();
        StartCoroutine(AnimateRelease());
    }

    private void FinishPutDown()
    {
        _playerInfo.InpsectedItem.transform.position = _originalPos;
        _playerInfo.InpsectedItem.transform.rotation = _originalRot;

        _playerInfo.InpsectedItem = null;
    }

    private IEnumerator AnimatePickup()
    {
        _animating = true;

        Transform obj = _playerInfo.InpsectedItem.transform;
        Vector3 startPosition = obj.position;
        float timer = 0.0f;

        while ((obj.position - _playerInfo.InspectionPoint.position).magnitude > 0.01f)
        {
            obj.position = Vector3.Lerp(startPosition, _playerInfo.InspectionPoint.position, timer);

            timer += Time.deltaTime * _moveSpeed;
            yield return null;
        }

        obj.position = _playerInfo.InspectionPoint.position;

        _animating = false;
    }

    private IEnumerator AnimateRelease()
    {
        _animating = true;

        Transform obj = _playerInfo.InpsectedItem.transform;
        Vector3 startPosition = obj.position;
        float timer = 0.0f;

        while (Vector3.Distance(obj.transform.position, _originalPos) < 0.01f && Quaternion.Angle(obj.transform.rotation, _originalRot) < 1.0f)
        {
            obj.transform.SetPositionAndRotation(Vector3.Lerp(startPosition, _originalPos, timer), Quaternion.Slerp(obj.transform.rotation, _originalRot, timer));
            timer += Time.deltaTime * _moveSpeed;

            yield return null;
        }

        FinishPutDown();

        // Note we don't reset _animating as we don't want the player to rotate whilst it is placed down.
    }

}
