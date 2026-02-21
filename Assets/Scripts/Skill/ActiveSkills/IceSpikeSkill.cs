using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceSpikeSkill : Skill, IActiveSkill<Monster>
{
    private int[] atkCount = { 2, 2, 3 };
    private float[] damageCoef = { 0.8f, 0.85f, 0.7f };

    public override string description =>
        $"【单体伤害】对目标造成{atkCount[skillLevel - 1]}次攻击力×[{damageCoef[skillLevel - 1]}]的[水系、物理]伤害\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public IceSpikeSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 55, 55, 55 };
        skillName = "冰刺";
        skillTypeName = Skills.IceSpikeSkill;
        factions.Add(Faction.Atk);
        factions.Add(Faction.Water);
        factions.Add(Faction.Physical);

    }

    /// <summary>
    /// 执行技能效果
    /// </summary>
    /// <param name="target">目标魔物</param>
    /// <returns>技能执行成功返回true</returns>
    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, DamageType.Water, DamageType.Physical);
        for (int i = 0; i < atkCount[skillLevel - 1]; i++)
        {
            owner.Attack(target, damage);
        }

        return true;
    }
}