using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaShield_Buff : Buff
{
    public override string description =>
        "被攻击时使攻击者获得3层着火，此次伤害减20\n" +
        "随后移除1层熔岩护盾";

    public LavaShield_Buff(Monster owner, int maxLevel = 1, int times = -1) : base(owner, maxLevel, times)
    {
        buffname = "熔岩护盾";
        type = BuffType.LavaShield;
        isPositive = true;
    }

    private void Effect(MonsterHurtEventArgs args)
    {
        if (level > 0)
        {
            args.damage.value = Mathf.Max(0, args.damage.value - 20);

            Monster attacker = args.cause;
            if (attacker == null || attacker == Attacker.Instance) return;
            attacker.AddBuff(null, BuffType.Fire, 3);
            owner.RemoveBuff(null, BuffType.LavaShield);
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
        if (level != 0) return;
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<MonsterHurtEventArgs>(Effect);
            isSubscribed = false;
        }
    }
}