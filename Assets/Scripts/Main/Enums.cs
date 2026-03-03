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

/// <summary>
/// 技能攻击类型
/// </summary>
public enum SkillType
{
    SingleAtk,      //单体伤害
    TeamAtk,        //群体伤害
    SingleBuff,     //单体增益
    TeamBuff,       //群体增益
    Passive,        //被动技能
}

/// <summary>
/// 方便AI理解这个增益技能的具体作用
/// </summary>
public enum BuffSkillTypeAI
{
    Other,//不是增益技能
    Buff,//主要添加BUFF
    Cure,//主要治疗
    Shiled,//主要加盾
    Magic,//主要魔力维护
    reMoveBuff,//移除debuff
}

/// <summary>
/// 流派
/// </summary>
public enum Faction
{
    /// <summary>
    /// 默认流派，最基础的所有魔物都能获取的技能
    /// </summary>
    Default,
    /// <summary>
    /// 普通流派
    /// </summary>
    None,
    /// <summary>
    /// 专属技能
    /// </summary>
    Speacial,
    /// <summary>
    /// 攻击
    /// </summary>
    Atk,
    /// <summary>
    /// 水系流派（冻结、冻伤、霜冻）
    /// </summary>
    Water,
    /// <summary>
    /// 冻结流派
    /// </summary>
    Freezing,
    /// <summary>
    /// 冻伤、霜冻流派
    /// </summary>
    Frostbite,
    /// <summary>
    /// 火系流派
    /// </summary>
    Fire,
    /// <summary>
    /// 风系流派
    /// </summary>
    Wind,
    /// <summary>
    /// 土系流派
    /// </summary>
    Dirt,
    /// <summary>
    /// 治疗
    /// </summary>
    Cure,
    /// <summary>
    /// 再生流派
    /// </summary>
    Regeneration,
    /// <summary>
    /// 魔力维系
    /// </summary>
    AddMagic,
    /// <summary>
    /// 护盾（加盾）
    /// </summary>
    Shield,
    /// <summary>
    /// 物理
    /// </summary>
    Physical,
    /// <summary>
    /// 流血
    /// </summary>
    Bleeding,
    /// <summary>
    /// 暴击
    /// </summary>
    Crit,
    /// <summary>
    /// 驱散（移除buff/debuff）
    /// </summary>
    Dispel,
    /// <summary>
    /// 老化
    /// </summary>
    Old,
    /// <summary>
    /// 回蓝
    /// </summary>
    ReMagic,
    /// <summary>
    /// 能量
    /// </summary>
    Energy,
    /// <summary>
    /// 燃烧
    /// </summary>
    Burn,
    /// <summary>
    /// 中毒
    /// </summary>
    Poison,
    /// <summary>
    /// 辅助(增加增益、移除减益等非伤害性的技能)
    /// </summary>
    Assist,
    /// <summary>
    /// 带电
    /// </summary>
    Electrified,
    /// <summary>
    /// 减益（一些非元素系的减益）
    /// </summary>
    Debuff,

    /*预计还有：
    物理流血流派、盾爆流派
    攻击强化流派（每个buff+10伤害，攻击完默认移除所有）
     */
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

    Fire = 1,//着火
    Poison,//中毒
    Electrify,//带电
    Brokendefense,//破甲
    //petrifaction,//石化
    Thistle,//荆棘
    Freezing,//冻结
    Weakness,//虚弱
    Unlucky,//不幸
    Frostbite,//冻伤
    Frostburn,//霜冻
    Bleeding,//流血

    Strength = 101,//强力
    Protect,//保护
    IceShield,//寒冰护盾
    Regeneration,//再生
    SuperCrue,//治愈强化
    Lucky,//幸运
    Quick,//敏捷
    GiveMagic,//魔力输送
    LavaShield,//熔岩护盾
    //honour,//荣耀
    Old,//老化
    Energy,//能量
}

public enum Relics
{
    none,

    StarPowerBracelet,//星力手环
    FrostySnowflake,//冰霜雪花
    WandofFrosting,//结霜魔杖
    WaterFlowBadge,//流水徽章
    MagmaStone,//岩浆石
    FireGauntlet,//烈火手套
    PowerRing,//力量戒指
    LifeAmulet,//生命护符
    RegenGarland,//再生花环
    GhostIncenseBurner,//幽灵香炉
    HealingOintment,//治疗药膏
    HolyShield,//神圣盾牌
    TimedBomb,//定时炸弹
    GoldenStatue,//黄金雕像
    UndeadTotem,//不死图腾
    SafetyHelmet,//安全头盔
    FakeWarrant,//伪通缉令
    WarmTent,//温暖帐篷
    LavaBadge,//熔岩徽章
    HeroArmor,//英雄铠甲
    CriticalRing,//暴击指环
}

