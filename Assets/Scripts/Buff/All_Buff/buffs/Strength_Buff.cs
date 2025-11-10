using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Strength_Buff : Buff
{
    public override string description
    {
        get
        {
            return "+20%攻击力\n"
                + "从第二级开始都只增加10%攻击力"
                + $"当前等级：{level}/{maxLevel}";
        }
    }
    public Strength_Buff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        buffname = "强力";
        isPositive = true;
    }

    public override void AddEffect()
    {
        if (level > maxLevel) return;

        owner.attack.RemoveAdditive(this);

        float addValue = level > 0 ? (0.1f * (level + 1)) : 0f;

        owner.attack.AddAdditive(this, AdditiveType.Multi, addValue);
    }

    public override void RemoveEffect()
    {
        owner.attack.RemoveAdditive(this);
        if(level != 0)
        {
            AddEffect();
        }
    }
}