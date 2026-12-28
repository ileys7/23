namespace RemoteLectureSystem
{
    public static class Define
    {
        public const int PORT = 11923; // 서버 포트

        public const short HEADER_SIZE = 4;
        public const int BUFFER_SIZE = 10000;
    }

    public enum EStreamType
    {
        Video,
        Audio
    }

    public enum EStreamState
    {
        None,
        ReqStream,
        PlayStream
    }
}