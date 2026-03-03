using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 遗物工厂类：基于现有Relics枚举，统一创建遗物实例
/// </summary>
public static class RelicFactory
{
    /// <summary>
    /// 根据Relics枚举创建对应的遗物实例
    /// </summary>
    /// <param name="relicType">要创建的遗物枚举类型</param>
    public static Relic CreateRelic(Relics relicType)
    {
        if (relicType == Relics.none) return null;

        return relicType switch
        {
            Relics.StarPowerBracelet => new StarPowerBracelet(),
            Relics.FrostySnowflake => new FrostySnowflake(),
            Relics.WandofFrosting => new WandofFrosting(),
            Relics.WaterFlowBadge => new WaterFlowBadge(),
            Relics.MagmaStone => new MagmaStone(),
            Relics.FireGauntlet => new FireGauntlet(),
            Relics.PowerRing => new PowerRing(),
            Relics.LifeAmulet => new LifeAmulet(),
            Relics.RegenGarland => new RegenGarland(),
            Relics.GhostIncenseBurner => new GhostIncenseBurner(),
            Relics.HealingOintment => new HealingOintment(),
            Relics.HolyShield => new HolyShield(),
            Relics.TimedBomb => new TimedBomb(),
            Relics.GoldenStatue => new GoldenStatue(),
            Relics.UndeadTotem => new UndeadTotem(),
            Relics.SafetyHelmet => new SafetyHelmet(),
            Relics.FakeWarrant => new FakeWarrant(),
            Relics.WarmTent => new WarmTent(),
            Relics.LavaBadge => new LavaBadge(),
            Relics.HeroArmor => new HeroArmor(),
            Relics.CriticalRing => new CriticalRing(),

            _ => null
        };
    }

    /*
     Enum.TryParse<Relics>(relicTypeName, out var relicType)//把字符串转成枚举
     (虽然我感觉用不上这个功能，但是你知道吗，AI实在是太好用了)
    */

    /// <summary>
    /// 获取所有可用的遗物枚举（排除none）
    /// </summary>
    /// <returns>可用遗物枚举列表</returns>
    public static List<Relics> GetAllRelics()
    {
        var allRelics = new List<Relics>();
        foreach (Relics relic in Enum.GetValues(typeof(Relics)))
        {
            if (relic != Relics.none)
            {
                allRelics.Add(relic);
            }
        }
        return allRelics;
    }
}