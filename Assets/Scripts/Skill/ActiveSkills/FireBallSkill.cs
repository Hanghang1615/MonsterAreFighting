using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBallSkill : Skill, IActiveSkill<Monster>
{


    private float[] damageCoef = { 0.7f, 0.75f, 0.8f };
    private int atkCount = 2;
    private int[] probability = { 50, 65, 80 };
    private int[] addBuffLevel = { 2, 3, 4 };
    public override string description =>
        $"【单体伤害】对目标造成{atkCount}次攻击力×{damageCoef[skillLevel - 1]}的[火系、魔法]伤害\n" +
        $"{probability[skillLevel - 1]}%概率为目标添加{addBuffLevel[skillLevel - 1]}层着火debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";
    
    public FireBallSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 4, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 40, 40, 40 }; // 设置技能消耗魔力
        skillName = "火球术";
        skillTypeName = Skills.FireBallSkill;
        factions.Add(Faction.Atk);
        factions.Add(Faction.Fire);
        factions.Add(Faction.Burn);
    }

    /// <summary>
    /// 执行技能
    /// </summary>
    /// <param name="target">目标</param>
    /// <returns></returns>
    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, false, false, true, DamageType.Fire, DamageType.Magic);
        for (int i = 0; i < atkCount; i++)
        {
            owner.Attack(target, damage);
        }

        //一定概率添加一层着火debuff
        if (owner.Lucky(probability[skillLevel - 1] * (owner.luck - target.luck + 1), "为目标添加着火减益")) 
        {
            target.AddBuff(owner, BuffType.Fire, addBuffLevel[skillLevel - 1]);
        }
        return true;
    }
}
