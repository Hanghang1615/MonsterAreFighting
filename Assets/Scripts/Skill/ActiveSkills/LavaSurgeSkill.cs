using System;
using UnityEngine;

public class LavaSurgeSkill : Skill, IActiveSkill<Team>
{
    private float[] healCoef = { 0.6f, 0.8f, 1f };

    public override string description =>
        $"【群体增益】恢复所有魔物治愈力×{healCoef[skillLevel - 1]}点生命值\n" +
        $"为所有魔物添加一层熔岩护盾buff\n" +
        $"队伍中随机一个魔物获得1层保护\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public LavaSurgeSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, SkillType.TeamBuff, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 50, 50, 50 };
        skillName = "熔岩涌动";
        skillTypeName = Skills.LavaSurgeSkill;
        factions.Add(Faction.Fire);
        factions.Add(Faction.Cure);
        typeToAI = BuffSkillTypeAI.Cure;
    }

    public bool Execute(Team target)
    {
        if (!Check(target)) return false;

        float healValue = owner.cure.Value() * healCoef[skillLevel - 1];
        target.ExecuteForAllMonsters(monster =>
        {
            monster.Heal(owner, healValue);
            monster.AddBuff(owner, BuffType.LavaShield);
        });

        Monster randomMonster = target.GetRandomMonster();
        randomMonster?.AddBuff(owner, BuffType.Protect);

        return true;
    }
}