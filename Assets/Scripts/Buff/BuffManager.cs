using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

/// <summary>
/// Buff管理器
/// </summary>
public partial class BuffManager : MonoBehaviour
{
    public Monster onwer;
    public List<Buff> buffs = new List<Buff>();
    public List<Buff> deBuffs = new List<Buff>();

    public BuffManager(Monster onwer)
    {
        this.onwer = onwer;
        buffs = new List<Buff>();
        deBuffs = new List<Buff>();
    }

    //初始化
    public void initialize()
    {
        //foreach (BuffType type in Enum.GetValues(typeof(BuffType)))

        deBuffs.Add(new Fire_DeBuff(onwer, BuffType.fire));
        deBuffs.Add(new Poision_DeBuff(onwer, BuffType.poision));
        deBuffs.Add(new Electrify_DeBuff(onwer, BuffType.electrify));

        buffs.Add(new Strength_Buff(onwer, BuffType.strength));
    }

    /// <summary>
    /// 添加Buff
    /// </summary>
    /// <param name="type">Buff种类</param>
    /// <param name="times">持续回合(默认-1永久)</param>
    public void AddBuff(BuffType type, int maxLevel_ADD = 0, int times = -1)
    {
        if (type == BuffType.none) return;//将Buff改为none类型可以取消添加

        ProcessBuff(UseTypeGetBuffList(type), buffList =>
        {
            foreach(Buff b in buffList)
            {
                if (type == b.type)//找到这个buff
                {
                    b.maxLevel += maxLevel_ADD;
                    if (b.level < b.maxLevel && b.level < 10)//还没到最高等级
                    {    
                        //等级+1且触发增加时的效果
                        b.AddEffect();
                        b.level++;
                    }
                    return;
                }
            }
        });
    }

    /// <summary>
    /// 移除buff
    /// </summary>
    /// <param name="type">buff类型</param>
    public void RemoveBuff(BuffType type)
    {
        if (type == BuffType.none) return;//将Buff改为none类型可以取消移除

        ProcessBuff(UseTypeGetBuffList(type), buffList =>
        {
            
            foreach (Buff b in buffList)
            {
                if(b.type == type && b.level > 0)
                {
                    b.RemoveEffect();
                    b.level--;
                }
            }
        });
    }

    /// <summary>
    /// 获取一个可添加的随机的Buff
    /// </summary>
    /// <param name="isPositive">是否为增益</param>
    /// <returns>ture则返回增益，false则返回减益</returns>
    public BuffType GetRandomBuffType(bool isPositive)
    {
        //可以添加的buff类型列表
        List<BuffType> typeList = new List<BuffType>();

        ProcessBuff(UseBoolGetBuffList(isPositive), list => 
        { 
            foreach(Buff b in list)
            {
                if (b.level < b.maxLevel)//当前等级没到最大等级就可以添加
                    typeList.Add(b.type);
            }
        });

        //如果没有可添加的Buff，返回none
        if (typeList.Count == 0)
            return BuffType.none;

        int randomIndex = UnityEngine.Random.Range(0, typeList.Count);
        return typeList[randomIndex];
    }

    /// <summary>
    /// 获取一个可移除的随机的Buff
    /// </summary>
    /// <param name="isPositive">是否为增益</param>
    /// <returns>ture则返回增益，false则返回减益</returns>
    public BuffType GetRandomCanRemoveBuffType(bool isPositive)
    {
        //可以移除的buff类型列表
        List<BuffType> typeList = new List<BuffType>();

        ProcessBuff(UseBoolGetBuffList(isPositive), buffList =>
        {
            foreach (Buff b in buffList)
            {
                if (b.level > 0)//当前等级大于0级就可以移除
                    typeList.Add(b.type);
            }
        });

        //如果没有可移除的Buff，返回none
        if (typeList.Count == 0)
            return BuffType.none;

        int randomIndex = UnityEngine.Random.Range(0, typeList.Count);
        return typeList[randomIndex];
    }

    /// <summary>
    /// 获取增益或减益的数量
    /// </summary>
    /// <param name="isPositive">是否为增益</param>
    /// <returns>ture则返回增益数量，false则返回减益数量</returns>
    public int CountBuff(bool isPositive)
    {
        int count = 0;
        ProcessBuff(UseBoolGetBuffList(isPositive), buffList =>
        {
            foreach (Buff b in buffList)
            {
                if (b.level > 0)
                    count++;
            }
        });
        return count;
    }
}

//一些打包的小方法
public partial class BuffManager
{
    /// <summary>
    /// 根据Buff类型获取对应的存储列表
    /// </summary>
    /// <param name="type">Buff类型</param>
    /// <returns>增益Buff返回buffs列表，减益Buff返回deBuffs列表</returns>
    public List<Buff> UseTypeGetBuffList(BuffType type)
    {
        return (int)type <= 100 ? deBuffs : buffs;
    }

    /// <summary>
    /// 根据bool获取对应的存储列表
    /// </summary>
    /// <param name="isPositive">是否为增益</param>
    /// <returns>true返回buffs列表，false返回deBuffs列表</returns>
    public List<Buff> UseBoolGetBuffList(bool isPositive)
    {
        return isPositive ? buffs : deBuffs;
    }

    /// <summary>
    /// 处理Buff操作的通用方法
    /// </summary>
    /// <param name="buffList">要操作的Buff列表</param>
    /// <param name="processor">处理逻辑委托，接收需要处理的列表</param>
    public void ProcessBuff(List<Buff> buffList, Action<List<Buff>> processor)
    {
        processor(buffList);
    }
}