using System.Collections.Generic;
using UnityEngine;

public class FatalCleaveSkill : Skill, IActiveSkill<Monster>
{
    readonly float[] damageCoef = { 0.7f, 0.75f, 0.85f };

    public override string description =>
        $"【单体伤害】对目标造成3次攻击力×{damageCoef[skillLevel - 1]}的[物理]伤害\n" +
        $"每次暴击都为目标添加1层流血\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public FatalCleaveSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 8, Rarity.Blue, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 55, 55, 55 };
        skillName = "致命劈砍";
        skillTypeName = Skills.FatalCleaveSkill;
        factions.Add(Faction.Physical);
        factions.Add(Faction.Atk);
        factions.Add(Faction.Crit);
        factions.Add(Faction.Bleeding);
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, false, false, true, DamageType.Physical);

        for (int i = 0; i < 3; i++)
        {
            owner.Attack(target, damage);

            // 若触发暴击，为目标添加1层流血
            if (damage.isCrit)
            {
                target.AddBuff(owner, BuffType.Bleeding, addLevel: 1);
            }
        }

        return true;
    }
}