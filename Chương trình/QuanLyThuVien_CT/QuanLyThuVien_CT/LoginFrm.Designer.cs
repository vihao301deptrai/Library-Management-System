namespace QuanLyThuVien_CT
{
    partial class LoginFrm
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
            this.btndnnew = new System.Windows.Forms.Button();
            this.txtTK2 = new System.Windows.Forms.TextBox();
            this.btndsnew = new System.Windows.Forms.Button();
            this.btnqmknew = new System.Windows.Forms.Button();
            this.txtMK2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.rdnv2 = new System.Windows.Forms.RadioButton();
            this.rdql2 = new System.Windows.Forms.RadioButton();
            this.pichide1 = new System.Windows.Forms.PictureBox();
            this.picshow1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pnlUser = new System.Windows.Forms.Panel();
            this.pnlPass = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pichide1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picshow1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.pnlUser.SuspendLayout();
            this.pnlPass.SuspendLayout();
            this.SuspendLayout();
            // 
            // btndnnew
            // 
            this.btndnnew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btndnnew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btndnnew.FlatAppearance.BorderSize = 0;
            this.btndnnew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btndnnew.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndnnew.ForeColor = System.Drawing.Color.White;
            this.btndnnew.Location = new System.Drawing.Point(40, 480);
            this.btndnnew.Name = "btndnnew";
            this.btndnnew.Size = new System.Drawing.Size(370, 50);
            this.btndnnew.TabIndex = 5;
            this.btndnnew.Text = "Đăng nhập";
            this.btndnnew.UseVisualStyleBackColor = false;
            this.btndnnew.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // txtTK2
            // 
            this.txtTK2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTK2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTK2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtTK2.Location = new System.Drawing.Point(10, 11);
            this.txtTK2.Name = "txtTK2";
            this.txtTK2.Size = new System.Drawing.Size(345, 27);
            this.txtTK2.TabIndex = 1;
            // 
            // btndsnew
            // 
            this.btndsnew.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btndsnew.FlatAppearance.BorderSize = 0;
            this.btndsnew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btndsnew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btndsnew.ForeColor = System.Drawing.Color.Gray;
            this.btndsnew.Location = new System.Drawing.Point(260, 540);
            this.btndsnew.Name = "btndsnew";
            this.btndsnew.Size = new System.Drawing.Size(150, 40);
            this.btndsnew.TabIndex = 6;
            this.btndsnew.Text = "Thoát";
            this.btndsnew.UseVisualStyleBackColor = true;
            // 
            // btnqmknew
            // 
            this.btnqmknew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnqmknew.FlatAppearance.BorderSize = 0;
            this.btnqmknew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnqmknew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnqmknew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnqmknew.Location = new System.Drawing.Point(40, 540);
            this.btnqmknew.Name = "btnqmknew";
            this.btnqmknew.Size = new System.Drawing.Size(150, 40);
            this.btnqmknew.TabIndex = 7;
            this.btnqmknew.Text = "Quên mật khẩu?";
            this.btnqmknew.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnqmknew.UseVisualStyleBackColor = true;
            this.btnqmknew.Click += new System.EventHandler(this.btnqmknew_Click);
            // 
            // txtMK2
            // 
            this.txtMK2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMK2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMK2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtMK2.Location = new System.Drawing.Point(10, 12);
            this.txtMK2.Name = "txtMK2";
            this.txtMK2.PasswordChar = '●';
            this.txtMK2.Size = new System.Drawing.Size(305, 27);
            this.txtMK2.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Gray;
            this.label3.Location = new System.Drawing.Point(40, 225);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 23);
            this.label3.TabIndex = 5;
            this.label3.Text = "Tài khoản";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Gray;
            this.label4.Location = new System.Drawing.Point(40, 315);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 23);
            this.label4.TabIndex = 6;
            this.label4.Text = "Mật khẩu";
            // 
            // rdnv2
            // 
            this.rdnv2.AutoSize = true;
            this.rdnv2.Checked = true;
            this.rdnv2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdnv2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.rdnv2.Location = new System.Drawing.Point(50, 420);
            this.rdnv2.Name = "rdnv2";
            this.rdnv2.Size = new System.Drawing.Size(109, 27);
            this.rdnv2.TabIndex = 3;
            this.rdnv2.TabStop = true;
            this.rdnv2.Text = "Nhân viên";
            this.rdnv2.UseVisualStyleBackColor = true;
            // 
            // rdql2
            // 
            this.rdql2.AutoSize = true;
            this.rdql2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdql2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.rdql2.Location = new System.Drawing.Point(200, 420);
            this.rdql2.Name = "rdql2";
            this.rdql2.Size = new System.Drawing.Size(90, 27);
            this.rdql2.TabIndex = 4;
            this.rdql2.Text = "Quản lý";
            this.rdql2.UseVisualStyleBackColor = true;
            // 
            // pichide1
            // 
            this.pichide1.BackColor = System.Drawing.Color.White;
            this.pichide1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pichide1.Image = global::QuanLyThuVien_CT.Properties.Resources.invisible;
            this.pichide1.Location = new System.Drawing.Point(330, 10);
            this.pichide1.Name = "pichide1";
            this.pichide1.Size = new System.Drawing.Size(30, 30);
            this.pichide1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pichide1.TabIndex = 11;
            this.pichide1.TabStop = false;
            this.pichide1.Visible = false;
            this.pichide1.Click += new System.EventHandler(this.pichide1_Click);
            // 
            // picshow1
            // 
            this.picshow1.BackColor = System.Drawing.Color.White;
            this.picshow1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picshow1.Image = global::QuanLyThuVien_CT.Properties.Resources.visible;
            this.picshow1.Location = new System.Drawing.Point(330, 10);
            this.picshow1.Name = "picshow1";
            this.picshow1.Size = new System.Drawing.Size(30, 30);
            this.picshow1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picshow1.TabIndex = 10;
            this.picshow1.TabStop = false;
            this.picshow1.Click += new System.EventHandler(this.picshow1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::QuanLyThuVien_CT.Properties.Resources.LogoSliver_UFM2025;
            this.pictureBox2.Location = new System.Drawing.Point(175, 40);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(100, 100);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.label5.Location = new System.Drawing.Point(47, 150);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(357, 28);
            this.label5.TabIndex = 12;
            this.label5.Text = "University of Finance and Marketing";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Gray;
            this.label6.Location = new System.Drawing.Point(165, 180);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 23);
            this.label6.TabIndex = 13;
            this.label6.Text = "Library System";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlUser
            // 
            this.pnlUser.BackColor = System.Drawing.Color.White;
            this.pnlUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUser.Controls.Add(this.txtTK2);
            this.pnlUser.Location = new System.Drawing.Point(40, 250);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(370, 50);
            this.pnlUser.TabIndex = 14;
            // 
            // pnlPass
            // 
            this.pnlPass.BackColor = System.Drawing.Color.White;
            this.pnlPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPass.Controls.Add(this.txtMK2);
            this.pnlPass.Controls.Add(this.picshow1);
            this.pnlPass.Controls.Add(this.pichide1);
            this.pnlPass.Location = new System.Drawing.Point(40, 340);
            this.pnlPass.Name = "pnlPass";
            this.pnlPass.Size = new System.Drawing.Size(370, 50);
            this.pnlPass.TabIndex = 15;
            // 
            // btnClose
            // 
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.Gray;
            this.btnClose.Location = new System.Drawing.Point(410, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(35, 35);
            this.btnClose.TabIndex = 16;
            this.btnClose.Text = "X";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // LoginFrm
            // 
            this.AcceptButton = this.btndnnew;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btndsnew;
            this.ClientSize = new System.Drawing.Size(450, 620);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pnlPass);
            this.Controls.Add(this.pnlUser);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btndnnew);
            this.Controls.Add(this.btnqmknew);
            this.Controls.Add(this.btndsnew);
            this.Controls.Add(this.rdql2);
            this.Controls.Add(this.rdnv2);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.LoginFrm_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pichide1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picshow1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            this.pnlPass.ResumeLayout(false);
            this.pnlPass.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btndnnew;
        private System.Windows.Forms.TextBox txtTK2;
        private System.Windows.Forms.Button btndsnew;
        private System.Windows.Forms.Button btnqmknew;
        private System.Windows.Forms.TextBox txtMK2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton rdnv2;
        private System.Windows.Forms.RadioButton rdql2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pichide1;
        private System.Windows.Forms.PictureBox picshow1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.Panel pnlPass;
        private System.Windows.Forms.Button btnClose;
    }
}