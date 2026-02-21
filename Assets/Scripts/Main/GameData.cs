using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class GameData 
{
    public static List<MonsterType> AllMonsterList;
    public static List<MonsterType> AllEnemyList;
    public static List<Relics> AllRelics;
    public static List<Skill> BackpackSkills;
    public static List<Relic> BackpackRelics;

    public static Team playerTeam;

    public static int CurrentFloor = 1;//当前层数

    public static int coin = 0;
    public static int RefreshSkillTimes = 0;//升级时刷新技能的次数
    public static int ShopRelicCount = 4;//商店遗物刷新数量
    public static int RefreshRelicFirstPrice = 2;//商店遗物第一次刷新价格
    public static int RefreshSkillPrice = 5;//商店技能刷新价格
    public static bool NextShopCanLevelUpSkill = true;//下一次商店是否可以升级技能

    public static List<SpecialEvent> EventPool = new();//特殊事件池

    //初始化游戏数据，只会在游戏开始时调用一次
    public static void Init()
    {
        AllMonsterList = MonsterFactory.GetAllMonsters();
        AllEnemyList = new();
        AllRelics = RelicFactory.GetAllRelics();
        BackpackSkills = new List<Skill>();
        BackpackRelics = new List<Relic>();
        coin = 0;
        playerTeam = new();
        CreatEevenPool();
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
        List<MonsterType> tempList;
        tempList = new List<MonsterType>(AllMonsterList);

        //当n<AllMonsterList.Cout时，只返还AllMonsterList.Cout个
        int takeCount = Math.Min(n, tempList.Count);

        if (takeCount <= 0)
        {
            return new List<Monster>();
        }

        // 随机排序
        // 先随机打乱列表，然后取前n个
        var randomMonsters = tempList.OrderBy(m => UnityEngine.Random.value).Take(takeCount).ToList();
        // 将MonsterType转换为Monster实例
        List<Monster> result = new List<Monster>();
        foreach (var monsterType in randomMonsters)
        {
            Monster monster = MonsterFactory.CreateMonster(monsterType);
            if (monster != null)
            {
                result.Add(monster);
            }
        }

        return result;
    }

    /// <summary>
    /// 从AllEnemyList中获取随机的n个Monster
    /// </summary>
    /// <param name="n">需要获取的数量</param>
    /// <param name="key">从对应key里取</param>
    /// <returns>随机Monster列表</returns>
    public static List<Monster> GetRandomEnemys(int n,int key = 0)
    {
        switch(key)
        {
            case 0:
                if (AllEnemyList == null || AllEnemyList.Count == 0)
                {
                    return new List<Monster>();
                }

                // 创建副本避免原列表在操作时被修改
                List<MonsterType> tempList;
                tempList = new List<MonsterType>(AllEnemyList);

                //当n<AllMonsterList.Cout时，只返还AllMonsterList.Cout个
                int takeCount = Math.Min(n, tempList.Count);

                if (takeCount <= 0)
                {
                    return new List<Monster>();
                }

                // 随机排序
                // 先随机打乱列表，然后取前n个
                var randomMonsters = tempList.OrderBy(m => UnityEngine.Random.value).Take(takeCount).ToList();
                // 将MonsterType转换为Monster实例
                List<Monster> result = new();
                foreach (var monsterType in randomMonsters)
                {
                    Monster monster = MonsterFactory.CreateMonster(monsterType);
                    if (monster != null)
                    {
                        result.Add(monster);
                    }
                }

                return result;
            default:
               
                return null;
        }
       
    }


    /*
    /// <summary>
    /// 从AllRelics中获取随机的n个遗物类型
    /// </summary>
    /// <param name="n">获取的遗物类型数量</param>
    /// <returns>随机遗物类型列表</returns>

    public static List<Relics> GetRandomRelicType(int n)
    {
        if (AllRelics == null || AllRelics.Count == 0)
        { 
            return new List<Relics>();
        }

        List<Relics> tempList = new List<Relics>(AllRelics);

        int takeCount = Math.Min(n, tempList.Count);
        if (takeCount <= 0)
        {
            return new List<Relics>();
        }

        var randomRelics = tempList.OrderBy(m => UnityEngine.Random.value).Take(takeCount).ToList();

        return randomRelics;
    }
    */
    public static string RarityToString(Rarity rarity)
    {
        return rarity switch
        {
            Rarity.White => "白色",
            Rarity.Green => "普通",
            Rarity.Blue => "稀有",
            Rarity.Gold => "史诗",
            _ => "未知",
        };
    }

    //生成事件池
    static void CreatEevenPool()
    {
        BatchExecutor.Execute(EventPool.Add,
            new SpecialEvent(
                "魔物小队在穿行林间小径时，意外发现了一处被藤蔓遮掩的隐秘洞窟。洞窟深处散落着闪闪发光的星尘碎片，这些蕴含着幸运之力的光点主动环绕在魔物们周身...",
                "队伍中随机一只魔物的幸运值永久提升0.2!",
                () => {
                    var randomMonster = playerTeam.GetRandomMonster(needAlive: false);
                    if (randomMonster != null)
                    {
                        randomMonster.luck.baseValue += 0.2f;
                        TipsManager.Instance.ShowTips($"{randomMonster.mName}的幸运值提升了0.2!");
                    }
                }
                ),

            new SpecialEvent(
                "翻过一处陡峭的山坡后，魔物们在一块巨石下方，捡到了一个布满灰尘的补给包。看样式，应该是前辈冒险家遗留的物资。",
                "打开一看，里面塞满了防护卷轴，下次战斗开始时全队获得30%最大生命值点护盾",
                () =>
                {
                    playerTeam.ExecuteForAllMonsters(m => {
                        m.eventAggregator.SubscribeOnce<MonsterBattleStartEventArgs>(e => {
                            int shieldValue = (int)(m.maxHealth.ValueI() * 0.3f);
                            m.AddShield(null, shieldValue);
                        });
                    });
                    TipsManager.Instance.ShowTips($"下次战斗开始时全队获得30%最大生命值点护盾!");
                }
                )

            //...可以继续添加更多事件
            );
    }

    static void OnlyTest()
    {
        coin = 0;

        BatchExecutor.Execute(AllEnemyList.Add,
            MonsterType.NONE, MonsterType.NONE, MonsterType.NONE, MonsterType.NONE, MonsterType.NONE, MonsterType.NONE);
    }
}

public interface IItem { }

