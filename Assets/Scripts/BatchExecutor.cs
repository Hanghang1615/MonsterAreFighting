using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 通用批量执行工具类
/// 化简重复的单参数函数调用
/// </summary>
//（静态类，直接调用，无需实例化）
public static class BatchExecutor
{
    /// <summary>
    /// 批量执行「单参数函数」：每个传入的参数都执行一次目标函数
    /// </summary>
    /// <typeparam name="TParam">函数的参数类型（如Skills、Monster等）</typeparam>
    /// <param name="action">要执行的单参数函数（例：monster.AddSkill、list.Add）</param>
    /// <param name="paramsList">要传入函数的参数数组（可传任意多个同类型参数）</param>
    public static void Execute<TParam>(Action<TParam> action, params TParam[] paramsList)
    {
        // 空值校验（避免传入null导致报错）
        if (action == null)
        {
            Debug.LogError("BatchExecutor.Execute：目标函数（action）不能为空！");
            return;
        }
        if (paramsList == null || paramsList.Length == 0)
        {
            Debug.LogWarning("BatchExecutor.Execute：未传入任何参数，无需执行！");
            return;
        }

        // 遍历所有参数，逐个执行函数
        foreach (TParam param in paramsList)
        {
            action.Invoke(param); // 执行函数（等价于 action(param)）
        }
    }

    /// <summary>
    /// 重载：支持传入List类型参数（适配已存在的参数列表）
    /// </summary>
    /// <typeparam name="TParam">函数的参数类型</typeparam>
    /// <param name="action">要执行的单参数函数</param>
    /// <param name="paramsList">参数列表（List<TParam>）</param>
    public static void Execute<TParam>(Action<TParam> action, List<TParam> paramsList)
    {
        // 直接调用上面的数组版本（List转数组）
        Execute(action, paramsList?.ToArray() ?? Array.Empty<TParam>());
    }
}