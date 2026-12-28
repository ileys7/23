using System.Collections.Generic;
using UnityEngine;

namespace RemoteLectureSystem
{
    public class Logger : MonoBehaviour
    {
        private List<string> _logList = new List<string>();

        void OnEnable()
        {
            Application.logMessageReceived += HandleLog;
        }

        void OnDisable()
        {
            Application.logMessageReceived -= HandleLog;
        }

        private void OnGUI()
        {
            string logAll = string.Empty;
            foreach (var log in _logList)
            {
                logAll += log;
            }

            GUILayout.Label(logAll);
        }

        private void HandleLog(string logString, string stackTrace, LogType type)
        {
            _logList.Add("[" + type + "] : " + logString + "\n");
            if (_logList.Count > 20)
                _logList.RemoveAt(0);
        }
    }
}