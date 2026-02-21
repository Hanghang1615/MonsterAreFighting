using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColdAuraSkill : Skill, IActiveSkill<Team>
{
    private int[] probability = { 40, 50, 75 };

    public override string description =>
        $"【群体伤害/额外行动】敌方每只魔物都有{probability[skillLevel - 1]}%几率被施加一层冻结\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}" +
        $"【额外行动】:不会结束怪物的行动\n" +
        $"每回合每只怪物只能使用一次额外行动";

    public ColdAuraSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, SkillType.TeamAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 10, 10, 10 };
        skillName = "寒气";
        skillTypeName = Skills.ColdAuraSkill;
        factions.Add(Faction.Water);
        factions.Add(Faction.Atk);
        factions.Add(Faction.Freezing);
        isExtraAction = true;
    }

    public bool Execute(Team target)
    {
        if (!Check(target)) return false;

        target.ExecuteForAllMonsters((enemy) =>
        {
            if (owner.Lucky(probability[skillLevel - 1] * owner.luck.Value(), "为目标添加冻结减益"))
            {
                enemy.AddBuff(owner, BuffType.Freezing, addLevel: 1);
            }
        });

        return true;
    }
}