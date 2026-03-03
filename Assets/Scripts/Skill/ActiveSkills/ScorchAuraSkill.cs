using System.Collections.Generic;
using UnityEngine;

public class ScorchAuraSkill : Skill, IActiveSkill<Team>
{
    readonly float[] damageCoef = { 0.7f, 0.8f, 0.9f };
    readonly float[] burnDamageBonus = { 0.1f, 0.15f, 0.2f };
    readonly int[] addBurnLevel = { 2, 3, 5 };

    public override string description =>
        $"【群体伤害】对敌方全体造成1次攻击力×{damageCoef[skillLevel - 1]}的[火系、魔法]伤害\n" +
        $"对处于燃烧状态的目标，伤害提升{burnDamageBonus[skillLevel - 1] * 100}%\n" +
        $"为敌方每个敌人添加{addBurnLevel[skillLevel - 1]}层着火\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public ScorchAuraSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, SkillType.TeamAtk, skillLevel)
    {
        magicExpend = new int[] { 50, 50, 50 };
        skillName = "炎热火环";
        skillTypeName = Skills.ScorchAuraSkill;
        factions.Add(Faction.Fire);
        factions.Add(Faction.Atk);
        factions.Add(Faction.Burn);
    }

    public bool Execute(Team target)
    {
        if (!Check(target)) return false;

        float baseDamage = owner.attack.Value() * damageCoef[skillLevel - 1];

        target.ExecuteForAllMonsters(enemy =>
        {
            // 计算最终伤害（燃烧状态加成）
            float finalDamage = baseDamage;
            if (enemy.buffManager.GetBuff(BuffType.Fire).level > 0)
            {
                finalDamage *= (1 + burnDamageBonus[skillLevel - 1]);
            }

            // 造成火系魔法伤害
            Damage damage = new Damage(finalDamage, false, false, true, DamageType.Fire, DamageType.Magic);
            owner.Attack(enemy, damage);

            // 为目标添加着火debuff
            enemy.AddBuff(owner, BuffType.Fire, addLevel: addBurnLevel[skillLevel - 1], needPublish: false);
        });

        return true;
    }
}