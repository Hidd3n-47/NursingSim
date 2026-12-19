using System.Collections;
using UnityEngine;

public class DoorInteractable : IInteractable
{
    [SerializeField] private float _yRotation         = 90.0f;
    [SerializeField] private float _animationDuration = 1.0f;

    private float _rotationAmount = 0.0f;

    public override void StartInteraction(PlayerInfo playerInfo)
    {
        StartCoroutine(AnimateOpen());
    }

    public override void UpdateInteraction()
    {
    }

    public override void EndInteraction()
    {
    }

    private IEnumerator AnimateOpen()
    {
        while (Mathf.Abs(_rotationAmount) < Mathf.Abs(_yRotation))
        {
            float delta = _yRotation / _animationDuration * Time.deltaTime;

            transform.Rotate(new Vector3(0, delta, 0));

            _rotationAmount += delta;

            yield return null;
        }

        Destroy(this);
    }
}
