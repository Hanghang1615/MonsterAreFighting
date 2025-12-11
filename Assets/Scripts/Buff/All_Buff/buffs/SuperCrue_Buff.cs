using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuperCrue_Buff : Buff
{
    public override string description =>
    "增加20%治愈力\n" +
    "从第二级开始，每级增加10%治愈力";

    public SuperCrue_Buff(Monster onwer, int maxLevel = 1, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "治愈强化";
        type = BuffType.SuperCrue;
        isPositive = true;
    }

    public override void AddEffect()
    {
        if (level > maxLevel) return;

        owner.cure.RemoveAdditive(this);

        float addValue = level > 0 ? (0.1f * (level + 1)) : 0f;

        owner.cure.AddAdditive(this, AdditiveType.Multi, addValue);
    }

    public override void RemoveEffect()
    {
        owner.cure.RemoveAdditive(this);
        if (level != 0)
        {
            AddEffect();
        }
    }
}
