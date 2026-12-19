using System.Collections;
using System.Diagnostics.Metrics;
using UnityEngine;
using UnityEngine.InputSystem;

internal class PlayerInteractionState : IState
{
    private PlayerInfo  _playerInfo;

    private void Start()
    {
        _playerInfo = GetComponentInParent<PlayerInfo>();
    }

    public override void OnStateEnter()
    {
        _playerInfo.InpsectedItem.StartInteraction(_playerInfo);
    }

    public override void StateUpdate()
    {
        _playerInfo.InpsectedItem?.UpdateInteraction();
    }

    public override void OnStateExit()
    {
        _playerInfo.InpsectedItem?.EndInteraction();
    }
}
