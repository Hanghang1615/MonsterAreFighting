using System.Collections.Generic;
using UnityEngine;

public class AxeSwingSkill : Skill, IActiveSkill<Monster>
{
    readonly float[] damageCoef = { 1.1f, 1.2f, 1.3f };
    readonly float[] Probability = { 0.2f, 0.25f, 0.33f };

    public override string description =>
        $"【单体伤害】对目标造成1次攻击力×{damageCoef[skillLevel - 1]}的[物理、无属性]伤害\n" +
        $"有{Probability[skillLevel - 1] * 100}%+暴击率({owner.critRate.baseValue * 100})%概率为目标添加1层流血\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public AxeSwingSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 4, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 35, 35, 35 };
        skillName = "野蛮挥砍";
        skillTypeName = Skills.AxeSwingSkill;
        factions.Add(Faction.Speacial);
        typeToAI = BuffSkillTypeAI.Other;
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float finalDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(finalDamage, false, false, true, DamageType.Physical, DamageType.None);
        owner.Attack(target, damage);
        float prob = (Probability[skillLevel - 1] + owner.critRate.baseValue) * owner.luck.Value();
        if (owner.Lucky(prob, "为目标添加流血减益"))
        {
            target.AddBuff(owner, BuffType.Bleeding, addLevel: 1);
        }

        return true;
    }
}