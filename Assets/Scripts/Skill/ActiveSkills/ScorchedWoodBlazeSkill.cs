using System.Collections.Generic;
using UnityEngine;

public class ScorchedWoodBlazeSkill : Skill, IActiveSkill<Monster>
{
    const float damageCoef = 1.3f;
    const int addFireLevel = 5;

    public override string description =>
        $"【单体伤害】对目标造成1次攻击力×{damageCoef}的[火系、魔法]伤害\n" +
        $"并为目标添加{addFireLevel}层着火debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public ScorchedWoodBlazeSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 15, Rarity.Gold, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 40, 40, 40 };
        skillName = "焦木焚焰";
        skillTypeName = Skills.ScorchedWoodBlazeSkill;
        factions.Add(Faction.Speacial);
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float finalDamage = owner.attack.Value() * damageCoef;
        Damage damage = new Damage(finalDamage, false, false, true, DamageType.Fire, DamageType.Magic);
        owner.Attack(target, damage);

        target.AddBuff(owner, BuffType.Fire, addLevel: addFireLevel, needPublish: false);

        return true;
    }
}