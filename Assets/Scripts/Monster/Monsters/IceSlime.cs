using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceSlime : Monster
{
    public IceSlime()
    {
        mName = "冰冻史莱姆";
        description = "水系、冻伤、治疗";
        monsterType = MonsterType.SnowMan;
        weaknesses.Add(DamageType.Dirt);
        resistances.Add(DamageType.Wind);

        SetInfos(maxHP: 200, maxMG: 90, reMG: 45, atk: 50, def: 50, rlf: 0.2f, cur: 50);

        health = maxHealth.ValueI();
        AddSkill(Skills.NormalAttack);
        AddSkill(Skills.FrozenSlimeSkill);
        AddSkill(Skills.SlimeInfection_Passive);

        GetSkills();
    }

    protected override void GetSkills()
    {
        base.GetSkills();// 获取基础技能
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Water, Faction.Atk, Faction.Frostbite))
        {// 获取所有水系、攻击、冻伤的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Water, Faction.Cure))
        {// 获取所有水系、治愈的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Atk))
        {// 获取所有普通、攻击的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Cure))
        {// 获取所有普通、治愈的技能
            AllSkills.Add(skill);
        }
    }
}
