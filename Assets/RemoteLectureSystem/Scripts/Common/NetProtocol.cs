namespace RemoteLectureSystem
{
    public enum ENetProtocol : short
    {
        // 기본사용 프로토콜번호는 -값만 사용하게함 (사용자 정의 프로토콜은 0부터 사용)
        SC_REQ_CLOSE = -1,          // 종료요청
        CS_ACK_CLOSE = -2,          // 종료응답
        SC_START_HEARTBEAT = -3,    // HeartBeat 시작
        CS_UPDATE_HEARTBEAT = -4,   // HeartBeat 갱신

        SC_REQ_START_TRACK = -10,   // 트랙Add요청
        CS_ACK_START_TRACK = -11,   // 트랙Add응답
        NET_OFFER_SDP = -12,
        NET_ANSWER_SDP = -13,
        NET_ICE_CANDIDATE = -14,

        NET_REQ_SEND_STREAM = -20,      // 스트림 보내기 요청
        NET_ACK_RECEIVE_STREAM = -21,   // 스트림 받기 응답
        NET_REQ_ENABLE_STREAM = -22,    // 스트림 켜기, 끄기
    }
}