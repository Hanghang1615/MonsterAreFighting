using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FakeWarrant : Relic
{
    private const float BossDamageMulti = 0.25f; // 对Boss伤害加成

    public override string description => $"持有者对Boss造成的伤害增加{BossDamageMulti * 100}%";

    public FakeWarrant() : base(price: 10, Rarity.Blue)
    {
        relicName = "伪通缉令";
        relicTypeNmae = Relics.FakeWarrant;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 订阅攻击事件，仅对Boss目标附加伤害加成
        owner.eventAggregator.Subscribe<MonsterAttackEventArgs>(OnOwnerAttack);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterAttackEventArgs>(OnOwnerAttack);
    }

    private void OnOwnerAttack(MonsterAttackEventArgs args)
    {
        // 目标为Boss时，额外增加30%伤害
        if (args.target != null && args.target.isBoss)
        {
            args.damage.value *= (1 + BossDamageMulti);
        }
    }
}