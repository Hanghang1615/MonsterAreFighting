using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Protect_Buff : Buff
{
    public override string description =>
        "增加20%防御力\n" +
        "从第二级开始，每级增加10%防御力" +
        $"当前等级：{level}/{maxLevel}";

    public Protect_Buff(Monster onwer, int maxLevel = 1, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "保护";
        type = BuffType.Protect;
        isPositive = true;
    }

    public override void AddEffect()
    {
        if (level > maxLevel) return;

        owner.defense.RemoveAdditive(this);

        float addValue = level > 0 ? (0.1f * (level + 1)) : 0f;

        owner.defense.AddAdditive(this, AdditiveType.Multi, addValue);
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
