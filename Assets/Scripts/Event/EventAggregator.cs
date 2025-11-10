using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


/// <summary>
/// 事件聚合器
/// </summary>
public class EventAggregator
{
   

    /// <summary>
    /// 事件订阅列表(事件类型,该事件对应的所有订阅者列表)
    /// </summary>
    Dictionary<Type, List<Delegate>> eventSubscribers = new();// 存储常规订阅（键：事件类型，值：订阅者列表）
    private Dictionary<Type, List<Delegate>> oneTimeSubscribers = new();// 存储存储一次性订阅（键：事件类型，值：一次性订阅者列表）

    /// <summary>
    /// <para>订阅事件</para>
    /// <para>定义：订阅事件是指某个组件（订阅者）向事件聚合器表明自己对特定类型的事件感兴趣，当该类型的事件发生时，订阅者希望收到通知并执行相应的处理逻辑。</para>
    /// <para>作用：让订阅者能够监听特定事件，当事件触发时，订阅者可以执行相应的操作。这使得不同组件之间可以在不直接依赖彼此的情况下进行通信。</para>
    /// </summary>
    /// <typeparam name="T">事件参数类型(必须继承自EventArgs)</typeparam>
    /// <param name="action">当事件触发时要执行的方法</param>
    public void Subscribe<T>(Action<T> action) where T : EventArgs
    {
        // 1. 获取事件类型（例如MonsterHurtEventArgs）
        Type eventType = typeof(T);

        // 2. 检查是否已有该类型事件的订阅者列表
        if (!eventSubscribers.ContainsKey(eventType))
        {
            // 如果没有，创建一个新的空列表
            eventSubscribers[eventType] = new List<Delegate>();
        }

        // 3. 将订阅者的方法添加到对应事件的列表中
        eventSubscribers[eventType].Add(action);
    }

    /// <summary>
    /// 一次性订阅（事件触发后自动取消订阅）
    /// </summary>
    public void SubscribeOnce<T>(Action<T> action) where T : EventArgs
    {
        Type eventType = typeof(T);
        if (!oneTimeSubscribers.ContainsKey(eventType))
        {
            oneTimeSubscribers[eventType] = new List<Delegate>();
        }
        oneTimeSubscribers[eventType].Add(action);
    }


    /// <summary>
    /// <para>发布事件</para>
    /// <para>定义：发布事件是指某个组件（发布者）向事件聚合器发送一个特定类型的事件，并携带相关的事件数据。事件聚合器会将该事件通知给所有订阅了该类型事件的订阅者。</para>
    /// <para>作用：触发事件，通知所有对该事件感兴趣的订阅者执行相应的操作。这使得发布者可以在不关心有哪些订阅者的情况下，将信息传递给其他组件。</para>
    /// </summary>
    /// <typeparam name="T">事件参数类型</typeparam>
    /// <param name="args">事件附带的数据</param>
    public void Publish<T>(ref T args) where T : EventArgs
    {
        // 1. 获取事件类型
        Type eventType = typeof(T);

        // 2. 检查是否有模块订阅了该事件
        if (eventSubscribers.ContainsKey(eventType))
        {
            // 3. 遍历所有订阅者
            foreach (Delegate action in eventSubscribers[eventType])
            {
                // 4. 执行每个订阅者的方法，并传入事件数据
                ((Action<T>)action)(args);
            }
        }

        // 5. 再执行一次性订阅（执行后自动移除）
        if (oneTimeSubscribers.ContainsKey(eventType))
        {
            // 先获取获取当前的一次性订阅列表并清空存储（避免二次触发）
            var tempSubscribers = oneTimeSubscribers[eventType].ToList();
            oneTimeSubscribers[eventType].Clear();

            // 执行触发一次性订阅的方法
            foreach (Delegate action in tempSubscribers)
            {
                ((Action<T>)action)(args);
            }
        }
    }

    /// <summary>
    /// <para>取消订阅事件</para>
    /// <para>定义：取消订阅事件是指从事件聚合器中移除某个订阅者对特定类型事件的监听。当订阅者不再需要接收该事件的通知时，通过此方法解除关联。</para>
    /// <para>作用：避免订阅者继续接收已不再关心的事件通知，释放资源，防止内存泄漏（如组件销毁前需取消订阅）。</para>
    /// </summary>
    /// <typeparam name="T">事件参数类型</typeparam>
    /// <param name="action">要取消订阅的方法</param>
    public void Unsubscribe<T>(Action<T> action) where T : EventArgs
    {
        Type eventType = typeof(T);
        if (eventSubscribers.ContainsKey(eventType))
        {
            eventSubscribers[eventType].Remove(action);
        }
    }
    /// <summary>
    /// <para>一键清空所有订阅（常规订阅 + 一次性订阅）</para>
    /// <para>场景：战斗结束、游戏场景切换、全局重置时使用</para>
    /// </summary>
    public void ClearAllSubscribers()
    {
        eventSubscribers.Clear();
        oneTimeSubscribers.Clear();
    }
}


/*
   //单例模式
   private static EventAggregator instance;
   public static EventAggregator Instance
   {
       get
       {
           if (instance == null)//第一次调用时创建实例
               instance = new EventAggregator();
           return instance;//后续调用直接返回已有实例
       }
   }
   */