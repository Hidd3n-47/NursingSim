using System;
using System.Collections;
using UnityEngine;

public enum ObjectType
{
    Positive,
    Nothing,
    Negative
}

[Serializable]
public class ObjectVariant
{
    public Transform  prefab;
    public ObjectType type;
}

[CreateAssetMenu(fileName = "Object", menuName = "Scriptable Objects/Object")]
public class Object : ScriptableObject
{
    public int             relatedQuestionIndex;
    public bool            interactable;
    public ObjectVariant[] variants;
}
