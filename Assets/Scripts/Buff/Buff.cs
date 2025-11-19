using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

/// <summary>
/// 效果（分为增益和减益）
/// </summary>
public abstract class Buff
{
    public int level = 0;//当前等级
    public int maxLevel = 1;//最大等级
    /// <summary>
    /// 剩余回合,-1表示永久
    /// </summary>
    public int times = 0;           
    /// <summary>
    /// 是否可以堆叠
    /// </summary>
    //public bool isStackable = true;
    /// <summary>
    /// true为增益，false为减益
    /// </summary>
    public bool isPositive = true;
    /// <summary>
    /// Buff名称
    /// </summary>
    public string buffname = "未知Buff";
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
    /// Buff持有者
    /// </summary>
    public Monster owner;
    /// <summary>
    /// Buff类型
    /// </summary>
    public BuffType type = BuffType.none;

    /// <summary> 是否订阅事件</summary>
    public bool isSubscribed = false;

    /// <summary>
    /// Buff构造函数
    /// </summary>
    /// <param name="owner">Buff拥有者</param>
    /// <param name="type">Buff种类</param>
    /// <param name="maxLevel">最大等级(默认为1)</param>
    /// <param name="times">持续回合(-1为无限)</param>
    public Buff(Monster owner, int maxLevel = 1, int times = -1)
    {
        this.owner = owner;
        this.maxLevel = maxLevel;
        this.times = times;

        if ((int)type <= 100)
            isPositive = true;
        else
            isPositive = false;
    }

    /// <summary> Buff是否生效(level是否大于0) </summary>
    public bool IsActive()
    {
        return level > 0;
    }

    /// <summary>
    /// 添加Buff时
    /// </summary>
    public abstract void AddEffect();

    /// <summary>
    /// 持续时间结束
    /// </summary>
    public virtual void TimesEnd()
    {
        RemoveEffect();
    }

    /// <summary>
    /// 移除1级此效果
    /// </summary>
    public abstract void RemoveEffect();


    /// <summary>
    /// 回合结束时
    /// </summary>
    public virtual void OnRoundEnd(MonsterRoundEndEventArgs e) { }


    /// <summary>
    /// 回合开始时
    /// </summary>
    public virtual void OnRoundStart(MonsterRoundStartEventArgs e) 
    {
        if (times > 0)
        {
            times--;
            if (times == 0)
                TimesEnd();
        }
    }
}