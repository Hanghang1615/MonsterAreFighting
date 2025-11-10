using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Brokendefense_Debuff : Buff
{
    public override string description
    {
        get
        {
            return "-20%防御力\n"
                + "从第二级开始都只减少10%防御力"
                + $"当前等级：{level}/{maxLevel}";
        }
    }

    public Brokendefense_Debuff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        buffname = "破甲";
        isPositive = false;
    }

    public override void AddEffect()
    {
        if (level > maxLevel) return;

        owner.defense.RemoveAdditive(this);


        float subValue = level > 0 ? (-0.2f - (level - 1) * 0.1f) : 0f;

        owner.defense.AddAdditive(this, AdditiveType.Multi, subValue);
    }

    public override void RemoveEffect()
    {
        owner.defense.RemoveAdditive(this);
        if (level != 0)
        {
            AddEffect();
        }   
    }
}
