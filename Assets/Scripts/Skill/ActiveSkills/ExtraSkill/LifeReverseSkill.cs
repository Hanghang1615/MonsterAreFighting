using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeReverseSkill : Skill,IActiveSkill<Monster>
{
    private int[] addBuffLevel = { 1, 2, 2 };

    public override string description =>
        $"【单体增益/额外行动】对目标添加{addBuffLevel[skillLevel - 1]}层再生buff\n" +
        $"触发目标身上所有再生buff" +
        $"对随机一个敌人造成[触发再生层数×5]点无属性伤害" +
        $"此伤害无视防御力减伤" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}\n" +
        $"【额外行动】:不会结束怪物的行动\n" +
        $"每回合每只怪物只能使用一次额外行动";

    public LifeReverseSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 8, Rarity.Blue, SkillType.SingleBuff, skillLevel)
    {
        magicExpend = new int[] { 30, 25, 20 };// 魔力消耗
        skillName = "生命逆流";
        skillTypeName = Skills.LifeReverseSkill;
        isExtraAction = true;
        factions.Add(Faction.Cure);
        factions.Add(Faction.Regeneration);
        typeToAI = BuffSkillTypeAI.Buff;
    }

    /// <summary>
    /// 执行技能
    /// </summary>
    public bool Execute(Monster target)
    {
        if(!Check(target)) return false;

        target.AddBuff(owner, BuffType.Regeneration,addLevel: addBuffLevel[skillLevel - 1]);
        Regeneration_Buff buff = target.buffManager.GetBuff(BuffType.Regeneration) as Regeneration_Buff;
        int levelCout = buff.level;
        while (buff.level != 0)
        {
            buff.OnEffect(new MonsterRoundStartEventArgs() { who = target });
        }
        Damage damage = new(levelCout * 5, true, false, true, DamageType.None);
        owner.Attack(owner.team.other.GetRandomMonster(), damage);
        return true;
    }
}
