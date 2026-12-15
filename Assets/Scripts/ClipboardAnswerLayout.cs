using UnityEngine;

public class ClipboardAnswerLayout : MonoBehaviour
{
    [SerializeField] private float startingHeight = 160f;
    [SerializeField] private float spacing = 20f;

    private void Awake()
    {
        ClipboardAnswer[] answers = GetComponentsInChildren<ClipboardAnswer>();

        float currentHeight = startingHeight;

        foreach (ClipboardAnswer answer in answers)
        {
            RectTransform rectTransform = answer.GetComponent<RectTransform>();

            if (rectTransform == null)
                continue;

            Vector2 position = rectTransform.anchoredPosition;
            position.y = currentHeight;
            rectTransform.anchoredPosition = position;

            currentHeight -= rectTransform.rect.height + spacing;
        }
    }
}
