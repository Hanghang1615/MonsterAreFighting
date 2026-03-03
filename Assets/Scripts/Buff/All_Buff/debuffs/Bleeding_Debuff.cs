using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bleeding_Debuff : Buff
{
    public float coef = 0.1f;
    public float etrDamageValue = 0;//额外造成的伤害值，方便遗物和被动增伤
    public override string description =>
    $"每回合失去[最大生命值×{coef * 100}%]点生命值\n" +
     "每回合减少一层流血\n" +
     "（实际上是造成无视防御力减伤、无视护盾值、不可闪避的物理伤害）";

    public Bleeding_Debuff(Monster onwer, int maxLevel = 10, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "流血";
        type = BuffType.Bleeding;
        isPositive = false;
    }

    public override void OnRoundStart(MonsterRoundStartEventArgs e)
    {
        base.OnRoundStart(e);
        if (level > 0)
        {
            float damageValue = owner.maxHealth * coef + etrDamageValue;
            Damage damage = new Damage(damageValue, true, true, false, DamageType.Physical);
            owner.Hurt(null, damage, false);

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
