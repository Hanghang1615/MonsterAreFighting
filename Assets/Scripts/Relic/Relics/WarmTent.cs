using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarmTent : Relic
{
    private const float MaxHealthMulti = 0.1f;   // 最大生命值+10%
    private const float AttackMulti = 0.08f;    // 攻击力+8%
    private const float ReMagicAdd = 5f;         // 魔力回复+5点
    private const float CureMulti = 0.08f;      // 治愈力+8%
    private const float DefenseMulti = 0.08f;   // 防御力+8%

    public override string description =>
        $"持有者增加{MaxHealthMulti * 100}%最大生命值、{AttackMulti * 100}%攻击力、{ReMagicAdd}点魔力回复\n" +
        $"{CureMulti * 100}%治愈力、{DefenseMulti * 100}%防御力";

    public WarmTent() : base(price: 12, Rarity.Gold)
    {
        relicName = "温暖帐篷";
        relicTypeNmae = Relics.WarmTent;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;

        // 最大生命值（乘区加成）
        owner.maxHealth.AddAdditive(this, AdditiveType.Multi, MaxHealthMulti);
        // 攻击力（乘区加成）
        owner.attack.AddAdditive(this, AdditiveType.Multi, AttackMulti);
        // 魔力回复（乘前加法）
        owner.reMagic.AddAdditive(this, AdditiveType.PreAdd, ReMagicAdd);
        // 治愈力（乘区加成）
        owner.cure.AddAdditive(this, AdditiveType.Multi, CureMulti);
        // 防御力（乘区加成）
        owner.defense.AddAdditive(this, AdditiveType.Multi, DefenseMulti);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;

        owner.maxHealth.RemoveAdditive(this);
        owner.attack.RemoveAdditive(this);
        owner.reMagic.RemoveAdditive(this);
        owner.cure.RemoveAdditive(this);
        owner.defense.RemoveAdditive(this);
    }
}