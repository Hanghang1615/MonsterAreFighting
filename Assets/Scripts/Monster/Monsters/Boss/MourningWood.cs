using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MourningWood : Monster
{
    public int rebirthCD = 0;

    public MourningWood()
    {
        mName = "哀悼之木";
        description = "Boss";
        isBoss = true;
        monsterType = MonsterType.MourningWood;
        weaknesses.Add(DamageType.Fire);
        resistances.Add(DamageType.Dirt);

        SetInfos(maxHP: 800, maxMG: 220, reMG: 85, atk: 55, def: 50, rlf: 0.25f, cur: 50);

        health = maxHealth.ValueI();
        AddSkill(Skills.ThornWitheredRootSkill);
        AddSkill(Skills.ScorchedWoodBlazeSkill);
        AddSkill(Skills.WitheringBreathSkill);
        AddSkill(Skills.WitheredTreeRebirthSkill);
        AddSkill(Skills.MagicThorn_Passive);

        GetSkills();
    }

    protected override void GetSkills()
    {
        base.GetSkills();// 获取基础技能
        BatchExecutor.Execute(skill => AllSkills.Add(skill),
            Skills.ThornWitheredRootSkill,
            Skills.ScorchedWoodBlazeSkill,
            Skills.WitheringBreathSkill,
            Skills.WitheredTreeRebirthSkill,
            Skills.MagicThorn_Passive
            );
    }
}
