using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class MoreFrostbite_Passive : Skill, IPassiveSkill
{
    public int[] moreLevel = { 5, 10, 10 };

    public override string description =>
        $"【被动】战斗开始时，使敌方魔物的冻结Debuff最大等级+{moreLevel[skillLevel - 1]}\n"
      + "3级时，在战斗开始时为敌方随机魔物添加5层冻伤\n"
      + $"当前等级：{skillLevel}|无法主动释放";

    public MoreFrostbite_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 4, Rarity.Green, unlockLevel: 1, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = 0; // 设置技能消耗魔力
        skillName = "多重冻伤";
        skillTypeName = Skills.MoreFrostbite_Passive;
        factions.Add(Faction.Water);
    }


    void MoreFrosybite(MonsterBattleStartEventArgs args)
    {
        owner.team.other.ExecuteForAllMonsters((monster) =>
        {
            monster.buffManager.GetBuff(BuffType.Frostbite).maxLevel += moreLevel[skillLevel - 1];
            Debug.Log($"<color=lightblue>[多重冻伤]{monster.mName}的冻伤最大等级改为：{monster.buffManager.GetBuff(BuffType.Frostbite).maxLevel}</color>");
        });
        if (skillLevel == 3)
        {
            Monster target = owner.team.other.GetRandomAliveMonster();
            if (target != null)
            {
                target.AddBuff(owner, BuffType.Frostbite, 5);
            }
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe)
        {
            owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(MoreFrosybite);
            isSubscribe = true;
        }
    }
    public void OnBattleEnd()
    {
        if (isSubscribe)
        {
            owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(MoreFrosybite);
            isSubscribe = false;
        }
    }
}
