using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Electrify_DeBuff : Buff
{
    public override string description
    {
        get
        {
            return $"每次受到伤害会额外受到[50%本次伤害]点[风系、减益]伤害\n"
             + "每次带电造成的伤害不会超过最大生命值的10%\n"
             + $"当前等级：{level}/{maxLevel}\n"
             + "（无视防御力减伤；不无视护盾值；不可闪避）";
        }
    }
    public Electrify_DeBuff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        buffname = "带电";
    }

    // 处理受伤事件的效果逻辑
    private void Effect(MonsterHurtEventArgs args)
    {
        if (level > 0)
        {
            //[原伤害的50%、当前怪物最大生命值的10%]取两者中的较小值作为最终额外伤害
            float damage = Mathf.Min(args.damage.value * 0.5f, owner.maxHealth * 0.1f);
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
        if (!isSubscribed)
        {
            owner.eventAggregator.Subscribe<MonsterHurtEventArgs>(Effect);
            isSubscribed = true;
        }
    }

    public override void RemoveEffect()
    {
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<MonsterHurtEventArgs>(Effect);
            isSubscribed = false;
        }
    }
}
