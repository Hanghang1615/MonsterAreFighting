using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Skill : IItem
{
    #region 基础属性
    /// <summary>
    /// 技能持有者
    /// </summary>
    public Monster owner;
    /// <summary>
    /// 商店价格
    /// </summary>
    public int price;
    /// <summary>
    /// 稀有度
    /// </summary>
    public Rarity rarity = Rarity.White;
    /// <summary>
    /// 技能等级
    /// </summary>
    public int skillLevel
    {
        get => _skillLevel; //读取时返回私有字段值
        set
        {
            // 限制值只能是 1、2、3,否则不修改
            if (value >= 1 && value <= 3)
            {
                _skillLevel = value;
            }
        }
    }
    /// <summary>
    /// 消耗的魔力值
    /// </summary>
    protected int[] magicExpend;
    /// <summary>
    /// 消耗的魔力值
    /// </summary>
    public int MagicExpend => magicExpend[skillLevel - 1];
    /// <summary>
    /// 描述
    /// </summary>
    public virtual string description
    {
        get
        {
            return "未知效果";
        }

    }
    /// <summary>
    /// 技能名字
    /// </summary>
    public string skillName = "未知技能";
    /// <summary>
    /// 技能类型
    /// </summary>
    public SkillType skillType;
    private int _skillLevel = 1;
    /// <summary>
    /// 被动技能是否已订阅事件
    /// </summary>
    protected bool isSubscribe = false;
    /// <summary>
    /// 是否为被动技能
    /// </summary>
    public bool isPassive => skillType == SkillType.Passive;
    /// <summary>
    /// 技能的对应枚举（每个子类单独赋值）
    /// </summary>
    public Skills skillTypeName = Skills.none;
    /// <summary>
    /// 流派列表
    /// </summary>
    public List<Faction> factions = new();
    /// <summary>
    /// 是否为额外行动
    /// </summary>
    public bool isExtraAction = false;
    /// <summary>
    /// 方便AI知道这个增益技能是干嘛的
    /// </summary>
    public BuffSkillTypeAI typeToAI = BuffSkillTypeAI.Other;
    #endregion
    public Skill(Monster owner, int price, Rarity rarity, SkillType skillType, int skillLevel)
    {
        this.owner = owner;
        this.price = price;
        this.rarity = rarity;
        this.skillType = skillType;
        this.skillLevel = skillLevel;
        isSubscribe = false;
    }

    public void SetOwner(Monster m)
    {
        owner = m;
    }

    /// <summary>
    /// 校验施法条件
    /// </summary>
    protected virtual bool Check(Monster target)
    {
        if (owner == null || !owner.isAlive)//自己存在且存活
        {
            Debug.LogWarning("技能施放失败：施法者无效或已死亡");
            return false;
        }
        if (target == null || !target.isAlive)//目标存在且存活
        {
            Debug.LogWarning("技能施放失败：目标无效或已死亡");
            return false;
        }
        return true;
    }

    /// <summary>
    /// 校验施法条件
    /// </summary>
    protected virtual bool Check(Team target)
    {
        if (owner == null || !owner.isAlive)//自己存在且存活
        {
            return false;
        }
        if (target == null || target.AllIsDead())//目标存在且非全部死亡
        {
            return false;
        }
        return true;
    }
}

/// <summary>
/// 主动技能接口
/// </summary>
/// <typeparam name="T">目标类型（Monster/Team）</typeparam>
public interface IActiveSkill<T> where T : class, ITeamOrMonster
{
    /// <summary>
    /// 执行效果
    /// </summary>
    /// <param name="target">技能目标,可以是Monster也可以是Team</param>
    /// <returns>是否成功执行？</returns>
    bool Execute(T target);
}

/// <summary>
/// 被动技能接口：仅被动技能需实现（必须写装备/卸载逻辑）
/// </summary>
public interface IPassiveSkill
{
    /// <summary>
    /// 被动技能装备时触发
    /// </summary>
    void OnBattleStart();

    /// <summary>
    /// 被动技能卸载时触发
    /// </summary>
    void OnBattleEnd();
}

/// <summary>
/// 标记接口：仅用于约束技能目标类型（只能是 Monster 或 Team）
/// </summary>
public interface ITeamOrMonster { }