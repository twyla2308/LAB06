namespace Lab3.Bai1
{
    partial class UDPServerForm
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
            this.lb_port = new System.Windows.Forms.Label();
            this.tb_port = new System.Windows.Forms.TextBox();
            this.btn_listen = new System.Windows.Forms.Button();
            this.lb_received_msgs = new System.Windows.Forms.Label();
            this.rtb_rcvd_msgs = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // lb_port
            // 
            this.lb_port.AutoSize = true;
            this.lb_port.Font = new System.Drawing.Font("Microsoft Tai Le", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_port.Location = new System.Drawing.Point(35, 30);
            this.lb_port.Name = "lb_port";
            this.lb_port.Size = new System.Drawing.Size(47, 23);
            this.lb_port.TabIndex = 0;
            this.lb_port.Text = "Port:";
            // 
            // tb_port
            // 
            this.tb_port.Font = new System.Drawing.Font("Microsoft Tai Le", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_port.Location = new System.Drawing.Point(90, 27);
            this.tb_port.Name = "tb_port";
            this.tb_port.Size = new System.Drawing.Size(120, 31);
            this.tb_port.TabIndex = 1;
            this.tb_port.Text = "8080";
            // 
            // btn_listen
            // 
            this.btn_listen.Font = new System.Drawing.Font("Microsoft Tai Le", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_listen.Location = new System.Drawing.Point(230, 25);
            this.btn_listen.Name = "btn_listen";
            this.btn_listen.Size = new System.Drawing.Size(120, 35);
            this.btn_listen.TabIndex = 2;
            this.btn_listen.Text = "Listen";
            this.btn_listen.UseVisualStyleBackColor = true;
            this.btn_listen.Click += new System.EventHandler(this.btn_listen_Click);
            // 
            // lb_received_msgs
            // 
            this.lb_received_msgs.AutoSize = true;
            this.lb_received_msgs.Font = new System.Drawing.Font("Microsoft Tai Le", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_received_msgs.Location = new System.Drawing.Point(35, 75);
            this.lb_received_msgs.Name = "lb_received_msgs";
            this.lb_received_msgs.Size = new System.Drawing.Size(167, 23);
            this.lb_received_msgs.TabIndex = 3;
            this.lb_received_msgs.Text = "Received messages";
            // 
            // rtb_rcvd_msgs
            // 
            this.rtb_rcvd_msgs.Font = new System.Drawing.Font("Microsoft Tai Le", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtb_rcvd_msgs.Location = new System.Drawing.Point(35, 105);
            this.rtb_rcvd_msgs.Name = "rtb_rcvd_msgs";
            this.rtb_rcvd_msgs.ReadOnly = true;
            this.rtb_rcvd_msgs.Size = new System.Drawing.Size(510, 240);
            this.rtb_rcvd_msgs.TabIndex = 4;
            this.rtb_rcvd_msgs.Text = "";
            // 
            // UDPServerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 370);
            this.Controls.Add(this.rtb_rcvd_msgs);
            this.Controls.Add(this.lb_received_msgs);
            this.Controls.Add(this.btn_listen);
            this.Controls.Add(this.tb_port);
            this.Controls.Add(this.lb_port);
            this.Font = new System.Drawing.Font("Microsoft Tai Le", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "UDPServerForm";
            this.Text = "UDP Server";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_port;
        private System.Windows.Forms.Label lb_received_msgs;
        private System.Windows.Forms.TextBox tb_port;
        private System.Windows.Forms.Button btn_listen;
        private System.Windows.Forms.RichTextBox rtb_rcvd_msgs;
    }
}