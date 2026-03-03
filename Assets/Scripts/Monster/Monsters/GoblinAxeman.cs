using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoblinAxeman : Monster
{
    public GoblinAxeman()
    {
        mName = "哥布林斧兵";
        description = "物理、暴击、流血";
        monsterType = MonsterType.GoblinAxeman;
        weaknesses.Add(DamageType.Fire);
        resistances.Add(DamageType.Dirt);

        SetInfos(maxHP: 200, maxMG: 90, reMG: 35, atk: 60, def: 30, rlf: 0.2f, cur: 20);
        critDamage.baseValue = 1.25f;
        critRate.baseValue =  0.5f;

        health = maxHealth.ValueI();
        AddSkill(Skills.AxeSwingSkill);
        AddSkill(Skills.ThickSkull_Passive);

        GetSkills();
    }

    protected override void GetSkills()
    {
        base.GetSkills();// 获取基础技能
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Atk, Faction.Physical))
        {// 获取所有攻击、物理的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Crit))
        {// 获取所有普通、暴击的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Bleeding))
        {// 获取所有普通、流血的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Physical, Faction.Bleeding))
        {// 获取所有物理、流血、（暴击）的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Atk))
        {// 获取所有普通、攻击的技能
            AllSkills.Add(skill);
        }
    }
}
