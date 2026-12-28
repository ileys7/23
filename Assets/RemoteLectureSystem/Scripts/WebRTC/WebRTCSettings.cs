using Unity.WebRTC;
using UnityEngine;

namespace RemoteLectureSystem
{
    /// <summary>
    /// WebRTC 관련 설정
    /// </summary>
    public class WebRTCSettings
    {
        public const int DefaultStreamWidth = 640;
        public const int DefaultStreamHeight = 360;

        private static bool s_limitTextureSize = true;
        private static Vector2Int s_StreamSize = new Vector2Int(DefaultStreamWidth, DefaultStreamHeight);
        private static RTCRtpCodecCapability s_useVideoCodec = null;

        public static bool LimitTextureSize
        {
            get { return s_limitTextureSize; }
            set { s_limitTextureSize = value; }
        }

        public static Vector2Int StreamSize
        {
            get { return s_StreamSize; }
            set { s_StreamSize = value; }
        }

        public static RTCRtpCodecCapability UseVideoCodec
        {
            get { return s_useVideoCodec; }
            set { s_useVideoCodec = value; }
        }
    }
}