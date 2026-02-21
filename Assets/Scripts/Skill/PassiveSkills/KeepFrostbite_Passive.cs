using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeepFrostbite_Passive : Skill, IPassiveSkill
{
    public int[] probability = { 60, 80, 100 };

    public override string description =>
        "【被动】敌方回合结束时若身上有冻伤效果" +
        $"有{probability[skillLevel - 1]}%概率为其添加1层冻伤减益\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public KeepFrostbite_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 4, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "持续冻伤";
        skillTypeName = Skills.KeepFrostbite_Passive;
        factions.Add(Faction.Water);
        factions.Add(Faction.Atk);
        factions.Add(Faction.Frostbite);
    }

    private void OnEnemyRoundEnd(MonsterRoundEndEventArgs args)
    {
        Buff frostbiteBuff = args.who.buffManager.GetBuff(BuffType.Frostbite);
        if (frostbiteBuff != null && frostbiteBuff.level > 0)
        {
            if (owner.Lucky(probability[skillLevel - 1] * owner.luck.Value(), "为敌人添加冻伤减益"))
            {
                args.who.AddBuff(owner, BuffType.Frostbite, addLevel: 1);
            }
        }
    }

    public void OnBattleStart()
    {
        owner.team.other.ExecuteForAllMonsters((enemy) =>
        {
            enemy.eventAggregator.Subscribe<MonsterRoundEndEventArgs>(OnEnemyRoundEnd);
        });
    }

    public void OnBattleEnd()
    {

    }
}