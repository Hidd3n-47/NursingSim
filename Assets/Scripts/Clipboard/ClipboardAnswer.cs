using TMPro;
using UnityEngine;

public class ClipboardAnswer : MonoBehaviour
{
    [SerializeField] private string _question;

    [SerializeField] private TextMeshProUGUI _questionText;

    public bool EnteredAnswer => transform.GetChild(1)
                                          .GetChild(0)
                                          .GetComponent<TextMeshProUGUI>()
                                          .text == "Yes";

    private void Awake()
    {
        _questionText.text = _question;
    }
}
