using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Quiet County/Building")]
public class BuildingDefinition : ScriptableObject
{
    [Serializable]
    public class Room
    {
        public string name;
        public Bounds localBounds;
        public ItemDefinition[] possibleLoot;
    }

    public string id;
    public GameObject prefab; // finished exterior and interior
    public Room[] rooms;
}
