using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Poison_DeBuff : Buff
{
    int baseDamageValue = 5;
    public override string description =>
        $"每回合造成[等级*{baseDamageValue}]({level * baseDamageValue})点[土系、减益]伤害\n" +
         "绕过耗护盾直接作用于生命值，造成伤害以后等级减半\n" +
        $"当前等级：{level}/{maxLevel}\n" +
         "（无视防御力减伤；视护盾值；不可闪避）";

    public Poison_DeBuff(Monster onwer, int maxLevel = 10, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "中毒";
        type = BuffType.poison;
        isPositive = false;
    }

    public override void OnRoundStart(MonsterRoundStartEventArgs e)
    {
        base.OnRoundStart(e);
        if (level > 0)
        {
            float damageValue = level * baseDamageValue;
            Damage damage = new Damage(damageValue, true, true, false, DamageType.Dirt, DamageType.Debuff);
            owner.Hurt(null, damage, false);

            level /= 2;
            if (level <= 0)
            {
                level = 0;
                RemoveEffect();
            }
        }
    }

    public override void AddEffect()
    {
        if (!isSubscribed)
        {
            owner.eventAggregator.Subscribe<MonsterRoundStartEventArgs>(OnRoundStart, 3);
            isSubscribed = true;
        }
    }

    public override void RemoveEffect()
    {
        if (level != 0) return;// 只有在等级为0时才移除效果
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<MonsterRoundStartEventArgs>(OnRoundStart);
            isSubscribed = false;
        }
    }
}
