using System;
using UnityEngine;

/// <summary>
/// 回血遗物：每次使用技能恢复10血
/// </summary>
public class TestRelic : Relic
{
    public int healAmount = 10; //每次使用技能恢复的血量
    public override string description
    {
        get
        {
            return $"每次使用技能后，恢复{healAmount}点生命值";
        }
    }

    // 构造函数：初始化遗物信息
    private void Awake()
    {
        relicName = "测试遗物";
        rarity = Rarity.Green;
        price = 1615;
    }

    /// <summary>
    /// 订阅装备者的「技能使用事件」
    /// </summary>
    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 订阅技能使用事件
        owner.eventAggregator.Subscribe<MonsterUseSkillEventArgs>(OnOwnerUseSkill);
    }

    /// <summary>
    /// 取消订阅事件
    /// </summary>
    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        // 取消订阅技能使用事件
        owner.eventAggregator.Unsubscribe<MonsterUseSkillEventArgs>(OnOwnerUseSkill);
    }

    /// <summary>
    /// 装备者使用技能时触发：回血
    /// </summary>
    private void OnOwnerUseSkill(MonsterUseSkillEventArgs args)
    {
        if (owner == null || !owner.isAlive) return;

        // 调用装备者的回血方法
        owner.Heal(owner, healAmount);
        Debug.Log($"[{relicName}] {owner.mName} 使用技能后恢复 {healAmount} 血！当前血量：{owner.health}");
    }
}