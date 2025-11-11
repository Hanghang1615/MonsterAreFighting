using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Team : ITeamOrMonster
{
    List<Monster> monsterList = new();
    public Team other;
    public int combo = 0;
    public bool isOver = false;

    public Team(params Monster[] monsters)
    {
        monsterList = new List<Monster>(monsters);
        ExecuteForAllMonsters((monster) => monster.team = this, false);
        combo = 0;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public void Initialize()
    {
        isOver = false;
        ExecuteForAllMonsters((monster) => monster.Initialize(), false);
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
    /// 随机返回一个还活着的魔物
    /// </summary>
    /// <returns>存活的随机魔物（无存活时返回null）</returns>
    public Monster GetRandomAliveMonster()
    {
        if(AllIsDead())return null;
        // 筛选出所有存活的魔物
        List<Monster> aliveMonsters = monsterList.FindAll(monster => !monster.isAlive);

        // 随机选取一个存活魔物（使用Unity的Random类保证随机性）
        int randomIndex = UnityEngine.Random.Range(0, aliveMonsters.Count);
        return aliveMonsters[randomIndex];
    }

    /// <summary>
    /// 获取指定类型的一个魔物
    /// </summary>
    /// <param name="type">选择的类型</param>
    /// <returns>monsterList中指定类型的Monster对象</returns>
    public Monster GetMonster(ChooseMonsterType type)
    {
        switch (type)
        {
            case ChooseMonsterType.HealthMax:
                Monster monster_HPmax = monsterList[0];
                foreach (Monster m in monsterList)
                {
                    if (m.health > monster_HPmax.health)
                        monster_HPmax = m;
                }
                return monster_HPmax;

            case ChooseMonsterType.HealthMin:
                Monster monster_HPmin = monsterList[0];
                foreach (Monster m in monsterList)
                {
                    if (m.health < monster_HPmin.health)
                        monster_HPmin = m;
                }
                return monster_HPmin;

        }
        return null;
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
