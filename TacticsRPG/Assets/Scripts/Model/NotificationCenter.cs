using System;
using System.Collections.Generic;
using UnityEngine;

public static class NotificationCenter
{
    private static Dictionary<string, Dictionary<object, List<Action<object, object>>>> _listeners = 
        new Dictionary<string, Dictionary<object, List<Action<object, object>>>>();

    // Domain reload is disabled: drop observers left over from the last play session.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        _listeners = new Dictionary<string, Dictionary<object, List<Action<object, object>>>>();
    }

    public static void AddObserver(Action<object, object> handler, string notificationName, object sender = null)
    {
        if (handler == null || string.IsNullOrEmpty(notificationName))
            return;

        if (!_listeners.ContainsKey(notificationName))
            _listeners[notificationName] = new Dictionary<object, List<Action<object, object>>>();

        var senderKey = sender ?? typeof(object);
        if (!_listeners[notificationName].ContainsKey(senderKey))
            _listeners[notificationName][senderKey] = new List<Action<object, object>>();

        _listeners[notificationName][senderKey].Add(handler);
    }

    public static void RemoveObserver(Action<object, object> handler, string notificationName, object sender = null)
    {
        if (handler == null || string.IsNullOrEmpty(notificationName))
            return;

        if (!_listeners.ContainsKey(notificationName))
            return;

        var senderKey = sender ?? typeof(object);
        if (!_listeners[notificationName].ContainsKey(senderKey))
            return;

        _listeners[notificationName][senderKey].Remove(handler);

        // Clean up empty collections
        if (_listeners[notificationName][senderKey].Count == 0)
            _listeners[notificationName].Remove(senderKey);

        if (_listeners[notificationName].Count == 0)
            _listeners.Remove(notificationName);
    }

    public static void PostNotification(string notificationName, object sender, object e = null)
    {
        if (string.IsNullOrEmpty(notificationName))
            return;

        if (!_listeners.ContainsKey(notificationName))
            return;

        var senderKey = sender ?? typeof(object);

        // Notify specific sender listeners
        if (_listeners[notificationName].ContainsKey(senderKey))
        {
            var handlers = new List<Action<object, object>>(_listeners[notificationName][senderKey]);
            foreach (var handler in handlers)
            {
                try
                {
                    handler(sender, e);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Exception in notification handler: {ex}");
                }
            }
        }

        // Notify global listeners (null sender key)
        if (!senderKey.Equals(typeof(object)) && _listeners[notificationName].ContainsKey(typeof(object)))
        {
            var handlers = new List<Action<object, object>>(_listeners[notificationName][typeof(object)]);
            foreach (var handler in handlers)
            {
                try
                {
                    handler(sender, e);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Exception in notification handler: {ex}");
                }
            }
        }
    }

    public static void Clear()
    {
        _listeners.Clear();
    }
}