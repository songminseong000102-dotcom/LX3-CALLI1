using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionInspector
{
    public class Plc
    {
        Socket Sck;
        string IP;
        int PORT;
        public bool isConnect = false;
        byte[] Buffer = new byte[2048];
        public Dic<object> D;
        public Dic<string> Z;
        public Dic<double> R;
        public Dic<short> W;

        public Dic<bool> M;
        public Dic<bool> L;
        public Dic<bool> B;
        public Dic<bool> X;
        public Dic<bool> Y;
        int DisconnectCount = 0;
        /// <summary> Ping을 날려 네트워크 상태를 점검한다. </summary>
        public bool Ping()
        {
            Ping ping = new Ping();
            try
            {
                PingReply pr = ping.Send(IP, 1000);
                switch (pr.Status)
                {
                    case IPStatus.Success:
                        DisconnectCount = 0;
                        // 소켓이 없거나 연결 실패 상태면 재연결 (연결 시도 중이면 대기, 3초 간격)
                        if ((Sck == null || !isConnect) && !connecting
                            && (DateTime.Now - lastConnectTry).TotalSeconds >= 3)
                        {
                            connect();
                        }
                        ping.Dispose();
                        return true;
                    case IPStatus.TimedOut:
                        {
                            try
                            {
                                DisconnectCount++;
                                if (DisconnectCount > 5)
                                {
                                    DisconnectCount = 0;
                                    isConnect = false;
                                    if (Sck != null) { Disconnect(); }
                                }
                            }
                            catch
                            {
                                Disconnect();
                            }
                            return false;
                        }
                    default:
                        return false;
                }
            }
            catch
            {
                return false;
            }
        }
        public enum eReg : byte { M = 0x90, W = 0xB4, D = 0xA8, X = 0x9C, Y = 0x9D, R = 0xAF, Z = 0xB0, B = 0xA0, L = 0x92 }
        public enum CmdType { WRITE, TEXT, NUMBER, CONTACT }
        public bool D_is_Dword = false;
        public Plc(string ip, int port, bool d_is_dword = false)
        {
            IP = ip;
            PORT = port;
            D_is_Dword = d_is_dword;
            D = new Dic<object>(eReg.D, this);
            Z = new Dic<string>(eReg.Z, this);
            R = new Dic<double>(eReg.R, this);
            W = new Dic<short>(eReg.W, this);
            M = new Dic<bool>(eReg.M, this);
            L = new Dic<bool>(eReg.L, this);
            B = new Dic<bool>(eReg.B, this);
            X = new Dic<bool>(eReg.X, this);
            Y = new Dic<bool>(eReg.Y, this);
        }
        volatile bool connecting = false;
        DateTime lastConnectTry = DateTime.MinValue;
        public void connect()
        {
            if (connecting) return;
            connecting = true;
            lastConnectTry = DateTime.Now;
            try
            {
                if (Sck != null)
                {
                    try { Sck.Close(); } catch { }
                    Sck = null;
                }
                isConnect = false;
                Sck = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                Sck.BeginConnect(IPAddress.Parse(IP), PORT, new AsyncCallback(asConnect), Sck);
            }
            catch (Exception e)
            {
                // 재연결 루프에서 반복 호출되므로 MessageBox 대신 콘솔에 남긴다.
                Console.WriteLine($"{IP}:{PORT} PLC 연결실패 : {e.Message}");
                Sck = null;
                connecting = false;
            }
        }
        public void Disconnect()
        {
            if (Sck != null)
            {
                try
                {
                    Console.WriteLine($"{IP} Disconnected!");
                    isConnect = false;
                    //Sck.Disconnect(false);
                    Sck.Close();
                }
                catch
                {
                    Sck = null;
                }
                Sck = null;
            }
        }
        private void asConnect(IAsyncResult ar)
        {
            Socket cb = ar.AsyncState as Socket;
            try
            {

                cb.EndConnect(ar);
                isConnect = cb.Connected;
                Console.WriteLine($"{IP} Connected!  = {isConnect}");
                if (!isConnect) isConnect = true;
                cb.BeginReceive(Buffer, 0, Buffer.Length, SocketFlags.None, new AsyncCallback(cbReceive), cb);

            }
            catch (Exception ex)
            {
                // 연결 실패 시 소켓을 정리해야 Ping()에서 재연결을 시도한다.
                Console.WriteLine($"{IP}:{PORT} Connect 실패 : {ex.Message} (3초 후 재시도)");
                isConnect = false;
                try { cb?.Close(); } catch { }
                if (Sck == cb) Sck = null;
            }
            finally
            {
                connecting = false;
            }
        }
        Command CurCmd;
        AutoResetEvent Sync = new AutoResetEvent(false);
        bool SyncFlag = false;
        public bool Read(Command cmd)
        {
            // if (IP == "192.168.1.100")
            //{
            // Console.WriteLine($"{(Sck != null ? "OK" : "NULL")} {isConnect}");
            //}
            if (WriteQ.Count > 0)
            {
                WriteQ.TryDequeue(out CurCmd);
                if (Sck != null && isConnect)
                {
                    try
                    {
                        Sync.Reset();
                        Sck.Send(CurCmd.Protocol);
                        if (!Sync.WaitOne(1000))
                        {
                            Disconnect();
                        }
                    }
                    catch
                    {
                    }
                }
            }
            if (!ReadQ.Contains(cmd)) ReadQ.Enqueue(cmd);
            bool ReadOK = false;
            if (ReadQ.Count > 0 && Sck != null && isConnect)
            {
                ReadQ.TryDequeue(out CurCmd);
                //CurCmd = cmd;
                if (Sck != null && isConnect)
                {
                    try
                    {
                        Sync.Reset();
                        //if(IP == "192.168.1.100")
                        //  Console.WriteLine($"{IP} => Send Read {CurCmd.Data}");
                        Sck.Send(CurCmd.Protocol);
                        //await Task.Run(() =>
                        // {
                        if (!Sync.WaitOne(1000))
                        {
                            Disconnect();
                        }
                        else
                        {
                            //if (IP == "192.168.1.100")
                            //    Console.WriteLine($"{IP} => Send Read OK!");
                            ReadOK = true;
                        }
                        // });
                    }
                    catch
                    {
                        // Disconnect();
                    }
                }
            }
            return ReadOK;
        }
        object locking = new object();
        ConcurrentQueue<Command> WriteQ = new ConcurrentQueue<Command>();
        ConcurrentQueue<Command> ReadQ = new ConcurrentQueue<Command>();
        public void Write(Command cmd)
        {
            if (WriteQ.Contains(cmd)) return;
            else WriteQ.Enqueue(cmd);

        }


        /// <summary> 바이트 배열에서 실수값을 추출한다. </summary>
        double ToNumber(byte[] datas)
        {
            byte[] RealData = datas.Sub(11, 11); //값읽기
            return BitConverter.ToDouble(RealData, 0);
        }
        List<short> ToShorts(byte[] datas)
        {
            int start = 11; // 받은 데이터의 시작 부분
            int recvDataLen = BitConverter.ToInt16(new byte[2] { datas[7], datas[8] }, 0) + start - 2; // 받은 데이터의 바이트 수
            List<short> idatas = new List<short>();
            for (int i = start; i < recvDataLen; i += 2)
            {
                idatas.Add(BitConverter.ToInt16(new byte[2] { datas[i], datas[i + 1] }, 0));
            }
            return idatas;
        }
        static List<double> ToDoubles(byte[] datas)
        {
            int start = 11; // 받은 데이터의 시작 부분
            int recvDataLen = BitConverter.ToInt16(new byte[2] { datas[7], datas[8] }, 0) + start - 2; // 받은 데이터의 바이트 수
            List<double> idatas = new List<double>();
            for (int i = start; i < recvDataLen; i += 2)
            {
                idatas.Add(BitConverter.ToInt16(new byte[2] { datas[i], datas[i + 1] }, 0));
            }
            return idatas;
        }
        List<int> ToInts(byte[] datas)
        {
            int start = 11; // 받은 데이터의 시작 부분
            int recvDataLen = BitConverter.ToInt16(new byte[2] { datas[7], datas[8] }, 0) + start - 2; // 받은 데이터의 바이트 수
            List<int> idatas = new List<int>();
            for (int i = start; i < recvDataLen; i += 4)
            {
                int idata = 0;

                byte[] bdata = new byte[4] { datas[i], datas[i + 1], datas[i + 2], datas[i + 3] };
                //byte[] brdata = bdata.Reverse().ToArray();
                idata = BitConverter.ToInt32(bdata, 0);
                idatas.Add(idata);
                idatas.Add(0);
            }
            return idatas;
        }
        List<double> ToReal(byte[] datas)
        {
            int start = 11; // 받은 데이터의 시작 부분
            int recvDataLen = BitConverter.ToInt16(new byte[2] { datas[7], datas[8] }, 0) + start - 2; // 받은 데이터의 바이트 수
            List<double> idatas = new List<double>();
            for (int i = start; i < recvDataLen; i += 4)
            {
                double idata = 0;

                byte[] bdata = new byte[4] { datas[i], datas[i + 1], datas[i + 2], datas[i + 3] };

                idata = BitConverter.ToSingle(bdata, 0);

                idatas.Add(idata);
                idatas.Add(0);
            }
            return idatas;
        }
        /// <summary> 전달된 바이트 배열 길이 만큼의 접점에서 16비트 값들을 추출한다 </summary>
        List<bool> ToContact(byte[] datas)
        {
            int start = 11; // 받은 데이터의 시작 부분
            int recvDataLen = BitConverter.ToInt16(new byte[2] { datas[7], datas[8] }, 0) + start - 2; // 받은 데이터의 바이트 수
            List<bool> ldatas = new List<bool>();
            for (int i = start; i < recvDataLen; i += 2)
            {
                int value = BitConverter.ToInt16(new byte[2] { datas[i], datas[i + 1] }, 0);
                ldatas.AddRange(new BitArray(datas.Sub(start, recvDataLen)).Cast<bool>());
            }
            return ldatas;
        }

        /// <summary> 전달된 바이트 배열 길이 만큼의 접점에서 16비트 값들을 지정된 갯수만큼만 추출한다. </summary>
        List<bool> ToContact(byte[] datas, int max)
        {
            int start = 11; // 받은 데이터의 시작 부분
            int recvDataLen = BitConverter.ToInt16(new byte[2] { datas[7], datas[8] }, 0) + start - 2; // 받은 데이터의 바이트 수
            List<bool> ldatas = new List<bool>();
            for (int i = start; i < recvDataLen; i += 2)
            {
                int value = BitConverter.ToInt16(new byte[2] { datas[i], datas[i + 1] }, 0);
                ldatas.AddRange(new BitArray(datas.Sub(start, recvDataLen)).Cast<bool>());
                if (ldatas.Count >= max) break;
            }
            return ldatas.Take(max).ToList();
        }

        /// <summary> 바이트 배열에서 문자열을 추출한다. </summary>
        string ToText(byte[] datas)
        {
            byte[] RealData = datas.Sub(11, 31); //값읽기
            return Encoding.UTF8.GetString(RealData);
        }
        DateTime now = DateTime.Now;
        private void cbReceive(IAsyncResult ar)
        {

            Socket cb = ar.AsyncState as Socket;
            int ret = 0;
            try
            {
                ret = cb.EndReceive(ar);
                if (ret == 0)
                {
                    Console.WriteLine($"{IP} => Disconnected!");
                    isConnect = false;
                    Disconnect();
                    cb = null;
                    Sck = null;
                }
                else
                {
                    Sck_vReceived(Buffer);
                }
            }
            catch
            {
            }
            finally
            {
                Array.Clear(Buffer, 0, Buffer.Length);
                if (ret != 0)
                {
                    if (cb != null && cb.IsBound && cb.Connected && cb.Handle != null && cb.Handle != IntPtr.Zero)
                        cb.BeginReceive(Buffer, 0, Buffer.Length, SocketFlags.None, new AsyncCallback(cbReceive), cb);
                }
                Sync.Set();
                //Console.WriteLine(DateTime.Now.Subtract(now).TotalMilliseconds);
            }
        }
        void Sck_vReceived(byte[] datas)
        {
            //if(IP == "192.168.1.100")
            //{
            //    Console.WriteLine($"{datas.Length} - {datas[0]:X2}");
            //}
            if (datas.Length < 12) { return; }
            if (datas[0] != 0xd0) { return; }
            if (datas[9] != 0x00 && datas[10] != 0x00) { return; }
            try
            {
                int addr = CurCmd.Address;
                switch (CurCmd.Reg)
                {
                    case eReg.D:
                        if (D_is_Dword)
                        {
                            List<int> DwD = ToInts(datas);
                            foreach (var item in DwD) D.Update(addr++, item);
                        }
                        else
                        {
                            List<short> Ds = ToShorts(datas);
                            foreach (var item in Ds) D.Update(addr++, (short)item);
                        }
                        break;
                    case eReg.Z:
                        string Zs = ToText(datas);
                        Z.Update(addr, Zs);
                        break;
                    case eReg.R:
                        R.Update(addr, ToNumber(datas));
                        break;
                    case eReg.M:
                        List<bool> Ms = ToContact(datas, M.Length);
                        foreach (var item in Ms) M.Update(addr++, item);
                        break;
                    case eReg.W:
                        List<short> Ws = ToShorts(datas);
                        foreach (var item in Ws) W.Update(addr++, item);
                        break;
                    case eReg.X:
                        List<bool> Xs = ToContact(datas);
                        foreach (var item in Xs) X.Update(addr++, item);
                        break;
                    case eReg.Y:
                        List<bool> Ys = ToContact(datas);
                        foreach (var item in Ys) Y.Update(addr++, item);
                        break;
                    case eReg.B:
                        List<bool> Bs = ToContact(datas, B.Length);
                        foreach (var item in Bs) B.Update(addr++, item);
                        //Console.WriteLine($"B 접점 수신 {Bs.Count}");
                        break;
                    case eReg.L:
                        List<bool> Ls = ToContact(datas);
                        foreach (var item in Ls) L.Update(addr++, item);
                        break;
                    default:
                        break;
                }
            }
            catch
            {

            }
        }
        public class Command
        {
            /// <summary> 명령 종류 </summary>
            public CmdType Type { get; private set; }

            /// <summary> 레지스터 </summary>
            public eReg Reg { get; private set; }

            /// <summary> 생성된 프로토콜 </summary>
            public byte[] Protocol { get; private set; }

            /// <summary> 주소 </summary>
            public int Address { get; private set; }

            /// <summary> 쓰기데이터 </summary>
            public object Data { get; private set; }

            /// <summary> 길이 </summary>
            public int Length { get; private set; }

            /// <summary> 데이터 읽기 </summary>
            public Command(eReg reg, CmdType type, int addr, int score)
            {
                Reg = reg;
                Type = type;
                Address = addr;
                Length = score;
                //주소를 바이트배열로 변환한다.
                byte[] Addr = BitConverter.GetBytes(addr);
                byte[] Score = BitConverter.GetBytes(score);
                //                      Header    , Nt  , PcNo, IO        , ex  , DataLength, CPU Timer , Command   , SubCommand, Address                        , 레지스터 , Dev Score
                Protocol = new byte[] { 0x50, 0x00, 0x00, 0xFF, 0xFF, 0x03, 0x00, 0x0C, 0x00, 0x0A, 0x00, 0x01, 0x04, 0x00, 0x00, Addr[0], Addr[1], Addr[2], (byte)reg, Score[0], Score[1] };
            }

            /// <summary> 데이터 쓰기 </summary>
            public Command(eReg reg, int addr, object val)
            {
                Reg = reg;
                Type = CmdType.WRITE;
                Address = addr;
                Data = val;
                byte[] Addr = BitConverter.GetBytes(addr); //주소를 바이트배열로 변환한다.


                if (val is string)
                {
                    if (string.IsNullOrEmpty(val.ToString())) val = "0000";
                    List<byte> data = new List<byte>();
                    data.AddRange(Encoding.UTF8.GetBytes(((string)val).FitToEven()));
                    data.Reverse(0, 2);
                    data.Reverse(2, 2);


                    Length = data.Count;
                    byte[] Score = BitConverter.GetBytes(data.Count / 2);
                    byte[] Len = BitConverter.GetBytes(12 + data.Count);

                    //                                Header    , Nt  , PcNo, IO        , ex  , DataLength        , CPU Timer , Command   , SubCommand, Address                        , 레지스터 , Dev Score
                    List<byte> tmp = new List<byte> { 0x50, 0x00, 0x00, 0xFF, 0xFF, 0x03, 0x00, Len[0], Len[1], 0x10, 0x00, 0x01, 0x14, 0x00, 0x00, Addr[0], Addr[1], Addr[2], (byte)reg, Score[0], Score[1] };
                    tmp.AddRange(data); //데이터를 프로토콜에 추가한다.
                    Protocol = tmp.ToArray();

                }
                else if (val is double)
                {
                    byte[] data = BitConverter.GetBytes((double)val);

                    Length = data.Length;
                    byte[] Score = BitConverter.GetBytes(data.Length / 2);
                    byte[] Len = BitConverter.GetBytes(12 + data.Length);

                    //                                Header    , Nt  , PcNo, IO        , ex  , DataLength        , CPU Timer , Command   , SubCommand, Address                        , 레지스터 , Dev Score
                    List<byte> tmp = new List<byte> { 0x50, 0x00, 0x00, 0xFF, 0xFF, 0x03, 0x00, Len[0], Len[1], 0x10, 0x00, 0x01, 0x14, 0x00, 0x00, Addr[0], Addr[1], Addr[2], (byte)reg, Score[0], Score[1] };
                    tmp.AddRange(data); //데이터를 프로토콜에 추가한다. 
                    Protocol = tmp.ToArray();

                }
                else if (val is short)
                {

                    byte[] data = BitConverter.GetBytes((short)val.ToInt());

                    Length = data.Length;
                    byte[] Score = BitConverter.GetBytes(data.Length / 2);
                    byte[] Len = BitConverter.GetBytes(12 + data.Length);

                    //                                Header    , Nt  , PcNo, IO        , ex  , DataLength        , CPU Timer , Command   , SubCommand, Address                        , 레지스터 , Dev Score
                    List<byte> tmp = new List<byte> { 0x50, 0x00, 0x00, 0xFF, 0xFF, 0x03, 0x00, Len[0], Len[1], 0x10, 0x00, 0x01, 0x14, 0x00, 0x00, Addr[0], Addr[1], Addr[2], (byte)reg, Score[0], Score[1] };
                    tmp.AddRange(data); //데이터를 프로토콜에 추가한다.
                    Protocol = tmp.ToArray();

                }
                else if (val is int)
                {
                    byte[] data = BitConverter.GetBytes((int)val.ToInt());

                    Length = data.Length;
                    byte[] Score = BitConverter.GetBytes(data.Length / 2);
                    byte[] Len = BitConverter.GetBytes(12 + data.Length);

                    //                                Header    , Nt  , PcNo, IO        , ex  , DataLength        , CPU Timer , Command   , SubCommand, Address                        , 레지스터 , Dev Score
                    List<byte> tmp = new List<byte> { 0x50, 0x00, 0x00, 0xFF, 0xFF, 0x03, 0x00, Len[0], Len[1], 0x10, 0x00, 0x01, 0x14, 0x00, 0x00, Addr[0], Addr[1], Addr[2], (byte)reg, Score[0], Score[1] };
                    tmp.AddRange(data); //데이터를 프로토콜에 추가한다.
                    Protocol = tmp.ToArray();
                }
                else
                {
                    int data = (bool)val ? 1 : 0;
                    //                      Header    , Nt  , PcNo, IO        , ex  , DataLength, CPU Timer , Command   , SubCommand, Address                        , 레지스터 , Dev Score
                    Protocol = new byte[] { 0x50, 0x00, 0x00, 0xFF, 0xFF, 0x03, 0x00, 0x0D, 0x00, 0x10, 0x00, 0x01, 0x14, 0x01, 0x00, Addr[0], Addr[1], Addr[2], (byte)reg, 0x01, 0x00, (byte)(data << 4) };
                }

            }
        }
        public class Dic<T> : Dictionary<int, T>
        {
            eReg _Reg;
            CmdType _Type;
            Plc PLC;
            public Dic(eReg Reg, Plc plc)
            {
                _Reg = Reg;
                PLC = plc;
                Type tmp = typeof(T);

                if (tmp == typeof(string))
                {
                    _Type = CmdType.TEXT;
                }
                else if (tmp == typeof(double) || tmp == typeof(short) || tmp == typeof(int))
                {
                    _Type = CmdType.NUMBER;
                }
                else if (tmp == typeof(bool))
                {
                    _Type = CmdType.CONTACT;
                }
            }
            public new T this[int index]
            {
                get { return ContainsKey(index) ? base[index] : default(T); }
                set
                {
                    PLC.Write(new Command(_Reg, index, value));
                }
            }

            public int Length { get; private set; } = 0;
            public bool Read(int address, int score = 1)
            {

                var OK = PLC.Ping();
                //Console.WriteLine($"{PLC.IP} PING {OK}");
                try
                {
                    if (OK)
                    {
                        if (_Type == CmdType.TEXT)
                        {
                            Length = score;
                        }
                        else if (_Type == CmdType.NUMBER)
                        {
                            Length = score;
                        }
                        else if (_Type == CmdType.CONTACT)
                        {
                            //if (PLC.IP == "192.168.1.100")
                            //    Console.WriteLine($"{PLC.IP} PING {OK}");
                            Length = score * 16;
                        }
                        OK = PLC.Read(new Command(_Reg, _Type, address, score));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                return OK;
            }

            public void Update(int index, T value)
            {
                if (ContainsKey(index))
                {
                    base[index] = value;
                }
                else Add(index, value);
            }
        }
    }
}
