namespace Lab3
{
    partial class Menu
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
            this.btn_bai1 = new System.Windows.Forms.Button();
            this.btn_bai2 = new System.Windows.Forms.Button();
            this.btn_bai3 = new System.Windows.Forms.Button();
            this.btn_bai4 = new System.Windows.Forms.Button();
            this.btn_bai5 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_bai1
            // 
            this.btn_bai1.Location = new System.Drawing.Point(42, 46);
            this.btn_bai1.Name = "btn_bai1";
            this.btn_bai1.Size = new System.Drawing.Size(680, 58);
            this.btn_bai1.TabIndex = 0;
            this.btn_bai1.Text = "Bài 1";
            this.btn_bai1.UseVisualStyleBackColor = true;
            this.btn_bai1.Click += new System.EventHandler(this.btn_bai1_Click);
            // 
            // btn_bai2
            // 
            this.btn_bai2.Location = new System.Drawing.Point(42, 125);
            this.btn_bai2.Name = "btn_bai2";
            this.btn_bai2.Size = new System.Drawing.Size(680, 58);
            this.btn_bai2.TabIndex = 1;
            this.btn_bai2.Text = "Bài 2";
            this.btn_bai2.UseVisualStyleBackColor = true;
            this.btn_bai2.Click += new System.EventHandler(this.btn_bai2_Click);
            // 
            // btn_bai3
            // 
            this.btn_bai3.Location = new System.Drawing.Point(42, 203);
            this.btn_bai3.Name = "btn_bai3";
            this.btn_bai3.Size = new System.Drawing.Size(680, 58);
            this.btn_bai3.TabIndex = 2;
            this.btn_bai3.Text = "Bài 3";
            this.btn_bai3.UseVisualStyleBackColor = true;
            this.btn_bai3.Click += new System.EventHandler(this.btn_bai3_Click);
            // 
            // btn_bai4
            // 
            this.btn_bai4.Location = new System.Drawing.Point(42, 290);
            this.btn_bai4.Name = "btn_bai4";
            this.btn_bai4.Size = new System.Drawing.Size(680, 58);
            this.btn_bai4.TabIndex = 3;
            this.btn_bai4.Text = "Bài 4";
            this.btn_bai4.UseVisualStyleBackColor = true;
            this.btn_bai4.Click += new System.EventHandler(this.btn_bai4_Click);
            // 
            // btn_bai5
            // 
            this.btn_bai5.Location = new System.Drawing.Point(42, 369);
            this.btn_bai5.Name = "btn_bai5";
            this.btn_bai5.Size = new System.Drawing.Size(680, 58);
            this.btn_bai5.TabIndex = 4;
            this.btn_bai5.Text = "Bài 5";
            this.btn_bai5.UseVisualStyleBackColor = true;
            this.btn_bai5.Click += new System.EventHandler(this.btn_bai5_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_bai5);
            this.Controls.Add(this.btn_bai4);
            this.Controls.Add(this.btn_bai3);
            this.Controls.Add(this.btn_bai2);
            this.Controls.Add(this.btn_bai1);
            this.Name = "Menu";
            this.Text = "Menu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_bai1;
        private System.Windows.Forms.Button btn_bai2;
        private System.Windows.Forms.Button btn_bai3;
        private System.Windows.Forms.Button btn_bai4;
        private System.Windows.Forms.Button btn_bai5;
    }
}

