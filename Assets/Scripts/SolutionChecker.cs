using System.Linq;
using TMPro;
using UnityEngine;

public class SolutionChecker : MonoBehaviour
{
    [SerializeField] private Transform _clipboard;

    public void CheckSolution()
    {
        int correctCount = 0;

        bool[] slns = GetSolution();
        bool[] subd = GetSubmitted();

        for (int i = 0; i < slns.Length; ++i)
        {
            if (slns[i] == subd[i])
            {
                ++correctCount;
            }
        }

        Debug.Log($"Correct Answers: {correctCount} / {slns.Length}");
    }

    private bool[] GetSolution()
    {
        Item[] items = Resources.FindObjectsOfTypeAll(typeof(Item)) as Item[];
        int count    = items.Select(t => t.RelatedQuestionIndex).Distinct().Count();
        bool[] slns  = new bool[count];

        for (int i = 0; i < slns.Length; ++i)
        {
            slns[i] = true;
        }

        for (int i = 0; i < items.Length; ++i)
        {
            slns[items[i].RelatedQuestionIndex] &= items[i].ObjectType == ObjectType.Positive;
        }

        return slns;
    }

    private bool[] GetSubmitted()
    {
        ClipboardAnswer[] submitted = _clipboard.GetComponentsInChildren<ClipboardAnswer>();
        return submitted.Select(t => t.EnteredAnswer).ToArray();
    }
}
