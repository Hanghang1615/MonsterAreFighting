using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quick_Buff : Buff
{
    public override string description =>
        "增加20%点闪避率\n" +
        "从第二级开始，每级增加10%点闪避率";

    public Quick_Buff(Monster onwer, int maxLevel = 1, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "敏捷";
        type = BuffType.Quick;
        isPositive = true;
    }

    public override void AddEffect()
    {
        if (level > maxLevel) return;

        owner.dodge.RemoveAdditive(this);

        float addValue = level > 0 ? (0.1f * (level + 1)) : 0f;

        owner.dodge.AddAdditive(this, AdditiveType.PreAdd, addValue);
    }

    public override void RemoveEffect()
    {
        owner.dodge.RemoveAdditive(this);
        if (level != 0)
        {
            AddEffect();
        }
    }
}
