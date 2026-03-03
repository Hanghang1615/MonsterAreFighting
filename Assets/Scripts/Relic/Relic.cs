using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 遗物
/// </summary>
public abstract class Relic: IItem
{
    public Monster owner;
    public int price = 10;
    public Rarity rarity = Rarity.White;
    public virtual string description => "未知效果";
    public string relicName = "未知遗物";//名字
    public bool isEquipped = false; // 装备状态
    public Relics relicTypeNmae = Relics.none;
    public List<Faction> factions = new();
    public Relic(int price, Rarity rarity)
    {
        this.price = price;
        this.rarity = rarity;
        isEquipped = false;
        factions.Add(Faction.None);
    }



    /// <summary>
    /// 战斗开始时生效
    /// </summary>
    /// <param name="monster">携带此遗物的魔物</param>
    public virtual bool OnBattleStart(Monster monster)
    {
        if (monster == null || !monster.isAlive || isEquipped)
        {
            Debug.LogWarning($"[{relicName}] 装备失败！装备者无效或已装备");
            return false;
        }
        owner = monster;
        isEquipped = true;

        // 订阅装备者的事件
        SubscribeToOwnerEvents();

        // 打印装备日志
        Debug.Log($"[{relicName}] 已装备给 {owner.mName}！");

        //触发装备成功事件
        //OnRelicEquipped?.Invoke(this, owner);

        return true;
    }

    /// <summary>
    /// 战斗结束时移除所有效果
    /// </summary>
    public virtual bool OnBattleEnd()
    {
        // 是否已装备
        if (!isEquipped || owner == null)
        {
            Debug.LogWarning($"[{relicName}] 卸下失败！未装备或所有者无效");
            return false;
        }

        // 取消订阅事件
        UnsubscribeFromOwnerEvents();
        Debug.Log($"[{relicName}] 已从 {owner.mName} 卸下！");

        // 触发卸下成功事件
        //OnRelicUnequipped?.Invoke(this, owner);

        // 重置状态
        owner = null;
        isEquipped = false;

        return true;
    }

    /// <summary>
    /// <para>订阅装备者的事件（核心：遗物效果通过事件触发）</para>
    /// <para>子类重写此方法，订阅需要的事件（如技能使用、受伤、回血等）</para>
    /// </summary>
    protected abstract void SubscribeToOwnerEvents();

    /// <summary>
    /// <para>取消订阅装备者的事件（必须重写，避免内存泄漏）</para>
    /// </summary>
    protected abstract void UnsubscribeFromOwnerEvents();

    /// <summary>
    /// <para>遗物gameobject销毁时强制卸下（避免内存泄漏）</para>
    /// <para>记得到时候把这个方法写进RelicComponent的OnDestroy里</para>
    /// </summary>
    protected virtual void OnDestroy()
    {
        if (isEquipped)
        {
            OnBattleEnd();
        }
    }

    /// <summary>
    /// 遗物装备成功事件
    /// </summary>
    //public event Action<Relic, Monster> OnRelicEquipped;

    /// <summary>
    /// 遗物卸下成功事件
    /// </summary>
    //public event Action<Relic, Monster> OnRelicUnequipped;
}

