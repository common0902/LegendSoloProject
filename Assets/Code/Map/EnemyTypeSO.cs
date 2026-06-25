using UnityEngine;

[CreateAssetMenu(fileName = "EnemyType", menuName = "SO/EnemyType")]
public class EnemyTypeSO : ScriptableObject
{
    [field: SerializeField] public string DisplayName { get; private set; } = "근접";
    [field: SerializeField] public GameObject Prefab { get; private set; }
}