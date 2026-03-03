using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireGauntlet : Relic
{

    public override string description =>
        $"使敌方所有魔物的着火Debuff基础伤害提升2点\n" +
        $"霜冻Debuff基础伤害提升2点";

    public FireGauntlet() : base(price: 5, Rarity.Green)
    {
        relicName = "烈火手套";
        relicTypeNmae = Relics.FireGauntlet;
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
            // 修改着火Debuff的基础伤害
            Fire_DeBuff fireDebuff = monster.buffManager.GetBuff(BuffType.Fire) as Fire_DeBuff;
            fireDebuff.baseDamageValue += 2;
            // 修改霜冻Debuff的基础伤害
            FrostBurn_Debuff frostDebuff = monster.buffManager.GetBuff(BuffType.Frostburn) as FrostBurn_Debuff;
            frostDebuff.baseDamageValue += 2;

        });
    }
}