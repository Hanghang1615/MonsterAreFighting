using System.Collections.Generic;
using UnityEngine;

public class ThickSkull_Passive : Skill, IPassiveSkill
{
    readonly float[] healthPercentThreshold = { 0.5f, 0.6f, 0.7f };
    readonly float[] attackAddRatio = { 0.15f, 0.2f, 0.2f };
    readonly float[] critDamgeAdd = { 0.1f, 0.15f, 0.25f };
    const float critRateAdd = 0.25f;
    private bool isBuffActive = false;//当前增益是否激活

    public override string description =>
        $"【被动】生命值低于{healthPercentThreshold[skillLevel - 1] * 100}%时\n" +
        $"攻击力+{attackAddRatio[skillLevel - 1] * 100}%，暴击率+{critRateAdd * 100}%，暴击伤害+{critDamgeAdd[skillLevel - 1] * 100}%\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public ThickSkull_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 5, Rarity.Green, SkillType.Passive, skillLevel)
    {
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "顽劣头骨";
        skillTypeName = Skills.ThickSkull_Passive;
        factions.Add(Faction.Speacial);
    }

    private void CheckHealthAndApplyBuff()
    {
        float currentHealthPercent = (float)owner.health / owner.maxHealth.Value();
        bool shouldActivate = currentHealthPercent <= healthPercentThreshold[skillLevel - 1];

        if (shouldActivate && !isBuffActive)
        {
            owner.attack.AddAdditive(this, AdditiveType.Multi, attackAddRatio[skillLevel - 1]);
            owner.critRate.AddAdditive(this, AdditiveType.PreAdd, critRateAdd);
            owner.critDamage.AddAdditive(this, AdditiveType.PreAdd, critDamgeAdd[skillLevel - 1]);
            isBuffActive = true;
        }
        else if (!shouldActivate && isBuffActive)
        {
            owner.attack.RemoveAdditive(this);
            owner.critRate.RemoveAdditive(this);
            owner.critDamage.RemoveAdditive(this);
            isBuffActive = false;
        }
    }

    private void OnMonsterHurt(MonsterHurtEventArgs args)
    {
        CheckHealthAndApplyBuff();
    }

    private void OnMonsterHeal(MonsterHealEventArgs args)
    {
        CheckHealthAndApplyBuff();
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null)
        {
            CheckHealthAndApplyBuff();// 战斗开始时检查一次，因为战斗开始时初始化会把生命值最低设置为50%
            owner.eventAggregator.Subscribe<MonsterHurtEventArgs>(OnMonsterHurt);
            owner.eventAggregator.Subscribe<MonsterHealEventArgs>(OnMonsterHeal);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            if (isBuffActive)
            {
                owner.attack.RemoveAdditive(this);
                owner.critRate.RemoveAdditive(this);
                owner.critDamage.RemoveAdditive(this);
                isBuffActive = false;
            }
            owner.eventAggregator.Unsubscribe<MonsterHurtEventArgs>(OnMonsterHurt);
            owner.eventAggregator.Unsubscribe<MonsterHealEventArgs>(OnMonsterHeal);
            isSubscribe = false;
        }
    }
}