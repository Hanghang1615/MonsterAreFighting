using System.Collections.Generic;
using UnityEngine;

public class SnowmanSpirit_Passive : Skill, IPassiveSkill
{
    readonly int[] freezeMaxAdd = { 1, 2, 2 };
    readonly int[] energyAdd = { 3, 4, 5 };

    public override string description =>
        "【被动】获得老化能力（每回合增加一层老化）\n" +
        "战斗开始时，使敌方魔物的冻结Debuff最大等级+" + $"{freezeMaxAdd[skillLevel - 1]}\n" +
        "每叠加2层老化时，获得" + $"{energyAdd[skillLevel - 1]}层能量buff\n" +
        $"该魔物自带2点经验值\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public SnowmanSpirit_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 6, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "雪人精神";
        skillTypeName = Skills.SnowmanSpirit_Passive;
        factions.Add(Faction.Speacial);
    }

    private void OnGrowingOld(MonsterOldEventArgs args)
    {
        if (args.who != owner)
            return;
        int level = args.who.buffManager.GetBuff(BuffType.Old).level;
        if (level > 0 && level % 2 == 0)
        {
            owner.AddBuff(null, BuffType.Energy, addLevel: energyAdd[skillLevel - 1], needPublish: false);
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null)
        {
            owner.OldMode = true;
            owner.team.other.ExecuteForAllMonsters((enemy) =>
            {
                enemy.buffManager.GetBuff(BuffType.Freezing).maxLevel += freezeMaxAdd[skillLevel - 1];
            });
            owner.eventAggregator.Subscribe<MonsterOldEventArgs>(OnGrowingOld);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            owner.OldMode = false;
            owner.eventAggregator.Unsubscribe<MonsterOldEventArgs>(OnGrowingOld);
            isSubscribe = false;
        }
    }
}