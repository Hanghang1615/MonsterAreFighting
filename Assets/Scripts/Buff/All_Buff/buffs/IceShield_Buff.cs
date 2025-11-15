using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceShield_Buff : Buff
{
    public override string description =>
        "被攻击时使被攻击者获得3层冻伤，此次伤害减10\n" +
        "随后移除1层寒冰护盾" +
        $"当前等级：{level}/{maxLevel}";

    public IceShield_Buff(Monster onwer, int maxLevel = 1, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "寒冰护盾";
        type = BuffType.IceShield;
        isPositive = true;
    }

    private void Effect(MonsterHurtEventArgs args)
    {
        if (level > 0)
        {
            args.damage.value = Mathf.Max(0, args.damage.value - 10);//伤害减10

            Monster monster = args.cause;
            if (monster == null || monster == Attacker.Instance) return; 
            monster.AddBuff(null, BuffType.Frostbite, 3);
            owner.RemoveBuff(null, BuffType.IceShield);//触发后移除
        }
    }


    public override void AddEffect()
    {
        if (!isSubscribed)
        {
            owner.eventAggregator.Subscribe<MonsterHurtEventArgs>(Effect);
            isSubscribed = true;
        }
    }

    public override void RemoveEffect()
    {
        if (level != 0) return;// 只有在等级为0时才移除效果
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<MonsterHurtEventArgs>(Effect);
            isSubscribed = false;
        }
    }
}
