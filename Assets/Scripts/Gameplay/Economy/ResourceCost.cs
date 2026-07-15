using System;
using System.Collections.Generic;

[Serializable]
public class ResourceCost
{
    public int gold;
    public int wood;
    public int stone;

    public bool IsFree()
    {
        return gold <= 0 && wood <= 0 && stone <= 0;
    }

    public bool CanAfford(ResourceManager manager)
    {
        return manager != null && manager.CanAfford(this);
    }

    public string ToReadableString()
    {
        if (IsFree())
        {
            return "Free";
        }

        List<string> parts = new List<string>();

        if (gold > 0)
        {
            parts.Add(gold + " Gold");
        }

        if (wood > 0)
        {
            parts.Add(wood + " Wood");
        }

        if (stone > 0)
        {
            parts.Add(stone + " Stone");
        }

        return string.Join(", ", parts);
    }
}
