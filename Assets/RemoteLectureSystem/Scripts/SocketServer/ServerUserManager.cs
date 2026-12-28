using System.Collections.Generic;
using System;
using System.Threading;
using UnityEngine;

namespace RemoteLectureSystem
{
    public class ServerUserManager
    {
        private object _lockUser = new object();
        private List<UserToken> _userList = new List<UserToken>();

        private Timer _timerHeartbeat;
        private long _heartbeatDuration;

        public void StartHeartbeatChecking(uint checkIntervalSec, uint allowDurationSec)
        {
            _heartbeatDuration = allowDurationSec * 10000000;
            _timerHeartbeat = new Timer(CheckHeartbeat, null, 1000 * checkIntervalSec, 1000 * checkIntervalSec);
        }

        public void StopHeartbeatChecking()
        {
            _timerHeartbeat.Dispose();
        }

        public void Add(UserToken user)
        {
            lock (_lockUser)
            {
                _userList.Add(user);
            }
        }

        public void Remove(UserToken user)
        {
            lock (_lockUser)
            {
                _userList.Remove(user);
            }
        }

        public bool IsExist(UserToken user)
        {
            lock (_lockUser)
            {
                return _userList.Exists(obj => obj == user);
            }
        }

        public int GetTotalCount()
        {
            lock (_lockUser)
            {
                return _userList.Count;
            }
        }

        public void CloseAll()
        {
            lock (_lockUser)
            {
                for (int i = 0; i < _userList.Count; ++i)
                {
                    _userList[i].Peer.Remove();
                    _userList[i].Close();
                }
                _userList.Clear();
            }
        }

        private void CheckHeartbeat(object state)
        {
            long allowed_time = DateTime.Now.Ticks - this._heartbeatDuration;

            lock (_lockUser)
            {
                for (int i = 0; i < _userList.Count; ++i)
                {
                    long heartbeat_time = _userList[i].LatestHeartbeatTime;
                    if (heartbeat_time >= allowed_time)
                    {
                        continue;
                    }

                    _userList[i].Disconnect();
                }
            }
        }
    }
}