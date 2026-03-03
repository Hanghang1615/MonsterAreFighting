using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class FrozenSlimeSkill : Skill, IActiveSkill<Monster>
{
    private float[] damageCoef = { 1f, 1.2f, 1.5f };
    private int[] addBuffLevel = { 2, 3, 5 };
    private float[] cureCoef = { 0.5f, 1f, 1.5f };

    public override string description =>
        $"【单体伤害】对目标造成1次攻击力×{damageCoef[skillLevel - 1]}的[水系]伤害\n" +
        $"为目标添加{addBuffLevel[skillLevel - 1]}层冻伤debuff\n" +
        $"为队伍中血量最低的一只魔物恢复治愈力×{cureCoef[skillLevel - 1]}点生命值" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public FrozenSlimeSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 45, 45, 45 };
        skillName = "冰冻粘液";
        skillTypeName = Skills.FrozenSlimeSkill;
        factions.Add(Faction.Speacial);
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, false, false, true, DamageType.Water);
        owner.Attack(target, damage);

        target.AddBuff(owner, BuffType.Frostbite, addBuffLevel[skillLevel - 1]);

        //治疗队伍中血量最低的魔物
        List<Monster> monsters = owner.team.GetMonsters(ChooseMonsterType.HealthMin);
        //取列表中的随机一只魔物
        if(monsters != null && monsters.Count > 0)
        {
            Monster healTarget = monsters[Random.Range(0, monsters.Count)];
            healTarget.Heal(owner, owner.cure * cureCoef[skillLevel - 1]);
        }

        return true;
    }
}
