using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Frostbite_Debuff : Buff
{
    int baseDamageValue = 7;
    int realDamageValue
    {
        get
        {
            if (owner == null)
            {
                return baseDamageValue; 
            }
            int temp = (int)(baseDamageValue * (1 - owner.relief.Value()));
            temp = Mathf.Max(1, temp);// 伤害最低为1
            return temp;
        }
    }
    public override string description =>
        $"每回合造成[等级*{realDamageValue}]({level * realDamageValue})点[水系、减益]伤害\n" +
        "伤害无视护盾和防御力（但会根据防御系数减伤）\n" +
        "造成伤害以后等级减半\n" +
       $"当前等级：{level}/{maxLevel}\n" +
        "（无视防御力减伤；无视护盾值；不可闪避）";


    public Frostbite_Debuff(Monster onwer, int maxLevel = 10, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "冻伤";
        type = BuffType.Frostbite;
        isPositive = false;
    }

    public override void OnRoundStart(MonsterRoundStartEventArgs e)
    {
        base.OnRoundStart(e);
        if (level > 0)
        {
            float damageValue = level * realDamageValue;
            Damage damage = new Damage(damageValue, true, false, false, DamageType.Water, DamageType.Debuff);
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
