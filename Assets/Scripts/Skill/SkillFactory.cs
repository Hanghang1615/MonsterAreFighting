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
            Skills.FrostArrowSkill => new FrostArrowSkill(owner, skillLevel),
            Skills.FrozenSlimeSkill => new FrozenSlimeSkill(owner, skillLevel),
            Skills.IcyStrikeSkill => new IcyStrikeSkill(owner, skillLevel), 
            Skills.ColdCurseImprintSkill => new ColdCurseImprintSkill(owner, skillLevel),
            Skills.IceCrystalInvocationSkill => new IceCrystalInvocationSkill(owner, skillLevel),
            Skills.IceArmorSkill => new IceArmorSkill(owner, skillLevel),
            Skills.ColdAuraSkill => new ColdAuraSkill(owner, skillLevel),
            Skills.ThrowSnowballSkill => new ThrowSnowballSkill(owner, skillLevel),
            Skills.GrowingSnowballRollSkill => new GrowingSnowballRollSkill(owner, skillLevel),
            Skills.ColdGrowthSkill => new ColdGrowthSkill(owner, skillLevel),
            Skills.OvergrowthSkill => new OvergrowthSkill(owner, skillLevel),
            Skills.AxeSwingSkill => new AxeSwingSkill(owner, skillLevel),
            Skills.ElementalAxeSkill => new ElementalAxeSkill(owner, skillLevel),
            Skills.FatalCleaveSkill => new FatalCleaveSkill(owner, skillLevel),
            Skills.SweepingAxeSkill => new SweepingAxeSkill(owner, skillLevel),
            Skills.BloodyWhirlSkill => new BloodyWhirlSkill(owner, skillLevel),
            Skills.EndlessBleedSkill => new EndlessBleedSkill(owner, skillLevel),
            Skills.BlazeBiteSkill => new BlazeBiteSkill(owner, skillLevel),
            Skills.BurningBloodClawSkill => new BurningBloodClawSkill(owner, skillLevel),
            Skills.BlazeHowlSkill => new BlazeHowlSkill(owner, skillLevel),
            Skills.CombustStrikeSkill => new CombustStrikeSkill(owner, skillLevel),
            Skills.ScorchAuraSkill => new ScorchAuraSkill(owner, skillLevel),
            Skills.FlameSurgeSkill => new FlameSurgeSkill(owner, skillLevel),
            Skills.ThornWitheredRootSkill => new ThornWitheredRootSkill(owner, skillLevel),
            Skills.ScorchedWoodBlazeSkill => new ScorchedWoodBlazeSkill(owner, skillLevel),
            Skills.WitheringBreathSkill => new WitheringBreathSkill(owner, skillLevel),
            Skills.WitheredTreeRebirthSkill => new WitheredTreeRebirthSkill(owner, skillLevel),
            Skills.MoltenCompressHealSkill => new MoltenCompressHealSkill(owner, skillLevel),
            Skills.LavaSurgeSkill => new LavaSurgeSkill(owner, skillLevel),
            Skills.LavaHealSkill => new LavaHealSkill(owner, skillLevel),



            // 被动技能
            Skills.IceCrystalMagic_Passive => new IceCrystalMagic_Passive(owner, skillLevel),
            Skills.SlimeInfection_Passive => new SlimeInfection_Passive(owner, skillLevel),
            Skills.PowerfulFreeze_Passive => new PowerfulFreeze_Passive(owner, skillLevel),
            Skills.HealSurplus_Passive => new HealSurplus_Passive(owner, skillLevel),
            Skills.CritHeal_Passive => new CritHeal_Passive(owner, skillLevel),
            Skills.Thermotherapy_Passive => new Thermotherapy_Passive(owner, skillLevel),
            Skills.Cryotherapy_Passive => new Cryotherapy_Passive(owner, skillLevel),
            Skills.PerpetualIceberg_Passive => new PerpetualIceberg_Passive(owner, skillLevel),
            Skills.RegenSpread_Passive => new RegenSpread_Passive(owner, skillLevel),
            Skills.LRC_Passive => new LRC_Passive(owner,skillLevel),
            Skills.MoreFire_Passive => new MoreFire_Passive(owner,skillLevel),
            Skills.SnowUponFrost_Passive => new SnowUponFrost_Passive(owner, skillLevel),
            Skills.KeepFrostbite_Passive => new KeepFrostbite_Passive(owner, skillLevel),
            Skills.SteadfastGuard_Passive => new SteadfastGuard_Passive(owner, skillLevel),
            Skills.AutoShield_Passive => new AutoShield_Passive(owner, skillLevel),
            Skills.SnowmanSpirit_Passive => new SnowmanSpirit_Passive(owner, skillLevel),
            Skills.ThickSkinned_Passive => new ThickSkinned_Passive(owner, skillLevel),
            Skills.GrowingManaFlow_Passive => new GrowingManaFlow_Passive(owner, skillLevel),
            Skills.IceCoreDetonate_Passive => new IceCoreDetonate_Passive(owner, skillLevel),
            Skills.AgeBurst_Passive => new AgeBurst_Passive(owner, skillLevel),
            Skills.ProtectGrowth_Passive => new ProtectGrowth_Passive(owner, skillLevel),
            Skills.ThickSkull_Passive => new ThickSkull_Passive(owner, skillLevel),
            Skills.HeroicSpirit_Passive => new HeroicSpirit_Passive(owner, skillLevel),
            Skills.Energized_Passive => new Energized_Passive(owner, skillLevel),
            Skills.BlazeBloodInstinct_Passive => new BlazeBloodInstinct_Passive(owner, skillLevel),
            Skills.BurnSpread_Passive => new BurnSpread_Passive(owner, skillLevel),
            Skills.BloodErodeStrengthen_Passive => new BloodErodeStrengthen_Passive(owner, skillLevel),
            Skills.InfernoRage_Passive => new InfernoRage_Passive(owner, skillLevel),
            Skills.MagicThorn_Passive => new MagicThorn_Passive(owner, skillLevel),
            Skills.BlazeIgniteExplode_Passive => new BlazeIgniteExplode_Passive(owner, skillLevel),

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

    /// <summary>
    /// 根据多个派系，筛选出同时包含所有派系的技能枚举类型列表
    /// </summary>
    /// <param name="requiredFactions">需要同时满足的派系参数</param>
    /// <returns>满足所有派系条件的Skills枚举类型列表</returns>
    public static List<Skills> GetSkillsByFactions(params Faction[] requiredFactions)
    {
        //初始化返回列表（存储Skills枚举类型）
        List<Skills> matchedSkillTypes = new();

        //空参数校验：如果没有传入派系要求，返回空列表
        if (requiredFactions == null || requiredFactions.Length == 0)
        {
            Debug.LogWarning("技能工厂：筛选派系技能时，派系参数不能为空！");
            return matchedSkillTypes;
        }

        //获取所有可用技能枚举（排除none）
        List<Skills> allSkillTypes = GetAllSkills();

        //遍历所有技能类型，创建临时实例校验派系后，只保留枚举类型
        foreach (Skills skillType in allSkillTypes)
        {
            //创建临时技能实例（用于校验派系）
            Skill tempSkill = CreateSkill(skillType, null, 1);

            // 跳过创建失败的技能
            //if (tempSkill == null || tempSkill.factions == null) continue;

            //检查该技能是否包含所有要求的派系
            bool hasAllFactions = true;
            foreach (Faction faction in requiredFactions)
            {
                if (!tempSkill.factions.Contains(faction))
                {
                    hasAllFactions = false;
                    break;
                }
            }

            //满足所有派系条件则加入枚举类型列表
            if (hasAllFactions)
            {
                matchedSkillTypes.Add(skillType);
            }
        }

        return matchedSkillTypes;
    }
}

