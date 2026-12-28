using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RemoteLectureSystem
{
    /// <summary>
    /// 수신된 메시지를 Unity의 메인쓰레드에서 수행하게 한다.
    /// </summary>
    public class LogicMessageDispatcher : MonoBehaviour, IMessageDispatcher
    {
        private static LogicMessageDispatcher _instance;
        private bool _start;

        public static LogicMessageDispatcher Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = GameObject.FindObjectOfType(typeof(LogicMessageDispatcher)) as LogicMessageDispatcher;

                    if (_instance == null)
                    {
                        GameObject container = new GameObject();
                        container.name = "LogicMessageDispatcher";
                        _instance = container.AddComponent<LogicMessageDispatcher>() as LogicMessageDispatcher;
                        DontDestroyOnLoad(_instance.gameObject);
                    }
                }

                return _instance;
            }
        }

        DoubleBufferingQueue _messageQueue = new DoubleBufferingQueue();

        public void StartDispatcher()
        {
            if (_start)
                return;

            StartCoroutine(ProcessMessage());
            _start = true;
        }

        public void OnMessage(UserToken user, ArraySegment<byte> buffer)
        {
            Packet msg = new Packet(buffer, user);
            _messageQueue.Enqueue(msg);
        }

        private IEnumerator ProcessMessage()
        {
            while (true)
            {
                DispatchAll(_messageQueue.GetAll());
                yield return null;
            }
        }

        void DispatchAll(Queue<Packet> queue)
        {
            while (queue.Count > 0)
            {
                Packet msg = queue.Dequeue();
                if (!msg.Owner.IsConnected)
                    continue;

                msg.Owner.OnMessage(msg);
            }
        }
    }
}