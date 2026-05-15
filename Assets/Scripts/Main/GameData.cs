using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public static class GameData 
{
    public static GameMode gameMode = GameMode.Normal;
    public static bool nextLevelisBoos = false;//下一层是否是Boss层
    public static int randEventTimes = 0;//问号房发生随机事件的次数，只要不是随机事件就会重置为0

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

    public static bool OnlyTestMode = false;//开发者模式，会在战斗中有作弊按钮


    public static List<SpecialEvent> EventPool = new();//特殊事件池

    //初始化游戏数据，只会在游戏开始时调用一次
    public static void Init()
    {
        LevelMapSceneMain.LevelIndex = 0;
        LevelMapSceneMain.isMapInitialized = false;
        nextLevelisBoos = false;
        randEventTimes = 0;
        CurrentFloor = 1;
        AllMonsterList = MonsterFactory.GetAllMonsters();
        AllEnemyList = MonsterFactory.GetAllMonsters();
        AllRelics = RelicFactory.GetAllRelics();
        BackpackSkills = new List<Skill>();
        BackpackRelics = new List<Relic>();
        coin = 0;
        playerTeam = new();
        switch(gameMode)
        {
            case GameMode.Normal:
                RefreshSkillTimes = 3;
                ShopRelicCount = 4;
                break;
            case GameMode.Hard:
                RefreshSkillTimes = 2;
                ShopRelicCount = 3;
                break;
            case GameMode.NIGHTMARE:
                RefreshSkillTimes = 1;
                ShopRelicCount = 3;
                break;
        }

        CreatEevenPool();

        RefreshRelicFirstPrice = 2;
        RefreshSkillPrice = 5;
        NextShopCanLevelUpSkill = true;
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
                "魔物小队在穿行林间小径时，意外发现了一处被草蔓遮掩的隐蔽山洞。山洞深处散落着闪闪发光的星尘碎片，这些蕴含着幸运之力的光点主动环绕在魔物们周身...",
                "队伍中随机一只魔物的幸运值永久提升0.2!",
                () => {
                    var randomMonster = playerTeam.GetRandomMonster(needAlive: false);
                    if (randomMonster != null)
                    {
                        randomMonster.luck.baseValue += 0.2f;
                        TipsManager.Instance.ShowTips($"{randomMonster.mName}的幸运值提升了0.2!");
                    }
                }),

            new SpecialEvent(
                "翻过一处陡峭的山坡后，魔物们在一块巨石下方，捡到了一个布满灰尘的补给包。看样式，应该是前辈冒险家遗留的物资。",
                "打开一看，里面塞满了防护卷轴，下次战斗开始时全队获得30%最大生命值点护盾",
                () =>
                {
                    playerTeam.ExecuteForAllMonsters(m =>
                    {
                        m.eventAggregator.SubscribeOnce<MonsterBattleStartEventArgs>(e =>
                        {
                            int shieldValue = (int)(m.maxHealth.ValueI() * 0.3f);
                            m.AddShield(null, shieldValue, needPublish: false);
                        });
                    }, false);
                    TipsManager.Instance.ShowTips($"下次战斗开始时全队获得30%最大生命值点护盾!");
                }),

            new SpecialEvent(
                "魔物小队在魔法密林中发现了一株千年灵草，采摘后灵气四散，一只魔物的魔力核心被彻底滋养...",
                "队伍中随机一只魔物的最大魔力值永久提升10点，魔力恢复永久提升5点!",
                () => {
                    var randomMonster = playerTeam.GetRandomMonster(needAlive: false);
                    if (randomMonster != null)
                    {
                        randomMonster.maxMagic.baseValue += 10;
                        randomMonster.reMagic.baseValue += 5;
                        TipsManager.Instance.ShowTips($"{randomMonster.mName}最大魔力+10，魔力恢复+5!");
                    }
                }),

            new SpecialEvent(
                "魔物们在一棵老槐树下发现了一个上锁的冒险宝箱，说不定用力砸开会捡到里面装着冒险家遗落的金币和修炼秘籍...",
                "随机魔物在下一场战斗开始时获得无力debuff，获得随机数量的枚金币，队伍中所有魔物获得1点经验值!",
                () => {
                    var randomMonster = playerTeam.GetRandomMonster(needAlive: false);
                    if(randomMonster != null)
                    {
                        randomMonster.eventAggregator.SubscribeOnce<MonsterBattleStartEventArgs>(e => {
                            randomMonster.AddBuff(null, BuffType.Weakness, needPublish: false);
                        });
                    }
                    int randomCoin = UnityEngine.Random.Range(5, 11); // 随机生成5到10之间的金币数量
                    coin += randomCoin;
                    playerTeam.ExecuteForAllMonsters(m => {
                        m.exp += 1;
                    }, false);
                    TipsManager.Instance.ShowTips($"{randomMonster.mName}打开了宝箱，\n获得{randomCoin}枚金币，全队魔物获得1点经验值!");
                }),

            new SpecialEvent(
                "魔物小队途经生命祭坛，祭坛将小队所有金币化作生命能量，尽数注入魔物体内...",
                "失去所有金币，全体魔物最大生命值永久提升20%!",
                () => {
                    GameData.coin = 0;
                    playerTeam.ExecuteForAllMonsters(m => {
                        m.maxHealth.baseValue *= 1.2f;
                        if (m.health > m.maxHealth.ValueI()) m.health = m.maxHealth.ValueI();
                    }, false);
                    TipsManager.Instance.ShowTips($"失去所有金币，全体魔物最大生命值永久+20%!");
                }),

            new SpecialEvent(
                "魔物小队发现一汪治愈灵泉，灵泉魔力自动涌向伤势最重的魔物，将其伤势彻底抚平...",
                "队伍中血量最低的魔物恢复至满血状态!",
                () => {
                    Monster lowestHpMonster = playerTeam.monsterList.Where(m => m.isAlive).OrderBy(m => m.health).FirstOrDefault();
                    if (lowestHpMonster != null)
                    {
                        int fullHp = lowestHpMonster.maxHealth.ValueI();
                        lowestHpMonster.health = fullHp;
                        TipsManager.Instance.ShowTips($"{lowestHpMonster.mName}已恢复至满血状态!");
                    }
                }),

            new SpecialEvent(
                "魔物小队闯入迷雾幻境，幻境魔法让魔物身形飘忽，但也让自身攻击准头大幅下降...",
                "全体魔物下一场战斗闪避率+15%，命中率-5%!",
                () => {
                    playerTeam.ExecuteForAllMonsters(m => {
                        m.eventAggregator.SubscribeOnce<MonsterBattleStartEventArgs>(e => {
                            m.dodge.AddAdditive("MistIllusion", AdditiveType.PreAdd, 15);
                            m.hitRate.AddAdditive("MistIllusion", AdditiveType.PreAdd, -5);
                        });
                    }, false);
                    TipsManager.Instance.ShowTips($"下一场战斗全体闪避+15%、命中-5%!");
                }),

            new SpecialEvent(
                "魔物小队偶遇元素精灵，精灵随机赐福一种元素之力，让对应元素技能威力大增...",
                "下一场战斗随机一种元素（风/火/土/水）技能伤害提升20%!",
                () => {
                    DamageType[] elementTypes = new[] { DamageType.Wind, DamageType.Fire, DamageType.Dirt, DamageType.Water };
                    DamageType randomElement = elementTypes[UnityEngine.Random.Range(0, elementTypes.Length)];
                    string elementName = randomElement switch
                    {
                        DamageType.Wind => "风",
                        DamageType.Fire => "火",
                        DamageType.Dirt => "土",
                        DamageType.Water => "水",
                        _ => "未知"
                    };
                    playerTeam.ExecuteForAllMonsters(m => {
                        m.eventAggregator.SubscribeOnce<MonsterBattleStartEventArgs>(e => {
                            m.attack.AddAdditive($"ElementBless_{randomElement}", AdditiveType.Multi, 0.2f);
                        });
                    }, false);
                    TipsManager.Instance.ShowTips($"下一场战斗{elementName}系技能伤害+20%!");
                }),

            new SpecialEvent(
                "有只魔物想要触碰到魔力水晶，水晶掠夺其部分魔力恢复能力，却永久扩充了魔力核心...",
                "随机魔物下一场战斗魔力恢复-5，最大魔力值永久+15点!",
                () => {
                    Monster randomMonster = playerTeam.GetRandomMonster(needAlive: false);
                    if (randomMonster != null)
                    {
                        randomMonster.eventAggregator.SubscribeOnce<MonsterBattleStartEventArgs>(e => {
                            randomMonster.reMagic.AddAdditive("ManaCrystal", AdditiveType.PreAdd, -5);
                        });
                        randomMonster.maxMagic.baseValue += 15;
                        if (randomMonster.magic > randomMonster.maxMagic.ValueI()) randomMonster.magic = randomMonster.maxMagic.ValueI();
                        TipsManager.Instance.ShowTips($"{randomMonster.mName}下一场战斗魔力恢复-5，最大魔力永久+15!");
                    }
                }),

            new SpecialEvent(
                "魔物小队踏入荆棘陷阱，尖刺毒素渗入体内，下一场战斗开始时便会引发剧烈流血...",
                "全体魔物下一场战斗开始时被施加1层流血减益!",
                () => {
                    playerTeam.ExecuteForAllMonsters(m => {
                        m.eventAggregator.SubscribeOnce<MonsterBattleStartEventArgs>(e => {
                            m.AddBuff(null, BuffType.Bleeding, addLevel: 1, needPublish: false);
                        });
                    }, false);
                    TipsManager.Instance.ShowTips($"下一场战斗开始时，全体魔物获得1层流血!");
                }),

            new SpecialEvent(
                "随机的一只魔物想要领悟治愈之道，攻击执念因此减弱，但治愈能力得到永久提升...",
                "随机魔物下一场战斗攻击力-5，治愈力永久+10点!",
                () => {
                    Monster randomMonster = playerTeam.GetRandomMonster(needAlive: false);
                    if (randomMonster != null)
                    {
                        randomMonster.eventAggregator.SubscribeOnce<MonsterBattleStartEventArgs>(e => {
                            randomMonster.attack.AddAdditive("HealInsight", AdditiveType.PreAdd, -5);
                        });
                        randomMonster.cure.baseValue += 10;
                        TipsManager.Instance.ShowTips($"{randomMonster.mName}下一场战斗攻击力-5，治愈力永久+10!");
                    }
                }),

            new SpecialEvent(
                "随机的一只魔物发现了力量试炼石，想要触碰后接受试炼：要么承受伤势，要么获得永久力量增幅...",
                "随机魔物有40%概率损失10%最大生命值，60%概率永久增加5点攻击力!",
                () => {
                    Monster randomMonster = playerTeam.GetRandomMonster(needAlive: false);
                    if (randomMonster != null)
                    {
                        float randomRate = UnityEngine.Random.value;
                        if (randomRate < 0.4f)
                        {
                            int damage = (int)(randomMonster.maxHealth.ValueI() * 0.1f);
                            randomMonster.health = Mathf.Max(1, randomMonster.health - damage);
                            TipsManager.Instance.ShowTips($"{randomMonster.mName}试炼失败，损失{damage}点生命值!");
                        }
                        else
                        {
                            randomMonster.attack.baseValue += 5;
                            TipsManager.Instance.ShowTips($"{randomMonster.mName}试炼成功，攻击力永久+5!");
                        }
                    }
                }),

            new SpecialEvent(
                "魔物小队激发狂化血脉，短时间攻击力暴增，但也失去了所有防御减伤能力...",
                "全体魔物下一场战斗攻击力临时+50%，伤害减免降至0!",
                () => {
                    playerTeam.ExecuteForAllMonsters(m => {
                        m.eventAggregator.SubscribeOnce<MonsterBattleStartEventArgs>(e => {
                            m.attack.AddAdditive("Berserk", AdditiveType.Multi, 0.5f);
                            m.relief.AddAdditive("Berserk", AdditiveType.PreAdd, -m.relief.baseValue);
                        });
                    }, false);
                    TipsManager.Instance.ShowTips($"下一场战斗全体攻击力+50%，伤害减免降至0!");
                }),

            new SpecialEvent(
                "魔物小队遭遇属性扭曲魔法，随机一只魔物的debuff属性被永久扭曲...",
                "随机1只魔物60%概率将debuff设为抗性，40%概率设为弱点!",
                () => {
                    Monster randomMonster = playerTeam.GetRandomMonster(needAlive: false);
                    if (randomMonster != null)
                    {
                        DamageType debuffType = DamageType.Debuff;
                        float randomRate = UnityEngine.Random.value;
                        if (randomRate < 0.6f)
                        {
                            if (!randomMonster.resistances.Contains(debuffType))
                            {
                                randomMonster.resistances.Add(debuffType);
                            }
                            TipsManager.Instance.ShowTips($"{randomMonster.mName}属性扭曲，将debuff设为永久抗性!");
                        }
                        else
                        {
                            if (!randomMonster.weaknesses.Contains(debuffType))
                            {
                                randomMonster.weaknesses.Add(debuffType);
                            }
                            TipsManager.Instance.ShowTips($"{randomMonster.mName}属性扭曲，将debuff设为永久弱点!");
                        }
                    }
                }),

            new SpecialEvent(
                "魔物小队偶遇流动商贩，商贩为感谢魔物们帮其赶走野兽，额外提供了一份遗物货源",
                "商店页面遗物商品数量+1（最多不超过6个）",
                () => {
                    ShopRelicCount = Mathf.Min(ShopRelicCount + 1, 5);
                    TipsManager.Instance.ShowTips($"商店遗物商品数量+1，当前上限：{ShopRelicCount}个!");
                }),

            new SpecialEvent(
                "魔物小队找到一本残缺的技能图谱，研读后获得刷新灵感，但其中一只魔物不慎被图谱附带的诅咒影响",
                "获得2次技能刷新机会，随机一只魔物下一场战斗开始时获得1层破甲debuff",
                () => {
                    RefreshSkillTimes += 2;
                    Monster randMonster = playerTeam.GetRandomMonster(needAlive: false);
                    if(randMonster != null)
                    {
                        randMonster.eventAggregator.SubscribeOnce<MonsterBattleStartEventArgs>(e => {
                            randMonster.AddBuff(null, BuffType.Brokendefense, addLevel: 1, needPublish: false);
                        });
                        TipsManager.Instance.ShowTips($"获得2次技能刷新机会！{randMonster.mName}下一场战斗将获得1层破甲debuff!");
                    }
                  
                })

            //...可以继续添加更多事件
            );
    }

    static void OnlyTest()
    {
       
    }
}

public interface IItem { }

