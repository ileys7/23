using System;

namespace RemoteLectureSystem
{
    public interface IMessageDispatcher
    {
        void OnMessage(UserToken user, ArraySegment<byte> buffer);
    }
}