using UnityEngine;

// Component used to store the information that is needed across states. Public as this is analogous to a data struct.
public class PlayerInfo : MonoBehaviour
{
    public Transform InpsectedItem    = null;
    public bool IsInspecting => InpsectedItem != null;

    public bool ViewingClipboard = false;
}
