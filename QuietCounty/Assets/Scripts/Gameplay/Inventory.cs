using System;
using System.Collections.Generic;

// Weight-limited container: backpacks, cupboards, car trunks.
[Serializable]
public class Inventory
{
    [Serializable]
    public class Stack
    {
        public ItemDefinition item;
        public int count;
    }

    public float capacityKg;
    public List<Stack> stacks = new List<Stack>();

    public Inventory(float capacityKg) => this.capacityKg = capacityKg;

    public float WeightKg
    {
        get
        {
            float total = 0;
            foreach (var s in stacks) total += s.item.weightKg * s.count;
            return total;
        }
    }

    // All or nothing: returns false and changes nothing if the items would not fit.
    public bool TryAdd(ItemDefinition item, int count)
    {
        if (item == null || count <= 0 || WeightKg + item.weightKg * count > capacityKg + 0.0001f) return false;
        foreach (var s in stacks)
        {
            if (s.item != item) continue;
            int moved = Math.Max(0, Math.Min(count, item.maxStack - s.count));
            s.count += moved;
            count -= moved;
        }
        while (count > 0)
        {
            int moved = Math.Min(count, Math.Max(1, item.maxStack));
            stacks.Add(new Stack { item = item, count = moved });
            count -= moved;
        }
        return true;
    }

    public bool TryRemove(ItemDefinition item, int count)
    {
        int have = 0;
        foreach (var s in stacks) if (s.item == item) have += s.count;
        if (count <= 0 || have < count) return false;
        for (int i = stacks.Count - 1; i >= 0 && count > 0; i--)
        {
            if (stacks[i].item != item) continue;
            int moved = Math.Min(count, stacks[i].count);
            stacks[i].count -= moved;
            count -= moved;
            if (stacks[i].count == 0) stacks.RemoveAt(i);
        }
        return true;
    }
}
