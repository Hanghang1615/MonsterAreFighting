using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 火球术：对目标敌人造成2次自己攻击力x0.75点伤害，并添加1层着火debuff（单体伤害技能）
/// </summary>
public class TestSkill : Skill, ISkill<Monster>
{
    // 伤害系数（攻击力×0.75）
    private const float DAMAGE_COEF = 0.75f;
    // 攻击次数
    private const int ATTACK_COUNT = 2;
    // 消耗魔力值
    private const int MAGIC_COST = 25;

    // 构造函数：初始化技能基础信息（指定为单体伤害类型）
    public TestSkill(Monster owner)
        : base(owner, price: 150, level: 1, skillType: SkillType.SingleAtk) // 技能类型=SingleAtk（单体伤害）
    {
        this.owner = owner;
        this.magic = MAGIC_COST; // 设置技能消耗魔力
        this.description = $"【单体伤害】对目标造成2次攻击力×{DAMAGE_COEF}的火焰伤害，附加1层着火Debuff\n消耗魔力：{MAGIC_COST}\n解锁等级：{level}级";
        this.skillName = "测试技能";
    }

    /// <summary>
    /// 执行技能（实现ISkill接口，单体目标专用）
    /// </summary>
    /// <param name="target">技能目标（单个敌方魔物）</param>
    /// <returns>是否成功执行</returns>
    public bool Execute(Monster target)
    {
        // 1. 基础条件校验（复用你的Monster状态逻辑）
        if (!CheckCastCondition(target))
            return false;

        // 2. 消耗魔力（复用Monster的魔力消耗方法）
        owner.MagicExpend(magic);

        // 3. 2次火焰伤害（火焰属性，触发弱点/抗性）
        float singleDamage = owner.attack.Value() * DAMAGE_COEF;
        for (int i = 0; i < ATTACK_COUNT; i++)
        {
            Damage fireDamage = new Damage(singleDamage, false, false, true, DamageType.Fire);
            owner.Attack(target, fireDamage); // 复用Monster.Attack，自动计算闪避/防御/弱点
        }

        // 4. 添加1层着火Debuff（对应你的Fire_DeBuff和BuffType.fire）
        owner.AddBuff(owner, BuffType.fire, maxLevel_ADD: 0, times: -1); // 不提升最大等级，永久生效（可改times为持续回合）
        Debug.Log($"{target.mName} 被点燃！获得1层着火Debuff");

        return true;
    }

    /// <summary>
    /// 校验施法条件（抽取通用逻辑，便于维护）
    /// </summary>
    private bool CheckCastCondition(Monster target)
    {
        if (owner == null || !owner.isAlive)//自己存在且存活
        {
            return false;
        }
        if (target == null || !target.isAlive)//目标存在且存活
        {
            return false;
        }
        if (owner.magic < magic)//魔力值是否足够
        {
            return false;
        }
        return true;
    }
}