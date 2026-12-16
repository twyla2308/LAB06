using System;
using System.Windows.Forms;

namespace Lab3.Bai1
{
    public partial class Bai1 : Form
    {
        public Bai1()
        {
            InitializeComponent();
        }

        private void btn_server_Click(object sender, EventArgs e)
        {
            UDPServerForm serverForm = new UDPServerForm();
            serverForm.Show();
        }

        private void btn_client_Click(object sender, EventArgs e)
        {
            UDPClientForm clientForm = new UDPClientForm();
            clientForm.Show();
        }
    }
}