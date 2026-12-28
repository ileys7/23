using System.Reflection;
using UnityEngine;

public class SettingDataLoader
{
    /// <summary>
    /// 게임 최초 시작시 호출된다.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Load()
    {
        Object[] objects = Resources.LoadAll("Data");
        for (int i = 0; i < objects.Length; i++)
        {
            var dataField = objects[i].GetType().BaseType.GetField("_data",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static);

            if (dataField == null)
                continue;

            dataField.SetValue(objects[i], objects[i]);
        }
    }
}