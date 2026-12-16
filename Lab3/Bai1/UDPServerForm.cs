using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab3.Bai1
{
    public partial class UDPServerForm : Form
    {
        private UdpClient udpServer;
        private Thread listenThread;
        private bool isListening = false;

        public UDPServerForm()
        {
            InitializeComponent();
        }

        private void btn_listen_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tb_port.Text, out int port))
            {
                MessageBox.Show("Port không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                udpServer = new UdpClient(port);
                isListening = true;

                listenThread = new Thread(new ThreadStart(ListenForData));
                listenThread.IsBackground = true;
                listenThread.Start();

                btn_listen.Enabled = false;
                tb_port.Enabled = false;
                AppendText("Server đang lắng nghe trên port " + port + "...\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể khởi tạo Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListenForData()
        {
            IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);

            while (isListening)
            {
                try
                {
                    byte[] receiveBytes = udpServer.Receive(ref remoteEP);
                    string returnData = Encoding.UTF8.GetString(receiveBytes);

                    string message = $"{remoteEP.Address}:{remoteEP.Port}: {returnData}\n";
                    AppendText(message);
                }
                catch (SocketException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    if (isListening)
                    {
                        AppendText("Lỗi nhận dữ liệu: " + ex.Message + "\n");
                    }
                    break;
                }
            }
        }

        private delegate void SafeCallDelegate(string text);

        private void AppendText(string text)
        {
            if (this.IsDisposed || this.Disposing) return;

            if (rtb_rcvd_msgs.InvokeRequired)
            {
                var d = new SafeCallDelegate(AppendText);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                rtb_rcvd_msgs.AppendText(text);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            isListening = false;

            if (udpServer != null)
            {
                try
                {
                    udpServer.Close();
                }
                catch { }
            }

            if (listenThread != null && listenThread.IsAlive)
            {
                try
                {
                    listenThread.Abort();
                }
                catch { }
            }
        }
    }
}