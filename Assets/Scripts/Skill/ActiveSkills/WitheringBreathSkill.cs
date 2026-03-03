using System.Collections.Generic;
using UnityEngine;

public class WitheringBreathSkill : Skill, IActiveSkill<Team>
{
    const float damageCoef = 1f;
    const int addPoisonLevel = 4;

    public override string description =>
        $"【群体伤害】对敌方全队造成1次攻击力×{damageCoef}的[土系、魔法]伤害\n" +
        $"并为每个敌人添加{addPoisonLevel}层中毒debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public WitheringBreathSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 15, Rarity.Gold, SkillType.TeamAtk, skillLevel)
    {
        magicExpend = new int[] { 55, 55, 55 };
        skillName = "枯萎吐息";
        skillTypeName = Skills.WitheringBreathSkill;
        factions.Add(Faction.Speacial);
    }

    public bool Execute(Team target)
    {
        if (!Check(target)) return false;

        float finalDamage = owner.attack.Value() * damageCoef;
        Damage damage = new Damage(finalDamage, false, false, true, DamageType.Dirt, DamageType.Magic);

        target.ExecuteForAllMonsters(enemy =>
        {
            owner.Attack(enemy, damage);
            enemy.AddBuff(owner, BuffType.Poison, addLevel: addPoisonLevel, needPublish: false);
        });

        return true;
    }
}