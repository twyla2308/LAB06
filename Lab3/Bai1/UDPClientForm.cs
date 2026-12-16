using System;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace Lab3.Bai1
{
    public partial class UDPClientForm : Form
    {
        public UDPClientForm()
        {
            InitializeComponent();
        }

        private void bt_send_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_IP.Text) || string.IsNullOrWhiteSpace(tb_port.Text))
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
                UdpClient udpClient = new UdpClient();
                byte[] sendBytes = Encoding.UTF8.GetBytes(rtb_message.Text);

                udpClient.Send(sendBytes, sendBytes.Length, tb_IP.Text, port);

                rtb_message.Clear();
                udpClient.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}