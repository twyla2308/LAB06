using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab6.Bai5
{
    public partial class TCPServerForm : Form
    {
        private Socket listenerSocket;
        private Thread listenThread;
        private Dictionary<string, string> userAccounts = new Dictionary<string, string>();
        private Dictionary<string, List<Socket>> roomClients = new Dictionary<string, List<Socket>>();
        private Dictionary<Socket, string> clientUsernames = new Dictionary<Socket, string>();
        private Dictionary<Socket, string> clientRooms = new Dictionary<Socket, string>();
        private string secretKey = "";

        public TCPServerForm()
        {
            InitializeComponent();
        }

        private void btn_listen_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_key.Text))
            {
                MessageBox.Show("Vui lòng nhập khóa bí mật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            secretKey = tb_key.Text;
            tb_key.Enabled = false;
            CheckForIllegalCrossThreadCalls = false;
            listenThread = new Thread(new ThreadStart(StartServer));
            listenThread.IsBackground = true;
            listenThread.Start();
            btn_listen.Enabled = false;
            tb_port.Enabled = false;
        }

        private void StartServer()
        {
            int port = int.TryParse(tb_port.Text, out int p) ? p : 8080;
            listenerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listenerSocket.Bind(new IPEndPoint(IPAddress.Any, port));
            listenerSocket.Listen(10);

            AppendLog($"Server started on port {port}...\n");
            AppendLog("Thuật toán: AES-256 (CBC). Mọi gói tin đều được mã hóa.\n");

            while (true)
            {
                try
                {
                    Socket clientSocket = listenerSocket.Accept();
                    Thread clientThread = new Thread(() => HandleClient(clientSocket));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
                catch
                {
                    break;
                }
            }
        }

        private void HandleClient(Socket clientSocket)
        {
            byte[] buffer = new byte[2048];
            StringBuilder sb = new StringBuilder();

            while (clientSocket.Connected)
            {
                try
                {
                    int bytesRead = clientSocket.Receive(buffer);
                    if (bytesRead == 0) break;

                    string chunk = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    sb.Append(chunk);

                    string fullContent = sb.ToString();
                    string[] lines = fullContent.Split(new[] { '\n' }, StringSplitOptions.None);

                    for (int i = 0; i < lines.Length - 1; i++)
                    {
                        string line = lines[i].TrimEnd('\r');
                        if (!string.IsNullOrEmpty(line))
                        {
                            AppendCipher($"[Nhận] {line}\n");
                            string plain;
                            try
                            {
                                plain = AESHelper.Decrypt(line, secretKey);
                            }
                            catch
                            {
                                AppendLog("Không giải mã được gói tin (sai khóa bí mật)!\n");
                                SendRaw(clientSocket, "ERR_KEY");
                                continue;
                            }
                            ProcessCommand(clientSocket, plain);
                        }
                    }

                    sb.Clear();
                    sb.Append(lines[lines.Length - 1]);
                }
                catch
                {
                    break;
                }
            }

            DisconnectClient(clientSocket);
        }

        private void ProcessCommand(Socket clientSocket, string rawData)
        {
            string[] parts = rawData.Split(new char[] { '|' }, 3);
            string action = parts[0];

            switch (action)
            {
                case "REGISTER":
                    ProcessRegister(clientSocket, parts);
                    break;

                case "LOGIN":
                    ProcessLogin(clientSocket, parts);
                    break;

                case "CREATE_ROOM":
                    ProcessCreateRoom(clientSocket, parts);
                    break;

                case "JOIN_ROOM":
                    ProcessJoinRoom(clientSocket, parts);
                    break;

                case "LEAVE_ROOM":
                    ProcessLeaveRoom(clientSocket);
                    break;

                case "MSG":
                    ProcessMessage(clientSocket, parts);
                    break;

                case "QUIT":
                    DisconnectClient(clientSocket);
                    break;
            }
        }

        private void ProcessRegister(Socket socket, string[] parts)
        {
            if (parts.Length < 3) return;
            string user = parts[1];
            string pass = parts[2];

            lock (userAccounts)
            {
                if (userAccounts.ContainsKey(user))
                {
                    SendToClient(socket, "REG_RES|FAILED|Tài khoản đã tồn tại!");
                }
                else
                {
                    userAccounts[user] = AESHelper.HashPassword(pass);
                    AppendLog($"Đăng ký mới: {user} (SHA-256: {userAccounts[user].Substring(0, 16)}...)\n");
                    SendToClient(socket, "REG_RES|SUCCESS");
                }
            }
        }

        private void ProcessLogin(Socket socket, string[] parts)
        {
            if (parts.Length < 3) return;
            string user = parts[1];
            string pass = parts[2];

            lock (userAccounts)
            {
                if (userAccounts.ContainsKey(user) && userAccounts[user] == AESHelper.HashPassword(pass))
                {
                    lock (clientUsernames)
                    {
                        if (clientUsernames.ContainsValue(user))
                        {
                            SendToClient(socket, "LOGIN_RES|FAILED|Tài khoản đang đăng nhập ở máy khác!");
                            return;
                        }
                        clientUsernames[socket] = user;
                    }
                    AppendLog($"{user} đăng nhập thành công.\n");
                    SendToClient(socket, "LOGIN_RES|SUCCESS");
                }
                else
                {
                    SendToClient(socket, "LOGIN_RES|FAILED|Sai tài khoản hoặc mật khẩu!");
                }
            }
        }

        private void ProcessCreateRoom(Socket socket, string[] parts)
        {
            if (parts.Length < 2) return;
            string code = parts[1];

            lock (roomClients)
            {
                if (roomClients.ContainsKey(code))
                {
                    SendToClient(socket, "ROOM_RES|FAILED|Mã phòng đã tồn tại!");
                    return;
                }
                roomClients[code] = new List<Socket>();
                AppendLog($"Phòng chat mới được khởi tạo: {code}\n");
                UpdateRoomListBox();
            }

            SendToClient(socket, $"ROOM_RES|SUCCESS|{code}");
            JoinRoomInternal(socket, code, isCreate: true);
        }

        private void ProcessJoinRoom(Socket socket, string[] parts)
        {
            if (parts.Length < 2) return;
            string code = parts[1];

            lock (roomClients)
            {
                if (!roomClients.ContainsKey(code))
                {
                    SendToClient(socket, "ROOM_RES|FAILED|Mã phòng không tồn tại!");
                    return;
                }
            }

            SendToClient(socket, $"ROOM_RES|SUCCESS|{code}");
            JoinRoomInternal(socket, code, isCreate: false);
        }

        private void JoinRoomInternal(Socket socket, string code, bool isCreate)
        {
            string username = clientUsernames.ContainsKey(socket) ? clientUsernames[socket] : "Unknown";
            string timeStr = DateTime.Now.ToString("HH:mm:ss");

            lock (roomClients)
            {
                if (!roomClients[code].Contains(socket))
                {
                    roomClients[code].Add(socket);
                }
            }
            clientRooms[socket] = code;

            if (isCreate)
            {
                SendToClient(socket, $"NOTIF|[{timeStr}] *** Phòng {code} được tạo thành công! ***");
            }

            BroadcastToRoom(code, $"NOTIF|[{timeStr}] *** {username} đã tham gia phòng chat. ***");

            // Ghi nhật ký hiển thị trên Server
            AppendLog($"{username} đã tham gia phòng {code}.\n");

            UpdateRoomMemberList(code);
            UpdateRoomListBox();
        }

        private void ProcessLeaveRoom(Socket socket)
        {
            if (clientRooms.TryGetValue(socket, out string code))
            {
                string username = clientUsernames.ContainsKey(socket) ? clientUsernames[socket] : "Unknown";
                string timeStr = DateTime.Now.ToString("HH:mm:ss");

                RemoveClientFromRoom(socket, code);
                BroadcastToRoom(code, $"NOTIF|[{timeStr}] *** {username} đã rời phòng chat. ***");

                // Ghi nhật ký hiển thị trên Server khi có người rời phòng
                AppendLog($"{username} đã rời phòng {code}.\n");

                UpdateRoomMemberList(code);
                UpdateRoomListBox();
                SendToClient(socket, "LEFT_ROOM_OK");
            }
        }

        private void ProcessMessage(Socket socket, string[] parts)
        {
            if (parts.Length < 2) return;
            string msg = parts[1];
            string timeStr = DateTime.Now.ToString("HH:mm:ss");

            if (clientRooms.TryGetValue(socket, out string code) && clientUsernames.TryGetValue(socket, out string sender))
            {
                AppendLog($"[{code}] {sender}: {msg}\n");
                BroadcastToRoom(code, $"MSG|[{timeStr}] {sender}|{msg}");
            }
        }

        private void RemoveClientFromRoom(Socket socket, string code)
        {
            lock (roomClients)
            {
                if (roomClients.ContainsKey(code))
                {
                    roomClients[code].Remove(socket);
                }
            }
            clientRooms.Remove(socket);
        }

        private void BroadcastToRoom(string roomCode, string rawMessage)
        {
            string cipher = AESHelper.Encrypt(rawMessage, secretKey);
            byte[] data = Encoding.UTF8.GetBytes(cipher + "\n");
            AppendCipher($"[Gửi phòng {roomCode}] {cipher}\n");
            lock (roomClients)
            {
                if (roomClients.TryGetValue(roomCode, out var clients))
                {
                    foreach (Socket s in clients.ToList())
                    {
                        try
                        {
                            if (s.Connected) s.Send(data);
                        }
                        catch { }
                    }
                }
            }
        }

        private void UpdateRoomMemberList(string roomCode)
        {
            List<string> members = new List<string>();
            lock (roomClients)
            {
                if (roomClients.TryGetValue(roomCode, out var clients))
                {
                    foreach (var s in clients)
                    {
                        if (clientUsernames.TryGetValue(s, out string u))
                        {
                            members.Add(u);
                        }
                    }
                }
            }

            string memberString = string.Join(",", members);
            BroadcastToRoom(roomCode, $"MEMBERLIST|{memberString}");
        }

        private void UpdateRoomListBox()
        {
            lsb_rooms.Items.Clear();
            lock (roomClients)
            {
                foreach (var kvp in roomClients)
                {
                    lsb_rooms.Items.Add($"{kvp.Key} ({kvp.Value.Count} online)");
                }
            }
        }

        private void DisconnectClient(Socket socket)
        {
            ProcessLeaveRoom(socket);

            lock (clientUsernames)
            {
                if (clientUsernames.TryGetValue(socket, out string user))
                {
                    AppendLog($"{user} đã ngắt kết nối.\n");
                    clientUsernames.Remove(socket);
                }
            }

            try { socket.Close(); } catch { }
        }

        private void SendToClient(Socket socket, string message)
        {
            string cipher = AESHelper.Encrypt(message, secretKey);
            AppendCipher($"[Gửi] {cipher}\n");
            SendRaw(socket, cipher);
        }

        private void SendRaw(Socket socket, string message)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(message + "\n");
                socket.Send(data);
            }
            catch { }
        }

        private void AppendLog(string text)
        {
            rtb_logs.AppendText(text);
            rtb_logs.ScrollToCaret();
        }

        private void AppendCipher(string text)
        {
            rtb_cipher.AppendText(text);
            rtb_cipher.ScrollToCaret();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (listenerSocket != null)
            {
                listenerSocket.Close();
            }
            if (listenThread != null && listenThread.IsAlive)
            {
                listenThread.Abort();
            }
        }
    }
}