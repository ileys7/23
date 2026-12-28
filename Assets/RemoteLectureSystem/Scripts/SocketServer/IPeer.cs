namespace RemoteLectureSystem
{
    public interface IPeer
    {
        void ProcessMessage(Packet msg);
        void Remove();
        void Send(Packet msg);
    }
}