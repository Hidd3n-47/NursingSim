using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class SolutionChecker : MonoBehaviour
{
    [SerializeField] private Transform _clipboard;

    public void CheckSolution()
    {
        int correctCount = 0;

        bool sol1, sol2, sol3;
        GetSolution(out sol1, out sol2, out sol3);

        bool ans1, ans2, ans3;
        GetSubmitted(out ans1, out ans2, out ans3);

        correctCount += (sol1 == ans1 ? 1 : 0);
        correctCount += (sol2 == ans2 ? 1 : 0);
        correctCount += (sol3 == ans3 ? 1 : 0);

        Debug.Log($"Correct Answers: {correctCount} / 3");
    }

    private void GetSolution(out bool q1, out bool q2, out bool q3)
    {
        Item[] items = Resources.FindObjectsOfTypeAll(typeof(Item)) as Item[];

        q1 = true;
        q2 = true;
        q3 = true;

        foreach (Item item in items)
        {
            if (item.RelatedQuestionIndex == 0)
            {
                q1 &= item.ObjectType == ObjectType.Positive;
            }
            if (item.RelatedQuestionIndex == 1)
            {
                q2 &= item.ObjectType == ObjectType.Positive;
            }
            if (item.RelatedQuestionIndex == 2)
            {
                q3 &= item.ObjectType == ObjectType.Positive;
            }
        }

        Debug.Log($"Sln: {q1} | {q2} | {q3}");
    }

    private void GetSubmitted(out bool a1, out bool a2, out bool a3)
    {
        var parent = _clipboard.GetChild(0).GetChild(1);
        a1 = parent.GetChild(3).GetChild(0).GetComponent<TextMeshProUGUI>().text == "Yes";
        a2 = parent.GetChild(5).GetChild(0).GetComponent<TextMeshProUGUI>().text == "Yes";
        a3 = parent.GetChild(7).GetChild(0).GetComponent<TextMeshProUGUI>().text == "Yes";

        Debug.Log($"Submitted: {a1} | {a2} | {a3}");
    }
}
