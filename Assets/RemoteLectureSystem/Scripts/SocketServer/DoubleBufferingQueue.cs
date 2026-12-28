using System.Collections.Generic;

namespace RemoteLectureSystem
{
    /// <summary>
    /// 두개의 큐를 교체하면서 사용
    /// </summary>
    public class DoubleBufferingQueue
    {
        // 실제 데이터가 들어갈 큐.
        private Queue<Packet> _queue1 = new Queue<Packet>();
        private Queue<Packet> _queue2 = new Queue<Packet>();

        // 각각의 큐에 대한 참조.
        private Queue<Packet> _refInput;
        private Queue<Packet> _refOutput;

        object _lockWrite = new object();


        public DoubleBufferingQueue()
        {
            // 초기 세팅은 큐와 참조가 1:1로 매칭되게 설정한다.
            _refInput = _queue1;
            _refOutput = _queue2;
        }

        /// <summary>
        /// IO스레드에서 전달한 패킷을 보관한다.
        /// </summary>
        /// <param name="msg"></param>
        public void Enqueue(Packet msg)
        {
            lock (_lockWrite)
            {
                _refInput.Enqueue(msg);
            }
        }

        public Queue<Packet> GetAll()
        {
            Swap();
            return _refOutput;
        }

        /// <summary>
        /// 입력큐와 출력큐를 뒤바꾼다.
        /// </summary>
        private void Swap()
        {
            lock (_lockWrite)
            {
                Queue<Packet> temp = _refInput;
                _refInput = _refOutput;
                _refOutput = temp;
            }
        }
    }
}
