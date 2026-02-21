using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrostArrowSkill : Skill, IActiveSkill<Monster>
{
    private float[] damageCoef = { 0.5f, 0.6f, 0.5f };
    private int[] atkCount = { 3, 3, 4 };
    private int[] probability = { 60, 70, 80 };
    private int[] addBuffLevel = { 2, 3, 3 };

    public override string description =>
        $"【单体伤害】对目标造成{atkCount[skillLevel - 1]}次攻击力×{damageCoef[skillLevel - 1]}的[水系、物理]伤害\n" +
        $"{probability[skillLevel - 1]}%概率为目标添加{addBuffLevel[skillLevel - 1]}层冻伤debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public FrostArrowSkill(Monster owner, int skillLevel = 1)
    : base(owner, price: 5, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 45, 45, 45 };
        skillName = "寒冰箭";
        skillTypeName = Skills.FrostArrowSkill;
        factions.Add(Faction.Atk);
        factions.Add(Faction.Water);
        factions.Add(Faction.Frostbite);
        factions.Add(Faction.Physical);
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, false, false, true, DamageType.Water, DamageType.Physical);
        for (int i = 0; i < atkCount[skillLevel - 1]; i++)
        {
            owner.Attack(target, damage);
        }

        //一定概率添加一层冻伤debuff
        if (owner.Lucky(probability[skillLevel - 1] * (owner.luck - target.luck + 1), "为目标添加冻伤减益"))
        {
            target.AddBuff(owner, BuffType.Frostbite, addBuffLevel[skillLevel - 1]);
        }
        return true;
    }
}
