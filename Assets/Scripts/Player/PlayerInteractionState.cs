using System.Collections;
using System.Diagnostics.Metrics;
using UnityEngine;
using UnityEngine.InputSystem;

internal class PlayerInteractionState : IState
{
    //todo refactor these references when we fix up the functions.
    [Header("References")]
    [SerializeField] private Camera    _playerCamera;
    [SerializeField] private Transform _inspectPoint;

    [Header("Settings")]
    [SerializeField] private float reachDistance = 3f;
    [SerializeField] private float _moveSpeed     = 10f;
    [SerializeField] private float _rotationSpeed = 0.5f;

    private PlayerInfo  _playerInfo;

    private Transform  _originalParent;
    private Vector3    _originalPos;
    private Quaternion _originalRot;

    private bool       _animating = false;

    private void Start()
    {
        _playerInfo = GetComponentInParent<PlayerInfo>();
    }

    public override void OnStateEnter()
    {
        Rigidbody propRb = _playerInfo.InpsectedItem.GetComponent<Rigidbody>();

        _originalPos     = _playerInfo.InpsectedItem.transform.position;
        _originalRot     = _playerInfo.InpsectedItem.transform.rotation;
        _originalParent  = _playerInfo.InpsectedItem.transform.parent;

        if (propRb != null)
        {
            propRb.isKinematic      = true;
            propRb.detectCollisions = false;
        }

        _playerInfo.InpsectedItem.transform.SetParent(_inspectPoint);

        StopAllCoroutines();
        StartCoroutine(AnimatePickup());
    }

    public override void StateUpdate()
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

        _playerInfo.InpsectedItem.transform.Rotate(_playerCamera.transform.up   , -rotX, Space.World);
        _playerInfo.InpsectedItem.transform.Rotate(_playerCamera.transform.right,  rotY, Space.World);
    }

    private void DropItem()
    {
        _playerInfo.InpsectedItem.transform.SetParent(_originalParent);

        StopAllCoroutines();
        StartCoroutine(AnimateRelease());
    }

    private void FinishPutDown()
    {
        Rigidbody propRb = _playerInfo.InpsectedItem.GetComponent<Rigidbody>();

        _playerInfo.InpsectedItem.transform.position = _originalPos;
        _playerInfo.InpsectedItem.transform.rotation = _originalRot;

        if (propRb != null)
        {
            propRb.isKinematic      = false;
            propRb.detectCollisions = true;
        }

        _playerInfo.InpsectedItem = null;
    }

    private IEnumerator AnimatePickup()
    {
        _animating = true;

        Transform obj           = _playerInfo.InpsectedItem.transform;
        Vector3   startPosition = obj.position;
        float     timer         = 0.0f;

        while ((obj.position - _inspectPoint.position).magnitude > 0.01f)
        {
            obj.position = Vector3.Lerp(startPosition, _inspectPoint.position, timer);

            timer += Time.deltaTime * _moveSpeed;
            yield return null;
        }

        obj.position = _inspectPoint.position;

        _animating = false;
    }

    private IEnumerator AnimateRelease()
    {
        _animating = true;

        Transform obj           = _playerInfo.InpsectedItem.transform;
        Vector3   startPosition = obj.position;
        float     timer         = 0.0f;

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
