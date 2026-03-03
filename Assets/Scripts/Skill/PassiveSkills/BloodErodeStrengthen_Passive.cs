using System.Collections.Generic;
using UnityEngine;

public class BloodErodeStrengthen_Passive : Skill, IPassiveSkill
{
    readonly float[] extraBleedDamage = { 15f, 25f, 35f };

    public override string description =>
        $"【被动】使敌方所有魔物的流血debuff额外造成{extraBleedDamage[skillLevel - 1]}点伤害\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public BloodErodeStrengthen_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 4, Rarity.Green, SkillType.Passive, skillLevel)
    {
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "血蚀强化";
        skillTypeName = Skills.BloodErodeStrengthen_Passive;
        factions.Add(Faction.None);
        factions.Add(Faction.Bleeding);
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null && owner.team.other != null)
        {
            // 为所有敌方魔物的流血debuff添加额外伤害
            owner.team.other.ExecuteForAllMonsters(enemy =>
            {
                Bleeding_Debuff bleedingDebuff = enemy.buffManager.GetBuff(BuffType.Bleeding) as Bleeding_Debuff;
                bleedingDebuff.etrDamageValue += extraBleedDamage[skillLevel - 1];
            });
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null && owner.team.other != null)
        {
            // 战斗结束移除额外伤害加成
            owner.team.other.ExecuteForAllMonsters(enemy =>
            {
                Bleeding_Debuff bleedingDebuff = enemy.buffManager.GetBuff(BuffType.Bleeding) as Bleeding_Debuff;
                bleedingDebuff.etrDamageValue -= extraBleedDamage[skillLevel - 1];
            });
            isSubscribe = false;
        }
    }
}