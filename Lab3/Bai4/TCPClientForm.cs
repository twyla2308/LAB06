using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab3.Bai4
{
    public partial class TCPClientForm : Form
    {
        private Socket tcpClient;
        private Thread receiveThread;

        public TCPClientForm()
        {
            InitializeComponent();
        }

        private void ConnectToServer()
        {
            try
            {
                CheckForIllegalCrossThreadCalls = false;
                tcpClient = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                tcpClient.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8080));

                receiveThread = new Thread(new ThreadStart(ReceiveMessages));
                receiveThread.IsBackground = true;
                receiveThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_send_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_name.Text) || string.IsNullOrWhiteSpace(tb_message.Text))
            {
                MessageBox.Show("Vui lòng nhập tên người dùng và tin nhắn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tcpClient == null || !tcpClient.Connected)
            {
                ConnectToServer();
            }

            if (tcpClient != null && tcpClient.Connected)
            {
                try
                {
                    string fullMessage = $"{tb_name.Text}: {tb_message.Text}\n";
                    byte[] data = Encoding.UTF8.GetBytes(fullMessage);
                    tcpClient.Send(data);
                    tb_message.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi gửi dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ReceiveMessages()
        {
            byte[] buffer = new byte[1024];
            while (tcpClient != null && tcpClient.Connected)
            {
                try
                {
                    int bytesRead = tcpClient.Receive(buffer);
                    if (bytesRead == 0) break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    rtb_chat.AppendText(message);
                }
                catch
                {
                    break;
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (tcpClient != null && tcpClient.Connected)
            {
                tcpClient.Close();
            }
            if (receiveThread != null && receiveThread.IsAlive)
            {
                receiveThread.Abort();
            }
        }
    }
}