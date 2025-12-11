using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class MoreFire_Passive : Skill, IPassiveSkill
{
    public int[] moreLevel = { 5, 10, 10 };

    public override string description =>
        $"【被动】战斗开始时，使敌方魔物的着火Debuff最大等级+{moreLevel[skillLevel - 1]}\n"
      + "3级时，在战斗开始时为敌方随机魔物添加3层着火\n"
      + $"当前等级：{skillLevel}|无法主动释放";

    public MoreFire_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 4, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "多重着火";
        skillTypeName = Skills.MoreFire_Passive;
        factions.Add(Faction.Speacial);
    }


    void MoreFire(MonsterBattleStartEventArgs args)
    {
        owner.team.other.ExecuteForAllMonsters((monster) =>
        {
            monster.buffManager.GetBuff(BuffType.Fire).maxLevel += moreLevel[skillLevel - 1];
            
        });
        if (skillLevel == 3)
        {
            Monster target = owner.team.other.GetRandomAliveMonster();
            if (target != null)
            {
                target.AddBuff(owner, BuffType.Fire, 3);
            }
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe)
        {
            owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(MoreFire);
            isSubscribe = true;
        }
    }
    public void OnBattleEnd()
    {
        if (isSubscribe)
        {
            owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(MoreFire);
            isSubscribe = false;
        }
    }
}
