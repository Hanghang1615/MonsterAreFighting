using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafetyHelmet : Relic
{
    private const float ShieldPercent = 0.15f; // 护盾值比例（15%最大生命值）

    public override string description => $"持有者回合结束后若没有护盾值，则增加{ShieldPercent * 100}%最大生命值点护盾值";

    public SafetyHelmet() : base(price: 5, Rarity.Green)
    {
        relicName = "安全头盔";
        relicTypeNmae = Relics.SafetyHelmet;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 订阅回合结束事件，检测护盾并添加
        owner.eventAggregator.Subscribe<MonsterRoundEndEventArgs>(OnRoundEnd);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterRoundEndEventArgs>(OnRoundEnd);
    }

    private void OnRoundEnd(MonsterRoundEndEventArgs args)
    {
        // 存活且无护盾时添加护盾
        if (owner.isAlive && owner.shield <= 0)
        {
            int shieldValue = (int)(owner.maxHealth.Value() * ShieldPercent);
            owner.AddShield(null, shieldValue, needPublish: false);
        }
    }
}