using System;
using System.Collections.Generic;
using UnityEngine;

public class IceCrystalMagic_Passive : Skill, IPassiveSkill
{
    readonly int[] freezeMaxAdd = { 1, 2, 2 };
    readonly int[] shieldAdd = { 15, 15, 20 };

    public override string description =>
        "【被动】战斗开始时，使敌方魔物的冻结Debuff最大等级+" + $"{freezeMaxAdd[skillLevel - 1]}\n" +
        $"每回合为自己添加{shieldAdd[skillLevel - 1]}点护盾\n" +
        (skillLevel == 3 ? "3级时，战斗开始为敌方随机魔物添加1层冻结\n" : "") +
        $"当前等级：{skillLevel}|无法主动释放";

    public IceCrystalMagic_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 4, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "冰晶魔力";
        skillTypeName = Skills.IceCrystalMagic_Passive;
        factions.Add(Faction.Speacial);
    }

    private void OnOwnerRoundStart(MonsterRoundStartEventArgs args)
    {
        if (args.who != owner) return;
        owner.AddShield(owner, shieldAdd[skillLevel - 1], false);
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null)
        {
            // 战斗开始提升敌方冻结Buff最大等级
            owner.team.other?.ExecuteForAllMonsters((enemy) =>
            {
                enemy.buffManager.GetBuff(BuffType.Freezing).maxLevel += freezeMaxAdd[skillLevel - 1];
            });

            // 3级额外效果：为敌方随机魔物加1层冻结
            if (skillLevel == 3)
            {
                Monster randomEnemy = owner.team.other?.GetRandomMonster();
                randomEnemy?.AddBuff(owner, BuffType.Freezing, addLevel: 1, needPublish: false);
            }

            // 订阅自身回合开始事件，实现每回合加盾
            owner.eventAggregator.Subscribe<MonsterRoundStartEventArgs>(OnOwnerRoundStart);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            owner.eventAggregator.Unsubscribe<MonsterRoundStartEventArgs>(OnOwnerRoundStart);
            isSubscribe = false;
        }
    }
}