using System;
using System.Collections.Generic;
using System.Net.Sockets;

namespace RemoteLectureSystem
{
    class SocketAsyncEventArgsPool
    {
        Stack<SocketAsyncEventArgs> _pool;

        public int Count => _pool.Count;

        public SocketAsyncEventArgsPool(int capacity)
        {
            _pool = new Stack<SocketAsyncEventArgs>(capacity);
        }

        public void Push(SocketAsyncEventArgs item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("Items added to a SocketAsyncEventArgsPool cannot be null");
            }

            lock (_pool)
            {
                _pool.Push(item);
            }
        }

        public SocketAsyncEventArgs Pop()
        {
            lock (_pool)
            {
                return _pool.Pop();
            }
        }
    }
}
