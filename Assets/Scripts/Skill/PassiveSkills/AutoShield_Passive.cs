using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoShield_Passive : Skill, IPassiveSkill
{
    public float[] shieldRate = { 0.2f, 0.3f, 0.5f };

    public override string description =>
        "【被动】为队友添加护盾时" +
        $"给自己添加本次护盾值的{shieldRate[skillLevel - 1] * 100}%\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public AutoShield_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 5, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "自动护盾";
        skillTypeName = Skills.AutoShield_Passive;
        factions.Add(Faction.None);
        factions.Add(Faction.Shield);
    }

    private void OnAddShield(MonsterAddSheilEventArgs args)
    {
        if (args.cause == owner)
        {
            float selfShield = args.sheil * shieldRate[skillLevel - 1];
            owner.AddShield(owner, selfShield, false);
        }
    }

    public void OnBattleStart()
    {
        owner.team.ExecuteForAllMonsters((m) =>
        {
            m.eventAggregator.Subscribe<MonsterAddSheilEventArgs>(OnAddShield);
        });
    }

    public void OnBattleEnd()
    {
        owner.team.ExecuteForAllMonsters((m) =>
        {
            m.eventAggregator.Unsubscribe<MonsterAddSheilEventArgs>(OnAddShield);
        });
    }
}