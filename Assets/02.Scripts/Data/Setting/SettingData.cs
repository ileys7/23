using System;
using System.CodeDom;
using Sirenix.OdinInspector;
using UnityEngine;
using Object = UnityEngine.Object;

public abstract class SettingData<T> : ScriptableObject where T : SettingData<T>
{
    private static T _data;

    public static T Data => _data;
}