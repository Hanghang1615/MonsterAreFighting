using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegenHealSkill : Skill,IActiveSkill<Monster>
{
    private float[] coef = { 0.7f, 0.8f, 0.9f };
    private int CureCount = 2;
    public override string description =>
       $"【单体增益】对目标治疗{CureCount}次治愈力×{coef[skillLevel - 1]}点生命值\n" +
       $"并对目标附加3层再生buff\n" +
       $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";
    public RegenHealSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, SkillType.SingleBuff, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 55, 55, 55 }; // 设置技能消耗魔力
        skillName = "再生治疗";
        skillTypeName = Skills.RegenHealSkill;
        factions.Add(Faction.Cure);
        factions.Add(Faction.Regeneration);
        factions.Add(Faction.None);
        typeToAI = BuffSkillTypeAI.Cure;
    }

    /// <summary>
    /// 执行技能
    /// </summary>
    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float cureValue = owner.cure * coef[skillLevel - 1];
        for (int i = 0; i < CureCount; i++) 
        {
            target.Heal(owner, cureValue);
        }
        target.AddBuff(owner, BuffType.Regeneration, addLevel: 3);

        return true;
    }
}
