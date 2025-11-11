using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Skill
{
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
    /// 多少级解锁
    /// </summary>
    public int unlockLevel = 0;
    /// <summary>
    /// 技能等级
    /// </summary>
    public int skillLevel
    {
        get => _skillLevel; //读取时返回私有字段值
        set
        {
            // 限制值只能是 1、2、3，超出则默认设为 1（或抛出提示）
            if (value >= 1 && value <= 3)
            {
                _skillLevel = value;
            }
        }
    }
    /// <summary>
    /// 消耗的魔力值
    /// </summary>
    public int magicExpend;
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
    protected bool isSubscribe = false;
    public bool isPassive => skillType == SkillType.Passive;

    public Skill(Monster owner, int price, Rarity rarity, int unlockLevel, SkillType skillType, int skillLevel)
    {
        this.owner = owner;
        this.price = price;
        this.rarity = rarity;
        this.unlockLevel = unlockLevel;
        this.skillType = skillType;
        this.skillLevel = skillLevel;
        isSubscribe = false;
    }

    /// <summary>
    /// 装备时
    /// </summary>
    /// <param name="monster">携带此遗物的魔物</param>
    public virtual bool OnEquip(Monster monster)
    {
        owner = monster;
        return true;
    }

    /// <summary>
    /// 移除时
    /// </summary>
    /// <returns></returns>
    public virtual bool OnUnequip()
    {
        owner = null;
        return true;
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
        if (owner.magic < magicExpend)//魔力值是否足够
        {
            Debug.LogWarning("技能施放失败：魔力值不足");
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
        if (owner.magic < magicExpend)//魔力值是否足够
        {
            return false;
        }
        return true;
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