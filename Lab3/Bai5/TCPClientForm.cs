using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab3.Bai5
{
    public partial class TCPClientForm : Form
    {
        private Socket clientSocket;
        private Thread receiveThread;
        private string currentRoomCode = "";
        private string secretKey = "";

        public TCPClientForm()
        {
            InitializeComponent();
        }

        private bool EnsureConnected()
        {
            if (clientSocket != null && clientSocket.Connected) return true;

            if (string.IsNullOrWhiteSpace(tb_ip.Text) || !int.TryParse(tb_port.Text, out int port))
            {
                MessageBox.Show("IP hoặc Port không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(tb_key.Text))
            {
                MessageBox.Show("Vui lòng nhập khóa bí mật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            secretKey = tb_key.Text;

            try
            {
                CheckForIllegalCrossThreadCalls = false;
                clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSocket.Connect(new IPEndPoint(IPAddress.Parse(tb_ip.Text), port));

                receiveThread = new Thread(new ThreadStart(ReceiveMessages));
                receiveThread.IsBackground = true;
                receiveThread.Start();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối đến Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btn_register_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_username.Text) || string.IsNullOrWhiteSpace(tb_password.Text))
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!EnsureConnected()) return;

            SendPacket($"REGISTER|{tb_username.Text}|{tb_password.Text}");
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_username.Text) || string.IsNullOrWhiteSpace(tb_password.Text))
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!EnsureConnected()) return;

            SendPacket($"LOGIN|{tb_username.Text}|{tb_password.Text}");
        }

        private void btn_create_room_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_room_code.Text))
            {
                MessageBox.Show("Vui lòng nhập mã phòng muốn tạo!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SendPacket($"CREATE_ROOM|{tb_room_code.Text}");
        }

        private void btn_join_room_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_room_code.Text))
            {
                MessageBox.Show("Vui lòng nhập mã phòng muốn vào!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SendPacket($"JOIN_ROOM|{tb_room_code.Text}");
        }

        private void btn_send_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_message.Text)) return;
            SendPacket($"MSG|{tb_message.Text}");
            tb_message.Clear();
        }

        private void btn_leave_room_Click(object sender, EventArgs e)
        {
            SendPacket("LEAVE_ROOM");
        }

        private void ReceiveMessages()
        {
            byte[] buffer = new byte[2048];
            StringBuilder sb = new StringBuilder();

            while (clientSocket != null && clientSocket.Connected)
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
                        if (string.IsNullOrEmpty(line)) continue;

                        if (line == "ERR_KEY")
                        {
                            MessageBox.Show("Khóa bí mật không khớp với Server!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            clientSocket.Close();
                            return;
                        }

                        rtb_cipher.AppendText($"[Nhận] {line}\n");
                        string plain;
                        try
                        {
                            plain = AESHelper.Decrypt(line, secretKey);
                        }
                        catch
                        {
                            rtb_cipher.AppendText("Không giải mã được gói tin!\n");
                            continue;
                        }
                        ProcessPacket(plain);
                    }

                    sb.Clear();
                    sb.Append(lines[lines.Length - 1]);
                }
                catch
                {
                    break;
                }
            }
        }

        private void ProcessPacket(string line)
        {
            string[] parts = line.Split(new char[] { '|' }, 3);
            string cmd = parts[0];

            switch (cmd)
            {
                case "REG_RES":
                    if (parts[1] == "SUCCESS")
                    {
                        MessageBox.Show("Đăng ký thành công! Hãy bấm Đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Đăng ký thất bại: " + parts[2], "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;

                case "LOGIN_RES":
                    if (parts[1] == "SUCCESS")
                    {
                        MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        pnl_auth.Enabled = false;
                        pnl_room.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Đăng nhập thất bại: " + parts[2], "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;

                case "ROOM_RES":
                    if (parts[1] == "SUCCESS")
                    {
                        currentRoomCode = parts[2];
                        lb_room_info.Text = $"Đang ở phòng: {currentRoomCode}";
                        pnl_room.Enabled = false;
                        pnl_chat.Enabled = true;
                        rtb_chat.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Thao tác phòng thất bại: " + parts[2], "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;

                case "MSG":
                    if (parts.Length >= 3)
                    {
                        rtb_chat.AppendText($"{parts[1]}: {parts[2]}\n");
                    }
                    break;

                case "NOTIF":
                    if (parts.Length >= 2)
                    {
                        rtb_chat.AppendText(parts[1] + "\n");
                    }
                    break;

                case "MEMBERLIST":
                    lsb_members.Items.Clear();
                    if (parts.Length >= 2 && !string.IsNullOrEmpty(parts[1]))
                    {
                        string[] members = parts[1].Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string m in members)
                        {
                            lsb_members.Items.Add(m);
                        }
                    }
                    break;

                case "LEFT_ROOM_OK":
                    pnl_chat.Enabled = false;
                    pnl_room.Enabled = true;
                    currentRoomCode = "";
                    lb_room_info.Text = "Đang ở phòng: Chưa có";
                    rtb_chat.Clear();
                    lsb_members.Items.Clear();
                    break;
            }
        }

        private void SendPacket(string message)
        {
            if (clientSocket != null && clientSocket.Connected)
            {
                try
                {
                    string cipher = AESHelper.Encrypt(message, secretKey);
                    rtb_cipher.AppendText($"[Gửi] {cipher}\n");
                    byte[] data = Encoding.UTF8.GetBytes(cipher + "\n");
                    clientSocket.Send(data);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi gửi dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (clientSocket != null && clientSocket.Connected)
            {
                try
                {
                    SendPacket("QUIT");
                    clientSocket.Close();
                }
                catch { }
            }
            if (receiveThread != null && receiveThread.IsAlive)
            {
                receiveThread.Abort();
            }
        }
    }
}