using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire_DeBuff : Buff
{
    public Fire_DeBuff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        description = "每回合造成[20+目标20%防御力+目标5%护盾值]点[火系、减益]]伤害（无视防御力减伤；不无视护盾值；不可闪避）";
        buffname = "着火";
    }

    public override void OnRoundStart(RoundStartEventArgs e)
    {
        base.OnRoundStart(e);
        if (level > 0)
        {
            float damage_ = 20 + owner.defense * 0.2f + owner.shield * 0.05f;
            if (level > 1)//一级以后每层效果减半
                damage_ = damage_ + damage_ * (level - 1) * 0.5f;
            Damage damage = new Damage(damage_, true, false, false, DamageType.Fire, DamageType.Debuff);
            owner.Hurt(null, damage, false);
        }
    }

    public override void AddEffect()
    {
        base.AddEffect();
        if (!isSubscribed)
        {
            owner.eventAggregator.Subscribe<RoundStartEventArgs>(OnRoundStart);
            isSubscribed = true;
        }
    }

    public override void RemoveEffect()
    {
        base.RemoveEffect();
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<RoundStartEventArgs>(OnRoundStart);
            isSubscribed = false;
        }
    }
}
