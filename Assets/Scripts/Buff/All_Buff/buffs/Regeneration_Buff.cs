using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Regeneration_Buff : Buff
{
    float baseCureValue = 0.08f;
    public override string description =>
        $"每回合恢复[最大生命值×{baseCureValue}]点生命值\n" +
        "触发后等级减1";
    public Regeneration_Buff(Monster onwer, int maxLevel = 10, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "再生";
        type = BuffType.Regeneration;
        isPositive = true;
    }
    public void OnEffect(MonsterRoundStartEventArgs e)
    {
        if (level > 0)
        {
            float cureValue = owner.maxHealth * baseCureValue;
            owner.Heal(null, cureValue);

            level--;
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
            owner.eventAggregator.Subscribe<MonsterRoundStartEventArgs>(OnEffect, 3);
            isSubscribed = true;
        }
    }

    public override void RemoveEffect()
    {
        if (level != 0) return;// 只有在等级为0时才移除效果
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<MonsterRoundStartEventArgs>(OnEffect);
            isSubscribed = false;
        }
    }
}
