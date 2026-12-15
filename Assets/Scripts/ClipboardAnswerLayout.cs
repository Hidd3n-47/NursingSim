using UnityEngine;

public class ClipboardAnswerLayout : MonoBehaviour
{
    [SerializeField] private float startingHeight = 160f;
    [SerializeField] private float spacing = 20f;

    private void Awake()
    {
        float currentHeight = startingHeight;

        for (int i = 0; i < transform.childCount; ++i)
        {
            RectTransform t = transform.GetChild(i) as RectTransform;

            Vector2 position = t.anchoredPosition;
            position.y = currentHeight;
            t.anchoredPosition = position;

            currentHeight -= spacing;
        }
    }
}
