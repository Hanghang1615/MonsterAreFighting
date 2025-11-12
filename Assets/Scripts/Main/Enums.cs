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
    Passive,        //被动技能
}

public enum Rarity
{
    White = 0,  //白色
    Green = 1,  //普通（绿色）
    Blue = 2,   //稀有（蓝色）
    Gold = 3,   //史诗（金色）
}

public enum ChooseMonsterType
{
    HealthMax,//生命值最大者
    HealthMin,//生命值最小者
}

public enum BuffType
{
    none = 0,//无

    fire = 1,//着火
    poison,//中毒
    electrify,//带电
    brokendefense,//破甲
    //petrifaction,//石化
    thistle,//荆棘
    freezing,//冻结
    weakness,//虚弱
    unlucky,//不幸
    frostbite,//冻伤
    frostburn,//霜冻

    strength = 101,//强力
    protect,//保护
    iceShield,//寒冰护盾
    //regeneration,//再生
    //supercrue,//治愈强化
    //lucky,//幸运
    //quick,//敏捷
    //givemagic,//魔力输送
    //honour,//荣耀
}

public enum Relics
{
    StarPowerBracelet,//星力手环
    FrostySnowflake,//冰霜雪花
    WandofFrosting,//结霜魔杖
    WaterFlowBadge,//流水徽章
}

public enum Skills
{
    FireballSkill,//火球术
    IceBoltSkill,//寒冰弹
    IceStormSkill,//寒冰风暴
    DeepFreezeSkill,//深度冻结
    IceShieldSkill,//寒冰护盾
    IceScorchSkill,//冰灼
    IceSpikeSkill,//冰刺

    MoreFreezing_Passive,//多层冻结
    MoreFrostbite_Passive,//多层冻伤
    PowerfulFreeze_Passive,//强效冰冻
    HealSurplus_Passive,//治疗过剩
    CritHeal_Passive,//暴击治疗

}