using System.Net.Sockets;
using System;
using UnityEngine;

namespace RemoteLectureSystem
{
    public abstract class NetBase
    {
        protected void BeginReceive(Socket socket, SocketAsyncEventArgs receive_args, SocketAsyncEventArgs send_args)
        {
            try
            {
                // receive_args, send_args 아무곳에서나 꺼내와도 된다. 둘다 동일한 CUserToken을 물고 있다.
                UserToken token = receive_args.UserToken as UserToken;
                token.SetEventArgs(receive_args, send_args);
                // 생성된 클라이언트 소켓을 보관해 놓고 통신할 때 사용한다.
                token.socket = socket;

                bool pending = socket.ReceiveAsync(receive_args);
                if (!pending)
                {
                    ProcessReceive(receive_args);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("BeginReceive Error " + e);
            }
        }

        protected void OnReceiveCompleted(object sender, SocketAsyncEventArgs e)
        {
            if (e.LastOperation == SocketAsyncOperation.Receive)
            {
                ProcessReceive(e);
                return;
            }

            throw new ArgumentException("The last operation completed on the socket was not a receive.");
        }

        protected void OnSendCompleted(object sender, SocketAsyncEventArgs e)
        {
            try
            {
                UserToken token = e.UserToken as UserToken;
                token.ProcessSend(e);
            }
            catch (Exception)
            {
                Debug.LogError("OnSendCompleted Error");
            }
        }

        protected void ProcessReceive(SocketAsyncEventArgs e)
        {
            //Debug.Log("ProcessReceive " + e.BytesTransferred);

            UserToken token = e.UserToken as UserToken;
            if (e.BytesTransferred > 0 && e.SocketError == SocketError.Success)
            {
                token.OnReceive(e.Buffer, e.Offset, e.BytesTransferred);

                // Keep receive.
                bool pending = token.socket.ReceiveAsync(e);
                if (!pending)
                {
                    ProcessReceive(e);
                }
            }
            else
            {
                try
                {
                    token.Peer.Remove();
                    token.Close();
                }
                catch (Exception)
                {
                    Console.WriteLine("Already closed this socket.");
                }
            }
        }
    }
}