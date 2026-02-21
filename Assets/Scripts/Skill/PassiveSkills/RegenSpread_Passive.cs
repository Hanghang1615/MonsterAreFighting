using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegenSpread_Passive : Skill, IPassiveSkill
{
    float[] probability = { 30, 40, 50};
    public override string description =>
       $"【被动】在为队友添加再生buff时有{probability[skillLevel - 1]}%概率额外添加1层\n" +
       $"当前等级：{skillLevel}|无法主动释放";
    public RegenSpread_Passive(Monster owner, int skillLevel = 1)
        : base(owner, price: 5, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "再生蔓延";
        skillTypeName = Skills.RegenSpread_Passive;
        factions.Add(Faction.Regeneration);
    }

    void OnBuffAdd(MonsterAddBuffEventArgs e)
    {
        if (e.cause == owner && e.type == BuffType.Regeneration)
        {
            if (owner.Lucky(probability[skillLevel - 1] * owner.luck, "[再生蔓延]"))
            {
                e.who.AddBuff(owner, BuffType.Regeneration, needPublish: false);
            }
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe)
        {
            owner.team.ExecuteForAllMonsters(monster =>
            {
                monster.eventAggregator.Subscribe<MonsterAddBuffEventArgs>(OnBuffAdd);
            });
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe)
        {
            owner.team.ExecuteForAllMonsters(monster =>
            {
                monster.eventAggregator.Unsubscribe<MonsterAddBuffEventArgs>(OnBuffAdd);
            });
            isSubscribe = false;
        }
    }
}
