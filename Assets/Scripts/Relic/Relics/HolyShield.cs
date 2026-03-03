using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HolyShield : Relic
{
    private bool isUsed = false; // 标记本场战斗是否已使用过
    public override string description => 
        isUsed ? "阻止持有者在每场战斗受到的第一次伤害\n（已触发）"
        : "阻止持有者在每场战斗受到的第一次伤害\n（未触发）";

    public HolyShield() : base(price: 5, Rarity.Green)
    {
        relicName = "神圣盾牌";
        relicTypeNmae = Relics.HolyShield;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 常规订阅战斗开始事件
        owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(OnBattleStart);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(OnBattleStart);
    }

    private void OnBattleStart(MonsterBattleStartEventArgs args)
    {
        // 战斗开始时一次性订阅受伤事件（拦截第一次伤害后自动取消订阅）
        owner.eventAggregator.SubscribeOnce<MonsterHurtEventArgs>(OnOwnerFirstHurt);
    }

    private void OnOwnerFirstHurt(MonsterHurtEventArgs args)
    {
        //拦截第一次伤害，将伤害值设为0
        isUsed = true;
        args.damage.value = 0;
    }
}