using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unlucky_Debuff : Buff
{
    public override string description
    {
        get
        {
            return "-20%幸运值\n"
                + "从第二级开始都只减少10%幸运值"
                + $"当前等级：{level}/{maxLevel}";
        }
    }


    public Unlucky_Debuff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        buffname = "不幸";
        isPositive = false;
    }

    public override void AddEffect()
    {
        if (level > maxLevel) return;

        owner.luck.RemoveAdditive(this);

        float subValue = level > 0 ? (-0.2f - (level - 1) * 0.1f) : 0f;

        owner.luck.AddAdditive(this, AdditiveType.PostAdd, subValue);
    }

    public override void RemoveEffect()
    {
        owner.luck.RemoveAdditive(this);
        if (level != 0)
        {
            AddEffect();
        }
    }
}
