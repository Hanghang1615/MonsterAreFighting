using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CriticalRing : Relic
{
    private const float CritRateBoost = 0.2f; // 20%暴击率提升（乘区后加法）
    private const float CritDamageBoost = 0.05f; // 5%暴击伤害提升（乘区后加法）

    public override string description =>
        $"增加持有者20%暴击率和5%暴击伤害";

    public CriticalRing() : base(price: 6, Rarity.Green)
    {
        relicName = "暴击指环";
        relicTypeNmae = Relics.CriticalRing;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 乘区后加法：使用 AdditiveType.PostAdd
        owner.critRate.AddAdditive(this, AdditiveType.PostAdd, CritRateBoost);
        owner.critDamage.AddAdditive(this, AdditiveType.PostAdd, CritDamageBoost);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.critRate.RemoveAdditive(this);
        owner.critDamage.RemoveAdditive(this);
    }
}