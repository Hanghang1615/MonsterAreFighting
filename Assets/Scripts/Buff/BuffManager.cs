using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

/// <summary>
/// Buff管理器
/// </summary>
public class BuffManager
{
    public Monster owner;
    public List<Buff> buffs = new List<Buff>();
    public List<Buff> deBuffs = new List<Buff>();

    public BuffManager(Monster onwer)
    {
        this.owner = onwer;
        buffs = new List<Buff>();
        deBuffs = new List<Buff>();
    }

    //初始化
    public void Init()
    {
        //foreach (BuffType type in Enum.GetValues(typeof(BuffType)))
        deBuffs.Clear();
        buffs.Clear();

        deBuffs.Add(new Fire_DeBuff(owner));
        deBuffs.Add(new Poison_DeBuff(owner));
        deBuffs.Add(new Electrify_DeBuff(owner));
        deBuffs.Add(new Brokendefense_Debuff(owner));
        deBuffs.Add(new Thistle_Debuff(owner));
        deBuffs.Add(new Weakness_Debuff(owner));
        deBuffs.Add(new Unlucky_Debuff(owner));
        deBuffs.Add(new Freezing_Debuff(owner));
        deBuffs.Add(new Frostbite_Debuff(owner));
        deBuffs.Add(new FrostBurn_Debuff(owner));
        deBuffs.Add(new Bleeding_Debuff(owner));

        buffs.Add(new Strength_Buff(owner));
        buffs.Add(new Protect_Buff(owner));
        buffs.Add(new IceShield_Buff(owner));
        buffs.Add(new Regeneration_Buff(owner));
        buffs.Add(new Lucky_Buff(owner));
        buffs.Add(new Quick_Buff(owner));
        buffs.Add(new SuperCrue_Buff(owner));
        buffs.Add(new Energy_Buff(owner));
        buffs.Add(new GiveMagic_Buff(owner));
        buffs.Add(new LavaShield_Buff(owner));

        buffs.Add(new Old_Buff(owner));
    }

    #region 常用方法
    /// <summary>
    /// 添加Buff
    /// <para>不建议别的类调用此函数</para>
    /// <para>应该用Monster实例去调用Monster类的AddBuff</para>
    /// <para>这样可以发布添加Buff时的事件</para>
    /// </summary>
    /// <param name="type">Buff种类</param>
    /// <param name="addLevel">添加等级(默认只加1级)</param>
    /// <param name="maxLevel_ADD">最大等级增加值(默认不加)</param>
    /// <param name="times">持续回合(默认-1永久)</param>
    public void AddBuff(BuffType type, int addLevel = 1, int maxLevel_ADD = 0, int times = -1)
    {
        if (type == BuffType.none) return;//将Buff改为none类型可以取消添加

        ProcessBuff(UseTypeGetBuffList(type), buffList =>
        {
            foreach(Buff b in buffList)
            {
                if (type == b.type)//找到这个buff
                {
                    b.maxLevel += maxLevel_ADD;
                    // 循环添加指定等级，每次都检查是否未到最大等级
                    for (int i = 0; i < addLevel; i++)
                    {
                        if (b.level < b.maxLevel || b.type == BuffType.Old)//还没到最高等级或者是老化buff（老化buff没有等级上限）
                        {
                            //等级+1且触发增加时的效果
                            b.level++;
                            b.AddEffect();
                        }
                        else break;// 达到最大等级后停止添加
                    }
                    return;
                }
            }
        });
    }

    /// <summary>
    /// 移除buff
    /// <para>不建议别的类调用此函数</para>
    /// <para>应该用Monster实例去调用Monster类的RemoveBuff</para>
    /// <para>这样可以发布移除Buff时的事件</para>
    /// </summary>    
    /// <param name="type">Buff种类</param>
    /// <param name="removeLevel">移除等级(默认移除1级，负数则移除所有层数)</param>
    public void RemoveBuff(BuffType type, int removeLevel = 1)
    {
        //将Buff改为none类型可以取消移除
        //老化buff不能移除
        if (type == BuffType.none || type == BuffType.Old) return;

        ProcessBuff(UseTypeGetBuffList(type), buffList =>
        {
            foreach (Buff b in buffList)
            {
                if (b.type == type && b.level > 0)
                {
                    //负数则移除所有层数
                    int actualRemoveLevel = removeLevel < 0 ? b.level : removeLevel;
                    actualRemoveLevel = Mathf.Min(actualRemoveLevel, b.level);

                    // 循环移除指定层数，每层都触发RemoveEffect
                    for (int i = 0; i < actualRemoveLevel; i++)
                    {
                        if (b.level <= 0) break;//我还是不放心做了个保险

                        b.level--;
                        b.RemoveEffect();
                        
                    }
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
                //当前等级大于0级就可以移除
                //老化不能被移除
                if (b.level > 0 && b.type != BuffType.Old)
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

    /// <summary>
    /// 返还指定类型的Buff实例
    /// </summary>
    /// <param name="buffType">返还的Buff类型</param>
    public Buff GetBuff(BuffType buffType)
    {
        if(buffType == BuffType.none) return null;
        List<Buff> targetList = UseTypeGetBuffList(buffType);

        foreach (Buff buff in targetList)
        {
            if (buff.type == buffType)
            {
                return buff;
            }
        }
        Debug.LogWarning($"BuffManager：未找到类型为 {buffType} 的Buff实例！");
        return null;
    }
    #endregion
    #region 辅助方法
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

    /// <summary>
    /// 打印Buff信息（等级/最大等级）
    /// </summary>
    /// <param name="isPositive">true：打印增益Buff，false：打印减益Buff</param>
    /// <param name="printAll">true：打印所有Buff（含0级），false：仅打印非0级Buff（默认）</param>
    public void PrintBuffsInfo(bool isPositive, bool printAll = false)
    {
        List<Buff> targetList = UseBoolGetBuffList(isPositive);
        string buffInfo = string.Empty;
        foreach (Buff buff in targetList)
        {
            // 按条件筛选：printAll为true则全部打印，否则仅打印等级>0的
            if (printAll || buff.level > 0)
            {
                buffInfo += $"[{buff.type}]:{buff.level}/{buff.maxLevel}\n";
            }
        }
        // 移除末尾多余换行
        if (!string.IsNullOrEmpty(buffInfo))
        {
            buffInfo = buffInfo.TrimEnd('\n');
        }
        Debug.Log(isPositive ? $"[{owner.mName}]当前增益Buff信息：\n" + buffInfo : $"[{owner.mName}]当前减益Buff信息：\n" + buffInfo);
    }
    #endregion
}
