using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Incrementals")]
public class Incremental : ScriptableObject
{
    public Sprite activeUISprite;
    public Sprite deactiveUISprite;
    public int level { get; set; } = 1;
    public string displayName;
    public IncrementalType type;
    public int maxLevel = 10;
    public int baseUpgradePrice { get; set; } = 100;

    public virtual int CalculateUpgradePrice(int level)
    {
        return level > 1 ? baseUpgradePrice * (level - 1) : 0;
    }

    public void Initialize(int level)
    {
        this.level = level;
    }

    public void Upgrade()
    {
        level++;
        OnUpgrade();
        // ***MARK***
        //GameManager.Instance.inGameEventChannel.RaiseIncrementalUpgradeEvent(this);
    }

    protected virtual void OnUpgrade()
    {
        switch (type)
        {
            case IncrementalType.HoleCount:
                HoleManager.Instance.AddHole();
                break;
            case IncrementalType.HoleSize:
                HoleManager.Instance.ScaleByValue();
                break;
            case IncrementalType.StickLength:
                HoleManager.Instance.ChangeRadius(HoleManager.Instance.radius + 2f);
                break;
        }
    }
}

public enum IncrementalType
{
    HoleSize,
    HoleCount,
    StickLength,
}
