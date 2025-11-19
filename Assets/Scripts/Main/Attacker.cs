using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 造成非实体伤害时的cause
/// </summary>
public class Attacker : Monster
{
    

    public Attacker(string name) : base(name)
    {
        mName = "命中注定";//xx受到了[命中注定]的x点伤害
    }
    private static Attacker instance;
    public static Attacker Instance
    {
        get
        {
            if (instance == null)//第一次调用时创建实例
                instance = new Attacker("命中注定");
            return instance;//后续调用直接返回已有实例
        }
    }

    public override void BattleEnd()
    {
        return;
    }
    public override void Initialize()
    {
        return;
    }

    public new void Hurt(Monster cause, Damage damage, bool needPublish = true)
    {
        return;
    }

    public override void Die()
    {
        return;
    }

    public new void AddBuff(Monster cause, BuffType type, int addLevel = 1, int maxLevel_ADD = 0, int times = -1, bool b = true)
    {
        return;
    }
}
