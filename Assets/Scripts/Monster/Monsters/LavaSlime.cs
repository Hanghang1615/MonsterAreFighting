using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LavaSlime : Monster
{
    public LavaSlime()
    {
        mName = "熔岩史莱姆";
        description = "火系、燃烧、治疗";
        monsterType = MonsterType.LavaSlime;
        weaknesses.Add(DamageType.Water);
        resistances.Add(DamageType.Dirt);

        SetInfos(maxHP: 250, maxMG: 100, reMG: 45, atk: 40, def: 40, rlf: 0.2f, cur: 60);

        health = maxHealth.ValueI();
        AddSkill(Skills.MoltenCompressHealSkill);
        AddSkill(Skills.BlazeIgniteExplode_Passive);

        GetSkills();
    }

    protected override void GetSkills()
    {
        base.GetSkills();// 获取基础技能
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Fire, Faction.Burn))
        {// 获取所有火系、(攻击)、燃烧的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Fire, Faction.Cure))
        {// 获取所有火系、治愈的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Burn))
        {// 获取所有普通、燃烧的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Cure))
        {// 获取所有普通、治愈的技能
            AllSkills.Add(skill);
        }
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.None, Faction.Atk))
        {// 获取所有普通、攻击的技能
            AllSkills.Add(skill);
        }
    }
}
