using System.Collections.Generic;
using UnityEngine;

public class ProtectGrowth_Passive : Skill, IPassiveSkill
{
    readonly int[] protectRound = { 3, 4, 5 };
    readonly float[] shieldHpPercent = { 0.1f, 0.15f, 0.2f };
    readonly int[] shieldOldAdd = { 10, 15, 15 };
    private int currentRound = 0;

    public override string description =>
        "【被动】获得老化能力（每回合增加一层老化）\n" +
        $"前{protectRound[skillLevel - 1]}个回合\n" +
        $"获得{shieldHpPercent[skillLevel - 1] * 100}%最大生命值+老化层数×{shieldOldAdd[skillLevel - 1]}点护盾值\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public ProtectGrowth_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 5, Rarity.Green, SkillType.Passive, skillLevel)
    {
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "保护成长";
        skillTypeName = Skills.ProtectGrowth_Passive;
        factions.Add(Faction.None);
        factions.Add(Faction.Old);
    }

    private void OnMonsterRoundStart(MonsterRoundStartEventArgs args)
    {
        currentRound++;
        if (currentRound > protectRound[skillLevel - 1])
            return;

        float hpShield = owner.maxHealth.Value() * shieldHpPercent[skillLevel - 1];
        float oldShield = owner.buffManager.GetBuff(BuffType.Old).level * shieldOldAdd[skillLevel - 1];
        float totalShield = hpShield + oldShield;

        owner.AddShield(null, totalShield, needPublish: false);
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null)
        {
            currentRound = 0;
            owner.OldMode = true;
            owner.eventAggregator.Subscribe<MonsterRoundStartEventArgs>(OnMonsterRoundStart);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            owner.OldMode = false;
            owner.eventAggregator.Unsubscribe<MonsterRoundStartEventArgs>(OnMonsterRoundStart);
            isSubscribe = false;
        }
    }
}