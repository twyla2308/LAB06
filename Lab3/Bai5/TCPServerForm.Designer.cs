namespace Lab3.Bai5
{
    partial class TCPServerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lb_port = new System.Windows.Forms.Label();
            this.tb_port = new System.Windows.Forms.TextBox();
            this.btn_listen = new System.Windows.Forms.Button();
            this.rtb_logs = new System.Windows.Forms.RichTextBox();
            this.lsb_rooms = new System.Windows.Forms.ListBox();
            this.lb_rooms = new System.Windows.Forms.Label();
            this.lb_key = new System.Windows.Forms.Label();
            this.tb_key = new System.Windows.Forms.TextBox();
            this.lb_logs = new System.Windows.Forms.Label();
            this.lb_cipher = new System.Windows.Forms.Label();
            this.rtb_cipher = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // lb_port
            // 
            this.lb_port.AutoSize = true;
            this.lb_port.Location = new System.Drawing.Point(25, 25);
            this.lb_port.Name = "lb_port";
            this.lb_port.Size = new System.Drawing.Size(49, 23);
            this.lb_port.TabIndex = 0;
            this.lb_port.Text = "Port:";
            // 
            // tb_port
            // 
            this.tb_port.Location = new System.Drawing.Point(78, 22);
            this.tb_port.Name = "tb_port";
            this.tb_port.Size = new System.Drawing.Size(80, 31);
            this.tb_port.TabIndex = 1;
            this.tb_port.Text = "8080";
            // 
            // btn_listen
            // 
            this.btn_listen.Location = new System.Drawing.Point(560, 20);
            this.btn_listen.Name = "btn_listen";
            this.btn_listen.Size = new System.Drawing.Size(110, 35);
            this.btn_listen.TabIndex = 2;
            this.btn_listen.Text = "Listen";
            this.btn_listen.UseVisualStyleBackColor = true;
            this.btn_listen.Click += new System.EventHandler(this.btn_listen_Click);
            // 
            // rtb_logs
            // 
            this.rtb_logs.Location = new System.Drawing.Point(25, 100);
            this.rtb_logs.Name = "rtb_logs";
            this.rtb_logs.ReadOnly = true;
            this.rtb_logs.Size = new System.Drawing.Size(460, 220);
            this.rtb_logs.TabIndex = 3;
            this.rtb_logs.Text = "";
            // 
            // lsb_rooms
            // 
            this.lsb_rooms.FormattingEnabled = true;
            this.lsb_rooms.ItemHeight = 23;
            this.lsb_rooms.Location = new System.Drawing.Point(500, 100);
            this.lsb_rooms.Name = "lsb_rooms";
            this.lsb_rooms.Size = new System.Drawing.Size(170, 211);
            this.lsb_rooms.TabIndex = 4;
            // 
            // lb_rooms
            // 
            this.lb_rooms.AutoSize = true;
            this.lb_rooms.Location = new System.Drawing.Point(496, 72);
            this.lb_rooms.Name = "lb_rooms";
            this.lb_rooms.Size = new System.Drawing.Size(109, 23);
            this.lb_rooms.TabIndex = 5;
            this.lb_rooms.Text = "Phòng Chat";
            // 
            // lb_key
            // 
            this.lb_key.AutoSize = true;
            this.lb_key.Location = new System.Drawing.Point(180, 25);
            this.lb_key.Name = "lb_key";
            this.lb_key.Size = new System.Drawing.Size(119, 23);
            this.lb_key.TabIndex = 6;
            this.lb_key.Text = "Khóa bí mật:";
            // 
            // tb_key
            // 
            this.tb_key.Location = new System.Drawing.Point(300, 22);
            this.tb_key.Name = "tb_key";
            this.tb_key.Size = new System.Drawing.Size(245, 31);
            this.tb_key.TabIndex = 7;
            this.tb_key.Text = "NT106-25521700";
            // 
            // lb_logs
            // 
            this.lb_logs.AutoSize = true;
            this.lb_logs.Location = new System.Drawing.Point(21, 72);
            this.lb_logs.Name = "lb_logs";
            this.lb_logs.Size = new System.Drawing.Size(200, 23);
            this.lb_logs.TabIndex = 8;
            this.lb_logs.Text = "Nhật ký (đã giải mã):";
            // 
            // lb_cipher
            // 
            this.lb_cipher.AutoSize = true;
            this.lb_cipher.Location = new System.Drawing.Point(21, 332);
            this.lb_cipher.Name = "lb_cipher";
            this.lb_cipher.Size = new System.Drawing.Size(330, 23);
            this.lb_cipher.TabIndex = 9;
            this.lb_cipher.Text = "Dữ liệu mã hóa trên đường truyền:";
            // 
            // rtb_cipher
            // 
            this.rtb_cipher.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtb_cipher.Location = new System.Drawing.Point(25, 360);
            this.rtb_cipher.Name = "rtb_cipher";
            this.rtb_cipher.ReadOnly = true;
            this.rtb_cipher.Size = new System.Drawing.Size(645, 160);
            this.rtb_cipher.TabIndex = 10;
            this.rtb_cipher.Text = "";
            // 
            // TCPServerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(695, 540);
            this.Controls.Add(this.rtb_cipher);
            this.Controls.Add(this.lb_cipher);
            this.Controls.Add(this.lb_logs);
            this.Controls.Add(this.tb_key);
            this.Controls.Add(this.lb_key);
            this.Controls.Add(this.lb_rooms);
            this.Controls.Add(this.lsb_rooms);
            this.Controls.Add(this.rtb_logs);
            this.Controls.Add(this.btn_listen);
            this.Controls.Add(this.tb_port);
            this.Controls.Add(this.lb_port);
            this.Font = new System.Drawing.Font("Microsoft Tai Le", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "TCPServerForm";
            this.Text = "TCP Server (Advanced Chatroom)";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_port;
        private System.Windows.Forms.TextBox tb_port;
        private System.Windows.Forms.Button btn_listen;
        private System.Windows.Forms.RichTextBox rtb_logs;
        private System.Windows.Forms.ListBox lsb_rooms;
        private System.Windows.Forms.Label lb_rooms;
        private System.Windows.Forms.Label lb_key;
        private System.Windows.Forms.TextBox tb_key;
        private System.Windows.Forms.Label lb_logs;
        private System.Windows.Forms.Label lb_cipher;
        private System.Windows.Forms.RichTextBox rtb_cipher;
    }
}