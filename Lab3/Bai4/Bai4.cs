using System;
using System.Windows.Forms;

namespace Lab3.Bai4
{
    public partial class Bai4 : Form
    {
        public Bai4()
        {
            InitializeComponent();
        }

        private void btn_server_Click(object sender, EventArgs e)
        {
            TCPServerForm serverForm = new TCPServerForm();
            serverForm.Show();
        }

        private void btn_client_Click(object sender, EventArgs e)
        {
            TCPClientForm clientForm = new TCPClientForm();
            clientForm.Show();
        }
    }
}