using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceArmorSkill : Skill, IActiveSkill<Team>
{
    private float[] shieldCoef = { 0.75f, 1f, 1.25f };

    public override string description =>
        $"【群体增益】为全队增加防御力×{shieldCoef[skillLevel - 1]}点护盾\n" +
        $"为队伍中随机一只魔物添加1层敏捷\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public IceArmorSkill(Monster owner, int skillLevel = 1)
    : base(owner, price: 5, Rarity.Green, SkillType.TeamBuff, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 55, 55, 55 };
        skillName = "冰甲守护";
        skillTypeName = Skills.IceArmorSkill;
        factions.Add(Faction.Water);
        factions.Add(Faction.Shield);
        typeToAI = BuffSkillTypeAI.Shiled;
    }

    public bool Execute(Team target)
    {
        if (!Check(target)) return false;

        float shieldValue = owner.defense.Value() * shieldCoef[skillLevel - 1];
        target.ExecuteForAllMonsters(monster =>
        {
            monster.AddShield(owner, shieldValue);
        });

        Monster randomMonster = target.GetRandomMonster();
        randomMonster.AddBuff(owner, BuffType.Quick, addLevel: 1);

        return true;
    }
}