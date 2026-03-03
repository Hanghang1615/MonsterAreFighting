using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeAmulet : Relic
{
    // 30%最大生命值加成（Multi类型，最终计算为1+0.3）
    private const float MaxHealthMulti = 0.3f;

    public override string description => $"持有者的最大生命值增加{MaxHealthMulti * 100}%";

    public LifeAmulet() : base(price: 7, Rarity.Green)
    {
        relicName = "生命护符";
        relicTypeNmae = Relics.LifeAmulet;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 最大生命值加成使用Multi类型（乘区），直接作用于maxHealth属性
        owner.maxHealth.AddAdditive(this, AdditiveType.Multi, MaxHealthMulti);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.maxHealth.RemoveAdditive(this);
    }
}