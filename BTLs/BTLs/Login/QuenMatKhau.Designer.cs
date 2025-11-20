namespace BTLs
{
    partial class QuenMatKhau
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
            this.txtEmailDK = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnLayLaiMk = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label_QuenMatKhau = new System.Windows.Forms.Label();
            this.txtMk = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtEmailDK
            // 
            this.txtEmailDK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmailDK.Location = new System.Drawing.Point(246, 196);
            this.txtEmailDK.Name = "txtEmailDK";
            this.txtEmailDK.Size = new System.Drawing.Size(160, 30);
            this.txtEmailDK.TabIndex = 0;
            this.txtEmailDK.TextChanged += new System.EventHandler(this.txtEmailDK_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(68, 196);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Email Đăng Ký : ";
            // 
            // btnLayLaiMk
            // 
            this.btnLayLaiMk.AutoSize = true;
            this.btnLayLaiMk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnLayLaiMk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLayLaiMk.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLayLaiMk.Location = new System.Drawing.Point(142, 353);
            this.btnLayLaiMk.Name = "btnLayLaiMk";
            this.btnLayLaiMk.Size = new System.Drawing.Size(177, 37);
            this.btnLayLaiMk.TabIndex = 2;
            this.btnLayLaiMk.Text = "Lấy Lại Mật Khẩu";
            this.btnLayLaiMk.UseVisualStyleBackColor = true;
            this.btnLayLaiMk.Click += new System.EventHandler(this.btnLayLaiMk_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(68, 251);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Mật Khẩu : ";
            // 
            // label_QuenMatKhau
            // 
            this.label_QuenMatKhau.AutoSize = true;
            this.label_QuenMatKhau.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_QuenMatKhau.Location = new System.Drawing.Point(126, 93);
            this.label_QuenMatKhau.Name = "label_QuenMatKhau";
            this.label_QuenMatKhau.Size = new System.Drawing.Size(210, 29);
            this.label_QuenMatKhau.TabIndex = 4;
            this.label_QuenMatKhau.Text = "Lấy Lại Mật Khẩu";
            // 
            // txtMk
            // 
            this.txtMk.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMk.Location = new System.Drawing.Point(246, 251);
            this.txtMk.Name = "txtMk";
            this.txtMk.Size = new System.Drawing.Size(160, 30);
            this.txtMk.TabIndex = 5;
            this.txtMk.TextChanged += new System.EventHandler(this.txtMk_TextChanged);
            // 
            // QuenMatKhau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(458, 494);
            this.Controls.Add(this.txtMk);
            this.Controls.Add(this.label_QuenMatKhau);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnLayLaiMk);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtEmailDK);
            this.Name = "QuenMatKhau";
            this.Text = "QuenMatKhau";
            this.Load += new System.EventHandler(this.QuenMatKhau_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtEmailDK;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLayLaiMk;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label_QuenMatKhau;
        private System.Windows.Forms.TextBox txtMk;
    }
}