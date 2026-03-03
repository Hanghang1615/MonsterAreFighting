using System;
using UnityEngine;

public class MoltenCompressHealSkill : Skill, IActiveSkill<Monster>
{
    private float[] healCoef = { 1.75f, 2f, 2.25f };
    private float[] shieldCoef = { 0.4f, 0.5f, 0.6f };
    // 最大生命值减少比例（固定10%）
    private const float MaxHpReduceRatio = 0.1f;
    // 停止减血阈值
    private const int MaxHpReduceThreshold = 50;

    public override string description =>
        $"【单体增益】在本场战斗中减少目标10%最大生命值\n" +
        $"为目标恢复治愈力×{healCoef[skillLevel - 1]}点生命值\n" +
        $"并添加目标最大生命值×{shieldCoef[skillLevel - 1]}点护盾值\n" +
        $"目标最大生命值小于{MaxHpReduceThreshold}时此技能不再减少最大生命值\n" +
        $"治疗改为将目标回满血，并为目标添加其最大生命值×{shieldCoef[skillLevel - 1]}点护盾值\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public MoltenCompressHealSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 6, Rarity.Green, SkillType.SingleBuff, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 50, 45, 45 };
        skillName = "压缩治疗";
        skillTypeName = Skills.MoltenCompressHealSkill;
        factions.Add(Faction.Speacial);
        typeToAI = BuffSkillTypeAI.Cure;
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        if (target.maxHealth.Value() >= MaxHpReduceThreshold)
        {
            // 为目标最大生命值添加负向加成（本场战斗生效，战斗结束会通过ClearAllAdditives重置）
            target.maxHealth.AddAdditive(this, AdditiveType.Multi, -0.1f);

            target.Heal(owner, owner.cure.Value() * healCoef[skillLevel - 1]);
        }
        else
        {
            target.Heal(owner, target.maxHealth.Value() - target.health);
        }

        float shieldValue = target.maxHealth.Value() * shieldCoef[skillLevel - 1];
        target.AddShield(owner, shieldValue);

        return true;
    }
}