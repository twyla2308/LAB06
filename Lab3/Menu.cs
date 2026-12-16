using System;
using System.Windows.Forms;

namespace Lab3
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void btn_bai1_Click(object sender, EventArgs e)
        {
            Lab3.Bai1.Bai1 bai1Form = new Lab3.Bai1.Bai1();
            bai1Form.Show();
        }

        private void btn_bai2_Click(object sender, EventArgs e)
        {
            Lab3.Bai2.Bai2 bai2Form = new Lab3.Bai2.Bai2();
            bai2Form.Show();
        }

        private void btn_bai3_Click(object sender, EventArgs e)
        {
            Lab3.Bai3.Bai3 bai3Form = new Lab3.Bai3.Bai3();
            bai3Form.Show();
        }

        private void btn_bai4_Click(object sender, EventArgs e)
        {
            Lab3.Bai4.Bai4 bai4Form = new Lab3.Bai4.Bai4();
            bai4Form.Show();
        }

        private void btn_bai5_Click(object sender, EventArgs e)
        {
            Lab3.Bai5.Bai5 bai5Form = new Lab3.Bai5.Bai5();
            bai5Form.Show();
        }
    }
}