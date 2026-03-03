using System.Collections.Generic;
using UnityEngine;

public class SweepingAxeSkill : Skill, IActiveSkill<Team>
{
    readonly float[] damageCoef = { 1f, 1.2f, 1.5f };
    readonly float[] armorBreakProb = { 0.33f, 0.5f, 0.66f };

    public override string description =>
        $"【群体伤害】对敌方全体造成1次攻击力×{damageCoef[skillLevel - 1]}的[物理]伤害\n" +
        $"敌方每只魔物都有{armorBreakProb[skillLevel - 1] * 100}%概率被施加一层破甲\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public SweepingAxeSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, SkillType.TeamAtk, skillLevel)
    {
        magicExpend = new int[] { 55, 55, 55 };
        skillName = "横扫劈砍";
        skillTypeName = Skills.SweepingAxeSkill;
        factions.Add(Faction.Atk);
        factions.Add(Faction.Physical);
    }

    public bool Execute(Team target)
    {
        if (!Check(target)) return false;

        float finalDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(finalDamage, false, false, true, DamageType.Physical);

        target.ExecuteForAllMonsters(enemy =>
        {
            owner.Attack(enemy, damage);
            float prob = armorBreakProb[skillLevel - 1] * owner.luck.Value();
            if (owner.Lucky(prob, "为目标添加破甲减益"))
            {
                enemy.AddBuff(owner, BuffType.Brokendefense, addLevel: 1, needPublish: false);
            }
        });

        return true;
    }
}