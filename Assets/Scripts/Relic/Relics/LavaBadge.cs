using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaBadge : Relic
{
    private const float FireDamageMulti = 0.25f; // 火系伤害加成（25%）

    public override string description => $"持有者的火系伤害增加{FireDamageMulti * 100}%";

    public LavaBadge() : base(price: 10, Rarity.Blue)
    {
        relicName = "熔岩徽章";
        relicTypeNmae = Relics.LavaBadge;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 订阅攻击事件，仅对火系伤害附加加成
        owner.eventAggregator.Subscribe<MonsterAttackEventArgs>(OnOwnerAttack);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterAttackEventArgs>(OnOwnerAttack);
    }

    private void OnOwnerAttack(MonsterAttackEventArgs args)
    {
        // 攻击包含火系伤害类型时，附加25%伤害
        if (args.damage.type.Contains(DamageType.Fire))
        {
            args.damage.value *= (1 + FireDamageMulti);
        }
    }
}