using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum DamageType
{
    Wind,       // 风
    Fire,       // 火
    Dirt,      // 土
    Water,      // 水
    Physical,   // 物理
    Magic,      // 魔法
    Debuff,     // 减益
    None,       // 无
}

// 加成类型枚举（标记加成属于哪类计算阶段）
public enum AdditiveType
{
    PreAdd,   // 乘区前加法
    Multi,    // 乘区（系数，最终计算为 1 + 所有Multi总和）
    PostAdd   // 乘区后加法
}


public enum SkillType
{
    SingleAtk,      //单体伤害
    TeamAtk,        //群体伤害
    SingleBuff,     //单体增益
    TeamBuff,       //群体增益
}


public enum BuffType
{
    none = 0,//无
    fire = 1,//着火
    poision,//中毒
    electrify,//带电
    armorPenetration,//破甲
    petrifaction,//石化
    thistle,//荆棘
    freezing,//冻结
    weakness,//虚弱
    unlucky,//不幸

    strength = 101,//强力
    protect,//保护
    regeneration,//再生
    supercrue,//治愈强化
    lucky,//幸运
    quick,//敏捷
    givemagic,//魔力输送
    honour,//荣耀
}