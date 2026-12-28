using System;
using System.Collections.Generic;

namespace RemoteLectureSystem
{
    public class PacketBufferManager
    {
        static object _lockObj = new object();
        static Stack<Packet> _pool;
        static int _poolCapacity;

        public static void Init(int capacity)
        {
            _pool = new Stack<Packet>();
            _poolCapacity = capacity;
            Allocate();
        }

        static void Allocate()
        {
            for (int i = 0; i < _poolCapacity; ++i)
            {
                _pool.Push(new Packet());
            }
        }

        public static Packet Pop()
        {
            lock (_lockObj)
            {
                if (_pool.Count <= 0)
                {
                    Allocate();
                }

                return _pool.Pop();
            }
        }

        public static void Push(Packet packet)
        {
            lock (_lockObj)
            {
                _pool.Push(packet);
            }
        }
    }
}