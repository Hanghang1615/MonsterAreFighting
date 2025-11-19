using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WandofFrosting : Relic
{
    public override string description =>
            "当持有者为造成水系伤害时，此遗物将有20%概率额外添加1-3级冻伤减益\n";

    public WandofFrosting() : base(price: 6, Rarity.Green)
    {
        relicName = "结霜魔杖";
        relicTypeNmae = Relics.WandofFrosting;
        factions.Add(Faction.Water);
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Subscribe<MonsterAttackEventArgs>(OnAttackAdd);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterAttackEventArgs>(OnAttackAdd);
    }

    private void OnAttackAdd(MonsterAttackEventArgs args)
    {
        if (args.target != null && args.target != Attacker.Instance && args.damage.type.Contains(DamageType.Water))
        {
            if (owner.Lucky(20 * owner.luck, "[结霜魔杖]添加减益"))
            {
                int randomLevel = UnityEngine.Random.Range(1, 4);
                args.target.AddBuff(null, BuffType.Frostbite, randomLevel);
            }
        }
    }

}
