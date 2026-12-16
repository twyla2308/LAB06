namespace Lab6
{
    partial class Menu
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
            this.lb_title = new System.Windows.Forms.Label();
            this.lb_algorithm = new System.Windows.Forms.Label();
            this.btn_server = new System.Windows.Forms.Button();
            this.btn_client = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lb_title
            // 
            this.lb_title.Font = new System.Drawing.Font("Microsoft Tai Le", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_title.Location = new System.Drawing.Point(20, 20);
            this.lb_title.Name = "lb_title";
            this.lb_title.Size = new System.Drawing.Size(380, 35);
            this.lb_title.TabIndex = 0;
            this.lb_title.Text = "Chat Room mã hóa AES";
            this.lb_title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_algorithm
            // 
            this.lb_algorithm.Location = new System.Drawing.Point(20, 58);
            this.lb_algorithm.Name = "lb_algorithm";
            this.lb_algorithm.Size = new System.Drawing.Size(380, 25);
            this.lb_algorithm.TabIndex = 1;
            this.lb_algorithm.Text = "AES-256 (CBC, PKCS7) - Khóa dẫn xuất bằng SHA-256";
            this.lb_algorithm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_server
            // 
            this.btn_server.Location = new System.Drawing.Point(40, 100);
            this.btn_server.Name = "btn_server";
            this.btn_server.Size = new System.Drawing.Size(150, 45);
            this.btn_server.TabIndex = 2;
            this.btn_server.Text = "TCP Server";
            this.btn_server.UseVisualStyleBackColor = true;
            this.btn_server.Click += new System.EventHandler(this.btn_server_Click);
            // 
            // btn_client
            // 
            this.btn_client.Location = new System.Drawing.Point(230, 100);
            this.btn_client.Name = "btn_client";
            this.btn_client.Size = new System.Drawing.Size(150, 45);
            this.btn_client.TabIndex = 3;
            this.btn_client.Text = "TCP Client";
            this.btn_client.UseVisualStyleBackColor = true;
            this.btn_client.Click += new System.EventHandler(this.btn_client_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 175);
            this.Controls.Add(this.btn_client);
            this.Controls.Add(this.btn_server);
            this.Controls.Add(this.lb_algorithm);
            this.Controls.Add(this.lb_title);
            this.Font = new System.Drawing.Font("Microsoft Tai Le", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lab 6 - 25521700 - Huỳnh Nguyễn Phương Thanh";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lb_title;
        private System.Windows.Forms.Label lb_algorithm;
        private System.Windows.Forms.Button btn_server;
        private System.Windows.Forms.Button btn_client;
    }
}
