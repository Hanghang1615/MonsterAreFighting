using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Team
{
    List<Monster> monsterList = new();
    public Team other;
    public int combo = 0;
    public bool isOver = false;

    public Team(params Monster[] monsters)
    {
        this.monsterList = new List<Monster>(monsters);
        combo = 0;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public void Initialize()
    {
        isOver = false;
        foreach (Monster monster in monsterList)
        {
            monster.Initialize();
        }
    }

    /// <summary>
    /// 战斗开始
    /// </summary>
    public void BattleStart()
    {
        foreach (Monster monster in monsterList)
        {
            monster.BattleStart();
        }
    }

    /// <summary>
    /// 回合开始
    /// </summary>
    public void RoundStart()
    {
        if(AllIsDead()) isOver = true;
        if (isOver) return;
        combo = 0;
        foreach (Monster monster in monsterList)
        {
            monster.RoundStart();
        }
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
        int randomIndex = Random.Range(0, aliveMonsters.Count);
        return aliveMonsters[randomIndex];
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
}
