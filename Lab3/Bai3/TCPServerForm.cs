using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab3.Bai3
{
    public partial class TCPServerForm : Form
    {
        private Socket listenerSocket;
        private Socket clientSocket;
        private Thread serverThread;

        public TCPServerForm()
        {
            InitializeComponent();
        }

        private void btn_listen_Click(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;
            serverThread = new Thread(new ThreadStart(StartUnsafeThread));
            serverThread.IsBackground = true;
            serverThread.Start();
            btn_listen.Enabled = false;
            tb_ip.Enabled = false;
            tb_port.Enabled = false;
        }

        void StartUnsafeThread()
        {
            int bytesReceived = 0;
            byte[] recv = new byte[1];

            listenerSocket = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp);

            int port = int.TryParse(tb_port.Text, out int p) ? p : 13000;
            IPAddress ip = IPAddress.TryParse(tb_ip.Text, out IPAddress address) ? address : IPAddress.Parse("127.0.0.1");

            IPEndPoint ipepServer = new IPEndPoint(ip, port);
            listenerSocket.Bind(ipepServer);
            listenerSocket.Listen(-1);

            rtb_messages.AppendText("Waiting for a connection...\n");

            clientSocket = listenerSocket.Accept();
            rtb_messages.AppendText("Connected\n");

            while (clientSocket.Connected)
            {
                string text = "";
                do
                {
                    bytesReceived = clientSocket.Receive(recv);
                    if (bytesReceived == 0) break;
                    text += Encoding.UTF8.GetString(recv, 0, bytesReceived);
                } while (text.Length > 0 && text[text.Length - 1] != '\n');

                if (text.Trim() == "quit") break;

                if (!string.IsNullOrEmpty(text))
                {
                    rtb_messages.AppendText("Client: " + text);
                }
            }

            rtb_messages.AppendText("Client disconnected.\n");
            listenerSocket.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (clientSocket != null && clientSocket.Connected)
            {
                clientSocket.Close();
            }
            if (listenerSocket != null)
            {
                listenerSocket.Close();
            }
            if (serverThread != null && serverThread.IsAlive)
            {
                serverThread.Abort();
            }
        }
    }
}