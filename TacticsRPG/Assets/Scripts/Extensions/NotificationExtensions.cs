using System;
using UnityEngine;

public static class NotificationExtensions
{
    public static void AddObserver(this object obj, Action<object, object> handler, string notificationName, object sender = null)
    {
        NotificationCenter.AddObserver(handler, notificationName, sender);
    }

    public static void RemoveObserver(this object obj, Action<object, object> handler, string notificationName, object sender = null)
    {
        NotificationCenter.RemoveObserver(handler, notificationName, sender);
    }

    public static void PostNotification(this object obj, string notificationName, object e = null)
    {
        NotificationCenter.PostNotification(notificationName, obj, e);
    }

    public static void PostNotification(this object obj, string notificationName)
    {
        NotificationCenter.PostNotification(notificationName, obj, null);
    }
}