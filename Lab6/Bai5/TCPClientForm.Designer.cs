namespace Lab6.Bai5
{
    partial class TCPClientForm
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
            this.pnl_auth = new System.Windows.Forms.Panel();
            this.btn_register = new System.Windows.Forms.Button();
            this.btn_login = new System.Windows.Forms.Button();
            this.tb_password = new System.Windows.Forms.TextBox();
            this.lb_pass = new System.Windows.Forms.Label();
            this.tb_username = new System.Windows.Forms.TextBox();
            this.lb_user = new System.Windows.Forms.Label();
            this.tb_port = new System.Windows.Forms.TextBox();
            this.lb_port = new System.Windows.Forms.Label();
            this.tb_ip = new System.Windows.Forms.TextBox();
            this.lb_ip = new System.Windows.Forms.Label();
            this.pnl_room = new System.Windows.Forms.Panel();
            this.btn_join_room = new System.Windows.Forms.Button();
            this.btn_create_room = new System.Windows.Forms.Button();
            this.tb_room_code = new System.Windows.Forms.TextBox();
            this.lb_room_code = new System.Windows.Forms.Label();
            this.pnl_chat = new System.Windows.Forms.Panel();
            this.btn_leave_room = new System.Windows.Forms.Button();
            this.btn_send = new System.Windows.Forms.Button();
            this.tb_message = new System.Windows.Forms.TextBox();
            this.lb_members = new System.Windows.Forms.Label();
            this.lsb_members = new System.Windows.Forms.ListBox();
            this.rtb_chat = new System.Windows.Forms.RichTextBox();
            this.lb_room_info = new System.Windows.Forms.Label();
            this.lb_key = new System.Windows.Forms.Label();
            this.tb_key = new System.Windows.Forms.TextBox();
            this.lb_cipher = new System.Windows.Forms.Label();
            this.rtb_cipher = new System.Windows.Forms.RichTextBox();
            this.pnl_auth.SuspendLayout();
            this.pnl_room.SuspendLayout();
            this.pnl_chat.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_auth
            // 
            this.pnl_auth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_auth.Controls.Add(this.tb_key);
            this.pnl_auth.Controls.Add(this.lb_key);
            this.pnl_auth.Controls.Add(this.btn_register);
            this.pnl_auth.Controls.Add(this.btn_login);
            this.pnl_auth.Controls.Add(this.tb_password);
            this.pnl_auth.Controls.Add(this.lb_pass);
            this.pnl_auth.Controls.Add(this.tb_username);
            this.pnl_auth.Controls.Add(this.lb_user);
            this.pnl_auth.Controls.Add(this.tb_port);
            this.pnl_auth.Controls.Add(this.lb_port);
            this.pnl_auth.Controls.Add(this.tb_ip);
            this.pnl_auth.Controls.Add(this.lb_ip);
            this.pnl_auth.Location = new System.Drawing.Point(20, 20);
            this.pnl_auth.Name = "pnl_auth";
            this.pnl_auth.Size = new System.Drawing.Size(680, 100);
            this.pnl_auth.TabIndex = 0;
            // 
            // btn_register
            // 
            this.btn_register.Location = new System.Drawing.Point(560, 52);
            this.btn_register.Name = "btn_register";
            this.btn_register.Size = new System.Drawing.Size(105, 35);
            this.btn_register.TabIndex = 9;
            this.btn_register.Text = "Đăng ký";
            this.btn_register.UseVisualStyleBackColor = true;
            this.btn_register.Click += new System.EventHandler(this.btn_register_Click);
            // 
            // btn_login
            // 
            this.btn_login.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_login.Location = new System.Drawing.Point(560, 10);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(105, 35);
            this.btn_login.TabIndex = 8;
            this.btn_login.Text = "Đăng nhập";
            this.btn_login.UseVisualStyleBackColor = true;
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // tb_password
            // 
            this.tb_password.Location = new System.Drawing.Point(415, 54);
            this.tb_password.Name = "tb_password";
            this.tb_password.PasswordChar = '*';
            this.tb_password.Size = new System.Drawing.Size(130, 31);
            this.tb_password.TabIndex = 7;
            // 
            // lb_pass
            // 
            this.lb_pass.AutoSize = true;
            this.lb_pass.Location = new System.Drawing.Point(320, 57);
            this.lb_pass.Name = "lb_pass";
            this.lb_pass.Size = new System.Drawing.Size(91, 23);
            this.lb_pass.TabIndex = 6;
            this.lb_pass.Text = "Mật khẩu:";
            // 
            // tb_username
            // 
            this.tb_username.Location = new System.Drawing.Point(415, 12);
            this.tb_username.Name = "tb_username";
            this.tb_username.Size = new System.Drawing.Size(130, 31);
            this.tb_username.TabIndex = 5;
            // 
            // lb_user
            // 
            this.lb_user.AutoSize = true;
            this.lb_user.Location = new System.Drawing.Point(320, 15);
            this.lb_user.Name = "lb_user";
            this.lb_user.Size = new System.Drawing.Size(95, 23);
            this.lb_user.TabIndex = 4;
            this.lb_user.Text = "Tài khoản:";
            // 
            // tb_port
            // 
            this.tb_port.Location = new System.Drawing.Point(235, 12);
            this.tb_port.Name = "tb_port";
            this.tb_port.Size = new System.Drawing.Size(70, 31);
            this.tb_port.TabIndex = 3;
            this.tb_port.Text = "8080";
            // 
            // lb_port
            // 
            this.lb_port.AutoSize = true;
            this.lb_port.Location = new System.Drawing.Point(185, 15);
            this.lb_port.Name = "lb_port";
            this.lb_port.Size = new System.Drawing.Size(49, 23);
            this.lb_port.TabIndex = 2;
            this.lb_port.Text = "Port:";
            // 
            // tb_ip
            // 
            this.tb_ip.Location = new System.Drawing.Point(50, 12);
            this.tb_ip.Name = "tb_ip";
            this.tb_ip.Size = new System.Drawing.Size(120, 31);
            this.tb_ip.TabIndex = 1;
            this.tb_ip.Text = "127.0.0.1";
            // 
            // lb_ip
            // 
            this.lb_ip.AutoSize = true;
            this.lb_ip.Location = new System.Drawing.Point(15, 15);
            this.lb_ip.Name = "lb_ip";
            this.lb_ip.Size = new System.Drawing.Size(30, 23);
            this.lb_ip.TabIndex = 0;
            this.lb_ip.Text = "IP:";
            // 
            // lb_key
            // 
            this.lb_key.AutoSize = true;
            this.lb_key.Location = new System.Drawing.Point(15, 57);
            this.lb_key.Name = "lb_key";
            this.lb_key.Size = new System.Drawing.Size(55, 23);
            this.lb_key.TabIndex = 10;
            this.lb_key.Text = "Khóa:";
            // 
            // tb_key
            // 
            this.tb_key.Location = new System.Drawing.Point(75, 54);
            this.tb_key.Name = "tb_key";
            this.tb_key.Size = new System.Drawing.Size(230, 31);
            this.tb_key.TabIndex = 11;
            this.tb_key.Text = "NT106-25521700";
            // 
            // pnl_room
            // 
            this.pnl_room.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_room.Controls.Add(this.btn_join_room);
            this.pnl_room.Controls.Add(this.btn_create_room);
            this.pnl_room.Controls.Add(this.tb_room_code);
            this.pnl_room.Controls.Add(this.lb_room_code);
            this.pnl_room.Enabled = false;
            this.pnl_room.Location = new System.Drawing.Point(20, 130);
            this.pnl_room.Name = "pnl_room";
            this.pnl_room.Size = new System.Drawing.Size(680, 60);
            this.pnl_room.TabIndex = 1;
            // 
            // btn_join_room
            // 
            this.btn_join_room.Location = new System.Drawing.Point(520, 12);
            this.btn_join_room.Name = "btn_join_room";
            this.btn_join_room.Size = new System.Drawing.Size(145, 35);
            this.btn_join_room.TabIndex = 3;
            this.btn_join_room.Text = "Vào phòng";
            this.btn_join_room.UseVisualStyleBackColor = true;
            this.btn_join_room.Click += new System.EventHandler(this.btn_join_room_Click);
            // 
            // btn_create_room
            // 
            this.btn_create_room.Location = new System.Drawing.Point(365, 12);
            this.btn_create_room.Name = "btn_create_room";
            this.btn_create_room.Size = new System.Drawing.Size(140, 35);
            this.btn_create_room.TabIndex = 2;
            this.btn_create_room.Text = "Tạo phòng mới";
            this.btn_create_room.UseVisualStyleBackColor = true;
            this.btn_create_room.Click += new System.EventHandler(this.btn_create_room_Click);
            // 
            // tb_room_code
            // 
            this.tb_room_code.Location = new System.Drawing.Point(165, 14);
            this.tb_room_code.Name = "tb_room_code";
            this.tb_room_code.Size = new System.Drawing.Size(180, 31);
            this.tb_room_code.TabIndex = 1;
            // 
            // lb_room_code
            // 
            this.lb_room_code.AutoSize = true;
            this.lb_room_code.Location = new System.Drawing.Point(15, 17);
            this.lb_room_code.Name = "lb_room_code";
            this.lb_room_code.Size = new System.Drawing.Size(145, 23);
            this.lb_room_code.TabIndex = 0;
            this.lb_room_code.Text = "Mã Phòng Chat:";
            // 
            // pnl_chat
            // 
            this.pnl_chat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_chat.Controls.Add(this.btn_leave_room);
            this.pnl_chat.Controls.Add(this.btn_send);
            this.pnl_chat.Controls.Add(this.tb_message);
            this.pnl_chat.Controls.Add(this.lb_members);
            this.pnl_chat.Controls.Add(this.lsb_members);
            this.pnl_chat.Controls.Add(this.rtb_chat);
            this.pnl_chat.Controls.Add(this.lb_room_info);
            this.pnl_chat.Enabled = false;
            this.pnl_chat.Location = new System.Drawing.Point(20, 200);
            this.pnl_chat.Name = "pnl_chat";
            this.pnl_chat.Size = new System.Drawing.Size(680, 320);
            this.pnl_chat.TabIndex = 2;
            // 
            // btn_leave_room
            // 
            this.btn_leave_room.Location = new System.Drawing.Point(510, 270);
            this.btn_leave_room.Name = "btn_leave_room";
            this.btn_leave_room.Size = new System.Drawing.Size(155, 35);
            this.btn_leave_room.TabIndex = 6;
            this.btn_leave_room.Text = "Rời phòng";
            this.btn_leave_room.UseVisualStyleBackColor = true;
            this.btn_leave_room.Click += new System.EventHandler(this.btn_leave_room_Click);
            // 
            // btn_send
            // 
            this.btn_send.Location = new System.Drawing.Point(395, 270);
            this.btn_send.Name = "btn_send";
            this.btn_send.Size = new System.Drawing.Size(100, 35);
            this.btn_send.TabIndex = 5;
            this.btn_send.Text = "Gửi";
            this.btn_send.UseVisualStyleBackColor = true;
            this.btn_send.Click += new System.EventHandler(this.btn_send_Click);
            // 
            // tb_message
            // 
            this.tb_message.Location = new System.Drawing.Point(15, 272);
            this.tb_message.Name = "tb_message";
            this.tb_message.Size = new System.Drawing.Size(370, 31);
            this.tb_message.TabIndex = 4;
            // 
            // lb_members
            // 
            this.lb_members.AutoSize = true;
            this.lb_members.Location = new System.Drawing.Point(506, 17);
            this.lb_members.Name = "lb_members";
            this.lb_members.Size = new System.Drawing.Size(107, 23);
            this.lb_members.TabIndex = 3;
            this.lb_members.Text = "Thành viên:";
            // 
            // lsb_members
            // 
            this.lsb_members.FormattingEnabled = true;
            this.lsb_members.ItemHeight = 23;
            this.lsb_members.Location = new System.Drawing.Point(510, 45);
            this.lsb_members.Name = "lsb_members";
            this.lsb_members.Size = new System.Drawing.Size(155, 211);
            this.lsb_members.TabIndex = 2;
            // 
            // rtb_chat
            // 
            this.rtb_chat.Location = new System.Drawing.Point(15, 45);
            this.rtb_chat.Name = "rtb_chat";
            this.rtb_chat.ReadOnly = true;
            this.rtb_chat.Size = new System.Drawing.Size(480, 215);
            this.rtb_chat.TabIndex = 1;
            this.rtb_chat.Text = "";
            // 
            // lb_room_info
            // 
            this.lb_room_info.AutoSize = true;
            this.lb_room_info.Font = new System.Drawing.Font("Arial", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_room_info.Location = new System.Drawing.Point(15, 12);
            this.lb_room_info.Name = "lb_room_info";
            this.lb_room_info.Size = new System.Drawing.Size(204, 21);
            this.lb_room_info.TabIndex = 0;
            this.lb_room_info.Text = "Đang ở phòng: Chưa có";
            // 
            // lb_cipher
            // 
            this.lb_cipher.AutoSize = true;
            this.lb_cipher.Location = new System.Drawing.Point(16, 530);
            this.lb_cipher.Name = "lb_cipher";
            this.lb_cipher.Size = new System.Drawing.Size(250, 23);
            this.lb_cipher.TabIndex = 3;
            this.lb_cipher.Text = "Gói tin mã hóa gửi / nhận:";
            // 
            // rtb_cipher
            // 
            this.rtb_cipher.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtb_cipher.Location = new System.Drawing.Point(20, 558);
            this.rtb_cipher.Name = "rtb_cipher";
            this.rtb_cipher.ReadOnly = true;
            this.rtb_cipher.Size = new System.Drawing.Size(680, 120);
            this.rtb_cipher.TabIndex = 4;
            this.rtb_cipher.Text = "";
            // 
            // TCPClientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 695);
            this.Controls.Add(this.rtb_cipher);
            this.Controls.Add(this.lb_cipher);
            this.Controls.Add(this.pnl_chat);
            this.Controls.Add(this.pnl_room);
            this.Controls.Add(this.pnl_auth);
            this.Font = new System.Drawing.Font("Microsoft Tai Le", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "TCPClientForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chat Client Advanced";
            this.pnl_auth.ResumeLayout(false);
            this.pnl_auth.PerformLayout();
            this.pnl_room.ResumeLayout(false);
            this.pnl_room.PerformLayout();
            this.pnl_chat.ResumeLayout(false);
            this.pnl_chat.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_auth;
        private System.Windows.Forms.Label lb_ip;
        private System.Windows.Forms.TextBox tb_ip;
        private System.Windows.Forms.Label lb_port;
        private System.Windows.Forms.TextBox tb_port;
        private System.Windows.Forms.Label lb_user;
        private System.Windows.Forms.TextBox tb_username;
        private System.Windows.Forms.Label lb_pass;
        private System.Windows.Forms.TextBox tb_password;
        private System.Windows.Forms.Button btn_login;
        private System.Windows.Forms.Button btn_register;
        private System.Windows.Forms.Panel pnl_room;
        private System.Windows.Forms.Label lb_room_code;
        private System.Windows.Forms.TextBox tb_room_code;
        private System.Windows.Forms.Button btn_create_room;
        private System.Windows.Forms.Button btn_join_room;
        private System.Windows.Forms.Panel pnl_chat;
        private System.Windows.Forms.Label lb_room_info;
        private System.Windows.Forms.RichTextBox rtb_chat;
        private System.Windows.Forms.ListBox lsb_members;
        private System.Windows.Forms.Label lb_members;
        private System.Windows.Forms.TextBox tb_message;
        private System.Windows.Forms.Button btn_send;
        private System.Windows.Forms.Label lb_key;
        private System.Windows.Forms.TextBox tb_key;
        private System.Windows.Forms.Label lb_cipher;
        private System.Windows.Forms.RichTextBox rtb_cipher;
        private System.Windows.Forms.Button btn_leave_room;
    }
}