using System.Collections.Generic;
using UnityEngine;

public class IceCoreDetonate_Passive : Skill, IPassiveSkill
{
    readonly int[] needOldLevel = { 10, 8, 6 };

    public override string description =>
        "【被动】获得老化能力（每回合增加一层老化）\n" +
        $"回合结束时，若自身老化层数达到{needOldLevel[skillLevel - 1]}层\n" +
        $"为随机敌人添加1层冻结\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public IceCoreDetonate_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 5, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "冰核爆破";
        skillTypeName = Skills.IceCoreDetonate_Passive;
        factions.Add(Faction.Water);
        factions.Add(Faction.Old);
        factions.Add(Faction.Freezing);
    }

    private void OnOwnerRoundEnd(MonsterRoundEndEventArgs args)
    {
        if (args.who != owner) return;

        int oldLevel = owner.buffManager.GetBuff(BuffType.Old).level;
        if (oldLevel >= needOldLevel[skillLevel - 1])
        {
            Monster randomEnemy = owner.team.other.GetRandomMonster();
            randomEnemy?.AddBuff(owner, BuffType.Freezing, addLevel: 1);
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null)
        {
            owner.OldMode = true;
            owner.eventAggregator.Subscribe<MonsterRoundEndEventArgs>(OnOwnerRoundEnd);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            owner.OldMode = false;
            owner.eventAggregator.Unsubscribe<MonsterRoundEndEventArgs>(OnOwnerRoundEnd);
            isSubscribe = false;
        }
    }
}