using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerfulFreeze_Passive : Skill, IPassiveSkill
{
    public int[] debuffLevel = { 2, 3, 4 };

    public override string description =>
        "【被动】为敌方添加冻结减益时" +
        $"将额外添加{debuffLevel[skillLevel - 1]}级冻伤减益\n" +
        $"当前等级：{skillLevel}|无法主动释放";


    public PowerfulFreeze_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price : 4, Rarity.Blue, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "强效冰冻";
        skillTypeName = Skills.PowerfulFreeze_Passive;
        factions.Add(Faction.Water);
        factions.Add(Faction.Atk);
        factions.Add(Faction.Freezing);
    }

    private void OnFreezingAdd(MonsterAddBuffEventArgs args)
    {
        if (args.cause == owner && args.type == BuffType.Freezing)
        {
            args.who.AddBuff(null, BuffType.Frostbite, addLevel: debuffLevel[skillLevel - 1]);
        }
    }

    public void OnBattleStart()
    {
        owner.team.other.ExecuteForAllMonsters((monster) =>
        {
            monster.eventAggregator.Subscribe<MonsterAddBuffEventArgs>(OnFreezingAdd);
        });
    }
    public void OnBattleEnd()
    {
        
    }
}
