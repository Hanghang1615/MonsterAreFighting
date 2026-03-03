using System.Collections.Generic;
using UnityEngine;

public class InfernoRage_Passive : Skill, IPassiveSkill
{
    readonly int[] attackAddPerBurn = { 3, 4, 5 };

    public override string description =>
        $"【被动】每回合开始时，敌方每有一只有燃烧debuff的魔物\n" +
        $"则该回合加{attackAddPerBurn[skillLevel - 1]}点攻击力\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public InfernoRage_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 8, Rarity.Blue, SkillType.Passive, skillLevel)
    {
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "炼狱狂怒";
        skillTypeName = Skills.InfernoRage_Passive;
        factions.Add(Faction.Burn);
        factions.Add(Faction.Atk);
    }

    private void OnMonsterRoundStart(MonsterRoundStartEventArgs args)
    {
        if (args.who != owner || owner.team.other == null) return;

        //先移除上一回合的攻击力增益
        owner.attack.RemoveAdditive(this);

        //统计敌方有燃烧debuff的魔物数量
        int burnMonsterCount = owner.team.other.GetMonsters(enemy =>
            enemy.buffManager.GetBuff(BuffType.Fire).level > 0
        ).Count;

        //计算本次增益数值并添加
        int totalAttackAdd = burnMonsterCount * attackAddPerBurn[skillLevel - 1];
        if (totalAttackAdd > 0)
        {
            owner.attack.AddAdditive(this, AdditiveType.PreAdd, totalAttackAdd);
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null)
        {
            owner.eventAggregator.Subscribe<MonsterRoundStartEventArgs>(OnMonsterRoundStart);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            // 战斗结束时移除残留增益
            owner.attack.RemoveAdditive(this);
            owner.eventAggregator.Unsubscribe<MonsterRoundStartEventArgs>(OnMonsterRoundStart);
            isSubscribe = false;
        }
    }
}