using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public static class DebugGameObjectSetting
{
    // 無限ループ（循環参照）を防ぐための訪問済みリスト
    private static HashSet<object> _visitedObjects = new HashSet<object>();
    public static void Validate(MonoBehaviour rootObject)
    {
        _visitedObjects.Clear();
        CheckRecursive(rootObject, rootObject.name);
        _visitedObjects.Clear();
    }

    private static void CheckRecursive(object target, string pathInfo)
    {
        if (target == null) return;

        if (_visitedObjects.Contains(target)) return;
        _visitedObjects.Add(target);
        Type type = target.GetType();
        if (type.Namespace != null && (type.Namespace.StartsWith("UnityEngine") || type.Namespace.StartsWith("UnityEditor")
        || type.Namespace.StartsWith("System")|| type.Namespace.StartsWith("TMPro")))
        {
            return;
        }
        var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);

        foreach (var field in fields)
        {
            bool hasSerializeField = field.GetCustomAttribute<SerializeField>() != null;
            bool isPublic = field.IsPublic;
            if (!hasSerializeField && !isPublic) continue;
            object value = field.GetValue(target);

            bool isNull = value == null || (value is UnityEngine.Object obj && obj == null);
            if (isNull)
            {
                // エラーログ：どこを経由して、どの変数がnullなのかを表示
                Debug.LogError($"<color=red>[Missing Reference]</color>\n" +
                               $"Path: {pathInfo} > <b>{type.Name}</b>\n" +
                               $"Variable: <b>{field.Name}</b> is NULL!", 
                               (target as UnityEngine.Object));
                continue;
            }
            if (value is MonoBehaviour monoBehaviour)
            {
                CheckRecursive(monoBehaviour, $"{pathInfo} > {field.Name}");
            }
            else if (value is IEnumerable list && !(value is string))
            {
                int index = 0;
                foreach (var item in list)
                {
                    if (item is MonoBehaviour itemMono)
                    {
                        CheckRecursive(itemMono, $"{pathInfo} > {field.Name}[{index}]");
                    }
                    index++;
                }
            }
        }
    }
}