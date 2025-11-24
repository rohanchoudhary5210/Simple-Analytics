using System.Collections.Generic;
using Firebase.Analytics;
using UnityEngine;

public static class SimpleAnalytics
{
    /// <summary>
    /// Universal Firebase Analytics logger.
    /// Example:
    /// SimpleAnalytics.Log("level_complete", ("level", 5), ("time", 42.5f), ("mode", "hard"));
    /// </summary>
    public static void Log(string eventName, params (string key, object value)[] parameters)
    {
        if (string.IsNullOrEmpty(eventName))
        {
            Debug.LogWarning("Event name is empty!");
            return;
        }

        // No parameters? Send simple event
        if (parameters == null || parameters.Length == 0)
        {
            FirebaseAnalytics.LogEvent(eventName);
            return;
        }

        // Convert to Firebase parameters
        List<Parameter> firebaseParams = new List<Parameter>();

        foreach (var p in parameters)
        {
            string key = p.key;
            object value = p.value;

            // Automatically detect type
            if (value is int i)
                firebaseParams.Add(new Parameter(key, i));
            else if (value is long l)
                firebaseParams.Add(new Parameter(key, l));
            else if (value is float f)
                firebaseParams.Add(new Parameter(key, f));
            else if (value is double d)
                firebaseParams.Add(new Parameter(key, d));
            else if (value is bool b)
                firebaseParams.Add(new Parameter(key, b ? 1 : 0));
            else if (value is string s)
                firebaseParams.Add(new Parameter(key, s));
            else
                firebaseParams.Add(new Parameter(key, value.ToString())); // fallback
        }

        FirebaseAnalytics.LogEvent(eventName, firebaseParams.ToArray());
    }
}
