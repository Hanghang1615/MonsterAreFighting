using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 技能工厂类：基于现有Skills枚举，统一创建技能实例
/// </summary>
public static class SkillFactory
{
    /// <summary>
    /// 根据Skills枚举创建对应的技能实例
    /// </summary>
    /// <param name="skillType">要创建的技能枚举类型</param>
    /// <param name="owner">技能持有者（魔物实例）</param>
    /// <param name="skillLevel">技能等级（默认1级，范围1-3）</param>
    /// <returns>创建成功的技能实例，失败返回null</returns>
    public static Skill CreateSkill(Skills skillType, Monster owner, int skillLevel = 1)
    {
        if (skillType == Skills.none)
        {
            Debug.LogWarning("技能工厂：无法创建Skills.none类型的技能！");
            return null;
        }

        /*
        if (owner == null)
        {
            Debug.LogError("技能工厂：技能持有者（Monster）不能为空！");
            return null;
        }
        */

        // 限制技能等级在1-3级范围内
        skillLevel = Mathf.Clamp(skillLevel, 1, 3);

        // 按枚举类型匹配对应的技能实例（switch表达式，与遗物工厂风格一致）
        return skillType switch
        {
            Skills.NormalAttack => new NormalAttack(owner, skillLevel),

            // 主动技能
            Skills.FireBallSkill => new FireBallSkill(owner, skillLevel),
            Skills.IceBoltSkill => new IceBoltSkill(owner, skillLevel),
            Skills.IceStormSkill => new IceStormSkill(owner, skillLevel),
            Skills.DeepFreezeSkill => new DeepFreezeSkill(owner, skillLevel),
            Skills.IceShieldSkill => new IceShieldSkill(owner, skillLevel),
            Skills.IceScorchSkill => new IceScorchSkill(owner, skillLevel),
            Skills.IceSpikeSkill => new IceSpikeSkill(owner, skillLevel),
            Skills.FrostEssenceHealSkill => new FrostEssenceHealSkill(owner, skillLevel),
            Skills.RegenHealSkill => new RegenHealSkill(owner, skillLevel),
            Skills.LifeReverseSkill => new LifeReverseSkill(owner, skillLevel),
            Skills.FireTornadoSkill => new FireTornadoSkill(owner, skillLevel),

            // 被动技能
            Skills.MoreFreezing_Passive => new MoreFreezing_Passive(owner, skillLevel),
            Skills.MoreFrostbite_Passive => new MoreFrostbite_Passive(owner, skillLevel),
            Skills.PowerfulFreeze_Passive => new PowerfulFreeze_Passive(owner, skillLevel),
            Skills.HealSurplus_Passive => new HealSurplus_Passive(owner, skillLevel),
            Skills.CritHeal_Passive => new CritHeal_Passive(owner, skillLevel),
            Skills.Thermotherapy_Passive => new Thermotherapy_Passive(owner, skillLevel),
            Skills.Cryotherapy_Passive => new Cryotherapy_Passive(owner, skillLevel),
            Skills.PerpetualIceberg_Passive => new PerpetualIceberg_Passive(owner, skillLevel),
            Skills.RegenSpread_Passive => new RegenSpread_Passive(owner, skillLevel),
            Skills.LRC_Passive => new LRC_Passive(owner,skillLevel),
            Skills.MoreFire_Passive => new MoreFire_Passive(owner,skillLevel),
            

            _ => null
        };
    }


    /// <summary>
    /// 获取所有可用的技能枚举（排除none）
    /// </summary>
    /// <returns>可用技能枚举列表</returns>
    public static List<Skills> GetAllSkills()
    {
        var allSkills = new List<Skills>();
        foreach (Skills skill in Enum.GetValues(typeof(Skills)))
        {
            if (skill != Skills.none)
            {
                allSkills.Add(skill);
            }
        }
        return allSkills;
    }

    /// <summary>
    /// 获取所有可用的主动技能枚举（排除none和被动技能）
    /// </summary>
    public static List<Skills> GetAllActiveSkills()
    {
        var activeSkills = new List<Skills>();
        foreach (Skills skill in Enum.GetValues(typeof(Skills)))
        {
            if (skill != Skills.none && !skill.ToString().EndsWith("_Passive"))
            {
                activeSkills.Add(skill);
            }
        }
        return activeSkills;
    }

    /// <summary>
    /// 获取所有可用的被动技能枚举（排除none和主动技能）
    /// </summary>
    public static List<Skills> GetAllPassiveSkills()
    {
        var passiveSkills = new List<Skills>();
        foreach (Skills skill in Enum.GetValues(typeof(Skills)))
        {
            if (skill != Skills.none && skill.ToString().EndsWith("_Passive"))
            {
                passiveSkills.Add(skill);
            }
        }
        return passiveSkills;
    }
}