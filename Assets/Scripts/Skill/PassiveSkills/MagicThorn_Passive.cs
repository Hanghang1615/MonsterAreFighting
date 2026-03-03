using System.Collections.Generic;
using UnityEngine;

public class MagicThorn_Passive : Skill, IPassiveSkill
{
    const int fireDamageReduce = 2; // 着火基础伤害降低值
    const float damageCoef = 1f; // 群体伤害系数
    const int magicConsumeThreshold = 150; // 魔力消耗触发阈值
    private int totalEnemyMagicConsume = 0; // 敌方累计魔力消耗

    public override string description =>
        $"【被动】着火减益的基础伤害-{fireDamageReduce}\n" +
        $"敌方阵营魔力总消耗每次到{magicConsumeThreshold}时，对敌方全队造成1次攻击力×{damageCoef}的[土系]伤害（不可闪避）\n" +
        $"魔力监听：{totalEnemyMagicConsume}/{magicConsumeThreshold}" +
        $"当前等级：{skillLevel}|无法主动释放";

    public MagicThorn_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 15, Rarity.Gold, SkillType.Passive, skillLevel)
    {
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "魔法荆棘";
        skillTypeName = Skills.MagicThorn_Passive;
        factions.Add(Faction.Speacial);
    }

    /// <summary>
    /// 监听敌方魔力消耗事件
    /// </summary>
    private void OnEnemyMagicExpend(MonsterMagicExpendEventArgs args)
    {
        // 累计敌方魔力消耗
        totalEnemyMagicConsume += (int)args.magic;

        // 达到阈值时触发群体伤害
        if (totalEnemyMagicConsume >= magicConsumeThreshold)
        {
            Debug.Log($"<color=red>魔法荆棘：触发伤害！</color>");
            float finalDamage = owner.attack.Value() * damageCoef;
            Damage damage = new Damage(finalDamage, false, false, false, DamageType.Dirt); // 不可闪避
            owner.team.other.ExecuteForAllMonsters(enemy =>
            {
                owner.Attack(enemy, damage);
            });

            totalEnemyMagicConsume = 0; // 重置阈值（不保留超过部分）
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null && owner.team.other != null)
        {
            // 初始化着火减益基础伤害降低
            Fire_DeBuff fireDebuff = owner.buffManager.GetBuff(BuffType.Fire) as Fire_DeBuff;
            fireDebuff.baseDamageValue = Mathf.Max(0, fireDebuff.baseDamageValue - fireDamageReduce);
            owner.team.other.ExecuteForAllMonsters(enemy =>
            {
                // 订阅该敌方魔物的魔力消耗事件
                enemy.eventAggregator.Subscribe<MonsterMagicExpendEventArgs>(OnEnemyMagicExpend);
            });

            isSubscribe = true;
            totalEnemyMagicConsume = 0;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null && owner.team.other != null)
        {
            Fire_DeBuff fireDebuff = owner.buffManager.GetBuff(BuffType.Fire) as Fire_DeBuff;
            fireDebuff.baseDamageValue += fireDamageReduce;
            owner.team.other.ExecuteForAllMonsters(enemy =>
            {
                // 取消事件订阅
                enemy.eventAggregator.Unsubscribe<MonsterMagicExpendEventArgs>(OnEnemyMagicExpend);
            });

            isSubscribe = false;
            totalEnemyMagicConsume = 0;
        }
    }
}