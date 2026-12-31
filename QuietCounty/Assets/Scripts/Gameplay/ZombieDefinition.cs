using UnityEngine;

[CreateAssetMenu(menuName = "Quiet County/Zombie")]
public class ZombieDefinition : ScriptableObject
{
    public string id;
    public GameObject prefab;
    [Min(0)] public float walkSpeed = 0.7f;
    [Min(0)] public float sightRange = 15f;
    [Min(0)] public float hearingRange = 25f;
    [Min(1)] public float health = 100f;
}
