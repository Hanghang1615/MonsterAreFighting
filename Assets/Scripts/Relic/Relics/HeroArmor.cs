using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroArmor : Relic
{
    private const float ReliefMulti = 0.1f;   // 伤害减免加成10%
    private const int DefenseAdd = 20;        // 防御力加成20点

    public override string description => $"持有者增加{ReliefMulti * 100}%伤害减免和{DefenseAdd}点防御力";

    public HeroArmor() : base(price: 10, Rarity.Blue)
    {
        relicName = "英雄护甲";
        relicTypeNmae = Relics.HeroArmor;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 伤害减免为乘前加法加成，防御力为乘前加法加成
        owner.relief.AddAdditive(this, AdditiveType.PreAdd, ReliefMulti);
        owner.defense.AddAdditive(this, AdditiveType.PreAdd, DefenseAdd);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.relief.RemoveAdditive(this);
        owner.defense.RemoveAdditive(this);
    }
}