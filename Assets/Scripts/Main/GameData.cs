using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class GameData 
{
    public static List<Monster> AllMonsterList;
    public static List<Relics> AllRelics;
    public static List<Skill> BackpackSkills;
    public static List<Relic> BackpackRelics;
    public static int coin = 0;
    public static Team playerTeam;
    public static void Init()
    {
        AllMonsterList = new List<Monster>();
        AllRelics = RelicFactory.GetAllRelics();
        BackpackSkills = new List<Skill>();
        BackpackRelics = new List<Relic>();
        coin = 0;
        playerTeam = new();

        //以下代码仅测试时使用
        OnlyTest();
    }

    /// <summary>
    /// 从AllMonsterList中获取随机的n个Monster
    /// </summary>
    /// <param name="n">需要获取的数量</param>
    /// <returns>随机Monster列表</returns>
    public static List<Monster> GetRandomMonsters(int n)
    {
        if (AllMonsterList == null || AllMonsterList.Count == 0)
        {
            return new List<Monster>();
        }

        // 创建副本避免原列表在操作时被修改
        List<Monster> tempList;
        tempList = new List<Monster>(AllMonsterList);

        //当n<AllMonsterList.Cout时，只返还AllMonsterList.Cout个
        int takeCount = Math.Min(n, tempList.Count);

        if (takeCount <= 0)
        {
            return new List<Monster>();
        }

        // 随机排序
        // 先随机打乱列表，然后取前n个
        var randomMonsters = tempList.OrderBy(m => UnityEngine.Random.value).Take(takeCount).ToList();

        return randomMonsters;
    }

    static void OnlyTest()
    {
        BatchExecutor.Execute(AllMonsterList.Add,
            new Monster("怪物1"),
            new Monster("怪物2"),
            new Monster("怪物3"),
            new Monster("怪物4"),
            new Monster("怪物5"),
            new Monster("怪物6"),
            new Monster("怪物7"),
            new Monster("怪物8"),
            new Monster("怪物9"),
            new Monster("怪物10"),
            new Monster("怪物11"),
            new Monster("怪物12"));

        for(int i=0;i< AllMonsterList.Count; i++)
        {
            AllMonsterList[i].isPlayer = true;
            AllMonsterList[i].maxHealth.baseValue = (i + 1) * 100;//测试用血量
            AllMonsterList[i].health = AllMonsterList[i].maxHealth.ValueI();
        }
        BackpackSkills.Add(SkillFactory.CreateSkill(Skills.FireBallSkill, null));
        BackpackRelics.Add(RelicFactory.CreateRelic(Relics.FireGauntlet));
        coin = 1615;

    }
}

public interface IItem { }
