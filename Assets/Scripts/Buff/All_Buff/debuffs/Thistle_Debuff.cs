using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Thistle_Debuff : Buff
{
    float damagePercentage = 0.6f;

    public override string description =>
        $"每次消耗魔力时，受到[消耗魔力的{damagePercentage * 100}%]点[土系、减益]伤害\n" +
        "从第二级开始，每级只有第一级伤害的一半\n" +
        $"当前等级：{level}/{maxLevel}\n" +
        "（不无视防御力减伤；不无视护盾值；不可闪避）";

    public Thistle_Debuff(Monster onwer, int maxLevel = 1, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "荆棘";
        type = BuffType.Thistle;
        isPositive = false;
    }

    private void Effect(MonsterMagicExpendEventArgs args)
    {
        if (level <= 0) return;

        // 基础伤害：消耗魔力的40%
        float baseDamage = args.magic * damagePercentage;
        // 2级及以上= 基础值 + (等级-1)次减半伤害
        float totalDamage = baseDamage + (level - 1) * (baseDamage * 0.5f);
        Damage totalDamageObj = new Damage(totalDamage, false, false, false, DamageType.Dirt, DamageType.Debuff);
        owner.Hurt(null, totalDamageObj, false);
    }

    public override void AddEffect()
    {
        if (!isSubscribed)
        {
            owner.eventAggregator.Subscribe<MonsterMagicExpendEventArgs>(Effect);
            isSubscribed = true;
        }
    }

    public override void RemoveEffect()
    {
        if (level != 0) return;// 只有在等级为0时才移除效果
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<MonsterMagicExpendEventArgs>(Effect);
            isSubscribed = false;
        }
    }
}
