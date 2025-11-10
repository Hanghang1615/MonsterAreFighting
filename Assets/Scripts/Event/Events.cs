using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MonsterBattleStartEventArgs : EventArgs
{
    
}

/// <summary>
/// 死亡事件参数
/// </summary>
public class MonsterDeathEventArgs : EventArgs 
{
    public Monster who;
}

/// <summary>
/// 回合开始事件
/// </summary>
public class MonsterRoundStartEventArgs : EventArgs
{
    public Monster who;
}

/// <summary>
/// 受伤事件参数
/// </summary>
public class MonsterHurtEventArgs : EventArgs
{
    public Monster cause;
    public Damage damage;
}

/// <summary>
/// 攻击事件参数
/// </summary>
public class MonsterAttackEventArgs : EventArgs
{
    public Monster target;
    public Damage damage;
}

/// <summary>
/// 治疗事件参数
/// </summary>
public class MonsterHealEventArgs : EventArgs
{
    public Monster cause;
    public float hp;
}

/// <summary>
/// 添加护盾事件参数
/// </summary>
public class MonsterAddSheilEventArgs : EventArgs
{
    public Monster cause;
    public float sheil;
}

/// <summary>
/// 添加魔法事件参数
/// </summary>
public class MonsterAddMagicEventArgs : EventArgs
{
    public Monster cause;
    public float magic;
}

/// <summary>
/// 魔法消耗事件参数
/// </summary>
public class MonsterMagicExpendEventArgs : EventArgs
{
    public float magic;
}

/// <summary>
/// 添加Buff事件参数
/// </summary>
public class MonsterAddBuffEventArgs : EventArgs
{
    public Monster cause;
    public BuffType type;
    public int addLevel;
    public int maxLevel_ADD;
    public int times;
}

/// <summary>
/// 移除Buff事件参数
/// </summary>
public class MonsterRemoveBuffEventArgs : EventArgs
{
    public Monster cause;
    public BuffType type;
}

/// <summary>
/// 技能添加事件参数
/// </summary>
public class MonsterAddSkillEventArgs : EventArgs
{
    public Monster monster;    // 学习技能的魔物
    public Type skillType;     // 学习的技能类型
}

/// <summary>
/// 技能使用事件参数
/// </summary>
public class MonsterUseSkillEventArgs : EventArgs
{
    public Monster monster;    // 使用技能的魔物
    public Type skillType;     // 使用的技能类型
    public object target;      // 技能目标（Monster 或 Team）
}
