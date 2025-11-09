using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarPowerBracelet : Relic
{
    float addMaxMagic = 30;
    float addReMagic = 10;

    public override string description
    {
        get
        {
            return $"装备后增加{addMaxMagic}最大魔力值和{addReMagic}魔力恢复";
        }
    }

    // 构造函数：初始化遗物信息
    private void Awake()
    {
        relicName = "星力手环";
        rarity = Rarity.Blue;
        price = 8;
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
