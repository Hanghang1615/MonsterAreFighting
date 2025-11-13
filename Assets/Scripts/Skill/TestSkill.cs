using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 火球术：对目标敌人造成2次自己攻击力x0.75点伤害，并添加1层着火debuff（单体伤害技能）
/// </summary>
public class TestSkill : Skill, IActiveSkill<Monster>
{
    private float[] damageCoef = { 0.9f, 0.95f, 1f };
    private int atkCount = 2;
    private const int MAGIC_COST = 40;
    public override string description
    {
        get
        {
            return $"【单体伤害】对目标造成{atkCount}次攻击力×{damageCoef[skillLevel - 1]}的无属性伤害\n"
             + $"当前等级：{skillLevel}|消耗魔力：{MAGIC_COST}\n"
             + "【我只是一个测试案例】";
        }
    }

    // 构造函数：初始化技能基础信息（指定为单体伤害类型）
    public TestSkill(Monster owner, int skillLevel = 1)
        : base(owner, 1615, Rarity.Green, 1, SkillType.SingleAtk, skillLevel) // 技能类型=SingleAtk（单体伤害）
    {
        this.owner = owner;
        this.magicExpend = MAGIC_COST; // 设置技能消耗魔力
        this.skillName = "测试技能";
    }

    /// <summary>
    /// 执行技能
    /// </summary>
    /// <param name="target">技能目标（单个敌方魔物）</param>
    /// <returns>是否成功执行</returns>
    public bool Execute(Monster target)
    {
        if (!Check(target))
            return false;

        owner.MagicExpend(magicExpend);

        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, DamageType.None);
        for (int i = 0; i < atkCount; i++)
        {
            owner.Attack(target, damage); // 复用Monster.Attack，自动计算闪避/防御/弱点
        }

        return true;
    }
}