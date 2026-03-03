using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerRing : Relic
{
    // 15%攻击力加成（Multi类型加成，最终计算为1+0.15）
    private const float AttackMulti = 0.15f;

    public override string description => $"持有者的攻击力增加{AttackMulti * 100}%";

    public PowerRing() : base(price: 6, Rarity.Green)
    {
        relicName = "力量戒指";
        relicTypeNmae = Relics.PowerRing;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 攻击力加成使用Multi类型（乘区），与基础攻击力相乘
        owner.attack.AddAdditive(this, AdditiveType.Multi, AttackMulti);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.attack.RemoveAdditive(this);
    }
}