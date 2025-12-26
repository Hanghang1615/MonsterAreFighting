using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Team : ITeamOrMonster
{
    public List<Monster> monsterList { get; private set; } = new();
    public int MaxCount = 3;
    public Team other;
    public int combo = 0;
    public bool isOver = false;
    public int AliveMonsterCount => monsterList.Count(monster => monster.isAlive);
    public Team(params Monster[] monsters)
    {
        monsterList = new List<Monster>(monsters);
        ExecuteForAllMonsters((monster) => monster.team = this, false);
        combo = 0;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public void Init()
    {
        isOver = false;
        ExecuteForAllMonsters((monster) => monster.Init(), false);
    }

    /// <summary>
    /// 战斗开始
    /// </summary>
    public void BattleStart()
    {
        ExecuteForAllMonsters((monster) => monster.BattleStart(),false);
    }

    /// <summary>
    /// 战斗结束
    /// </summary>
    public void BattleEnd()
    {
        ExecuteForAllMonsters((monster) => monster.BattleEnd(), false);
    }

    /// <summary>
    /// 回合开始
    /// </summary>
    public void RoundStart()
    {
        if(AllIsDead()) isOver = true;
        if (isOver) return;
        combo = 0;
        ExecuteForAllMonsters((monster) => monster.RoundStart());
    }

    /// <summary>
    /// 回合结束
    /// </summary>
    public void RoundEnd()
    {
        if (AllIsDead()) isOver = true;
        if (isOver) return;
        ExecuteForAllMonsters((monster) => monster.RoundEnd());
    }

    /// <summary>
    /// 选择对战队伍
    /// </summary>
    /// <param name="other">对战的队伍</param>
    public void SetOtherTeam(Team other)
    {
        this.other = other;
    }

    /// <summary>
    /// 是否全部已经攻击过
    /// </summary>
    /// <returns>如果全部已经攻击过返还true,否则返还false</returns>
    public bool AllIsAlreadyAttacked()
    {
        bool allIsAlreadyAttacked = true;
        foreach (Monster monster in monsterList)
        {
            if (monster.isAlive && !monster.alreadyAction) allIsAlreadyAttacked = false;//只要有一个存活的没攻击过就返回false
        }
        return allIsAlreadyAttacked;
    }

    public bool AddMonster(Monster monster)
    {
        if (monsterList.Count >= MaxCount) return false;
        monster.team = this;
        monsterList.Add(monster);
        return true;
    }

    public bool RemoveMonster(Monster monster)
    {
        return monsterList.Remove(monster);
    }

    /// <summary>
    /// 随机返回一个魔物
    /// </summary>
    /// <param name="needAlive">返回的魔物是否需要是存活的</param>
    /// <returns>随机魔物（无存活时返回null）</returns>
    public Monster GetRandomMonster(bool needAlive = true)
    {
        if(needAlive)
        {
            if (AllIsDead()) return null;

            List<Monster> aliveMonsters = monsterList.FindAll(monster => monster.isAlive);
            int randomIndex = UnityEngine.Random.Range(0, aliveMonsters.Count);
            return aliveMonsters[randomIndex];
        }
        else
        {
            int randomIndex = UnityEngine.Random.Range(0, monsterList.Count);
            return monsterList[randomIndex];
        }
       
    }

    /// <summary>
    /// 随机返回一个活着且未使用过技能的魔物
    /// </summary>
    /// <returns>活着且未攻击的魔物（无符合条件时返回null）</returns>
    public Monster GetRandomAliveUnattackedMonster()
    {
        if (AllIsDead())
            return null;

        //筛选条件：存活（isAlive=true）且未使用技能（alreadyAttacked=false）
        List<Monster> compliants = monsterList.FindAll(m =>
            m.isAlive && !m.alreadyAction
        );

        if (compliants.Count == 0)
            return null;
        int randomIndex = UnityEngine.Random.Range(0, compliants.Count);
        return compliants[randomIndex];
    }


    /// <summary>
    /// 自定义筛选队伍中的魔物（支持任意筛选逻辑，返回所有符合条件的魔物列表）
    /// </summary>
    /// <param name="filter">筛选逻辑（匿名函数表达式，返回bool表示是否符合条件）</param>
    /// <param name="includeDead">是否包含已死亡的魔物（默认false：只筛选存活魔物）</param>
    /// <returns>所有符合筛选条件的魔物列表（无符合条件时返回空列表，非null）</returns>
    public List<Monster> GetMonsters(Func<Monster, bool> filter, bool includeDead = false)
    {
        if (filter == null)
        {
            Debug.LogError("筛选逻辑（filter）不能为空！返回空列表");
            return new List<Monster>();
        }

        List<Monster> result = new List<Monster>();
        foreach (Monster monster in monsterList)
        {
            // 控制是否包含死亡魔物：默认只保留存活的
            if (!includeDead && !monster.isAlive)
                continue;

            // 应用自定义筛选逻辑，符合条件则加入结果列表
            if (filter(monster))
            {
                result.Add(monster);
            }
        }

        return result;
    }


    /// <summary>
    /// 获取指定类型的一个魔物
    /// </summary>
    /// <param name="type">选择的类型</param>
    /// <returns>monsterList中指定类型的Monster对象列表</returns>
    public List<Monster> GetMonsters(ChooseMonsterType type)
    {
        switch (type)
        {
            case ChooseMonsterType.HealthMax:
                int maxHealth = monsterList.Max(m => m.health);
                return GetMonsters(m => m.health == maxHealth);

            case ChooseMonsterType.HealthMin:
                int minHealth = monsterList.Min(m => m.health);
                return GetMonsters(m => m.health == minHealth);

            default:
                Debug.LogWarning($"你怎么找到这个奇怪的类型的?：{type}");
                return new List<Monster>();
        }
    }

    /// <summary>
    /// 是否全部死亡
    /// </summary>
    /// <returns>队伍中所有魔物全部死亡返还true,否则返还false</returns>
    public bool AllIsDead()
    {
        bool allIsDead = true;
        foreach (Monster monster in monsterList)
        {
            if(monster.isAlive) allIsDead = false;
        }
        return allIsDead;
    }

    /// <summary>
    /// 让队伍中所有存活的魔物执行同一个无参方法
    /// </summary>
    /// <param name="action">要执行的魔物方法（例：monster => monster.YourMethod()）</param>
    public void ExecuteForAllMonsters(Action<Monster> action, bool onlyAlive = true)
    {
        if (isOver) return;
        foreach (Monster monster in monsterList)
        {
            if(onlyAlive)
            {
                if (monster.isAlive)
                {
                    action?.Invoke(monster);
                }
            }
            else
            {
                action?.Invoke(monster);
            }
        }
    }
    /*
    使用示例：
    Team myTeam = new Team();

    让队伍中所有活着的魔物，都添加3层着火减益
    myTeam.ExecuteForAllMonsters((monster) => 
    {
        monster.AddBuff(null, BuffType.fire, 3);
    });
    */
}
