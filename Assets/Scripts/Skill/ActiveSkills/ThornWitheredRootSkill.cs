using System.Collections.Generic;
using UnityEngine;

public class ThornWitheredRootSkill : Skill, IActiveSkill<Monster>
{
    const float damageCoef = 1.3f;
    const int addThornLevel = 1;

    public override string description =>
        $"【单体伤害】对目标造成1次攻击力×{damageCoef}的[土系、魔法]伤害\n" +
        $"并为目标添加{addThornLevel}层荆棘Debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public ThornWitheredRootSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 15, Rarity.Gold, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 40, 40, 40 };
        skillName = "荆棘枯根";
        skillTypeName = Skills.ThornWitheredRootSkill;
        factions.Add(Faction.Speacial);
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float finalDamage = owner.attack.Value() * damageCoef;
        Damage damage = new Damage(finalDamage, false, false, true, DamageType.Dirt, DamageType.Magic);
        owner.Attack(target, damage);

        target.AddBuff(owner, BuffType.Thistle, addLevel: addThornLevel, needPublish: false);

        return true;
    }
}