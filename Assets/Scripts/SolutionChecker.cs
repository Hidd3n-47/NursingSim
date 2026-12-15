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
        Item[] items    = FindObjectsByType<Item>(FindObjectsInactive.Include);
        int    maxIndex = items.Max(t => t.RelatedQuestionIndex);
        bool[] slns     = new bool[maxIndex + 1];

        foreach (var group in items.GroupBy(t => t.RelatedQuestionIndex))
        {
            slns[group.Key] = group.All(item => item.ObjectType == ObjectType.Positive);
        }

        return slns;
    }

    private bool[] GetSubmitted()
    {
        ClipboardAnswer[] submitted = _clipboard.GetComponentsInChildren<ClipboardAnswer>();
        return submitted.Select(t => t.EnteredAnswer).ToArray();
    }
}
