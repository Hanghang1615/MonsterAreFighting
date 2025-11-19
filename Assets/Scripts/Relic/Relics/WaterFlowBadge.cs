using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterFlowBadge : Relic
{
    private const float damageCoef = 0.25f;

    public override string description =>
        $"持有者的水系伤害增加{damageCoef * 100}%";

    public WaterFlowBadge() : base(price: 10, Rarity.Blue)
    {
        relicName = "流水徽章";
        relicTypeNmae = Relics.WaterFlowBadge;
        factions.Add(Faction.Water);
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 订阅攻击事件，在伤害计算后、实际造成伤害前修改伤害值
        owner.eventAggregator.Subscribe<MonsterAttackEventArgs>(OnAttackBoost, 3);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterAttackEventArgs>(OnAttackBoost);
    }

    private void OnAttackBoost(MonsterAttackEventArgs args)
    {
        if (args.target != null && args.target != Attacker.Instance && args.damage.type.Contains(DamageType.Water))
        {
            float newDamage = Mathf.Floor(args.damage.value * (1 + damageCoef));
            // 更新伤害值
            args.damage.value = newDamage;
        }
    }
}