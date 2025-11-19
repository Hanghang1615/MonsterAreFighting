using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceShieldSkill : Skill, IActiveSkill<Monster>
{
    private float[] shieldCoef = { 0.5f, 0.35f, 0.5f };
    private int[] addCount = { 1, 2, 2 };
    private const int MAGIC_COST = 50;
    public override string description =>
        $"【单体增益】对目标添加[(治愈力+防御力)*{shieldCoef[skillLevel - 1]}]点护盾，添加{addCount[skillLevel - 1]}次\n" +
        $"为目标添加1层寒冰护盾buff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MAGIC_COST}";

    public IceShieldSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, unlockLevel: 1, SkillType.SingleBuff, skillLevel)
    {
        this.owner = owner;
        magicExpend = MAGIC_COST;
        skillName = "寒冰护盾";
        skillTypeName = Skills.IceShieldSkill;
        factions.Add(Faction.Shield);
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

        float shieldValue = (owner.cure + owner.defense) * shieldCoef[skillLevel - 1];
        for (int i = 0; i < addCount[skillLevel - 1]; i++)
        {
            target.AddShield(owner, shieldValue);
        }

        target.AddBuff(owner, BuffType.IceShield);

        return true;
    }
}
