using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceStormSkill : Skill, IActiveSkill<Team>
{
    private float[] damageCoef = { 0.9f, 1f, 1.2f };
    private int[] probability = { 40, 50, 70 };
    public override string description =>
        $"【群体伤害】对敌方每只魔物造成1次攻击力×{damageCoef[skillLevel - 1]}的[水系、魔法]伤害\n" +
        $"{probability[skillLevel - 1]}%概率为目标添加1层冻结debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public IceStormSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 4, Rarity.Green, SkillType.TeamAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 55, 55, 55 }; // 设置技能消耗魔力
        skillName = "寒冰风暴";
        skillTypeName = Skills.IceStormSkill;
        factions.Add(Faction.Atk);
        factions.Add(Faction.Water);
        factions.Add(Faction.Freezing);
    }

    /// <summary>
    /// 执行技能
    /// </summary>
    /// <param name="target">目标</param>
    /// <returns></returns>
    public bool Execute(Team target)
    {
        if (!Check(target)) return false;

        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, false, false, true, DamageType.Water, DamageType.Magic);

        target.ExecuteForAllMonsters((monster) =>
        {
            owner.Attack(monster, damage);
            //一定概率添加一层冻伤debuff
            if (owner.Lucky(probability[skillLevel - 1] * (owner.luck - monster.luck + 1), "为目标添加冻结减益"))
            {
                monster.AddBuff(owner, BuffType.Freezing);
            }
        });



        return true;
    }
}
