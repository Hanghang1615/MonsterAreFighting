using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnowMan : Monster
{
    public SnowMan()
    {
        mName = "雪人";
        description = "水系、冻结、老化";
        monsterType = MonsterType.SnowMan;
        weaknesses.Add(DamageType.Fire);
        resistances.Add(DamageType.Water);

        SetInfos(maxHP: 220, maxMG: 95, reMG: 45, atk: 50, def: 40, rlf: 0.2f, cur: 40);

        health = maxHealth.ValueI();
        AddSkill(Skills.NormalAttack);
        AddSkill(Skills.ThrowSnowballSkill);
        AddSkill(Skills.SnowmanSpirit_Passive);

        GetSkills();
    }

    protected override void GetSkills()
    {
        base.GetSkills();// 获取基础技能
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Water, Faction.Old))
        {// 获取所有水系、老化的技能（其中已经包含了水系、老化、冻结的了）
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Old))
        {// 获取所有普通、老化的技能
            AllSkills.Add(skill);
        }
    }
}
