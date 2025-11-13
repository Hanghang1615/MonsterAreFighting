using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Freezing_Debuff : Buff
{
    int damageOnRemove = 10;
    public override string description =>
        "-20%魔力恢复和最大魔力值\n" +
        "从第二级开始，每级减少10%魔力恢复速度与最大魔力值" +
        $"冻结在被移除时会造成[等级*{damageOnRemove}]({level * damageOnRemove}) 点[水系、减益]伤害" +
        $"当前等级：{level}/{maxLevel}";

    public Freezing_Debuff(Monster onwer, int maxLevel = 1, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "冻结";
        type = BuffType.Freezing;
        isPositive = false;
    }

    private void OnRemoveBuff(MonsterRemoveBuffEventArgs e)
    {
        if(level > 0)
        {
            if (e.type == type)
            {
                //大于0级时移除此效果会造成水系Debuff伤害
                Damage damage = new Damage(level * damageOnRemove, true, false, false, DamageType.Water, DamageType.Debuff);
                owner.Hurt(null, damage, false);
            }
        }
    }

    public override void AddEffect()
    {
        if (level > maxLevel) return;
        if (!isSubscribed)
        {
            owner.eventAggregator.Subscribe<MonsterRemoveBuffEventArgs>(OnRemoveBuff);
            isSubscribed = true;
        }


        owner.reMagic.RemoveAdditive(this);
        owner.maxMagic.RemoveAdditive(this);

        float subValue = level > 0 ? (-0.2f - (level - 1) * 0.1f) : 0f;

        owner.reMagic.AddAdditive(this, AdditiveType.Multi, subValue);
        owner.maxMagic.AddAdditive(this, AdditiveType.Multi, subValue);
        owner.magic = Mathf.Min(owner.magic, owner.maxMagic.ValueI());
    }
    
    public override void RemoveEffect()
    {
        owner.reMagic.RemoveAdditive(this);
        owner.maxMagic.RemoveAdditive(this);
        if (level != 0)
        {
            AddEffect();
        }
        if (level <=0 && isSubscribed)
        {
            owner.eventAggregator.Unsubscribe<MonsterRemoveBuffEventArgs>(OnRemoveBuff);
            isSubscribed = false;
        }
    }
}
