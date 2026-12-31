using UnityEngine;

public enum ItemCategory { Food, Drink, Medical, Tool, Weapon, Clothing, Material, VehiclePart }

[CreateAssetMenu(menuName = "Quiet County/Item")]
public class ItemDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    public ItemCategory category;
    [Min(0)] public float weightKg = 0.1f;
    [Min(1)] public int maxStack = 1;
    public GameObject worldPrefab; // stays empty until a finished model exists
}
