using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace Lab3.Bai3
{
    public partial class TCPClientForm : Form
    {
        private TcpClient tcpClient;
        private NetworkStream ns;

        public TCPClientForm()
        {
            InitializeComponent();
        }

        private void btn_connect_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_ip.Text) || string.IsNullOrWhiteSpace(tb_port.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ IP và Port!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(tb_port.Text, out int port))
            {
                MessageBox.Show("Port phải là một số nguyên hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                //1 Tạo đối tượng TcpClient[cite: 11]
                tcpClient = new TcpClient();

                //2 Kết nối đến Server với 1 địa chỉ Ip và Port xác định[cite: 11]
                IPAddress ipAddress = IPAddress.Parse(tb_ip.Text);
                IPEndPoint ipEndPoint = new IPEndPoint(ipAddress, port);
                tcpClient.Connect(ipEndPoint);

                //3 Tạo luồng để đọc và ghi dữ liệu dựa trên NetworkStream[cite: 11]
                ns = tcpClient.GetStream();

                btn_connect.Enabled = false;
                tb_ip.Enabled = false;
                tb_port.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_send_Click(object sender, EventArgs e)
        {
            if (tcpClient == null || !tcpClient.Connected || ns == null)
            {
                MessageBox.Show("Chưa kết nối đến Server!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(tb_message.Text)) return;

            try
            {
                //4 Dùng phương thức Write để gửi dữ liệu đến Server[cite: 11]
                Byte[] data = Encoding.UTF8.GetBytes(tb_message.Text + "\n");
                ns.Write(data, 0, data.Length);

                rtb_chat.AppendText(tb_message.Text + "\n");
                tb_message.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (ns != null && tcpClient != null && tcpClient.Connected)
            {
                try
                {
                    //5 Dùng phương thức Write để gửi dữ liệu mang dấu hiệu kết thúc cho Server biết và đóng kết nối[cite: 11]
                    Byte[] data = Encoding.UTF8.GetBytes("quit\n");
                    ns.Write(data, 0, data.Length);
                }
                catch { }

                ns.Close();
                tcpClient.Close();
            }
        }
    }
}