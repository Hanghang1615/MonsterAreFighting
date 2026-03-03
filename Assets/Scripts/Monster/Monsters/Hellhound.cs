using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hellhound : Monster
{
    public Hellhound()
    {
        mName = "地狱猎犬";
        description = "火系、燃烧、流血";
        monsterType = MonsterType.Hellhound;
        weaknesses.Add(DamageType.Water);
        resistances.Add(DamageType.Fire);

        SetInfos(maxHP: 200, maxMG: 90, reMG: 40, atk: 55, def: 35, rlf: 0.2f, cur: 20);

        health = maxHealth.ValueI();
        AddSkill(Skills.BlazeBiteSkill);
        AddSkill(Skills.BlazeBloodInstinct_Passive);

        GetSkills();
    }

    protected override void GetSkills()
    {
        base.GetSkills();// 获取基础技能
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Fire, Faction.Burn))
        {// 获取所有火系、(攻击)、燃烧的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Fire, Faction.Atk, Faction.Bleeding)) 
        {// 获取所有火系、攻击、流血的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Bleeding))
        {// 获取所有普通、流血的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Burn))
        {// 获取所有普通、燃烧的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Atk))
        {// 获取所有普通、攻击的技能
            AllSkills.Add(skill);
        }
    }
}
