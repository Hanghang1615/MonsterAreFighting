using System.Collections.Generic;
using UnityEngine;

public class CombustStrikeSkill : Skill, IActiveSkill<Monster>
{
    readonly float[] damageCoef = { 0.9f, 1.1f, 1.3f };
    readonly int[] firelevel = { 2, 3, 5 };

    public override string description =>
        $"【单体伤害】对目标造成1次攻击力×{damageCoef[skillLevel - 1]}的[火系、魔法]伤害\n" +
        $"对目标施加{firelevel[skillLevel - 1]}层着火\n" +
        $"触发目标身上的着火debuff并且不衰减层数\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public CombustStrikeSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 40, 40, 40 };
        skillName = "燃爆打击";
        skillTypeName = Skills.CombustStrikeSkill;
        factions.Add(Faction.Fire);
        factions.Add(Faction.Atk);
        factions.Add(Faction.Burn);
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        //造成基础火系魔法伤害
        float baseDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage magicDamage = new Damage(baseDamage, false, false, true, DamageType.Fire, DamageType.Magic);
        owner.Attack(target, magicDamage);
        target.AddBuff(owner, BuffType.Fire, addLevel: firelevel[skillLevel - 1]);
        //触发着火debuff效果（不衰减层数）
        Fire_DeBuff fire = target.buffManager.GetBuff(BuffType.Fire) as Fire_DeBuff;
        if (fire.level > 0)
        {
            
            float totalDamage = fire.level * fire.baseDamageValue;
            float healthDamage = totalDamage;

            //对护盾造成双倍伤害处理
            if (target.shield > 0)
            {
                float shieldNeed = target.shield;
                float shieldDamageBase = Mathf.Min(totalDamage, shieldNeed / 2);
                float actualShieldDamage = shieldDamageBase * 2;

                //计算护盾伤害（无视防御、不可闪避、不发布事件）
                Damage shieldDamage = new Damage(actualShieldDamage, true, false, false, DamageType.Fire, DamageType.Debuff);
                target.Hurt(Attacker.Instance, shieldDamage, false);

                //剩余伤害转为生命值伤害
                healthDamage = totalDamage - shieldDamageBase;
            }

            //剩余伤害打击生命值（无视防御、不可闪避、不发布事件）
            if (healthDamage > 0)
            {
                Damage healthDamageData = new Damage(healthDamage, true, false, false, DamageType.Fire, DamageType.Debuff);
                target.Hurt(Attacker.Instance, healthDamageData, false);
            }
        }

        return true;
    }
}