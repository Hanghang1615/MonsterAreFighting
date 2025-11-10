using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weakness_Debuff : Buff
{
    public override string description
    {
        get
        {
            return "-20%攻击力\n"
                + "从第二级开始都只减少10%攻击力"
                + $"当前等级：{level}/{maxLevel}";
        }
    }

    public Weakness_Debuff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        buffname = "无力";
        isPositive = false;
    }

    public override void AddEffect()
    {
        if (level > maxLevel) return;

        owner.attack.RemoveAdditive(this);

        float subValue = level > 0 ? (-0.2f - (level - 1) * 0.1f) : 0f;

        owner.attack.AddAdditive(this, AdditiveType.Multi, subValue);
    }

    public override void RemoveEffect()
    {
        owner.attack.RemoveAdditive(this);
        if (level != 0)
        {
            AddEffect();
        }
    }
}


