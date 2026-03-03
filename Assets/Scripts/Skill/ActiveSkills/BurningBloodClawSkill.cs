using System.Collections.Generic;
using UnityEngine;

public class BurningBloodClawSkill : Skill, IActiveSkill<Monster>
{
    readonly float[] damageCoef = { 0.7f, 0.75f, 0.8f };

    public override string description =>
        $"【单体伤害】对目标造成2次攻击力×{damageCoef[skillLevel - 1]}的[火系、物理]伤害\n" +
        $"对目标添加1层流血debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public BurningBloodClawSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 45, 45, 45 };
        skillName = "焚血爪击";
        skillTypeName = Skills.BurningBloodClawSkill;
        factions.Add(Faction.Fire);
        factions.Add(Faction.Atk);
        factions.Add(Faction.Bleeding);
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, false, false, true, DamageType.Fire, DamageType.Physical);

        // 造成2次伤害
        for (int i = 0; i < 2; i++)
        {
            owner.Attack(target, damage);
        }

        // 添加1层流血debuff
        target.AddBuff(owner, BuffType.Bleeding, addLevel: 1, needPublish: false);

        return true;
    }
}