using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldenStatue : Relic
{
    private const int CoinReward = 2; // 每场战斗结束获得的金币数量

    public override string description => $"佩戴时，每场战斗结束时获得{CoinReward}金币";

    public GoldenStatue() : base(price: 4, Rarity.Gold)
    {
        relicName = "黄金雕像";
        relicTypeNmae = Relics.GoldenStatue;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 订阅战斗结束事件，每场战斗结束后触发金币获取
        owner.eventAggregator.Subscribe<MonsterBattleEndEventArgs>(OnBattleEnd);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterBattleEndEventArgs>(OnBattleEnd);
    }

    private void OnBattleEnd(MonsterBattleEndEventArgs args)
    {
        GameData.coin += CoinReward;
    }
}