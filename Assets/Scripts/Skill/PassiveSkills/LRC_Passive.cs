using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LRC_Passive: Skill, IPassiveSkill
{
    float[] addHPvalue = { 0.3f, 0.5f, 0.7f };
    float[] addMGvalue = { 0.05f, 0.08f, 0.1f };
    public override string description =>
      $"【被动】在受伤时回复[受伤值×{addHPvalue[skillLevel-1]}]点魔力值\n" +
      $"在消耗魔力时回复[消耗值×{addMGvalue[skillLevel - 1]}]点生命值" +
      $"当前等级：{skillLevel}|无法主动释放";
    public LRC_Passive(Monster owner, int skillLevel = 1)
        : base(owner, price: 18, Rarity.Gold, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "李神祝福";
        skillTypeName = Skills.LRC_Passive;
        factions.Add(Faction.None);
    }
    
    void LiGodHPBless(MonsterMagicExpendEventArgs e)
    {
        Debug.Log($"<color=red>{owner.mName}触发李神祝福，回血：{addHPvalue[skillLevel - 1] * e.magic}</color>");
        owner.Heal(owner, addHPvalue[skillLevel - 1] * e.magic);
    }

    void LiGodMGBless(MonsterHurtEventArgs e)
    {
        Debug.Log($"<color=red>{owner.mName}触发李神祝福，回蓝：{addHPvalue[skillLevel - 1] * e.damage.value}</color>");
        owner.AddMagic(owner, addMGvalue[skillLevel - 1] * e.damage.value);
    }
    public void OnBattleStart()
    {
        if (!isSubscribe)
        {
            owner.team.ExecuteForAllMonsters(monster =>
            {
                monster.eventAggregator.Subscribe<MonsterMagicExpendEventArgs>(LiGodHPBless);
                monster.eventAggregator.Subscribe<MonsterHurtEventArgs>(LiGodMGBless);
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
                monster.eventAggregator.Unsubscribe<MonsterMagicExpendEventArgs>(LiGodHPBless);
                monster.eventAggregator.Unsubscribe<MonsterHurtEventArgs>(LiGodMGBless);
            });
            isSubscribe = false;
        }
    }
}
