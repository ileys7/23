using System.Collections;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;

namespace RemoteLectureSystem
{
    /// <summary>
    /// 메인쓰레드가 아닌 쓰레드에서 메인쓰레드로 함수를 호출할려고 할때 사용
    /// </summary>
    public class MainThreadDispatcher : ObjectSingleton<MainThreadDispatcher>
    {
        private static readonly Queue<Action> _executionQueue = new Queue<Action>();

        private void Update()
        {
            lock (_executionQueue)
            {
                while (_executionQueue.Count > 0)
                {
                    _executionQueue.Dequeue().Invoke();
                }
            }
        }

        public void Init()
        {

        }

        /// <summary> 메인 스레드에 작업 요청(코루틴) </summary>
        public void Request(IEnumerator coroutine)
        {
            lock (_executionQueue)
            {
                _executionQueue.Enqueue(() => { StartCoroutine(coroutine); });
            }
        }

        /// <summary> 메인 스레드에 작업 요청(메소드) </summary>
        public void Request(Action action)
        {
            Request(ActionWrapper(action));
        }

        /// <summary> 메인 스레드에 작업 요청 및 대기(await) </summary>
        public Task RequestAsync(Action action)
        {
            var tcs = new TaskCompletionSource<bool>();

            void WrappedAction()
            {
                try
                {
                    action();
                    tcs.TrySetResult(true);
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            }

            Request(ActionWrapper(WrappedAction));
            return tcs.Task;
        }

        /// <summary> 메인 스레드에 작업 요청 및 대기(await) + 값 받아오기 </summary>
        public Task<T> RequestAsync<T>(Func<T> action)
        {
            var tcs = new TaskCompletionSource<T>();

            void WrappedAction()
            {
                try
                {
                    var result = action();
                    tcs.TrySetResult(result);
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            }

            Request(ActionWrapper(WrappedAction));
            return tcs.Task;
        }

        /// <summary> Action을 코루틴으로 래핑 </summary>
        private IEnumerator ActionWrapper(Action a)
        {
            a();
            yield return null;
        }
    }
}