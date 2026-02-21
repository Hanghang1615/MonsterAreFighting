using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnowUponFrost_Passive : Skill, IPassiveSkill
{
    int[] bufflevel = { 10, 9, 8 };
    public override string description =>
        "【被动】自身回合结束时" +
        $"若敌方目标冻伤层数大于{bufflevel[skillLevel - 1]}，为其添加1层冻结减益\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public SnowUponFrost_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 5, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "雪上加霜";
        skillTypeName = Skills.SnowUponFrost_Passive;
        factions.Add(Faction.Water);
        factions.Add(Faction.Atk);
        factions.Add(Faction.Frostbite);
    }

    private void OnOwnerRoundEnd(MonsterRoundEndEventArgs args)
    {
        if (args.who != owner) return;

        owner.team.other.ExecuteForAllMonsters((enemy) =>
        {
            int frostbiteLevel = enemy.buffManager.GetBuff(BuffType.Frostbite).level;
            if (frostbiteLevel > bufflevel[skillLevel - 1]) 
            {
                enemy.AddBuff(owner, BuffType.Freezing, addLevel: 1);
            }
        });
    }

    public void OnBattleStart()
    {
        owner.eventAggregator.Subscribe<MonsterRoundEndEventArgs>(OnOwnerRoundEnd);
    }

    public void OnBattleEnd()
    {
        owner.eventAggregator.Unsubscribe<MonsterRoundEndEventArgs>(OnOwnerRoundEnd);
    }
}