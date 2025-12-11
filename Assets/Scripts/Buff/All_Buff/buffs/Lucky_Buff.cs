using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lucky_Buff : Buff
{
    public override string description =>
        "增加20%幸运值\n" +
        "从第二级开始，每级增加10%幸运值";

    public Lucky_Buff(Monster onwer, int maxLevel = 1, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "幸运";
        type = BuffType.Lucky;
        isPositive = true;
    }

    public override void AddEffect()
    {
        if (level > maxLevel) return;

        owner.luck.RemoveAdditive(this);

        float addValue = level > 0 ? (0.1f * (level + 1)) : 0f;

        owner.luck.AddAdditive(this, AdditiveType.Multi, addValue);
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
