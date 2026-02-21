using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColdCurseImprintSkill : Skill, IActiveSkill<Monster>
{
    private float[] damageCoef = { 1.5f, 1.8f, 2.2f };
    private int[] frostbiteLevel = { 2, 3, 5 };
    private int[] freezingLevel = { 1, 1, 1 };

    public override string description =>
        $"【单体伤害】造成1次攻击力×{damageCoef[skillLevel - 1]}的[水系、魔法]伤害\n" +
        $"为目标施加{freezingLevel[skillLevel - 1]}层冻结和{frostbiteLevel[skillLevel - 1]}层冻伤debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public ColdCurseImprintSkill(Monster owner, int skillLevel = 1)
    : base(owner, price: 8, Rarity.Blue, SkillType.SingleAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 55, 55, 55 };
        skillName = "寒咒刻印";
        skillTypeName = Skills.ColdCurseImprintSkill;
        factions.Add(Faction.Water);
        factions.Add(Faction.Atk);
        factions.Add(Faction.Frostbite);
        factions.Add(Faction.Freezing);
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, false, false, true, DamageType.Water, DamageType.Magic);

        owner.Attack(target, damage);

        target.AddBuff(owner, BuffType.Freezing, freezingLevel[skillLevel - 1]);
        target.AddBuff(owner, BuffType.Frostbite, frostbiteLevel[skillLevel - 1]);

        return true;
    }
}