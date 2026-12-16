using System;
using System.Windows.Forms;

namespace Lab3.Bai3
{
    public partial class Bai3 : Form
    {
        public Bai3()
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