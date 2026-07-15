using System;
using UnityEngine;

public enum ResourceType
{
    Gold,
    Wood,
    Stone
}

public class ResourceManager : MonoBehaviour
{
    public int startingGold = 100;
    public int startingWood;
    public int startingStone;

    [SerializeField] private int currentGold;
    [SerializeField] private int currentWood;
    [SerializeField] private int currentStone;

    public event Action OnResourcesChanged;

    public int CurrentGold
    {
        get { return currentGold; }
    }

    public int CurrentWood
    {
        get { return currentWood; }
    }

    public int CurrentStone
    {
        get { return currentStone; }
    }

    private void Awake()
    {
        ResetResources();
    }

    public void AddGold(int amount)
    {
        AddResource(ResourceType.Gold, amount);
    }

    public void AddWood(int amount)
    {
        AddResource(ResourceType.Wood, amount);
    }

    public void AddStone(int amount)
    {
        AddResource(ResourceType.Stone, amount);
    }

    public void AddResource(ResourceType type, int amount)
    {
        if (amount == 0)
        {
            return;
        }

        switch (type)
        {
            case ResourceType.Gold:
                currentGold = Mathf.Max(0, currentGold + amount);
                break;
            case ResourceType.Wood:
                currentWood = Mathf.Max(0, currentWood + amount);
                break;
            case ResourceType.Stone:
                currentStone = Mathf.Max(0, currentStone + amount);
                break;
        }

        NotifyResourcesChanged();
    }

    public bool CanAfford(ResourceCost cost)
    {
        if (cost == null)
        {
            return true;
        }

        return currentGold >= Mathf.Max(0, cost.gold)
            && currentWood >= Mathf.Max(0, cost.wood)
            && currentStone >= Mathf.Max(0, cost.stone);
    }

    public bool Spend(ResourceCost cost)
    {
        if (cost == null)
        {
            return true;
        }

        if (!CanAfford(cost))
        {
            return false;
        }

        currentGold -= Mathf.Max(0, cost.gold);
        currentWood -= Mathf.Max(0, cost.wood);
        currentStone -= Mathf.Max(0, cost.stone);
        NotifyResourcesChanged();
        return true;
    }

    public void ResetResources()
    {
        currentGold = Mathf.Max(0, startingGold);
        currentWood = Mathf.Max(0, startingWood);
        currentStone = Mathf.Max(0, startingStone);
        NotifyResourcesChanged();
    }

    private void NotifyResourcesChanged()
    {
        if (OnResourcesChanged != null)
        {
            OnResourcesChanged.Invoke();
        }
    }
}
