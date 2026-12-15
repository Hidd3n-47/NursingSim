using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SolutionChecker : MonoBehaviour
{
    [SerializeField] private Transform _clipboard;
    [SerializeField] private Color _correctColor   = Color.limeGreen;
    [SerializeField] private Color _incorrectColor = Color.red;

    public void CheckSolution()
    {
        int correctCount = 0;

        bool[] slns = GetSolution();
        bool[] subd = GetSubmitted(slns);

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

    private bool[] GetSubmitted(bool[] correctSolution)
    {
        ClipboardAnswer[] submitted = _clipboard.GetComponentsInChildren<ClipboardAnswer>();


        for(int i = 0; i < submitted.Length; ++i)
        {
            ClipboardAnswer ans = submitted[i];

            var dropdown = ans.transform.GetChild(1);
            dropdown.GetComponent<Image>().color =
                ans.EnteredAnswer == correctSolution[i] ? _correctColor : _incorrectColor;

            var d = dropdown.GetComponent<TMP_Dropdown>();
            var option = new TMP_Dropdown.OptionData(ans.EnteredAnswer ? "Yes" : "No");
            d.options = new List<TMP_Dropdown.OptionData> { option };
        }

        submitted.First().transform.parent.GetComponentInChildren<Button>().gameObject.SetActive(false);

        return submitted.Select(t => t.EnteredAnswer).ToArray();
    }
}
