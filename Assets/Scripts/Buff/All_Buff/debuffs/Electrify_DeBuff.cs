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
             + "从第二级开始，带电伤害是第一层的一半\n"
             + $"当前等级：{level}/{maxLevel}\n"
             + "（无视防御力减伤；不无视护盾值；不可闪避）";
        }
    }
    public Electrify_DeBuff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        buffname = "带电";
        isPositive = false;
    }

    // 处理受伤事件的效果逻辑
    private void Effect(MonsterHurtEventArgs args)
    {
        if (level > 0)
        {
            float baseExtraDamage = Mathf.Min(args.damage.value * 0.5f, owner.maxHealth * 0.1f);
            // 总伤害 = 基础伤害 + (层级-1)次减半伤害
            float totalDamage = baseExtraDamage + (level - 1) * (baseExtraDamage * 0.5f);

            Damage totalExtraDamage = new Damage(totalDamage, true, false, false, DamageType.Wind, DamageType.Debuff);
            owner.Hurt(null, totalExtraDamage, false);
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
