namespace Lab3.Bai1
{
    partial class UDPClientForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_IP = new System.Windows.Forms.Label();
            this.lb_message = new System.Windows.Forms.Label();
            this.lb_port = new System.Windows.Forms.Label();
            this.tb_IP = new System.Windows.Forms.TextBox();
            this.tb_port = new System.Windows.Forms.TextBox();
            this.rtb_message = new System.Windows.Forms.RichTextBox();
            this.bt_send = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_IP
            // 
            this.lbl_IP.AutoSize = true;
            this.lbl_IP.Font = new System.Drawing.Font("Microsoft Tai Le", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_IP.Location = new System.Drawing.Point(42, 52);
            this.lbl_IP.Name = "lbl_IP";
            this.lbl_IP.Size = new System.Drawing.Size(132, 23);
            this.lbl_IP.TabIndex = 0;
            this.lbl_IP.Text = "IP Remote host";
            // 
            // lb_message
            // 
            this.lb_message.AutoSize = true;
            this.lb_message.Font = new System.Drawing.Font("Microsoft Tai Le", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_message.Location = new System.Drawing.Point(42, 135);
            this.lb_message.Name = "lb_message";
            this.lb_message.Size = new System.Drawing.Size(80, 23);
            this.lb_message.TabIndex = 1;
            this.lb_message.Text = "Message";
            // 
            // lb_port
            // 
            this.lb_port.AutoSize = true;
            this.lb_port.Font = new System.Drawing.Font("Microsoft Tai Le", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_port.Location = new System.Drawing.Point(401, 52);
            this.lb_port.Name = "lb_port";
            this.lb_port.Size = new System.Drawing.Size(43, 23);
            this.lb_port.TabIndex = 2;
            this.lb_port.Text = "Port";
            // 
            // tb_IP
            // 
            this.tb_IP.Location = new System.Drawing.Point(46, 89);
            this.tb_IP.Multiline = true;
            this.tb_IP.Name = "tb_IP";
            this.tb_IP.Size = new System.Drawing.Size(298, 22);
            this.tb_IP.TabIndex = 3;
            // 
            // tb_port
            // 
            this.tb_port.Location = new System.Drawing.Point(405, 89);
            this.tb_port.Multiline = true;
            this.tb_port.Name = "tb_port";
            this.tb_port.Size = new System.Drawing.Size(165, 22);
            this.tb_port.TabIndex = 4;
            // 
            // rtb_message
            // 
            this.rtb_message.Location = new System.Drawing.Point(46, 161);
            this.rtb_message.Name = "rtb_message";
            this.rtb_message.Size = new System.Drawing.Size(524, 96);
            this.rtb_message.TabIndex = 5;
            this.rtb_message.Text = "";
            // 
            // bt_send
            // 
            this.bt_send.BackColor = System.Drawing.SystemColors.ControlLight;
            this.bt_send.Font = new System.Drawing.Font("Microsoft Tai Le", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_send.Location = new System.Drawing.Point(46, 276);
            this.bt_send.Name = "bt_send";
            this.bt_send.Size = new System.Drawing.Size(88, 32);
            this.bt_send.TabIndex = 6;
            this.bt_send.Text = "Send";
            this.bt_send.UseVisualStyleBackColor = false;
            this.bt_send.Click += new System.EventHandler(this.bt_send_Click);
            // 
            // UDPClientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(622, 331);
            this.Controls.Add(this.bt_send);
            this.Controls.Add(this.rtb_message);
            this.Controls.Add(this.tb_port);
            this.Controls.Add(this.tb_IP);
            this.Controls.Add(this.lb_port);
            this.Controls.Add(this.lb_message);
            this.Controls.Add(this.lbl_IP);
            this.Name = "UDPClientForm";
            this.Text = "UDP Client";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_IP;
        private System.Windows.Forms.Label lb_message;
        private System.Windows.Forms.Label lb_port;
        private System.Windows.Forms.TextBox tb_IP;
        private System.Windows.Forms.TextBox tb_port;
        private System.Windows.Forms.RichTextBox rtb_message;
        private System.Windows.Forms.Button bt_send;
    }
}