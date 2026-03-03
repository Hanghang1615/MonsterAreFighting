using System.Collections.Generic;
using UnityEngine;

public class BlazeBiteSkill : Skill, IActiveSkill<Monster>
{
    readonly float[] damageCoef = { 1.0f, 1.2f, 1.4f };
    readonly float[] burnAddProb = { 0.6f, 0.7f, 0.8f };
    readonly int[] burnAddLevel = { 2, 3, 4 };

    public override string description =>
        $"【单体伤害】对目标造成1次攻击力×{damageCoef[skillLevel - 1]}的[火系、物理]伤害\n" +
        $"若目标有着火debuff则添加1层流血debuff\n" +
        $"随后有{burnAddProb[skillLevel - 1] * 100}%概率为目标添加{burnAddLevel[skillLevel - 1]}层着火debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public BlazeBiteSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 4, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 40, 40, 40 };
        skillName = "烈焰撕咬";
        skillTypeName = Skills.BlazeBiteSkill;
        factions.Add(Faction.Speacial);
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        //计算基础伤害并攻击
        float finalDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(finalDamage, false, false, true, DamageType.Fire, DamageType.Physical);
        owner.Attack(target, damage);

        //目标有着火则添加流血
        int fireLevel = target.buffManager.GetBuff(BuffType.Fire).level;
        if (fireLevel > 0)
        {
            target.AddBuff(owner, BuffType.Bleeding, addLevel: 1, needPublish: false);
        }

        //概率添加着火debuff
        float prob = burnAddProb[skillLevel - 1] * owner.luck.Value();
        if (owner.Lucky(prob, "为目标添加着火减益"))
        {
            target.AddBuff(owner, BuffType.Fire, addLevel: burnAddLevel[skillLevel - 1], needPublish: false);
        }

        return true;
    }
}