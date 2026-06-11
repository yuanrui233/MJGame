// EventCenter.cs（全局事件中心）
using UnityEngine;
using System;
using System.Collections.Generic;

public static class EventCenter
{
    private static Dictionary<string, Action<object>> events = new Dictionary<string, Action<object>>();

    // 订阅事件
    public static void Subscribe(string eventName, Action<object> callback)
    {
        if (!events.ContainsKey(eventName)) events[eventName] = null;
        events[eventName] += callback;
    }

    // 取消订阅
    public static void Unsubscribe(string eventName, Action<object> callback)
    {
        if (events.ContainsKey(eventName))
        {
            events[eventName] -= callback;
            if (events[eventName] == null) events.Remove(eventName);
        }
    }

    // 触发事件
    public static void Publish(string eventName, object data = null)
    {
        if (events.TryGetValue(eventName, out Action<object> callback))
        {
            callback?.Invoke(data);
        }
    }
}
