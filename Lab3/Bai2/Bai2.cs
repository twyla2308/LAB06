using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab3.Bai2
{
    public partial class Bai2 : Form
    {
        private Socket listenerSocket;
        private Thread serverThread;

        public Bai2()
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
        }

        void StartUnsafeThread()
        {
            try
            {
                int bytesReceived = 0;
                byte[] recv = new byte[1];

                listenerSocket = new Socket(
                    AddressFamily.InterNetwork,
                    SocketType.Stream,
                    ProtocolType.Tcp);

                listenerSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);

                IPEndPoint ipepServer = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8080);

                listenerSocket.Bind(ipepServer);
                listenerSocket.Listen(-1);

                AppendText("Telnet running on 127.0.0.1:8080\n");

                Socket clientSocket = listenerSocket.Accept();
                AppendText("New client connected\n");

                while (clientSocket != null && clientSocket.Connected)
                {
                    string text = "";
                    do
                    {
                        bytesReceived = clientSocket.Receive(recv);
                        if (bytesReceived == 0) break;
                        text += Encoding.UTF8.GetString(recv, 0, bytesReceived);
                    }
                    while (text.Length > 0 && text[text.Length - 1] != '\n');

                    if (bytesReceived == 0) break;

                    AppendText(text);
                }

                AppendText("Client disconnected.\n");
                if (clientSocket != null) clientSocket.Close();
            }
            catch (Exception ex)
            {
                if (!this.IsDisposed)
                {
                    AppendText("Lỗi Socket: " + ex.Message + "\n");
                }
            }
        }

        private void AppendText(string text)
        {
            if (this.IsDisposed || this.Disposing) return;

            if (richTextBox1.InvokeRequired)
            {
                this.Invoke(new Action(() => richTextBox1.AppendText(text)));
            }
            else
            {
                richTextBox1.AppendText(text);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (listenerSocket != null)
            {
                try
                {
                    listenerSocket.Close();
                }
                catch { }
            }

            if (serverThread != null && serverThread.IsAlive)
            {
                try
                {
                    serverThread.Abort();
                }
                catch { }
            }
        }
    }
}