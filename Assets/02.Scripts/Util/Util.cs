using UnityEngine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Random = UnityEngine.Random;

public static class Util
{
    public static T GetComponentHierarchy<T>(GameObject gameObject) where T: UnityEngine.Component
    {
        T component = gameObject.GetComponent<T>();

        if (component != null)
            return component;

        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            Transform child = gameObject.transform.GetChild(i);
            component = GetComponentHierarchy<T>(child.gameObject);
            if (component != null)
                return component;
        }

        return null;
    }

    private static void AddRendererList(GameObject gameObject, List<Renderer> rendererList)
    {
        Renderer renderer = gameObject.GetComponent<Renderer>();
        if (renderer != null)
            rendererList.Add(renderer);

        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            AddRendererList(gameObject.transform.GetChild(i).gameObject, rendererList);
        }
    }

    public static void SetTag(GameObject gameObject, string tag)
    {
        gameObject.tag = tag;
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            Transform child = gameObject.transform.GetChild(i);
            SetTag(child.gameObject, tag);
        }
    }

    public static void SetLayer(GameObject gameObject, string layer)
    {
        gameObject.layer = LayerMask.NameToLayer(layer);
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            Transform child = gameObject.transform.GetChild(i);
            SetLayer(child.gameObject, layer);
        }
    }

    public static void SetLayer(GameObject gameObject, int layer)
    {
        gameObject.layer = layer;
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            Transform child = gameObject.transform.GetChild(i);
            SetLayer(child.gameObject, layer);
        }
    }

    public static void SetHideFlag(GameObject gameObject, HideFlags flags)
    {
        gameObject.hideFlags = flags;
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            Transform child = gameObject.transform.GetChild(i);
            SetHideFlag(child.gameObject, flags);
        }
    }

    public static Transform FindChildByName(Transform current, string name)
    {
        if (current.name == name)
            return current;

        for (int i = 0; i < current.childCount; ++i)
        {
            Transform found = FindChildByName(current.GetChild(i), name);
            if (found != null)
                return found;
        }

        return null;
    }

    public static T GetRandomListItem<T>(List<T> list)
    {
        int rand = UnityEngine.Random.Range(0, list.Count);
        return list[rand];
    }

    public static T GetRandomListItem<T>(IReadOnlyList<T> list)
    {
        int rand = UnityEngine.Random.Range(0, list.Count);
        return list[rand];
    }

    public static T GetRandomListItemAndRemove<T>(List<T> list)
    {
        int rand = UnityEngine.Random.Range(0, list.Count);
        T item = list[rand];
        list.Remove(item);

        return item;
    }

    public static string RemoveFileExtension(string fileName)
    {
        int index = fileName.LastIndexOf(".");
        if (index != -1)
            return fileName.Substring(0, index);

        return fileName;
    }

    public static int FindIndex(Enum selectIdx, Type type)
    {
        Array enumArray = System.Enum.GetValues(type);

        for (int i = 0; i < enumArray.Length; i++)
        {
            if (selectIdx.ToString().CompareTo((enumArray.GetValue(i)).ToString()) == 0)
                return i;
        }

        return -1;
    }
    
    public static T StringToEnum<T>(string str)
    {
        return (T)Enum.Parse(typeof(T), str);
    }

    public static Enum IndexToType(int index, Type type)
    {
        Array enumArray = System.Enum.GetValues(type);

        if (index < 0 || index >= enumArray.Length)
            return (Enum)enumArray.GetValue(0);

        return (Enum)enumArray.GetValue(index);
    }

    public static TKey GetKeyByValue<TKey, TValue>(Dictionary<TKey, TValue> dictionary, TValue value)
    {
        foreach (KeyValuePair<TKey, TValue> item in dictionary)
        {
            if (item.Value.Equals(value))
                return item.Key;
        }
        return default(TKey);
    }

    public static System.Collections.Hashtable MakeHash(params object[] args)
    {
        System.Collections.Hashtable hashTable = new System.Collections.Hashtable(args.Length / 2);
        if (args.Length % 2 != 0)
        {
            Debug.LogError("Hash requires an even number of arguments");
            return null;
        }
        else
        {
            int i = 0;
            while (i < args.Length - 1)
            {
                hashTable.Add(args[i], args[i + 1]);
                i += 2;
            }
            return hashTable;
        }
    }

    public static T CopyComponent<T>(T original, GameObject destination) where T : UnityEngine.Component
    {
        System.Type type = original.GetType();
        var dst = destination.GetComponent(type) as T;
        if (!dst) dst = destination.AddComponent(type) as T;
        var fields = type.GetFields();
        foreach (var field in fields)
        {
            if (field.IsStatic) continue;
            field.SetValue(dst, field.GetValue(original));
        }
        var props = type.GetProperties();
        foreach (var prop in props)
        {
            if (!prop.CanWrite || !prop.CanWrite || prop.Name == "name") continue;
            prop.SetValue(dst, prop.GetValue(original, null), null);
        }
        return dst as T;
    }

    public static string ConvertMinuteStripString(int value)
    {
        int minute = value / 60;
        int second = value % 60;

        if (minute > 0)
        {
            return string.Format("{0} : {1:D2}", minute, second);
        }
        else
        {
            return second.ToString();
        }
    }

    public static string ConvertMinuteString(float second)
    {
        var span = System.TimeSpan.FromSeconds(second);
        return $"{span.Minutes:00}:{span.Seconds:00}";
    }

    public static string NumToCommaString(int value)
    {
        if (value == 0)
            return value.ToString();

        return string.Format("{0:#,###}", value);
    }

    public static string NumToCommaString(long value)
    {
        if (value == 0)
            return value.ToString();

        return string.Format("{0:#,###}", value);
    }

    public static void ShuffleList<T>(List<T> list)
    {
        int random1;
        int random2;

        T tmp;

        for (int index = 0; index < list.Count; ++index)
        {
            random1 = UnityEngine.Random.Range(0, list.Count);
            random2 = UnityEngine.Random.Range(0, list.Count);

            tmp = list[random1];
            list[random1] = list[random2];
            list[random2] = tmp;
        }
    }

    public static T CreateGameObject<T>() where T : MonoBehaviour
    {
        return CreateGameObject<T>(null, Vector3.zero, Quaternion.identity);
    }

    public static T CreateGameObject<T>(Transform parent) where T : MonoBehaviour
    {
        return CreateGameObject<T>(parent, Vector3.zero, Quaternion.identity);
    }

    public static T CreateGameObject<T>(Transform parent, Vector3 pos) where T : MonoBehaviour
    {
        return CreateGameObject<T>(parent, pos, Quaternion.identity);
    }

    public static T CreateGameObject<T>(Transform parent, Vector3 pos, Quaternion rot) where T : MonoBehaviour
    {
        GameObject obj = new GameObject();
        
        if(parent != null)
        {
            obj.transform.SetParent(parent);
            obj.transform.localPosition = pos;
            obj.transform.localRotation = rot;
        }

        obj.name = typeof(T).Name;
        return obj.AddComponent<T>();
    }

    public static T RandomEnum<T>()
    {
        Array values = Enum.GetValues(typeof(T));
        return (T)values.GetValue(UnityEngine.Random.Range(0, values.Length));
    }

    public static float MoveTowards(float current, float target, float maxDistanceDelta)
    {
        if (current == target)
            return current;

        if (current < target)
        {
            current += maxDistanceDelta;
            current = Mathf.Min(current, target);
        }
        else
        {
            Debug.Log("C " + current + "   " + target + " " + maxDistanceDelta);
            current -= maxDistanceDelta;
            current = Mathf.Max(current, target);
        }

        return current;
    }

    /// <summary>
    /// 가속도 계산
    /// </summary>
    /// <param name="speed"></param>
    /// <param name="curAcc"></param>
    /// <param name="acc"></param>
    /// <param name="deltaTime"></param>
    /// <returns></returns>
    public static float CalcAcceleration(float speed, float curAcc, float acc, float deltaTime)
    {
        return (speed + curAcc) * deltaTime + (0.5f * acc * deltaTime * deltaTime);
    }

    /// <summary>
    /// 가속도계산, 기본속도가0일때사용
    /// </summary>
    /// <param name="curAcc"></param>
    /// <param name="acc"></param>
    /// <param name="deltaTime"></param>
    /// <returns></returns>
    public static float CalcAccelerationNonSpeed(float curAcc, float acc, float deltaTime)
    {
        return curAcc * deltaTime + (0.5f * acc * deltaTime * deltaTime);
    }

    /// <summary>
    /// 각도를 180에서 -180값으로 변경
    /// </summary>
    /// <param name="angle"></param>
    /// <returns></returns>
    public static float SingedAngle(float angle)
    {
        angle %= 360;
        return angle > 180 ? angle - 360 : angle;
    }

    public static bool IsTouchUI()
    {
            // UI위에 있는지 확인
        if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
        {
            return true;
        }

        // 터치시 UI위에 있는지 확인
        for (int i = 0; i < Input.touchCount; i++)
        {
            var touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began)
            {
                if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public static string[] GetEnumDescriptionArray(Type type)
    {
        Array enumArray = System.Enum.GetValues(type);

        string[] descriptionArray = new string[enumArray.Length];

        int count = 0;
        foreach (var value in enumArray)
        {
            var memInfo = type.GetMember(value.ToString());
            object[] attributes = memInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
            string description = ((DescriptionAttribute)attributes[0]).Description;
            descriptionArray[count] = description;
            count++;
        }

        return descriptionArray;
    }

    public static int GetEnumCount(Type type)
    {
        return System.Enum.GetValues(type).Length;
    }

    public static string GetEnumDescription(Enum value)
    {
        System.Reflection.FieldInfo fi = value.GetType().GetField(value.ToString());

        DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(
            typeof(DescriptionAttribute), false);

        if (attributes.Length > 0)
            return attributes[0].Description;
        else
            return value.ToString();
    }

    public static bool CalcWithinPercent(int percent)
    {
        int rnd = Random.Range(0, 100);
        if (percent > rnd)
            return true;

        return false;
    }

    public static int GetWeightIndex(params int[] weights)
    {
        if (weights.Length == 0)
            return -1;

        int totalWeight = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            totalWeight += weights[i];
        }

        if (totalWeight == 0)
            return -1;

        int rnd = Random.Range(0, totalWeight);
        int _curWeight = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            _curWeight += weights[i];

            if (rnd < _curWeight)
                return i;
        }

        return -1;
    }

#if UNITY_EDITOR
    public static float GetAnimationLength(GameObject gameObject, int nameHash)
    {
        var animator = Util.GetComponentHierarchy<Animator>(gameObject);
        var runtimeController = animator.runtimeAnimatorController;
        if (runtimeController == null)
        {
            Debug.LogErrorFormat("RuntimeAnimatorController must not be null.");
            return 0f;
        }

        var controller = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(UnityEditor.AssetDatabase.GetAssetPath(runtimeController));
        if (controller == null)
        {
            Debug.LogErrorFormat("AnimatorController must not be null.");
            return 0f;
        }

        foreach (var state in controller.layers[0].stateMachine.states)
        {
            if (nameHash == state.state.nameHash)
            {
                for (int i = 0; i < animator.runtimeAnimatorController.animationClips.Length; i++)
                {
                    if (state.state.motion.name == animator.runtimeAnimatorController.animationClips[i].name)
                    {
                        return animator.runtimeAnimatorController.animationClips[i].length;
                    }
                }
            }
        }

        return 0f;
    }
#endif
}