using System;
using System.Collections.Generic;

public static class EventBus
{
    private static readonly Dictionary<string, Action<object>> eventTable = new Dictionary<string, Action<object>>();

    public static void Subscribe(string eventName, Action<object> callback)
    {
        if (!eventTable.TryGetValue(eventName, out var action))
        {
            action = null;
        }

        eventTable[eventName] = action + callback;
    }

    public static void Unsubscribe(string eventName, Action<object> callback)
    {
        if (eventTable.TryGetValue(eventName, out var action))
        {
            eventTable[eventName] = action - callback;
            if (eventTable[eventName] == null)
            {
                eventTable.Remove(eventName);
            }
        }
    }

    public static void Publish(string eventName, object payload = null)
    {
        if (eventTable.TryGetValue(eventName, out var action))
        {
            action?.Invoke(payload);
        }
    }
}

public static class GameEvents
{
    public const string GamePaused = "GamePaused";
    public const string SpellCastStarted = "SpellCastStarted";
    public const string SpellCastFinished = "SpellCastFinished";
    public const string TargetChanged = "TargetChanged";
}
