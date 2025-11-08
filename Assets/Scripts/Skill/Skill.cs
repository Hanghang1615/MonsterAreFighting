using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill
{
    public Monster owner;
    public int price;//商店价格
    public int level = 0;//多少级解锁
    public int magic;//消耗的魔力值
    public string description = "未知效果";//描述
    public string skillName = "未知技能";//技能名字
    public SkillType skillType;

    public Skill(Monster owner, int price, int level, SkillType skillType)
    {
        this.owner = owner;
        this.price = price;
        this.level = level;
        this.skillType = skillType;
    }
}

public interface ISkill<T> where T : class, ITeamOrMonster
{
    /// <summary>
    /// 执行效果
    /// </summary>
    /// <param name="target">技能目标,可以是Monster也可以是Team</param>
    /// <returns>是否成功执行？</returns>
    bool Execute(T target);
}

/// <summary>
/// 标记接口：仅用于约束技能目标类型（只能是 Monster 或 Team）
/// </summary>
public interface ITeamOrMonster { }