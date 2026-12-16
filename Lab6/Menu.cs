using System;
using System.Windows.Forms;

namespace Lab6
{
    public partial class Menu : Form
    {
        public Menu()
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
