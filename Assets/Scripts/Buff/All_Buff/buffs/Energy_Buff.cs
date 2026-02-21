using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Energy_Buff : Buff
{
    int baseValue = 5;

    public override string description =>
    $"攻击时增加[等级x{baseValue}]({level * baseValue})点伤害\n" +
    $"每次攻击后移除2层能量";

    public Energy_Buff(Monster owner, int maxLevel = 10, int times = -1) : base(owner, maxLevel, times)
    {
        buffname = "能量";
        type = BuffType.Energy;
        isPositive = true;
    }

    private void Effect(MonsterAttackEventArgs args)
    {
        if (level > 0)
        {
            args.damage.value += level * baseValue;//增加伤害
            level -= 2;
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
            owner.eventAggregator.Subscribe<MonsterAttackEventArgs>(Effect);
            isSubscribed = true;
        }
    }

    public override void RemoveEffect()
    {
        if (level != 0) return;// 只有在等级为0时才移除效果
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<MonsterAttackEventArgs>(Effect);
            isSubscribed = false;
        }
    }
}
