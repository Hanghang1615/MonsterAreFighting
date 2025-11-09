using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Strength_Buff : Buff
{
    public override string description
    {
        get
        {
            return "+20%攻击力";
        }
    }
    public Strength_Buff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        buffname = "强力";
    }

    public override void AddEffect()
    {
        if (level >= maxLevel) return;

        float addValue = 0;
        for(int i=0;i<=level;i++)
        {
            if (i == 0)
            {
                addValue += 0.2f;
            }
            else
            {
                addValue += 0.1f;
            }
        }

        owner.attack.AddAdditive(this, AdditiveType.Multi, addValue);
    }

    public override void RemoveEffect()
    {
        owner.attack.RemoveAdditive(this);
    }
}