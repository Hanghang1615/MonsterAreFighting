using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostIncenseBurner : Relic
{
    private const int TriggerInterval = 5; // 触发间隔（每5回合）
    private const float DodgeRateBoost = 99f; // 闪避率加成（100%）
    private int currentRoundCount = 0; // 当前回合计数（战斗结束不重置）

    public override string description => $"持有者每{TriggerInterval}个回合获得1回合的{Mathf.RoundToInt(DodgeRateBoost)}%闪避率\n" +
        $"当前计数：{currentRoundCount}/{TriggerInterval}";

    public GhostIncenseBurner() : base(price: 8, Rarity.Blue)
    {
        relicName = "幽灵香炉";
        relicTypeNmae = Relics.GhostIncenseBurner;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 订阅回合开始事件（长期订阅，持续计数）
        owner.eventAggregator.Subscribe<MonsterRoundStartEventArgs>(OnOwnerRoundStart);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterRoundStartEventArgs>(OnOwnerRoundStart);
    }

    private void OnOwnerRoundStart(MonsterRoundStartEventArgs args)
    {
        if (currentRoundCount >= TriggerInterval)
        {
            currentRoundCount = 0;
        }
        currentRoundCount++;
        // 每6回合触发一次，通过一次性订阅实现单回合生效（自动取消订阅）
        if (currentRoundCount >= TriggerInterval)
        {
            //为什么不把currentRoundCount = 0写在这里？
            //为了确保描述中的计数显示正确（当前回合也算在内），
            //这样玩家在描述中看到的计数是从1到6，而不是从0到5，更符合直觉。
            // 一次性订阅回合结束事件，仅当前回合结束后移除闪避加成
            owner.eventAggregator.SubscribeOnce<MonsterRoundEndEventArgs>(OnEffectRoundEnd);
            owner.dodge.AddAdditive(this, AdditiveType.PreAdd, DodgeRateBoost);
        }
    }

    private void OnEffectRoundEnd(MonsterRoundEndEventArgs args)
    {
        owner.dodge.RemoveAdditive(this);
    }
}