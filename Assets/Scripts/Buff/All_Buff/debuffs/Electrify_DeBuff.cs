using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Electrify_DeBuff : Buff
{
    int baseDamageValue = 5;
    public override string description =>
        $"每次受到伤害时，额外受到[等级*{baseDamageValue}]({level * baseDamageValue})点[风系、减益]伤害" +
        $"造成伤害以后等级减1\n" +
       $"当前等级：{level}/{maxLevel}\n" +
        "（无视防御力减伤；无视护盾值；不可闪避）";

    public Electrify_DeBuff(Monster onwer, int maxLevel = 10, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "带电";
        type = BuffType.electrify;
        isPositive = false;
    }

    // 受伤时触发：额外伤害+等级-1
    private void OnHurtEffect(MonsterHurtEventArgs args)
    {
        if (level > 0)
        {
            float extraDamage = level * baseDamageValue;
            Damage totalExtraDamage = new Damage(extraDamage, true, true, false, DamageType.Wind, DamageType.Debuff);
            owner.Hurt(null, totalExtraDamage, false);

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
            owner.eventAggregator.Subscribe<MonsterHurtEventArgs>(OnHurtEffect);
            isSubscribed = true;
        }
    }

    public override void RemoveEffect()
    {
        if (level != 0) return;// 只有在等级为0时才移除效果
        if (isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<MonsterHurtEventArgs>(OnHurtEffect);
            isSubscribed = false;
        }
    }
}