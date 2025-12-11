using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrostySnowflake : Relic
{

    public override string description =>
        "当敌方魔物的冻结debuff层数达到5层或以上时\n" +
        "取消其本回合行动并移除所有冻结debuff";

    public FrostySnowflake() : base(price: 20, Rarity.Gold)
    {
        relicName = "冰霜雪花";
        relicTypeNmae = Relics.FrostySnowflake;
        factions.Add(Faction.Water);
    }

    public void Execute(MonsterBattleStartEventArgs args)
    {
        owner.team.other.ExecuteForAllMonsters((monster) =>
        {
            if (monster == null)
            {
                Debug.LogWarning("PowerfulFreeze_Passive: 目标魔物为空，无法订阅事件！");
                return;
            }
            monster.eventAggregator.Subscribe<MonsterRoundStartEventArgs>(TryToFreezing);
        });
    }

    public void TryToFreezing(MonsterRoundStartEventArgs args)
    {
        if (args.who.buffManager.GetBuff(BuffType.Freezing).level >= 5)
        {
            args.who.alreadyAction = true;//取消此次行动的能力
            Debug.Log($"[冰霜雪花]{args.who.mName}的冻结debuff达到5层或以上!");
            args.who.RemoveBuff(null, BuffType.Freezing, -1);//移除所有冻结debuff
        }
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(Execute);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(Execute);
    }

}
