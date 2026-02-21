using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrowingSnowballRollSkill : Skill, IActiveSkill<Monster>
{
    private int[] addOldLevel = { 1, 1, 2 };
    private int[] oldLevelPerFreeze = { 4, 3, 3 };

    public override string description =>
        $"【单体增益】若目标有老化能力则为其添加{addOldLevel[skillLevel - 1]}层老化\n" +
        $"每有{oldLevelPerFreeze[skillLevel - 1]}层老化，为敌方随机魔物添加1层冻结\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public GrowingSnowballRollSkill(Monster owner, int skillLevel = 1)
    : base(owner, price: 6, Rarity.Green, SkillType.SingleBuff, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 55, 55, 55 };
        skillName = "滚雪球";
        skillTypeName = Skills.GrowingSnowballRollSkill;
        factions.Add(Faction.Water);
        factions.Add(Faction.Old);
        factions.Add(Faction.Freezing);
        typeToAI = BuffSkillTypeAI.Buff;
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        //目标有老化能力则添加对应层数老化
        if (target.OldMode)
        {
            target.AddBuff(owner, BuffType.Old, addLevel: addOldLevel[skillLevel - 1], needPublish: false);
            //计算当前老化总层数，按比例添加冻结
            int totalOldLevel = target.buffManager.GetBuff(BuffType.Old).level;
            int freezeCount = totalOldLevel / oldLevelPerFreeze[skillLevel - 1];
            for (int i = 0; i < freezeCount; i++)
            {
                Monster randomEnemy = owner.team.other?.GetRandomMonster();
                randomEnemy?.AddBuff(owner, BuffType.Freezing, addLevel: 1);
            }

            return true;
        }
        else
        {
            return false;
        }

    }
}