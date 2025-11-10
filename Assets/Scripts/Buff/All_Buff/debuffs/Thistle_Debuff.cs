using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Thistle_Debuff : Buff
{
    public override string description
    {
        get
        {
            return $"每次消耗魔力时，受到相当于消耗魔力的40%的[土系、减益]伤害\n"
                + "从第二级开始，每级只有第一级伤害的一半\n"
                + $"当前等级：{level}/{maxLevel}\n"
                + "（无视防御力减伤；不无视护盾值；不可闪避）";
        }
    }

    public Thistle_Debuff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        buffname = "荆棘";
        isPositive = false;
    }

    private void Effect(MonsterMagicExpendEventArgs args)
    {
        if (level <= 0) return;

        // 基础伤害：消耗魔力的40%
        float baseDamage = args.magic * 0.4f;
        // 2级及以上= 基础值 + (等级-1)次减半伤害
        float totalDamage = baseDamage + (level - 1) * (baseDamage * 0.5f);
        Damage totalDamageObj = new Damage(totalDamage, true, false, false, DamageType.Dirt, DamageType.Debuff);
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
