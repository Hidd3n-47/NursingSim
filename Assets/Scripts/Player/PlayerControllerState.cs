using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

#if UNITY_EDITOR
using UnityEditor;
#endif

internal class PlayerControllerState : IState
{
    [Header("Camera Movement")]
    [SerializeField] private Camera _playerCamera;
    [SerializeField] private float  _lookSensitivity = 1.0f;
    [SerializeField] private float  _maxLookAngle    = 85f;

    [Header("Movement")]
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private float        _maxClickDistance = 100f;
    [SerializeField] private LayerMask    _walkableLayer    = ~0;
    [SerializeField] private LayerMask    _obstacleLayer;
    [SerializeField] private Transform    _walkPromptUI;
    [SerializeField] private Transform    _horizontalRotationObject;

    [Header("Click Effect")]
    [SerializeField] private Transform _clickEffectPrefab;
    [SerializeField] private float     _surfaceOffset  = 0.05f;
    [SerializeField] private float     _effectLifetime = 2f;

    [Header("Interaction")]
    [SerializeField] private float _distanceToInteract = 1.0f;

    private PlayerInfo _playerInfo;

    private float _verticalRotation = 0f;

    Transform _hitObject;

    private void Start()
    {
        _playerInfo = GetComponentInParent<PlayerInfo>();
    }

    public override void OnStateEnter()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public override void StateUpdate()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _playerInfo.ViewingClipboard = true;
        }

        HandleClickToMove();
        HandleCameraLook();

#if UNITY_EDITOR
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            EditorApplication.isPlaying = false;
        }
#endif
    }

    public override void OnStateExit()
    {
        if(_hitObject)
        {
            foreach (var item in _hitObject.GetComponentsInChildren<Outline>())
            {
                item.enabled = false;
            }
            _hitObject = null;
        }
    }

    private void HandleClickToMove()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray     ray      = _playerCamera.ScreenPointToRay(mousePos);

        LayerMask combinedMask = _walkableLayer | _obstacleLayer;

        bool canWalkHere = false;

        bool hovering = false;

        if (Physics.Raycast(ray, out RaycastHit hit, _maxClickDistance, combinedMask))
        {
            //todo distance.
            //todo not moving.
            //todo maybe nicer??
            if (((1 << hit.collider.gameObject.layer) & _obstacleLayer) != 0 && Vector3.Distance(hit.transform.position, transform.position) < _distanceToInteract)
            {
                hovering = true;

                if (_hitObject && _hitObject != hit.transform)
                {
                    foreach (var item in _hitObject.GetComponentsInChildren<Outline>())
                    {
                        item.enabled = false;
                    }
                }

                _hitObject = hit.transform;

                foreach (var item in _hitObject.GetComponentsInChildren<Outline>())
                {
                    item.enabled = true;
                }

                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    _playerInfo.InpsectedItem = hit.transform;
                    return;
                }
            }

            if (!hovering && _hitObject)
            {
                foreach (var item in _hitObject.GetComponentsInChildren<Outline>())
                {
                    item.enabled = false;
                }
            }

            //todo both if's can be made nicer.
            if (((1 << hit.collider.gameObject.layer) & _walkableLayer) != 0)
            {
                canWalkHere = true;

                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    _agent.SetDestination(hit.point);

                    SpawnClickEffect(hit.point);
                }
            }

        }

        //todo I think we can remove this or change this to when we hover.
        // Show or hide the UI prompt based on the hover result
        if (_walkPromptUI && _walkPromptUI.gameObject.activeSelf != canWalkHere)
        {
            _walkPromptUI.gameObject.SetActive(canWalkHere);
        }
    }

    private void SpawnClickEffect(Vector3 position)
    {
        Vector3    spawnPosition = position + (Vector3.up * _surfaceOffset);
        Quaternion spawnRotation = Quaternion.LookRotation(Vector3.up);

        Transform  spawnedEffect = Instantiate(_clickEffectPrefab, spawnPosition, spawnRotation);

        Destroy(spawnedEffect.gameObject, _effectLifetime);
    }

    private void HandleCameraLook()
    {
        Vector2 mouseDelta      = Mouse.current.delta.ReadValue();

        float   horizontalAngle = mouseDelta.x / Screen.width * 180f * _lookSensitivity;
        float   verticalAngle   = mouseDelta.y / Screen.height * 180f * _lookSensitivity;

        _verticalRotation      -= verticalAngle;
        _verticalRotation       = Mathf.Clamp(_verticalRotation, -1.0f * _maxLookAngle, _maxLookAngle);

        _horizontalRotationObject.Rotate(Vector3.up * horizontalAngle, Space.World);
        _playerCamera.transform.localRotation = Quaternion.Euler(_verticalRotation, 0.0f, 0.0f);
    }
}
