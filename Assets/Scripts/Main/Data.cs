using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Data
{
    public float baseValue;//基础数据

    //加成容器：Key=唯一标识（如遗物ID、Buff实例、技能ID），Value=该标识对应的所有加成（按类型分）
    //用Dictionary保证"一个标识对应一组加成"，移除时直接删Key即可
    //readonly 只读修饰符
    //给变量加了这个标识后，变量只能在 声明时 或 构造函数里 赋值，之后再也不能修改。
    public readonly Dictionary<object, Dictionary<AdditiveType, float>> additives = new();

    //单独乘区
    public readonly Dictionary<object, float> extMultiZones = new();

    public Data(float baseValue)
    {
        this.baseValue = baseValue;
    }

    /// <returns>修正后的数值(float)</returns>

    public float Value()
    {
        //计算乘区前加法
        float preAddTotal = CalculateAdditiveTotal(AdditiveType.PreAdd);
        //计算乘区总系数
        float normalMultiTotal = 1 + CalculateAdditiveTotal(AdditiveType.Multi);

        //计算到普通乘区的中间结果
        float middleValue = (baseValue + preAddTotal) * normalMultiTotal;

        //计算单独乘区
        foreach (var (_, multiValue) in extMultiZones)
        {
            middleValue *= (multiValue); // 每个单独乘区都是 (系数) 相乘[没有+1!]
        }

        //计算乘区后加法
        float postAddTotal = CalculateAdditiveTotal(AdditiveType.PostAdd);

        // 最终公式：(基础值 + 乘前加总和) * 乘区总系数 + 乘后加总和
        float finalValue =  middleValue + postAddTotal;
        return finalValue < 0 ? 0 : finalValue;
    }

    /// <returns>修正后的数值(int)</returns>
    public int ValueI()
    {
        return Mathf.RoundToInt(Value());
    }

    /// <summary>
    /// 辅助：计算某类加成的总和
    /// </summary>
    /// <param name="type">加成类型枚举</param>
    /// <returns></returns>
    private float CalculateAdditiveTotal(AdditiveType type)
    {
        float total = 0;
        foreach (var (_, typeValueDict) in additives)
        {
            // 若该标识有当前类型的加成，累加
            if (typeValueDict.TryGetValue(type, out float value))
                total += value;
        }
        return total;
    }

    /// <summary>
    /// 添加加成（遗物/技能/Buff通用）
    /// </summary>
    /// <param name="key">唯一标识（遗物实例/技能ID字符串/Buff实例）</param>
    /// <param name="type">加成类型</param>
    /// <param name="value">加成数值（乘区传入0.2代表+20%）</param>
    public void AddAdditive(object key, AdditiveType type, float value)
    {
        // 若该key无记录，新建一个类型-数值字典
        // 用 字典[key] = 值 的语法时，如果 key 不存在，字典会自动新增这个 key，并把 值 绑定给它
        if (!additives.ContainsKey(key))
        {
            additives[key] = new Dictionary<AdditiveType, float>();
        }
        // 如果已有该类型加成，累加；否则直接赋值
        if (additives[key].ContainsKey(type))
        {
            additives[key][type] += value; // 累加而非覆盖
        }
        else
        {
            additives[key][type] = value;
        }
    }

    /// <summary>
    /// 添加单独乘区加成（遗物/技能/Buff通用）
    /// </summary>
    /// <param name="key">唯一标识（遗物实例/技能ID字符串/Buff实例）</param>
    /// <param name="value">加成数值（乘区传入0.2代表+20%）</param>
    public void AddExtMultiZones(object key, float value)
    {
        if (key == null) return;
        if(extMultiZones.ContainsKey(key))
        {
            extMultiZones[key] += value;
        }
        else
        {
            extMultiZones[key] = value;
        }
    }

    /// <summary>
    /// 移除加成（遗物卸下/技能结束/Buff消失时调用）
    /// </summary>
    /// <param name="key">添加时用的唯一标识（必须和Add时一致）</param>
    /// <param name="isextMultiZones">是否是删除单独乘区加成</param>
    public void RemoveAdditive(object key,bool isextMultiZones = false)
    {
        if (isextMultiZones)
            extMultiZones.Remove(key);
        else
            additives.Remove(key);
    }

    /// <summary>
    /// 清空所有加成（如战斗结束重置）
    /// </summary>
    public void ClearAllAdditives()
    {
        additives.Clear();
        extMultiZones.Clear();
    }

    public static float operator +(Data d1,Data d2)
    {
        return d1.Value() + d2.Value(); 
    }
    public static float operator *(Data d1, Data d2)
    {
        return d1.Value() * d2.Value();
    }
    public static float operator -(Data d1, Data d2)
    {
        return d1.Value() - d2.Value();
    }
    public static float operator /(Data d1, Data d2)
    {
        return d1.Value() / d2.Value();
    }
    public static float operator +(Data d1, float d2)
    {
        return d1.Value() + d2;
    }
    public static float operator *(Data d1, float d2)
    {
        return d1.Value() * d2;
    }
    public static float operator -(Data d1, float d2)
    {
        return d1.Value() - d2;
    }
    public static float operator /(Data d1, float d2)
    {
        return d1.Value() / d2;
    }
    public static float operator +(float d1, Data d2)
    {
        return d1 + d2.Value();
    }
    public static float operator *(float d1, Data d2)
    {
        return d1 * d2.Value();
    }
    public static float operator -(float d1, Data d2)
    {
        return d1 - d2.Value();
    }
    public static float operator /(float d1, Data d2)
    {
        return d1 / d2.Value();
    }
}