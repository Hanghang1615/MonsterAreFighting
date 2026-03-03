using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceCrystalInvocationSkill : Skill, IActiveSkill<Monster>
{
    private int[] healCoef = { 3, 4, 5 };
    private int baseHeal = 30;

    public override string description =>
        $"【单体增益/额外行动】为目标治疗敌方冻伤总层数×{healCoef[skillLevel - 1]}+{baseHeal}点生命值\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}" +
        $"【额外行动】:不会结束怪物的行动\n" +
        $"每回合每只怪物只能使用一次额外行动";

    public IceCrystalInvocationSkill(Monster owner, int skillLevel = 1)
    : base(owner, price: 8, Rarity.Blue, SkillType.SingleBuff, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 20, 20, 20 };
        skillName = "冰晶祈愿";
        skillTypeName = Skills.IceCrystalInvocationSkill;
        factions.Add(Faction.Water);
        factions.Add(Faction.Cure);
        factions.Add(Faction.Frostbite);
        isExtraAction = true;
        typeToAI = BuffSkillTypeAI.Cure;
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        int enemyFrostbiteTotal = 0;
        owner.team.other.ExecuteForAllMonsters((enemy) =>
        {
            enemyFrostbiteTotal += enemy.buffManager.GetBuff(BuffType.Frostbite).level;
        });

        float healValue = enemyFrostbiteTotal * healCoef[skillLevel - 1] + baseHeal;
        target.Heal(owner, healValue);

        return true;
    }
}