using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire_DeBuff : Buff
{
    public int baseDamageValue = 5;
    public float levelReduceCoef = 0.5f;
    string INFO => levelReduceCoef == 0.5f ? "减半" : "减少1/3";
    public override string description =>
        $"每回合造成[等级*{baseDamageValue}]({level * baseDamageValue})点[火系、减益]伤害\n" +
        $"对护盾造成2倍伤害，造成伤害以后等级{INFO}\n" +
        $"当前等级：{level}/{maxLevel}\n" +
         "（无视防御力减伤；不无视护盾值；不可闪避）";


    public Fire_DeBuff(Monster onwer, int baseDamage = 5,int maxLevel = 10, int times = -1) : base(onwer, maxLevel, times)
    {
        baseDamageValue = baseDamage;
        buffname = "着火";
        type = BuffType.Fire;
        isPositive = false;
        levelReduceCoef = 0.5f;
    }

    public override void OnRoundStart(MonsterRoundStartEventArgs e)
    {
        base.OnRoundStart(e);
        if (level > 0)
        {
            //对护盾的伤害翻倍
            //比如2层着火默认10伤害，如果有8护盾值，那只扣除4伤害去打护盾（4*2=8），剩下6点打生命值
            float totalDamageValue = level * baseDamageValue;
            float healthDamageValue = totalDamageValue;
            if (owner.shield > 0)
            {
                //要么全打护盾，要么只需要算准到底需要多少去打护盾就行了
                float shieldBaseValue = Mathf.Min(totalDamageValue, owner.shield / 2);
                float actualValue = shieldBaseValue * 2;
                Damage shieldDamage = new Damage(actualValue, true, false, false, DamageType.Fire, DamageType.Debuff);
                owner.Hurt(null, shieldDamage, false);//打护盾

                // 剩余伤害转生命值伤害
                healthDamageValue = totalDamageValue - actualValue;
            }
            if (healthDamageValue > 0)
            {
                Damage healthDamage = new Damage(healthDamageValue, true, false, false, DamageType.Fire, DamageType.Debuff);
                owner.Hurt(null, healthDamage, false);//打生命
            }

            level = (int)(level * levelReduceCoef);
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
