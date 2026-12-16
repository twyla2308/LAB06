using System;
using System.Windows.Forms;

namespace Lab6.Bai5
{
    public partial class Bai5 : Form
    {
        public Bai5()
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