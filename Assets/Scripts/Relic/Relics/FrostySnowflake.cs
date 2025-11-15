using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrostySnowflake : Relic
{
    public override string description =>
        "当持有者为敌方添加冻结减益时，此遗物将额外添加3级冻伤减益\n" +
        "\"雪上加霜!\"";

    public FrostySnowflake() : base(price: 6, Rarity.Green)
    {
        relicName = "冰霜雪花";
        relicTypeNmae = Relics.FrostySnowflake;
        factions.Add(Faction.Water);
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

    private void OnFreezingAdd(MonsterAddBuffEventArgs args)
    {
        if(args.cause == owner && args.type == BuffType.Freezing)
        {
            args.who.AddBuff(null, BuffType.Frostbite, 3);
        }
    }

    private void OnBattleStart(MonsterBattleStartEventArgs args)
    {
        if(owner == null) return;
        owner.team.other.ExecuteForAllMonsters((monster)=>
        {
            monster.eventAggregator.Subscribe<MonsterAddBuffEventArgs>(OnFreezingAdd);
        });
    }
}
