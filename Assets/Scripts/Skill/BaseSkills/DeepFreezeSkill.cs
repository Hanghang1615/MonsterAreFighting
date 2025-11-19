using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class DeepFreezeSkill : Skill, IActiveSkill<Monster>
{
    private float damageCoef = 0.25f;
    private int[] atkCount = { 5, 6, 7 };
    private int[] probability = { 30, 35, 40 };
    private const int MAGIC_COST = 70;
    private int[] addBuffLevel = { 3, 4, 5 };
    public override string description =>
        $"【单体伤害】对目标造成{atkCount[skillLevel - 1]}次攻击力×{damageCoef}的[水系、魔法]伤害\n" +
        $"对目标添加{addBuffLevel[skillLevel - 1]}层冻伤debuff" +
        $"每一击都有{probability[skillLevel - 1]}%概率为目标添加1层冻结debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MAGIC_COST}";

    public DeepFreezeSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 8, Rarity.Blue, unlockLevel: 3, SkillType.SingleAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = MAGIC_COST; // 设置技能消耗魔力
        skillName = "深度冻结";
        skillTypeName = Skills.DeepFreezeSkill;
        factions.Add(Faction.Atk);
        factions.Add(Faction.Water);
    }

    /// <summary>
    /// 执行技能
    /// </summary>
    /// <param name="target">目标</param>
    /// <returns></returns>
    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        owner.MagicExpend(magicExpend);//消耗魔力

        float singleDamage = owner.attack.Value() * damageCoef;
        Damage damage = new Damage(singleDamage, false, false, true, DamageType.Water, DamageType.Magic);

        target.AddBuff(owner, BuffType.Frostbite, addBuffLevel[skillLevel - 1]);
        for (int i = 0; i < atkCount[skillLevel - 1]; i++)
        {
            owner.Attack(target, damage);

            //每一击都有概率添加一层冻结debuff
            if (owner.Lucky(probability[skillLevel - 1] * (owner.luck - target.luck + 1), "为目标添加冻结减益"))
            {
                target.AddBuff(owner, BuffType.Freezing);
            }
        }
        return true;
    }
}
