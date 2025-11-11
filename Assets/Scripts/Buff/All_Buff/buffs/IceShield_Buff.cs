using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceShield_Buff : Buff
{
    public override string description =>
        "被攻击时使被攻击者获得3-5层冻伤\n" +
        "随后移除1层寒冰护盾" +
        $"当前等级：{level}/{maxLevel}";

    public IceShield_Buff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        buffname = "寒冰护盾";
        isPositive = true;
    }

    private void Effect(MonsterHurtEventArgs args)
    {
        if (level > 0)
        {
            Monster monster = args.cause;
            if (monster == null || monster == Attacker.Instance) return; 
            int buffLevel = UnityEngine.Random.Range(3, 6); // 随机生成3到5层冻伤
            monster.AddBuff(null, BuffType.frostbite, buffLevel);
            owner.RemoveBuff(null, BuffType.iceShield);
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
