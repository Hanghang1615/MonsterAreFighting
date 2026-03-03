using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UndeadTotem : Relic
{
    private const float ReviveHealthPercent = 0.5f; // 复活后血量比例（50%）
    private bool hasRevived = false; // 是否已触发复活效果

    // 实时显示是否已使用状态
    public override string description
    {
        get
        {
            return hasRevived
                ? "佩戴后，第一次全队阵亡时复活所有魔物至50%的血量（已使用）"
                : "佩戴后，第一次全队阵亡时复活所有魔物至50%的血量（未使用）";
        }
    }

    public UndeadTotem() : base(price: 15, Rarity.Gold)
    {
        relicName = "不死图腾";
        relicTypeNmae = Relics.UndeadTotem;
    }

    protected override void SubscribeToOwnerEvents()
    {
        if (owner == null) return;

        // 订阅队伍中所有魔物的死亡事件，监测是否全队阵亡
        owner.team.ExecuteForAllMonsters(monster =>
        {
            monster.eventAggregator.Subscribe<MonsterDeathEventArgs>(OnMonsterDeath, 100);
        });
    }

    protected override void UnsubscribeFromOwnerEvents()
    {
        if (owner == null) return;
        // 取消订阅所有魔物的死亡事件
        owner.team.ExecuteForAllMonsters(monster =>
        {
            monster.eventAggregator.Unsubscribe<MonsterDeathEventArgs>(OnMonsterDeath);
        });
    }

    private void OnMonsterDeath(MonsterDeathEventArgs args)
    {
        //记录别的魔物的死亡状态，因为自己此时是没有死亡状态的，无法通过判断队伍是否全员阵亡来触发复活效果
        bool otherTeamMembersAllDead = true;
        owner.team.ExecuteForAllMonsters(monster =>
        {
            if (monster != args.who)
            {
                if (monster.isAlive)
                {
                    //只要有一个其他队员还活着，就不满足全队阵亡的条件
                    otherTeamMembersAllDead = false;
                }
            }
        });
        if (otherTeamMembersAllDead && !hasRevived)
        {
            args.tmpIsAlive = true;

            hasRevived = true;
            owner.team.ExecuteForAllMonsters(monster =>
            {
                // 复活并恢复50%最大生命值
                monster.isAlive = true;
                int reviveHealth = (int)(monster.maxHealth.Value() * ReviveHealthPercent);
                monster.health = reviveHealth;
                // 重置死亡相关状态（重新初始化Buff管理器）
                //monster.buffManager.Init();
                //monster.eventAggregator.ClearAllSubscribers();//清空事件订阅
            }, onlyAlive: false); // 包含已死亡魔物
        }
    }
}