using System.Collections.Generic;
using UnityEngine;

public class BlazeHowlSkill : Skill, IActiveSkill<Team>
{
    readonly float[] damageCoef = { 0.8f, 0.9f, 1.0f };
    readonly float[] baseBurnProb = { 0.5f, 0.6f, 0.7f };
    readonly int[] baseBurnLevel = { 2, 3, 3 };
    const float bleedProbBonus = 0.15f;
    const int bleedLevelBonus = 2;

    public override string description =>
        $"【群体伤害】对敌方全体造成1次攻击力×{damageCoef[skillLevel - 1]}的[火系、魔法]伤害\n" +
        $"{baseBurnProb[skillLevel - 1] * 100}%概率为每个目标添加{baseBurnLevel[skillLevel - 1]}层着火debuff\n" +
        $"对已有流血的目标，着火添加概率增加{bleedProbBonus * 100}%，层数+{bleedLevelBonus}\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public BlazeHowlSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 8, Rarity.Blue, SkillType.TeamAtk, skillLevel)
    {
        magicExpend = new int[] { 55, 55, 55 };
        skillName = "火海狂吠";
        skillTypeName = Skills.BlazeHowlSkill;
        factions.Add(Faction.Fire);
        factions.Add(Faction.Atk);
        factions.Add(Faction.Bleeding);
    }

    public bool Execute(Team target)
    {
        if (!Check(target)) return false;

        float finalDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(finalDamage, false, false, true, DamageType.Fire, DamageType.Magic);

        target.ExecuteForAllMonsters(enemy =>
        {
            //造成伤害
            owner.Attack(enemy, damage);

            //计算着火添加概率和层数
            float finalProb = baseBurnProb[skillLevel - 1];
            int finalLevel = baseBurnLevel[skillLevel - 1];

            if (enemy.buffManager.GetBuff(BuffType.Bleeding).level > 0)
            {
                finalProb += bleedProbBonus;
                finalLevel += bleedLevelBonus;
            }

            //概率添加着火debuff
            float prob = finalProb * owner.luck.Value();
            if (owner.Lucky(prob, "为目标添加着火减益"))
            {
                enemy.AddBuff(owner, BuffType.Fire, addLevel: finalLevel, needPublish: false);
            }
        });

        return true;
    }
}