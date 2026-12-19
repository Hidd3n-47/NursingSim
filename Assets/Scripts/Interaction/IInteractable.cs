using UnityEngine;

public abstract class IInteractable : MonoBehaviour
{
    public abstract void StartInteraction(PlayerInfo playerInfo);

    public abstract void UpdateInteraction();

    public abstract void EndInteraction();
}
