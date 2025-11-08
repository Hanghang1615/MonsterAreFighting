using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Poision_DeBuff : Buff
{
    public Poision_DeBuff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        description = "每回合造成[10+目标10%最大生命值]点[土系、减益]伤害（无视防御力减伤；无视护盾值；不可闪避）";
        buffname = "中毒";
        type = BuffType.poision;
    }

    public override void OnRoundStart(RoundStartEventArgs e)
    {
        base.OnRoundStart(e);
        if (level > 0)
        {
            float damage_ = 10 + owner.maxHealth * 0.1f;
            if (level > 1)//一级以后每层效果减半
                damage_ = damage_ + damage_ * (level - 1) * 0.5f;
            Damage damage = new Damage(damage_, true, true, false, DamageType.Dirt, DamageType.Debuff);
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
