using System.Linq;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Object    _objectScriptableObject;
    [SerializeField] private Transform _spawnedPrefab;
    [SerializeField, Range(0.0f, 100.0f)] private float _spawnChance = 100.0f;
    [SerializeField] private Color     _debugSphereColor = Color.green;

    private Transform _spawnPointsParent;

    void Awake()
    {
        float percentage = Random.Range(0.0f, 100.0f);
        if (percentage > _spawnChance)
        {
            return;
        }

        Transform[] transforms = GetComponentsInChildren<Transform>().Where(t => t != transform).ToArray();
        int randSpawnIndex     = Random.Range(0, transforms.Length);
        int randomVariant      = Random.Range(0, _objectScriptableObject.variants.Length);

        var obj = Instantiate(_spawnedPrefab, transforms[randSpawnIndex]);
        Instantiate(_objectScriptableObject.variants[randomVariant].prefab, obj);

        var item = obj.GetComponent<Item>();
        item.ObjectType = _objectScriptableObject.variants[randomVariant].type;
        item.RelatedQuestionIndex = _objectScriptableObject.relatedQuestionIndex;
    }

    private void OnDrawGizmos()
    {
        Transform[] children = GetComponentsInChildren<Transform>().Where(t => t != transform).ToArray();
        Gizmos.color  = _debugSphereColor;

        foreach (Transform child in children)
        {
            Gizmos.DrawSphere(child.position, 0.05f);
        }
    }
}
