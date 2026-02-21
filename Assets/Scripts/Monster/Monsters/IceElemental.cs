using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceElemental : Monster
{
   public IceElemental()
    {
        mName = "冰雪精";
        description = "水系、冻结、护盾";
        monsterType = MonsterType.IceElemental;
        weaknesses.Add(DamageType.Fire);
        resistances.Add(DamageType.Water);

        SetInfos(maxHP: 180, maxMG: 90, reMG: 40, atk: 40, def: 70, rlf: 0.3f, cur: 30);

        health = maxHealth.ValueI();
        AddSkill(Skills.NormalAttack);
        AddSkill(Skills.IcyStrikeSkill);
        AddSkill(Skills.IceCrystalMagic_Passive);

        GetSkills();
    }

    protected override void GetSkills()
    {
        base.GetSkills();// 获取基础技能
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Water, Faction.Atk, Faction.Freezing))
        {// 获取所有水系、攻击、冻结的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Water, Faction.Shield))
        {// 获取所有水系、护盾的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Atk))
        {// 获取所有普通、攻击的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Shield))
        {// 获取所有普通、护盾的技能
            AllSkills.Add(skill);
        }
    }
}
