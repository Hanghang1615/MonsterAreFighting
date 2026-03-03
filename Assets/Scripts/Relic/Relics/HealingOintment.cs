using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealingOintment : Relic
{
    private const float HealthThreshold = 0.6f; // 生命值阈值（60%）
    private const float HealPercent = 0.1f;   // 恢复比例（10%）

    public override string description => $"持有者在战斗开始时若生命值不足{HealthThreshold * 100}%，则恢复{HealPercent * 100}%的生命值";

    public HealingOintment() : base(price: 10, Rarity.Blue)
    {
        relicName = "治疗药膏";
        relicTypeNmae = Relics.HealingOintment;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 订阅战斗开始事件
        owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(OnBattleStart);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(OnBattleStart);
    }

    private void OnBattleStart(MonsterBattleStartEventArgs args)
    {
        // 计算当前生命值占比（避免除数为0）
        float maxHp = owner.maxHealth.ValueI();
        if (maxHp <= 0) return;

        float currentHealthPercent = (float)owner.health / maxHp;
        if (currentHealthPercent < HealthThreshold)
        {
            // 恢复10%最大生命值，上限为最大生命值
            float healValue = maxHp * HealPercent;
            owner.Heal(null, healValue, needPublish: false);
        }
    }
}