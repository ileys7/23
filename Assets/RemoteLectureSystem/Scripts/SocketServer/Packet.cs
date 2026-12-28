using System;
using System.Text;
using UnityEngine;

namespace RemoteLectureSystem
{
    /// <summary>
    /// byte[] 버퍼를 참조로 보관하여 pop_xxx 매소드 호출 순서대로 데이터 변환을 수행한다.
    /// </summary>
    public class Packet
    {
        private UserToken _owner;
        private byte[] _buffer;
        private int _position;
        private int _size;
        private Int16 _protocolID;

        public UserToken Owner => _owner;
        public byte[] Buffer => _buffer;
        public int Position => _position;
        public int Size => _size;
        public Int16 ProtocolID => _protocolID;

        public static Packet Create(Int16 protocolID)
        {
            Packet packet = new Packet();
            packet.SetProtocol(protocolID);
            return packet;
        }

        public Packet(ArraySegment<byte> buffer, UserToken owner)
        {
            // 참조로만 보관하여 작업한다.
            // 복사가 필요하면 별도로 구현해야 한다.
            _buffer = buffer.Array;

            // 헤더는 읽을필요 없으니 그 이후부터 시작한다.
            _position = Define.HEADER_SIZE;
            _size = buffer.Count;

            // 프로토콜 아이디만 확인할 경우도 있으므로 미리 뽑아놓는다.
            _protocolID = PopProtocolID();
            _position = Define.HEADER_SIZE;

            _owner = owner;
        }

        public Packet()
        {
            _buffer = new byte[Define.BUFFER_SIZE];
        }

        public Int16 PopProtocolID()
        {
            return PopInt16();
        }

        public void CopyTo(Packet target)
        {
            target.SetProtocol(_protocolID);
            target.Overwrite(_buffer, _position);
        }

        public void Overwrite(byte[] source, int position)
        {
            Array.Copy(source, _buffer, source.Length);
            this._position = position;
        }

        public byte PopByte()
        {
            byte data = _buffer[_position];
            _position += sizeof(byte);
            return data;
        }

        public Int16 PopInt16()
        {
            Int16 data = BitConverter.ToInt16(_buffer, _position);
            this._position += sizeof(Int16);
            return data;
        }

        public Int32 PopInt32()
        {
            Int32 data = BitConverter.ToInt32(_buffer, _position);
            _position += sizeof(Int32);
            return data;
        }

        public float PopFloat()
        {
            float data = BitConverter.ToSingle(_buffer, _position);
            _position += sizeof(float);
            return data;
        }

        public bool PopBool()
        {
            bool data = BitConverter.ToBoolean(_buffer, _position);
            _position += sizeof(bool);
            return data;
        }

        public string PopString()
        {
            // 문자열 길이는 최대 4바이트 까지.
            Int32 len = BitConverter.ToInt32(_buffer, _position);
            _position += sizeof(Int32);

            // 인코딩은 utf8로 통일한다.
            string data = System.Text.Encoding.UTF8.GetString(_buffer, _position, len);
            _position += len;
            return data;
        }

        public T PopEnum<T>()
        {
            int value = PopInt32();
            return (T)Enum.ToObject(typeof(T), value);
        }

        public void SetProtocol(Int16 protocol_id)
        {
            _protocolID = protocol_id;

            // 헤더는 나중에 넣을것이므로 데이터 부터 넣을 수 있도록 위치를 점프시켜놓는다.
            _position = Define.HEADER_SIZE;

            PushInt16(protocol_id);
        }

        public void RecordSize()
        {
            Int16 bodySize = (Int16) (_position - Define.HEADER_SIZE);
            byte[] header = BitConverter.GetBytes(bodySize);
            header.CopyTo(_buffer, 0);
        }

        public void PushInt16(Int16 data)
        {
            byte[] tempBuffer = BitConverter.GetBytes(data);
            tempBuffer.CopyTo(_buffer, _position);
            _position += tempBuffer.Length;
        }

        public void Push(byte data)
        {
            byte[] tempBuffer = BitConverter.GetBytes(data);
            tempBuffer.CopyTo(_buffer, _position);
            _position += sizeof(byte);
        }

        public void Push(Enum data)
        {
            Push(Convert.ToInt32(data));
        }

        public void Push(Int16 data)
        {
            byte[] tempBuffer = BitConverter.GetBytes(data);
            tempBuffer.CopyTo(_buffer, _position);
            _position += tempBuffer.Length;
        }

        public void Push(Int32 data)
        {
            byte[] tempBuffer = BitConverter.GetBytes(data);
            tempBuffer.CopyTo(_buffer, _position);
            _position += tempBuffer.Length;
        }

        public void Push(float data)
        {
            byte[] temp_buffer = BitConverter.GetBytes(data);
            temp_buffer.CopyTo(_buffer, _position);
            _position += temp_buffer.Length;
        }

        public void Push(bool data)
        {
            byte[] temp_buffer = BitConverter.GetBytes(data);
            temp_buffer.CopyTo(_buffer, _position);
            _position += temp_buffer.Length;
        }

        public void Push(string data)
        {
            byte[] tempBuffer = Encoding.UTF8.GetBytes(data);
            Int32 len = (Int32) tempBuffer.Length;
            byte[] len_buffer = BitConverter.GetBytes(len);
            len_buffer.CopyTo(_buffer, _position);
            _position += sizeof(Int32);

            tempBuffer.CopyTo(_buffer, _position);
            _position += tempBuffer.Length;
        }
    }
}