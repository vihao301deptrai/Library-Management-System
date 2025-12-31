namespace QuanLyThuVien_CT
{
    partial class FrmBCTK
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
            this.pnlLeftSidebar = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbLoaiBaoCao = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.panelQuickSelect = new System.Windows.Forms.Panel();
            this.btnNamNay = new System.Windows.Forms.Button();
            this.btnQuyNay = new System.Windows.Forms.Button();
            this.btnThangNay = new System.Windows.Forms.Button();
            this.btnXemBaoCao = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnlLeftSidebar.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.panelQuickSelect.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeftSidebar
            // 
            this.pnlLeftSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.pnlLeftSidebar.Controls.Add(this.lblHeader);
            this.pnlLeftSidebar.Controls.Add(this.grpFilter);
            this.pnlLeftSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlLeftSidebar.Location = new System.Drawing.Point(862, 0);
            this.pnlLeftSidebar.Name = "pnlLeftSidebar";
            this.pnlLeftSidebar.Size = new System.Drawing.Size(320, 700);
            this.pnlLeftSidebar.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(0, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(320, 100);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "BÁO CÁO\r\nTHỐNG KÊ";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.label1);
            this.grpFilter.Controls.Add(this.cbbLoaiBaoCao);
            this.grpFilter.Controls.Add(this.label2);
            this.grpFilter.Controls.Add(this.dtpTuNgay);
            this.grpFilter.Controls.Add(this.label3);
            this.grpFilter.Controls.Add(this.dtpDenNgay);
            this.grpFilter.Controls.Add(this.panelQuickSelect);
            this.grpFilter.Controls.Add(this.btnXemBaoCao);
            this.grpFilter.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.grpFilter.Location = new System.Drawing.Point(15, 120);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(290, 500);
            this.grpFilter.TabIndex = 1;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Bộ lọc dữ liệu";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.Location = new System.Drawing.Point(15, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Chọn Báo Cáo:";
            // 
            // cbbLoaiBaoCao
            // 
            this.cbbLoaiBaoCao.BackColor = System.Drawing.Color.White;
            this.cbbLoaiBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLoaiBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbLoaiBaoCao.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cbbLoaiBaoCao.ForeColor = System.Drawing.Color.Black;
            this.cbbLoaiBaoCao.FormattingEnabled = true;
            this.cbbLoaiBaoCao.Location = new System.Drawing.Point(15, 80);
            this.cbbLoaiBaoCao.Name = "cbbLoaiBaoCao";
            this.cbbLoaiBaoCao.Size = new System.Drawing.Size(260, 33);
            this.cbbLoaiBaoCao.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.Location = new System.Drawing.Point(15, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(15, 160);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(260, 32);
            this.dtpTuNgay.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.Location = new System.Drawing.Point(15, 210);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(15, 240);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(260, 32);
            this.dtpDenNgay.TabIndex = 5;
            // 
            // panelQuickSelect
            // 
            this.panelQuickSelect.Controls.Add(this.btnNamNay);
            this.panelQuickSelect.Controls.Add(this.btnQuyNay);
            this.panelQuickSelect.Controls.Add(this.btnThangNay);
            this.panelQuickSelect.Location = new System.Drawing.Point(15, 300);
            this.panelQuickSelect.Name = "panelQuickSelect";
            this.panelQuickSelect.Size = new System.Drawing.Size(260, 50);
            this.panelQuickSelect.TabIndex = 6;
            // 
            // btnNamNay
            // 
            this.btnNamNay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(188)))), ((int)(((byte)(156)))));
            this.btnNamNay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNamNay.FlatAppearance.BorderSize = 0;
            this.btnNamNay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNamNay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNamNay.Location = new System.Drawing.Point(180, 5);
            this.btnNamNay.Name = "btnNamNay";
            this.btnNamNay.Size = new System.Drawing.Size(80, 40);
            this.btnNamNay.TabIndex = 2;
            this.btnNamNay.Text = "Năm";
            this.btnNamNay.UseVisualStyleBackColor = false;
            // 
            // btnQuyNay
            // 
            this.btnQuyNay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(188)))), ((int)(((byte)(156)))));
            this.btnQuyNay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuyNay.FlatAppearance.BorderSize = 0;
            this.btnQuyNay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuyNay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuyNay.Location = new System.Drawing.Point(90, 5);
            this.btnQuyNay.Name = "btnQuyNay";
            this.btnQuyNay.Size = new System.Drawing.Size(80, 40);
            this.btnQuyNay.TabIndex = 1;
            this.btnQuyNay.Text = "Quý";
            this.btnQuyNay.UseVisualStyleBackColor = false;
            this.btnQuyNay.Click += new System.EventHandler(this.btnQuy1_Click);
            // 
            // btnThangNay
            // 
            this.btnThangNay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(188)))), ((int)(((byte)(156)))));
            this.btnThangNay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThangNay.FlatAppearance.BorderSize = 0;
            this.btnThangNay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThangNay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThangNay.Location = new System.Drawing.Point(0, 5);
            this.btnThangNay.Name = "btnThangNay";
            this.btnThangNay.Size = new System.Drawing.Size(80, 40);
            this.btnThangNay.TabIndex = 0;
            this.btnThangNay.Text = "Tháng";
            this.btnThangNay.UseVisualStyleBackColor = false;
            this.btnThangNay.Click += new System.EventHandler(this.btnThangNay_Click);
            // 
            // btnXemBaoCao
            // 
            this.btnXemBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnXemBaoCao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemBaoCao.FlatAppearance.BorderSize = 0;
            this.btnXemBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemBaoCao.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnXemBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnXemBaoCao.Location = new System.Drawing.Point(15, 380);
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.Size = new System.Drawing.Size(260, 50);
            this.btnXemBaoCao.TabIndex = 7;
            this.btnXemBaoCao.Text = "XEM BÁO CÁO";
            this.btnXemBaoCao.UseVisualStyleBackColor = false;
            this.btnXemBaoCao.Click += new System.EventHandler(this.btnXemBaoCao_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlMain.Controls.Add(this.reportViewer1);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(20);
            this.pnlMain.Size = new System.Drawing.Size(862, 700);
            this.pnlMain.TabIndex = 1;
            // 
            // reportViewer1
            // 
            this.reportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.Location = new System.Drawing.Point(20, 20);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(822, 660);
            this.reportViewer1.TabIndex = 0;
            // 
            // FrmBCTK
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 700);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlLeftSidebar);
            this.Name = "FrmBCTK";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Báo cáo & Thống kê";
            this.Load += new System.EventHandler(this.FrmBaoCaoThongKe_Load);
            this.pnlLeftSidebar.ResumeLayout(false);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.panelQuickSelect.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeftSidebar;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.Button btnXemBaoCao;
        private System.Windows.Forms.Panel panelQuickSelect;
        private System.Windows.Forms.Button btnNamNay;
        private System.Windows.Forms.Button btnQuyNay;
        private System.Windows.Forms.Button btnThangNay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbbLoaiBaoCao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Panel pnlMain;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
    }
}