public enum Skills
{
    none,
    NormalAttack,//普通攻击

    FireBallSkill,//火球术
    IceBoltSkill,//寒冰弹
    IceStormSkill,//寒冰风暴
    DeepFreezeSkill,//深度冻结
    IceShieldSkill,//寒冰护盾
    IceScorchSkill,//冰灼
    IceSpikeSkill,//冰刺
    FrostEssenceHealSkill,//冰霜精华
    RegenHealSkill,//再生治疗
    LifeReverseSkill,//生命逆流
    FireTornadoSkill,//火龙卷
    FrozenSlimeSkill,//冰冻粘液*
    FrostArrowSkill,//寒冰箭
    IcyStrikeSkill,//凛寒一击*
    ColdCurseImprintSkill,//寒咒刻印
    IceCrystalInvocationSkill,//冰晶祈愿
    IceArmorSkill,//冰甲守护
    ColdAuraSkill,//寒气
    ThrowSnowballSkill,//投掷雪球*
    GrowingSnowballRollSkill,//滚雪球
    ColdGrowthSkill,//寒冷生长
    OvergrowthSkill,//过度生长
    AxeSwingSkill,//野蛮挥砍*
    ElementalAxeSkill,//元素飞斧
    FatalCleaveSkill,//致命劈砍
    SweepingAxeSkill,//横扫劈砍
    BloodyWhirlSkill,//血旋斧
    EndlessBleedSkill,//血流不止
    BlazeBiteSkill,//烈焰撕咬*
    BurningBloodClawSkill,//焚血爪击
    BlazeHowlSkill,//火海狂吠
    CombustStrikeSkill,//燃爆打击
    ScorchAuraSkill,//炙热火环
    FlameSurgeSkill,//火焰涌动
    ThornWitheredRootSkill,//荆棘枯根-*-哀悼之木
    ScorchedWoodBlazeSkill,//焦木焚焰-*-哀悼之木
    WitheringBreathSkill,//枯萎吐息-*-哀悼之木
    WitheredTreeRebirthSkill,//枯树再生-*-哀悼之木
    MoltenCompressHealSkill,//压缩治疗*
    LavaSurgeSkill,//熔岩涌动
    LavaHealSkill,//熔火治愈

    IceCrystalMagic_Passive,//冰晶魔力*
    SlimeInfection_Passive,//粘液感染*
    PowerfulFreeze_Passive,//强效冰冻
    HealSurplus_Passive,//治疗过剩
    CritHeal_Passive,//暴击治疗
    Thermotherapy_Passive,//保温疗法
    Cryotherapy_Passive,//低温疗法
    PerpetualIceberg_Passive,//永恒冰山
    RegenSpread_Passive,//再生蔓延
    LRC_Passive,//
    MoreFire_Passive,//多重着火
    SnowUponFrost_Passive,//雪上加霜
    KeepFrostbite_Passive,//持续冻伤
    SteadfastGuard_Passive,//坚守
    AutoShield_Passive,//自动护盾
    SnowmanSpirit_Passive,//雪人精神*
    ThickSkinned_Passive,//皮糙肉厚
    GrowingManaFlow_Passive,//渐生魔力
    IceCoreDetonate_Passive,//冰核爆破
    AgeBurst_Passive,//年龄爆破
    ProtectGrowth_Passive,//保护成长
    ThickSkull_Passive,//顽劣头骨*
    HeroicSpirit_Passive,//英雄气概
    Energized_Passive,//能量焕发
    BlazeBloodInstinct_Passive,//炎血本能*
    BurnSpread_Passive,//燃焰蔓延
    BloodErodeStrengthen_Passive,//血蚀强化
    InfernoRage_Passive,//炼狱狂怒
    MagicThorn_Passive,//魔法荆棘-*-哀悼之木
    BlazeIgniteExplode_Passive,//燃爆殉身*

}

public enum MonsterType
{
    NONE,//会返还父类，仅测试时使用
    IceSlime,//冰冻史莱姆
    IceElemental,//冰雪精
    SnowMan,//雪人
    GoblinAxeman,//哥布林斧兵
    Hellhound,//地狱猎犬
    LavaSlime,

    MourningWood,//哀悼之木（Boss）
}

public enum GameMode
{
    Normal,//普通模式
    Hard,//困难模式
    NIGHTMARE,//噩梦模式
}