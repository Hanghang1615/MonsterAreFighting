using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlameStone : Relic
{
    private const float NewFireLevelReduceCoef = 0.68f;

    public override string description =>
        "使敌方所有魔物的着火Debuff衰减规则从[等级减半]调整为[等级减少1/3]";

    public FlameStone() : base(price: 20, Rarity.Gold)
    {
        relicName = "烈焰之石";
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(OnBattleStart);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(OnBattleStart);
    }

    private void OnBattleStart(MonsterBattleStartEventArgs args)
    {
        owner.team.other.ExecuteForAllMonsters((monster) =>
        {
            // 修改着火Debuff的等级衰减系数
            Fire_DeBuff fire_DeBuff = monster.buffManager.GetBuff(BuffType.fire) as Fire_DeBuff;
            fire_DeBuff.levelReduceCoef = NewFireLevelReduceCoef;
        });
    }
}