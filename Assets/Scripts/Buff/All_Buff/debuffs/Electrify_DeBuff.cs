using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Electrify_DeBuff : Buff
{
    public Electrify_DeBuff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        description = "每次受到伤害会额外受到[50%本次伤害]点[风系、减益]伤害，每次带电造成的伤害不会超过最大生命值的10%。（无视防御力减伤；不无视护盾值；不可闪避）";
        buffname = "带电";
    }

    // 处理受伤事件的效果逻辑
    private void Effect(MonsterHurtEventArgs args)
    {
        if (level > 0)
        {
            //基础额外伤害（原伤害的50%）
            float baseExtraDamage = args.damage.value * 0.5f;
            //最大允许伤害（当前怪物最大生命值的10%）
            float maxAllowedDamage = owner.maxHealth * 0.1f;
            //取两者中的较小值作为最终额外伤害
            float damage = Mathf.Min(baseExtraDamage, maxAllowedDamage);
            Damage extraDamage = new Damage(damage, true, false, false, DamageType.Wind, DamageType.Debuff);
            owner.Hurt(null, extraDamage, false);

            if (level > 1)//一级以后每层效果减半
            {
                damage *= 0.5f;
                for (int i = 2; i <= level; i++)
                {
                    extraDamage = new Damage(damage, true, false, false, DamageType.Wind, DamageType.Debuff);
                    owner.Hurt(null, extraDamage, false);
                }
            }
        }
    }

    public override void AddEffect()
    {
        base.AddEffect();
        if (!isSubscribed)
        {
            owner.eventAggregator.Subscribe<MonsterHurtEventArgs>(Effect);
            isSubscribed = true;
        }
    }

    public override void RemoveEffect()
    {
        base.RemoveEffect();
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<MonsterHurtEventArgs>(Effect);
            isSubscribed = false;
        }
    }
}
