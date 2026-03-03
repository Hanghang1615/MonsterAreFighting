using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegenGarland : Relic
{
    private const int RegenAddLevel = 1;

    public override string description => $"持有者每个回合都获得{RegenAddLevel}层再生";

    public RegenGarland() : base(price: 5, Rarity.Green)
    {
        relicName = "再生花环";
        relicTypeNmae = Relics.RegenGarland;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 订阅持有者的回合开始事件，每个回合触发一次再生Buff添加
        owner.eventAggregator.Subscribe<MonsterRoundStartEventArgs>(OnOwnerRoundStart);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterRoundStartEventArgs>(OnOwnerRoundStart);
    }

    private void OnOwnerRoundStart(MonsterRoundStartEventArgs args)
    {
        // 回合开始时为持有者添加1层再生Buff，无需发布事件
        owner.AddBuff(null, BuffType.Regeneration, addLevel: RegenAddLevel, needPublish: false);
    }
}