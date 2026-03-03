using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 怪物工厂类：基于现有MonsterType枚举，统一创建怪物实例
/// </summary>
public static class MonsterFactory
{
    /// <summary>
    /// 根据MonsterType枚举创建对应的怪物实例
    /// </summary>
    /// <param name="monsterType">要创建的怪物枚举类型</param>
    /// <param name="isPlayer">是否为玩家队伍成员（默认false）</param>
    /// <returns>创建成功的怪物实例，失败返回null</returns>
    public static Monster CreateMonster(MonsterType monsterType, bool isPlayer = false)
    {
        // 参数校验：排除无效的怪物类型
        if (!Enum.IsDefined(typeof(MonsterType), monsterType))
        {
            Debug.LogWarning($"怪物工厂：无法创建未定义的怪物类型 {monsterType}！");
            return null;
        }

        // 按枚举类型匹配对应的怪物实例
        Monster monster = monsterType switch
        {
            MonsterType.NONE => new Monster(),
            MonsterType.IceSlime => new IceSlime(),
            MonsterType.IceElemental => new IceElemental(),
            MonsterType.SnowMan => new SnowMan(),
            MonsterType.GoblinAxeman => new GoblinAxeman(),
            MonsterType.Hellhound => new Hellhound(),
            MonsterType.LavaSlime => new LavaSlime(),

            MonsterType.MourningWood => new MourningWood(),
            _ => null
        };

        monster.isPlayer = isPlayer;

        return monster;
    }

    /// <summary>
    /// 获取所有可用的怪物枚举类型
    /// </summary>
    /// <returns>所有MonsterType枚举列表</returns>
    public static List<MonsterType> GetAllMonsters()
    {
        var allMonsters = new List<MonsterType>();
        foreach (MonsterType monster in Enum.GetValues(typeof(MonsterType)))
        {
            if(monster == MonsterType.NONE || monster == MonsterType.MourningWood) 
                continue; // 跳过NONE和BOSS类型
            allMonsters.Add(monster);
        }
        return allMonsters;
    }
}
