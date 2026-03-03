using System.Collections.Generic;
using UnityEngine;

public class BloodyWhirlSkill : Skill, IActiveSkill<Monster>
{
    readonly float[] damageCoef = { 1f, 1.1f, 1.3f };
    readonly float[] critBleedProb = { 0.8f, 0.9f, 1f };
    const float bleedDamageBonus = 0.2f; // 每层流血额外20%伤害

    public override string description =>
        $"【单体伤害】对目标造成1次攻击力×{damageCoef[skillLevel - 1]}的【物理】伤害\n" +
        $"目标每有1层流血，此技能伤害+{bleedDamageBonus * 100}%\n" +
        $"暴击时有{critBleedProb[skillLevel - 1] * 100}%概率为目标添加1层流血\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public BloodyWhirlSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 8, Rarity.Blue, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 50, 50, 50 };
        skillName = "血旋斧";
        skillTypeName = Skills.BloodyWhirlSkill;
        factions.Add(Faction.Atk);
        factions.Add(Faction.Physical);
        factions.Add(Faction.Bleeding);
        factions.Add(Faction.Crit);
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        // 计算基础伤害与流血层数加成
        int bleedLevel = target.buffManager.GetBuff(BuffType.Bleeding).level;
        float damageBonus = 1 + (bleedLevel * bleedDamageBonus);
        float finalDamage = owner.attack.Value() * damageCoef[skillLevel - 1] * damageBonus;

        Damage damage = new Damage(finalDamage, false, false, true, DamageType.Physical);

        owner.Attack(target, damage);

        // 暴击后概率添加流血
        if (damage.isCrit)
        {
            float prob = critBleedProb[skillLevel - 1] * owner.luck.Value();
            if (owner.Lucky(prob, "暴击后添加流血减益"))
            {
                target.AddBuff(owner, BuffType.Bleeding, addLevel: 1, needPublish: false);
            }
        }

        return true;
    }
}