using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagmaStone : Relic
{

    public override string description =>
        "使敌方所有魔物的着火Debuff衰减规则调整为[等级减少1/3]\n";

    public MagmaStone() : base(price: 20, Rarity.Gold)
    {
        relicName = "岩浆石";
        relicTypeNmae = Relics.MagmaStone;
        factions.Add(Faction.Fire);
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
            Fire_DeBuff fire_DeBuff = monster.buffManager.GetBuff(BuffType.Fire) as Fire_DeBuff;
            fire_DeBuff.levelReduceCoef = 0.68f;
        });
    }
}