namespace QuanLyThuVien_CT
{
    partial class FrmThemDS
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.txtkt = new System.Windows.Forms.MaskedTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.txtisbn = new System.Windows.Forms.TextBox();
            this.cbbnn = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbnxb = new System.Windows.Forms.ComboBox();
            this.cbbtg = new System.Windows.Forms.ComboBox();
            this.cbbcn = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtst = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtmas = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtsl = new System.Windows.Forms.TextBox();
            this.txttens = new System.Windows.Forms.TextBox();
            this.btnthem = new System.Windows.Forms.Button();
            this.btnhuy = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.pnlHeader.Controls.Add(this.label4);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.ForeColor = System.Drawing.SystemColors.Control;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(800, 60);
            this.pnlHeader.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.Location = new System.Drawing.Point(20, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(313, 38);
            this.label4.TabIndex = 0;
            this.label4.Text = "THÊM ĐẦU SÁCH MỚI";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Controls.Add(this.txtkt);
            this.pnlContent.Controls.Add(this.label7);
            this.pnlContent.Controls.Add(this.label17);
            this.pnlContent.Controls.Add(this.txtisbn);
            this.pnlContent.Controls.Add(this.cbbnn);
            this.pnlContent.Controls.Add(this.label16);
            this.pnlContent.Controls.Add(this.label3);
            this.pnlContent.Controls.Add(this.cbbnxb);
            this.pnlContent.Controls.Add(this.cbbtg);
            this.pnlContent.Controls.Add(this.cbbcn);
            this.pnlContent.Controls.Add(this.label10);
            this.pnlContent.Controls.Add(this.label9);
            this.pnlContent.Controls.Add(this.txtst);
            this.pnlContent.Controls.Add(this.label8);
            this.pnlContent.Controls.Add(this.label6);
            this.pnlContent.Controls.Add(this.txtmas);
            this.pnlContent.Controls.Add(this.label5);
            this.pnlContent.Controls.Add(this.label2);
            this.pnlContent.Controls.Add(this.txtsl);
            this.pnlContent.Controls.Add(this.txttens);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlContent.Location = new System.Drawing.Point(0, 60);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(800, 420);
            this.pnlContent.TabIndex = 0;
            // 
            // txtkt
            // 
            this.txtkt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtkt.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtkt.Location = new System.Drawing.Point(415, 270);
            this.txtkt.Mask = "00x00";
            this.txtkt.Name = "txtkt";
            this.txtkt.PromptChar = '-';
            this.txtkt.Size = new System.Drawing.Size(350, 32);
            this.txtkt.TabIndex = 9;
            this.txtkt.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.txtkt_MaskInputRejected);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.DimGray;
            this.label7.Location = new System.Drawing.Point(415, 245);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(142, 23);
            this.label7.TabIndex = 61;
            this.label7.Text = "Kích thước (cm):";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label17.ForeColor = System.Drawing.Color.DimGray;
            this.label17.Location = new System.Drawing.Point(415, 170);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(54, 23);
            this.label17.TabIndex = 69;
            this.label17.Text = "ISBN:";
            // 
            // txtisbn
            // 
            this.txtisbn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtisbn.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtisbn.Location = new System.Drawing.Point(415, 195);
            this.txtisbn.Name = "txtisbn";
            this.txtisbn.Size = new System.Drawing.Size(350, 32);
            this.txtisbn.TabIndex = 8;
            // 
            // cbbnn
            // 
            this.cbbnn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbnn.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cbbnn.FormattingEnabled = true;
            this.cbbnn.Location = new System.Drawing.Point(415, 120);
            this.cbbnn.Name = "cbbnn";
            this.cbbnn.Size = new System.Drawing.Size(350, 33);
            this.cbbnn.TabIndex = 7;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.DimGray;
            this.label16.Location = new System.Drawing.Point(415, 95);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(96, 23);
            this.label16.TabIndex = 66;
            this.label16.Text = "Ngôn ngữ:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(415, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 23);
            this.label3.TabIndex = 65;
            this.label3.Text = "Số trang:";
            // 
            // cbbnxb
            // 
            this.cbbnxb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbnxb.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cbbnxb.FormattingEnabled = true;
            this.cbbnxb.Location = new System.Drawing.Point(35, 345);
            this.cbbnxb.Name = "cbbnxb";
            this.cbbnxb.Size = new System.Drawing.Size(350, 33);
            this.cbbnxb.TabIndex = 5;
            // 
            // cbbtg
            // 
            this.cbbtg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbtg.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cbbtg.FormattingEnabled = true;
            this.cbbtg.Location = new System.Drawing.Point(35, 270);
            this.cbbtg.Name = "cbbtg";
            this.cbbtg.Size = new System.Drawing.Size(350, 33);
            this.cbbtg.TabIndex = 4;
            // 
            // cbbcn
            // 
            this.cbbcn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbcn.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cbbcn.FormattingEnabled = true;
            this.cbbcn.Location = new System.Drawing.Point(35, 195);
            this.cbbcn.Name = "cbbcn";
            this.cbbcn.Size = new System.Drawing.Size(350, 33);
            this.cbbcn.TabIndex = 3;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.DimGray;
            this.label10.Location = new System.Drawing.Point(35, 320);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(124, 23);
            this.label10.TabIndex = 64;
            this.label10.Text = "Nhà Xuất Bản:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.DimGray;
            this.label9.Location = new System.Drawing.Point(35, 245);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(71, 23);
            this.label9.TabIndex = 63;
            this.label9.Text = "Tác giả:";
            // 
            // txtst
            // 
            this.txtst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtst.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtst.Location = new System.Drawing.Point(415, 45);
            this.txtst.Name = "txtst";
            this.txtst.Size = new System.Drawing.Size(350, 32);
            this.txtst.TabIndex = 6;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.Location = new System.Drawing.Point(35, 170);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(129, 23);
            this.label8.TabIndex = 62;
            this.label8.Text = "Chuyên ngành:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.DimGray;
            this.label6.Location = new System.Drawing.Point(415, 320);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(170, 23);
            this.label6.TabIndex = 60;
            this.label6.Text = "Số lượng (Ban đầu):";
            // 
            // txtmas
            // 
            this.txtmas.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtmas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmas.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtmas.Location = new System.Drawing.Point(35, 45);
            this.txtmas.Name = "txtmas";
            this.txtmas.Size = new System.Drawing.Size(350, 32);
            this.txtmas.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.DimGray;
            this.label5.Location = new System.Drawing.Point(35, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 23);
            this.label5.TabIndex = 59;
            this.label5.Text = "Mã sách:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(35, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 23);
            this.label2.TabIndex = 52;
            this.label2.Text = "Tên sách:";
            // 
            // txtsl
            // 
            this.txtsl.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtsl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsl.Enabled = false;
            this.txtsl.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtsl.Location = new System.Drawing.Point(415, 345);
            this.txtsl.Name = "txtsl";
            this.txtsl.ReadOnly = true;
            this.txtsl.Size = new System.Drawing.Size(350, 32);
            this.txtsl.TabIndex = 10;
            this.txtsl.Text = "0";
            // 
            // txttens
            // 
            this.txttens.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttens.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txttens.Location = new System.Drawing.Point(35, 120);
            this.txttens.Name = "txttens";
            this.txttens.Size = new System.Drawing.Size(350, 32);
            this.txttens.TabIndex = 2;
            // 
            // btnthem
            // 
            this.btnthem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnthem.FlatAppearance.BorderSize = 0;
            this.btnthem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnthem.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthem.ForeColor = System.Drawing.Color.White;
            this.btnthem.Location = new System.Drawing.Point(200, 500);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(180, 45);
            this.btnthem.TabIndex = 11;
            this.btnthem.Text = "LƯU";
            this.btnthem.UseVisualStyleBackColor = false;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
            // 
            // btnhuy
            // 
            this.btnhuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnhuy.FlatAppearance.BorderSize = 0;
            this.btnhuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnhuy.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhuy.ForeColor = System.Drawing.Color.White;
            this.btnhuy.Location = new System.Drawing.Point(420, 500);
            this.btnhuy.Name = "btnhuy";
            this.btnhuy.Size = new System.Drawing.Size(180, 45);
            this.btnhuy.TabIndex = 12;
            this.btnhuy.Text = "HỦY BỎ";
            this.btnhuy.UseVisualStyleBackColor = false;
            // 
            // FrmThemDS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(800, 570);
            this.Controls.Add(this.btnhuy);
            this.Controls.Add(this.btnthem);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemDS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm Đầu Sách Mới";
            this.Load += new System.EventHandler(this.FrmThemDS_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlContent;

        // Column 1 Controls
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtmas;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txttens;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbbcn;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbbtg;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbbnxb;

        // Column 2 Controls
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtst;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox cbbnn;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtisbn;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.MaskedTextBox txtkt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtsl;

        // Buttons
        private System.Windows.Forms.Button btnthem;
        private System.Windows.Forms.Button btnhuy;
    }
}