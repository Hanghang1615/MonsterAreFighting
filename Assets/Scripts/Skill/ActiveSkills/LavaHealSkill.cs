using System;
using UnityEngine;

public class LavaHealSkill : Skill, IActiveSkill<Monster>
{
    private float[] healCoef = { 0.7f, 0.8f, 0.9f };
    private int[] fireLayers = { 2, 3, 5 };

    public override string description =>
        $"【单体增益】为目标治疗2次治愈力×{healCoef[skillLevel - 1]}的生命值\n" +
        $"对随机敌人添加{fireLayers[skillLevel - 1]}层着火\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public LavaHealSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, SkillType.SingleBuff, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 50, 50, 50 };
        skillName = "熔火治愈";
        skillTypeName = Skills.LavaHealSkill;
        factions.Add(Faction.Fire);
        factions.Add(Faction.Cure);
        typeToAI = BuffSkillTypeAI.Cure;
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float healValue = owner.cure.Value() * healCoef[skillLevel - 1];
        for (int i = 0; i < 2; i++)
        {
            target.Heal(owner, healValue);
        }

        Monster randomEnemy = owner.team.other?.GetRandomMonster();
        randomEnemy?.AddBuff(owner, BuffType.Fire, fireLayers[skillLevel - 1]);

        return true;
    }
}