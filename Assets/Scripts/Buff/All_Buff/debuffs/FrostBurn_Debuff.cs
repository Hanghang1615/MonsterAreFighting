using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrostBurn_Debuff : Buff
{
    public int baseDamageValue = 8;
    public override string description =>
        $"每回合造成[等级*{baseDamageValue}]({level * baseDamageValue})点[水系、火系、减益]伤害\n" +
        "对护盾造成2倍伤害，造成伤害以后等级减半\n" +
        "回合结束时施加同等级的冻伤Debuff\n" +
        $"当前等级：{level}/{maxLevel}\n" +
        "（无视防御力减伤；不无视护盾值；不可闪避）";

    public FrostBurn_Debuff(Monster owner, int maxLevel = 10, int times = -1) : base(owner, maxLevel, times)
    {
        buffname = "霜冻";
        type = BuffType.Frostburn;
        isPositive = false;
    }

    public override void OnRoundStart(MonsterRoundStartEventArgs e)
    {
        base.OnRoundStart(e);
        if (level > 0)
        {
            float totalDamageValue = level * baseDamageValue;
            float healthDamageValue = totalDamageValue;

            // 对护盾造成双倍伤害处理
            if (owner.shield > 0)
            {
                // 计算需要多少基础伤害才能抵消护盾（实际护盾伤害=基础伤害×2）
                float shieldBaseValue = Mathf.Min(totalDamageValue, owner.shield / 2);
                float actualShieldDamage = shieldBaseValue * 2;
                Damage shieldDamage = new Damage(actualShieldDamage, true, false, false, DamageType.Water, DamageType.Fire, DamageType.Debuff);
                owner.Hurt(null, shieldDamage, false); // 打护盾

                // 剩余基础伤害转为生命值伤害
                healthDamageValue = totalDamageValue - shieldBaseValue;
            }

            if (healthDamageValue > 0)
            {
                Damage healthDamage = new Damage(healthDamageValue, true, false, false, DamageType.Water, DamageType.Fire, DamageType.Debuff);
                owner.Hurt(null, healthDamage, false); // 打生命
            }

            // 等级减半（向下取整）
            level = level / 2;
            if (level <= 0)
            {
                level = 0;
                RemoveEffect();
            }
        }
    }

    public override void OnRoundEnd(MonsterRoundEndEventArgs e)
    {
        base.OnRoundEnd(e);
        // 回合结束时施加同等级冻伤Debuff（不发布事件）
        if (level > 0 && owner.isAlive)
        {
            owner.AddBuff(null, BuffType.Frostbite, level, 0, -1, false);
        }
    }

    public override void AddEffect()
    {
        if (!isSubscribed)
        {
            owner.eventAggregator.Subscribe<MonsterRoundStartEventArgs>(OnRoundStart, 3);
            owner.eventAggregator.Subscribe<MonsterRoundEndEventArgs>(OnRoundEnd);
            isSubscribed = true;
        }
    }

    public override void RemoveEffect()
    {
        if (level != 0) return; // 只有在等级为0时才移除效果
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<MonsterRoundStartEventArgs>(OnRoundStart);
            owner.eventAggregator.Unsubscribe<MonsterRoundEndEventArgs>(OnRoundEnd);
            isSubscribed = false;
        }
    }
}