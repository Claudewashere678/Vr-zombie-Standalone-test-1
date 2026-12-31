using UnityEngine;

[CreateAssetMenu(menuName = "Quiet County/Vehicle")]
public class VehicleDefinition : ScriptableObject
{
    public string id;
    public GameObject prefab;
    [Min(1)] public int seats = 4;
    [Min(0)] public float fuelLitres = 50f;
    [Min(0)] public float trunkCapacityKg = 100f;
}
