using UnityEngine;
using System;

namespace RemoteLectureSystem
{
    /// <summary>
    /// 게임오브젝트와 연결할 싱글톤에 사용
    /// 이클래스를 상속한 클래스를 다시상속하지 말것
    /// </summary>
    /// <typeparam name="T">구상 클래스</typeparam>
    public class ObjectSingleton<T> : MonoBehaviour where T : ObjectSingleton<T>
    {
        private static T _instance = null;

        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = GameObject.FindObjectOfType(typeof(T)) as T;

                    if (_instance == null)
                    {
                        Type t = typeof(T);

                        GameObject container = new GameObject();
                        container.name = t.Name;
                        _instance = container.AddComponent(t) as T;
                    }
                }

                return _instance;
            }
        }

        public static void ReleaseInstance()
        {
            if (_instance == null)
                return;

            GameObject.Destroy(_instance.gameObject);
            _instance = null;
        }
    }
}
