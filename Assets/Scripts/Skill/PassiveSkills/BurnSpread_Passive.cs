using System.Collections.Generic;
using UnityEngine;

public class BurnSpread_Passive : Skill, IPassiveSkill
{
    readonly int[] burnLevelThreshold = { 6, 5, 5 };
    readonly int[] spreadBurnLevel = { 1, 1, 2 };

    public override string description =>
        $"【被动】敌方回合结束时若着火debuff层数达到{burnLevelThreshold[skillLevel - 1]}层及以上时\n" +
        $"向随机敌方魔物传递{spreadBurnLevel[skillLevel - 1]}层着火debuff\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public BurnSpread_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 4, Rarity.Green, SkillType.Passive, skillLevel)
    {
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "燃焰蔓延";
        skillTypeName = Skills.BurnSpread_Passive;
        factions.Add(Faction.Fire);
        factions.Add(Faction.Burn);
    }

    private void OnEnemyRoundEnd(MonsterRoundEndEventArgs args)
    {
        if (owner.team.other == null || owner.team.other.AllIsDead()) return;

        //筛选着火层数达标的敌方魔物
        List<Monster> qualifiedEnemies = owner.team.other.GetMonsters(enemy =>
            enemy.buffManager.GetBuff(BuffType.Fire).level >= burnLevelThreshold[skillLevel - 1]
        );

        if (qualifiedEnemies.Count == 0) return;

        foreach (var sourceEnemy in qualifiedEnemies)
        {
            // 随机选择一个其他敌方魔物作为目标（排除自身）
            List<Monster> targetCandidates = owner.team.other.GetMonsters(enemy => enemy != sourceEnemy);

            if (targetCandidates.Count == 0) return;

            Monster targetEnemy = targetCandidates[UnityEngine.Random.Range(0, targetCandidates.Count)];
            // 传递着火debuff
            targetEnemy.AddBuff(null, BuffType.Fire, addLevel: spreadBurnLevel[skillLevel - 1], needPublish: false);
        }

    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null)
        {
            // 订阅所有敌方魔物的回合结束事件
            owner.team.other?.ExecuteForAllMonsters(enemy =>
            {
                enemy.eventAggregator.Subscribe<MonsterRoundEndEventArgs>(OnEnemyRoundEnd);
            });
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null && owner.team.other != null)
        {
            // 取消所有敌方魔物的事件订阅
            owner.team.other.ExecuteForAllMonsters(enemy =>
            {
                enemy.eventAggregator.Unsubscribe<MonsterRoundEndEventArgs>(OnEnemyRoundEnd);
            });
            isSubscribe = false;
        }
    }
}