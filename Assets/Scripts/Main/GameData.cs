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

    public static Team playerTeam;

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
        AllMonsterList = new List<Monster>();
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
                        m.eventAggregator.SubscribeOnce<MonsterBattleEndEventArgs>(e => {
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
        playerTeam.AddMonster(new Monster("队伍怪物1"));
        playerTeam.AddMonster(new Monster("队伍怪物2"));
        playerTeam.AddMonster(new Monster("队伍怪物3"));
        playerTeam.ExecuteForAllMonsters(m => m.isPlayer = true);
        playerTeam.monsterList[0].AddSkill(Skills.FireBallSkill);
        playerTeam.monsterList[1].AddSkill(Skills.IceBoltSkill);
        playerTeam.monsterList[2].AddSkill(Skills.IceScorchSkill);
        playerTeam.monsterList[2].AddSkill(Skills.IceSpikeSkill);
        playerTeam.monsterList[2].AddSkill(Skills.CritHeal_Passive);
        for (int i=0;i< AllMonsterList.Count; i++)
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

