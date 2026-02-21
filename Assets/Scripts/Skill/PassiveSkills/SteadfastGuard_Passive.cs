using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteadfastGuard_Passive : Skill, IPassiveSkill
{
    public float[] shieldCoef = { 0.7f, 0.9f, 1.2f };

    public override string description =>
        "【被动】战斗开始时为每个生命不满的队友添加防御力×" +
        $"{shieldCoef[skillLevel - 1]}点护盾\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public SteadfastGuard_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 5, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "坚守";
        skillTypeName = Skills.SteadfastGuard_Passive;
        factions.Add(Faction.None);
        factions.Add(Faction.Shield);
    }

    public void OnBattleStart()
    {
        owner.team.ExecuteForAllMonsters((teammate) =>
        {
            if (teammate.health < teammate.maxHealth.ValueI())
            {
                float shieldValue = owner.defense.Value() * shieldCoef[skillLevel - 1];
                teammate.AddShield(owner, shieldValue);
            }
        });
    }

    public void OnBattleEnd()
    {

    }
}