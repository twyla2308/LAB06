namespace Lab3.Bai4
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
            this.btn_listen = new System.Windows.Forms.Button();
            this.lv_messages = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // btn_listen
            // 
            this.btn_listen.Font = new System.Drawing.Font("Microsoft Tai Le", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_listen.Location = new System.Drawing.Point(395, 25);
            this.btn_listen.Name = "btn_listen";
            this.btn_listen.Size = new System.Drawing.Size(120, 35);
            this.btn_listen.TabIndex = 0;
            this.btn_listen.Text = "Listen";
            this.btn_listen.UseVisualStyleBackColor = true;
            this.btn_listen.Click += new System.EventHandler(this.btn_listen_Click);
            // 
            // lv_messages
            // 
            this.lv_messages.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lv_messages.HideSelection = false;
            this.lv_messages.Location = new System.Drawing.Point(30, 75);
            this.lv_messages.Name = "lv_messages";
            this.lv_messages.Size = new System.Drawing.Size(485, 270);
            this.lv_messages.TabIndex = 1;
            this.lv_messages.UseCompatibleStateImageBehavior = false;
            this.lv_messages.View = System.Windows.Forms.View.List;
            // 
            // TCPServerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(545, 375);
            this.Controls.Add(this.lv_messages);
            this.Controls.Add(this.btn_listen);
            this.Name = "TCPServerForm";
            this.Text = "Chat Room Server";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_listen;
        private System.Windows.Forms.ListView lv_messages;
    }
}