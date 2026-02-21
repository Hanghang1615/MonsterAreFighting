using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class IceScorchSkill : Skill, IActiveSkill<Monster>
{
    private float[] damageCoef = { 0.8f, 0.85f, 0.9f };
    private int atkCount = 2;
    private int[] addBuffLevel = { 4, 5, 6 };
    public override string description =>
        $"【单体伤害】对目标造成{atkCount}次攻击力×{damageCoef[skillLevel - 1]}的[水系、魔法]伤害\n" +
        $"为目标添加{addBuffLevel[skillLevel - 1]}层霜冻debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public IceScorchSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 8, Rarity.Blue, SkillType.SingleAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 65, 60, 55 };// 魔力消耗
        skillName = "冰灼";
        skillTypeName = Skills.IceScorchSkill;
        factions.Add(Faction.Atk);
        factions.Add(Faction.Water);
        factions.Add(Faction.Frostbite);
    }

    /// <summary>
    /// 执行技能
    /// </summary>
    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, false, false, true, DamageType.Water, DamageType.Magic);
        for (int i = 0; i < atkCount; i++)
        {
            owner.Attack(target, damage);
        }

        target.AddBuff(owner, BuffType.Frostburn, addBuffLevel[skillLevel - 1]);

        return true;
    }
}
