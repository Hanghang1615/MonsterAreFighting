using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiveMagic_Buff : Buff
{
    public override string description =>
        "增加20%魔力恢复\n" +
        "从第二级开始，每级增加10%魔力恢复";

    public GiveMagic_Buff(Monster onwer, int maxLevel = 1, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "魔力输送";
        type = BuffType.GiveMagic;
        isPositive = true;
    }

    public override void AddEffect()
    {
        if (level > maxLevel) return;

        owner.reMagic.RemoveAdditive(this);

        float addValue = level > 0 ? (0.1f * (level + 1)) : 0f;

        owner.reMagic.AddAdditive(this, AdditiveType.Multi, addValue);
    }

    public override void RemoveEffect()
    {
        owner.reMagic.RemoveAdditive(this);
        if (level != 0)
        {
            AddEffect();
        }
    }
}
