using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Poision_DeBuff : Buff
{
    int baseDamageValue = 5;
    public override string description
    {
        get
        {
            return $"每回合造成[等级*{baseDamageValue}]({level * baseDamageValue})点[土系、减益]伤害\n"
             +      "造成伤害以后等级减半\n"
             +     $"当前等级：{level}/{maxLevel}\n"
             +      "（无视防御力减伤；视护盾值；不可闪避）";
        }
    }

    public Poision_DeBuff(Monster onwer, BuffType type, int maxLevel = 10, int times = -1) : base(onwer, type, maxLevel, times)
    {
        buffname = "中毒";
        type = BuffType.poision;
    }

    public override void OnRoundStart(RoundStartEventArgs e)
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
            owner.eventAggregator.Subscribe<RoundStartEventArgs>(OnRoundStart);
            isSubscribed = true;
        }
    }

    public override void RemoveEffect()
    {
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<RoundStartEventArgs>(OnRoundStart);
            isSubscribed = false;
        }
    }
}
