using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Strength_Buff : Buff
{
    public Strength_Buff(Monster onwer, BuffType type, int maxLevel = 1, int times = -1) : base(onwer, type, maxLevel, times)
    {
        description = "+20%¹¥»÷Á¦";
        buffname = "Ç¿Á¦";
    }

    public override void AddEffect()
    {
        base.AddEffect();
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
        base.RemoveEffect();

        owner.attack.RemoveAdditive(this);
    }
}