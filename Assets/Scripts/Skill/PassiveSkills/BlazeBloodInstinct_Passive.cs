using System.Collections.Generic;
using UnityEngine;

public class BlazeBloodInstinct_Passive : Skill, IPassiveSkill
{
    readonly int[] fireMaxAdd = { 5, 10, 10 };
    readonly int[] healPerBleed = { 10, 15, 20 };

    public override string description =>
        $"【被动】战斗开始时，使敌方魔物的着火debuff最大等级+{fireMaxAdd[skillLevel - 1]}\n" +
        $"回合结束时，恢复敌方流血总层数×{healPerBleed[skillLevel - 1]}点生命值\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public BlazeBloodInstinct_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 4, Rarity.Green, SkillType.Passive, skillLevel)
    {
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "炎血本能";
        skillTypeName = Skills.BlazeBloodInstinct_Passive;
        factions.Add(Faction.Speacial);
    }

    private void OnMonsterRoundEnd(MonsterRoundEndEventArgs args)
    {
        if (owner.team.other == null || owner.team.other.AllIsDead()) return;

        int totalBleedLevel = 0;
        owner.team.other.ExecuteForAllMonsters(enemy =>
        {
            totalBleedLevel += enemy.buffManager.GetBuff(BuffType.Bleeding).level;
        });

        if (totalBleedLevel > 0)
        {
            float healValue = totalBleedLevel * healPerBleed[skillLevel - 1];
            owner.Heal(owner, healValue, needPublish: false);
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null)
        {
            // 提升敌方着火debuff最大等级
            owner.team.other?.ExecuteForAllMonsters(enemy =>
            {
                enemy.buffManager.GetBuff(BuffType.Fire).maxLevel += fireMaxAdd[skillLevel - 1];
            });

            owner.eventAggregator.Subscribe<MonsterRoundEndEventArgs>(OnMonsterRoundEnd);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            owner.eventAggregator.Unsubscribe<MonsterRoundEndEventArgs>(OnMonsterRoundEnd);
            isSubscribe = false;
        }
    }
}