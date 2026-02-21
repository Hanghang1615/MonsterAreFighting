using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowSnowballSkill : Skill, IActiveSkill<Monster>
{
    private float[] damageRatePerOld = { 0.1f, 0.12f, 0.15f };
    private float[] baseDamageCoef = { 1f, 1f, 1f };

    public override string description =>
        $"【单体伤害】对目标造成1次攻击力×{baseDamageCoef[skillLevel - 1]}的[水系、物理]伤害\n" +
        $"每层老化为此技能增加{damageRatePerOld[skillLevel - 1] * 100}%的伤害\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public ThrowSnowballSkill(Monster owner, int skillLevel = 1)
    : base(owner, price: 6, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 45, 45, 45 };
        skillName = "投掷雪球";
        skillTypeName = Skills.ThrowSnowballSkill;
        factions.Add(Faction.Speacial);
        factions.Add(Faction.Water);
        factions.Add(Faction.Physical);
        typeToAI = BuffSkillTypeAI.Other;
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        //自身老化层数
        int oldLevel = owner.buffManager.GetBuff(BuffType.Old).level;
        //基础伤害
        float baseDamage = owner.attack.Value() * baseDamageCoef[skillLevel - 1];
        //计算老化增伤：基础伤害 × 老化层数 × 每级增伤比例
        float oldDamage = baseDamage * oldLevel * damageRatePerOld[skillLevel - 1];
        //最终伤害
        float finalDamage = baseDamage + oldDamage;

        Damage damage = new Damage(finalDamage, false, false, true, DamageType.Water, DamageType.Physical);
        owner.Attack(target, damage);

        return true;
    }
}