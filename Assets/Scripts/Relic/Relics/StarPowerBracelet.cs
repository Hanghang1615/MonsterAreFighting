using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarPowerBracelet : Relic
{
    float addMaxMagic = 20;
    float addReMagic = 10;

    public override string description => $"增加持有者的{addMaxMagic}最大魔力值和{addReMagic}魔力恢复";

    public StarPowerBracelet() : base(price: 5, Rarity.Green)
    {
        relicName = "星力手环";
        relicTypeNmae = Relics.StarPowerBracelet;
        factions.Add(Faction.None);
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        owner.maxMagic.AddAdditive(this, AdditiveType.PostAdd, addMaxMagic);
        owner.reMagic.AddAdditive(this, AdditiveType.PostAdd, addReMagic);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.maxMagic.RemoveAdditive(this);
        owner.reMagic.RemoveAdditive(this);
    }
}
