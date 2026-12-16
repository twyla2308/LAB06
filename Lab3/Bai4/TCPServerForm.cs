using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab3.Bai4
{
    public partial class TCPServerForm : Form
    {
        private Socket listenerSocket;
        private Thread listenThread;
        private List<Socket> clientSockets = new List<Socket>();

        public TCPServerForm()
        {
            InitializeComponent();
        }

        private void btn_listen_Click(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;
            listenThread = new Thread(new ThreadStart(StartServer));
            listenThread.IsBackground = true;
            listenThread.Start();
            btn_listen.Enabled = false;
        }

        private void StartServer()
        {
            listenerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint ipep = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8080);
            listenerSocket.Bind(ipep);
            listenerSocket.Listen(10);

            lv_messages.Items.Add(new ListViewItem("Server running on 127.0.0.1:8080"));

            while (true)
            {
                try
                {
                    Socket clientSocket = listenerSocket.Accept();
                    lock (clientSockets)
                    {
                        clientSockets.Add(clientSocket);
                    }

                    string remoteEp = clientSocket.RemoteEndPoint.ToString();
                    lv_messages.Items.Add(new ListViewItem($"New client connected from: {remoteEp}"));

                    Thread clientThread = new Thread(() => ReceiveFromClient(clientSocket));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
                catch
                {
                    break;
                }
            }
        }

        private void ReceiveFromClient(Socket clientSocket)
        {
            string remoteEp = clientSocket.RemoteEndPoint.ToString();
            byte[] buffer = new byte[1024];

            while (clientSocket.Connected)
            {
                try
                {
                    int bytesRead = clientSocket.Receive(buffer);
                    if (bytesRead == 0) break;

                    string msg = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    string logMsg = $"{remoteEp}: {msg.TrimEnd('\r', '\n')}";

                    lv_messages.Items.Add(new ListViewItem(logMsg));
                    Broadcast(msg);
                }
                catch
                {
                    break;
                }
            }

            lock (clientSockets)
            {
                clientSockets.Remove(clientSocket);
            }
            clientSocket.Close();
        }

        private void Broadcast(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            lock (clientSockets)
            {
                foreach (Socket s in clientSockets)
                {
                    try
                    {
                        if (s.Connected)
                        {
                            s.Send(data);
                        }
                    }
                    catch { }
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (listenerSocket != null)
            {
                listenerSocket.Close();
            }
            lock (clientSockets)
            {
                foreach (Socket s in clientSockets)
                {
                    try { s.Close(); } catch { }
                }
                clientSockets.Clear();
            }
            if (listenThread != null && listenThread.IsAlive)
            {
                listenThread.Abort();
            }
        }
    }
}