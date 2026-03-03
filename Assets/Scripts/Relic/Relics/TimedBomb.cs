using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimedBomb : Relic
{
    private const int TriggerRound = 4; // 触发回合
    private const float DamageValue = 100f; // 无属性伤害值
    private int currentRoundCount = 0; // 当前回合计数
    private bool hasTriggered = false; // 是否已触发（避免重复生效）

    
    public override string description
    {
        get
        {
            if (hasTriggered)
            {
                return $"在第{TriggerRound}个回合结束时，对所有存活的敌人造成{DamageValue}点无属性伤害（已触发）";
            }
            else
            {
                return $"在第{TriggerRound}个回合结束时，对所有存活的敌人造成{DamageValue}点无属性伤害（{currentRoundCount}/{TriggerRound}）";
            }
        }
    }

    public TimedBomb() : base(price: 5, Rarity.Green)
    {
        relicName = "定时炸弹";
        relicTypeNmae = Relics.TimedBomb;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;
        // 订阅回合开始事件（计数回合）
        owner.eventAggregator.Subscribe<MonsterRoundStartEventArgs>(OnRoundStart);
        // 订阅回合结束事件（检测是否触发伤害）
        owner.eventAggregator.Subscribe<MonsterRoundEndEventArgs>(OnRoundEnd);
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        owner.eventAggregator.Unsubscribe<MonsterRoundStartEventArgs>(OnRoundStart);
        owner.eventAggregator.Unsubscribe<MonsterRoundEndEventArgs>(OnRoundEnd);
    }

    private void OnRoundStart(MonsterRoundStartEventArgs args)
    {
        if (!hasTriggered)
        {
            currentRoundCount++;
        }
    }

    private void OnRoundEnd(MonsterRoundEndEventArgs args)
    {
        // 第5回合结束且未触发过，执行伤害逻辑
        if (currentRoundCount == TriggerRound && !hasTriggered)
        {
            hasTriggered = true;
            Team enemyTeam = owner.team.other;
            if (enemyTeam == null) return;

            //对敌方所有存活魔物造成无属性伤害
            enemyTeam.ExecuteForAllMonsters(monster =>
            {
                if (monster.isAlive)
                {
                    Damage damage = new(DamageValue, ignoreDefense: false, ignoreSheil: false, canDodge: false, DamageType.None);
                    monster.Hurt(null, damage);
                }
            });

        }
    }

    // 战斗结束后重置状态，确保下一场战斗可重新触发
    public override bool OnBattleEnd()
    {
        currentRoundCount = 0;
        hasTriggered = false;
        return base.OnBattleEnd();
    }
}