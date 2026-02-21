using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColdGrowthSkill : Skill, IActiveSkill<Monster>
{
    private float[] baseDamageCoef = { 0.6f, 0.7f, 0.8f };
    private int[] needOldLevel = { 6, 5, 4 };
    private float[] extraDamageCoef = { 1f, 1.2f, 1.5f };

    public override string description =>
        $"【单体伤害】对目标造成2次攻击力×{baseDamageCoef[skillLevel - 1]}的[水系、魔法]伤害\n" +
        $"若自身老化层数小于{needOldLevel[skillLevel - 1]}则为自己添加1层老化\n" +
        $"否则额外造成1次攻击力×{extraDamageCoef[skillLevel - 1]}的[水系、魔法]伤害\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public ColdGrowthSkill(Monster owner, int skillLevel = 1)
    : base(owner, price: 8, Rarity.Blue, SkillType.SingleAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 55, 55, 55 };
        skillName = "寒冷生长";
        skillTypeName = Skills.ColdGrowthSkill;
        factions.Add(Faction.Water);
        factions.Add(Faction.Old);
        typeToAI = BuffSkillTypeAI.Other;
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        //基础伤害
        Damage baseDamage = new Damage(owner.attack.Value() * baseDamageCoef[skillLevel - 1], false, false, true, DamageType.Water, DamageType.Magic);

        for (int i = 0; i < 2; i++)
        {
            owner.Attack(target, baseDamage);
        }

        int oldLevel = owner.buffManager.GetBuff(BuffType.Old).level;
        if (oldLevel < needOldLevel[skillLevel - 1])
        {
            //老化层数不足，为自身添加1层老化
            owner.AddBuff(owner, BuffType.Old, addLevel: 1, needPublish: false);
        }
        else
        {
            //老化层数达标，造成1次额外伤害
            Damage extraDamage = new Damage(owner.attack.Value() * extraDamageCoef[skillLevel - 1], false, false, true, DamageType.Water, DamageType.Magic);
            owner.Attack(target, extraDamage);
        }

        return true;
    }
}