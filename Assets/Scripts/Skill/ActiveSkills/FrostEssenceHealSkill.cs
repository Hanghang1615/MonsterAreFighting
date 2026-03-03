using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrostEssenceHealSkill : Skill, IActiveSkill<Team>
{
    private float[] coef = { 1f, 1.2f, 1.5f };
    public override string description =>
       $"【群体增益】治疗全队治愈力×{coef[skillLevel - 1]}点生命值\n" +
       $"治疗后每有一个人满血就给敌方队伍全队施加几×2层冻伤debuff\n" +
       $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public FrostEssenceHealSkill(Monster owner, int skillLevel = 1)
       : base(owner, price: 8, Rarity.Blue, SkillType.TeamBuff, skillLevel)
    {
        magicExpend = new int[] { 60, 60, 60 }; // 设置技能消耗魔力
        skillName = "冰霜精华";
        skillTypeName = Skills.FrostEssenceHealSkill;
        factions.Add(Faction.Cure);
        factions.Add(Faction.Water);
        factions.Add(Faction.Frostbite);
        typeToAI = BuffSkillTypeAI.Cure;
    }

    /// <summary>
    /// 执行技能
    /// </summary>
    public bool Execute(Team target)
    {
        if (!Check(target)) return false;

        float cureValue = owner.cure * coef[skillLevel - 1];
        int addlevel = 0;
        target.ExecuteForAllMonsters((m) =>
        {
            m.Heal(owner, cureValue);
            if(m.health == m.maxHealth.ValueI())
            {
                addlevel++;
            }
        });
        if (addlevel > 0) 
        {
            target.other.ExecuteForAllMonsters((monster) =>
            {
                monster.AddBuff(owner, BuffType.Frostbite, addLevel: addlevel * 2);
            });
        }
        
        return true;
    }
}
