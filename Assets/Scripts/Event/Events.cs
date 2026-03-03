using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


/// <summary>
/// 开始战斗事件
/// </summary>
public class MonsterBattleStartEventArgs : EventArgs
{
    public Monster who;
}

/// <summary>
/// 战斗结束事件
/// </summary>
public class MonsterBattleEndEventArgs : EventArgs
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
/// 回合结束事件
/// </summary>
public class MonsterRoundEndEventArgs : EventArgs
{
    public Monster who;
}

/// <summary>
/// 死亡事件
/// </summary>
public class MonsterDeathEventArgs : EventArgs 
{
    public Monster who;
    public bool tmpIsAlive;//临时记录是否死亡，否则可能无法成功复活
}

/// <summary>
/// 受伤事件
/// </summary>
public class MonsterHurtEventArgs : EventArgs
{
    public Monster who;
    public Monster cause;
    public Damage damage;
}

/// <summary>
/// 攻击事件
/// </summary>
public class MonsterAttackEventArgs : EventArgs
{
    public Monster who;
    public Monster target;
    public Damage damage;
}

/// <summary>
/// 治疗事件
/// </summary>
public class MonsterHealEventArgs : EventArgs
{
    public Monster who;
    public Monster cause;
    public float hp;
}

/// <summary>
/// 添加护盾事件
/// </summary>
public class MonsterAddSheilEventArgs : EventArgs
{
    public Monster who;
    public Monster cause;
    public float sheil;
}

/// <summary>
/// 添加魔法事件
/// </summary>
public class MonsterAddMagicEventArgs : EventArgs
{
    public Monster who;
    public Monster cause;
    public float magic;
}

/// <summary>
/// 魔法消耗事件
/// </summary>
public class MonsterMagicExpendEventArgs : EventArgs
{
    public Monster who;//谁消耗魔力值了
    public float magic;//消耗了多少
}

/// <summary>
/// 添加Buff事件
/// </summary>
public class MonsterAddBuffEventArgs : EventArgs
{
    public Monster who;//谁被添加buff
    public Monster cause;//谁添加的buff
    public BuffType type;
    public int maxLevel_ADD;
    public int times;

    public int addLevel;//添加的层数
    public int addLevelCount;//正在添加第几层
}

/// <summary>
/// 移除Buff事件
/// </summary>
public class MonsterRemoveBuffEventArgs : EventArgs
{
    public Monster who;
    public Monster cause;
    public BuffType type;
}

/// <summary>
/// 技能添加事件
/// </summary>
public class MonsterAddSkillEventArgs : EventArgs
{
    public Monster who;    // 学习技能的魔物
    public Type skillType;     // 学习的技能类型
}

/// <summary>
/// 技能使用事件
/// </summary>
public class MonsterUseSkillEventArgs : EventArgs
{
    public Monster who;    // 使用技能的魔物
    public Type skillType;     // 使用的技能类型
    public object target;      // 技能目标（Monster 或 Team）
}
/// <summary>
/// 老化事件
/// </summary>
public class MonsterOldEventArgs : EventArgs
{
    public Monster who;
    public int Oldlevel;//老化层数
}