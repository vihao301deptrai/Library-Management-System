namespace QuanLyThuVien_CT
{
    partial class FrmPhieuMuon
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
            this.label1 = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.tabControlXuLy = new System.Windows.Forms.TabControl();
            this.tabPhieu = new System.Windows.Forms.TabPage();
            this.grpPhieu = new System.Windows.Forms.GroupBox();
            this.btnktradk = new System.Windows.Forms.Button();
            this.txtmapm = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtmatt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbdocgia = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpnmuon = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtslm = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnthemphieu = new System.Windows.Forms.Button();
            this.btnxoa = new System.Windows.Forms.Button();
            this.btnreload = new System.Windows.Forms.Button();
            this.tabChiTiet = new System.Windows.Forms.TabPage();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.cbbtensach1 = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cbbbss1 = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtphantra = new System.Windows.Forms.DateTimePicker();
            this.btnthemsach = new System.Windows.Forms.Button();
            this.btnhoanthanhthem = new System.Windows.Forms.Button();
            this.btnxoact = new System.Windows.Forms.Button();
            this.tabTraGiaHan = new System.Windows.Forms.TabPage();
            this.grpTraGiaHan = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.nbsngh = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.btngiahan = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.dtpntra = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.cbbtinhtrangmuon = new System.Windows.Forms.ComboBox();
            this.btntra = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.pnlGridPM = new System.Windows.Forms.Panel();
            this.dgvpm = new System.Windows.Forms.DataGridView();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.cbblocpm = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.pnlGridCT = new System.Windows.Forms.Panel();
            this.dgvctmt = new System.Windows.Forms.DataGridView();
            this.label16 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.tabControlXuLy.SuspendLayout();
            this.tabPhieu.SuspendLayout();
            this.grpPhieu.SuspendLayout();
            this.tabChiTiet.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
            this.tabTraGiaHan.SuspendLayout();
            this.grpTraGiaHan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nbsngh)).BeginInit();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.pnlGridPM.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpm)).BeginInit();
            this.pnlFilter.SuspendLayout();
            this.pnlGridCT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvctmt)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1400, 60);
            this.pnlHeader.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(20, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(353, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "QUẢN LÝ PHIẾU MƯỢN";
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlRight.Controls.Add(this.tabControlXuLy);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(950, 60);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(5);
            this.pnlRight.Size = new System.Drawing.Size(450, 740);
            this.pnlRight.TabIndex = 1;
            // 
            // tabControlXuLy
            // 
            this.tabControlXuLy.Controls.Add(this.tabPhieu);
            this.tabControlXuLy.Controls.Add(this.tabChiTiet);
            this.tabControlXuLy.Controls.Add(this.tabTraGiaHan);
            this.tabControlXuLy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlXuLy.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControlXuLy.Location = new System.Drawing.Point(5, 5);
            this.tabControlXuLy.Name = "tabControlXuLy";
            this.tabControlXuLy.SelectedIndex = 0;
            this.tabControlXuLy.Size = new System.Drawing.Size(440, 730);
            this.tabControlXuLy.TabIndex = 0;
            // 
            // tabPhieu
            // 
            this.tabPhieu.Controls.Add(this.grpPhieu);
            this.tabPhieu.Location = new System.Drawing.Point(4, 32);
            this.tabPhieu.Name = "tabPhieu";
            this.tabPhieu.Padding = new System.Windows.Forms.Padding(3);
            this.tabPhieu.Size = new System.Drawing.Size(432, 694);
            this.tabPhieu.TabIndex = 0;
            this.tabPhieu.Text = "1. Lập Phiếu";
            this.tabPhieu.UseVisualStyleBackColor = true;
            // 
            // grpPhieu
            // 
            this.grpPhieu.Controls.Add(this.btnktradk);
            this.grpPhieu.Controls.Add(this.txtmapm);
            this.grpPhieu.Controls.Add(this.label5);
            this.grpPhieu.Controls.Add(this.txtmatt);
            this.grpPhieu.Controls.Add(this.label2);
            this.grpPhieu.Controls.Add(this.cbbdocgia);
            this.grpPhieu.Controls.Add(this.label6);
            this.grpPhieu.Controls.Add(this.dtpnmuon);
            this.grpPhieu.Controls.Add(this.label4);
            this.grpPhieu.Controls.Add(this.txtslm);
            this.grpPhieu.Controls.Add(this.label11);
            this.grpPhieu.Controls.Add(this.btnclear);
            this.grpPhieu.Controls.Add(this.btnthemphieu);
            this.grpPhieu.Controls.Add(this.btnxoa);
            this.grpPhieu.Controls.Add(this.btnreload);
            this.grpPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPhieu.Location = new System.Drawing.Point(3, 3);
            this.grpPhieu.Name = "grpPhieu";
            this.grpPhieu.Size = new System.Drawing.Size(426, 688);
            this.grpPhieu.TabIndex = 0;
            this.grpPhieu.TabStop = false;
            this.grpPhieu.Text = "Thông tin phiếu mượn";
            // 
            // btnktradk
            // 
            this.btnktradk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnktradk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnktradk.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnktradk.ForeColor = System.Drawing.Color.White;
            this.btnktradk.Location = new System.Drawing.Point(19, 330);
            this.btnktradk.Name = "btnktradk";
            this.btnktradk.Size = new System.Drawing.Size(380, 40);
            this.btnktradk.TabIndex = 61;
            this.btnktradk.Text = "Cập nhật phiếu";
            this.btnktradk.UseVisualStyleBackColor = false;
            this.btnktradk.Click += new System.EventHandler(this.btnktradk_Click);
            // 
            // txtmapm
            // 
            this.txtmapm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmapm.Enabled = false;
            this.txtmapm.Location = new System.Drawing.Point(149, 38);
            this.txtmapm.Name = "txtmapm";
            this.txtmapm.Size = new System.Drawing.Size(270, 30);
            this.txtmapm.TabIndex = 37;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 45);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 23);
            this.label5.TabIndex = 26;
            this.label5.Text = "Phiếu mượn:";
            // 
            // txtmatt
            // 
            this.txtmatt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmatt.Enabled = false;
            this.txtmatt.Location = new System.Drawing.Point(149, 73);
            this.txtmatt.Name = "txtmatt";
            this.txtmatt.Size = new System.Drawing.Size(270, 30);
            this.txtmatt.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 20;
            this.label2.Text = "Mã thủ thư:";
            // 
            // cbbdocgia
            // 
            this.cbbdocgia.FormattingEnabled = true;
            this.cbbdocgia.Location = new System.Drawing.Point(149, 108);
            this.cbbdocgia.Name = "cbbdocgia";
            this.cbbdocgia.Size = new System.Drawing.Size(270, 31);
            this.cbbdocgia.TabIndex = 36;
            this.cbbdocgia.SelectedIndexChanged += new System.EventHandler(this.cbbdocgia_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 115);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 23);
            this.label6.TabIndex = 27;
            this.label6.Text = "Mã độc giả:";
            // 
            // dtpnmuon
            // 
            this.dtpnmuon.CustomFormat = "dd/MM/yyyy";
            this.dtpnmuon.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpnmuon.Location = new System.Drawing.Point(149, 178);
            this.dtpnmuon.Name = "dtpnmuon";
            this.dtpnmuon.Size = new System.Drawing.Size(270, 30);
            this.dtpnmuon.TabIndex = 38;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 185);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 23);
            this.label4.TabIndex = 24;
            this.label4.Text = "Ngày mượn:";
            // 
            // txtslm
            // 
            this.txtslm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtslm.Enabled = false;
            this.txtslm.Location = new System.Drawing.Point(149, 216);
            this.txtslm.Name = "txtslm";
            this.txtslm.ReadOnly = true;
            this.txtslm.Size = new System.Drawing.Size(100, 30);
            this.txtslm.TabIndex = 58;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(15, 220);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(128, 23);
            this.label11.TabIndex = 40;
            this.label11.Text = "Số lượng mượn";
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnclear.FlatAppearance.BorderSize = 0;
            this.btnclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclear.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnclear.ForeColor = System.Drawing.Color.White;
            this.btnclear.Location = new System.Drawing.Point(20, 284);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(380, 40);
            this.btnclear.TabIndex = 28;
            this.btnclear.Text = "Tạo phiếu mới";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnlap_Click);
            // 
            // btnthemphieu
            // 
            this.btnthemphieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnthemphieu.Enabled = false;
            this.btnthemphieu.FlatAppearance.BorderSize = 0;
            this.btnthemphieu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnthemphieu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnthemphieu.ForeColor = System.Drawing.Color.White;
            this.btnthemphieu.Location = new System.Drawing.Point(20, 284);
            this.btnthemphieu.Name = "btnthemphieu";
            this.btnthemphieu.Size = new System.Drawing.Size(380, 40);
            this.btnthemphieu.TabIndex = 57;
            this.btnthemphieu.Text = "Lưu Phiếu";
            this.btnthemphieu.UseVisualStyleBackColor = false;
            this.btnthemphieu.Visible = false;
            this.btnthemphieu.Click += new System.EventHandler(this.btnthemphieu_Click_1);
            // 
            // btnxoa
            // 
            this.btnxoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnxoa.FlatAppearance.BorderSize = 0;
            this.btnxoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnxoa.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnxoa.ForeColor = System.Drawing.Color.White;
            this.btnxoa.Location = new System.Drawing.Point(19, 376);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(380, 40);
            this.btnxoa.TabIndex = 33;
            this.btnxoa.Text = "Xóa phiếu này";
            this.btnxoa.UseVisualStyleBackColor = false;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // btnreload
            // 
            this.btnreload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnreload.Enabled = false;
            this.btnreload.FlatAppearance.BorderSize = 0;
            this.btnreload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnreload.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnreload.ForeColor = System.Drawing.Color.White;
            this.btnreload.Location = new System.Drawing.Point(19, 330);
            this.btnreload.Name = "btnreload";
            this.btnreload.Size = new System.Drawing.Size(380, 40);
            this.btnreload.TabIndex = 55;
            this.btnreload.Text = "Hoàn tác";
            this.btnreload.UseVisualStyleBackColor = false;
            this.btnreload.Visible = false;
            this.btnreload.Click += new System.EventHandler(this.cbbreload_Click);
            // 
            // tabChiTiet
            // 
            this.tabChiTiet.Controls.Add(this.grpChiTiet);
            this.tabChiTiet.Location = new System.Drawing.Point(4, 32);
            this.tabChiTiet.Name = "tabChiTiet";
            this.tabChiTiet.Padding = new System.Windows.Forms.Padding(3);
            this.tabChiTiet.Size = new System.Drawing.Size(432, 694);
            this.tabChiTiet.TabIndex = 1;
            this.tabChiTiet.Text = "2. Thêm Sách";
            this.tabChiTiet.UseVisualStyleBackColor = true;
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.cbbtensach1);
            this.grpChiTiet.Controls.Add(this.label12);
            this.grpChiTiet.Controls.Add(this.cbbbss1);
            this.grpChiTiet.Controls.Add(this.label8);
            this.grpChiTiet.Controls.Add(this.label3);
            this.grpChiTiet.Controls.Add(this.dtphantra);
            this.grpChiTiet.Controls.Add(this.btnthemsach);
            this.grpChiTiet.Controls.Add(this.btnhoanthanhthem);
            this.grpChiTiet.Controls.Add(this.btnxoact);
            this.grpChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpChiTiet.Location = new System.Drawing.Point(3, 3);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(426, 688);
            this.grpChiTiet.TabIndex = 0;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chọn sách mượn";
            // 
            // cbbtensach1
            // 
            this.cbbtensach1.FormattingEnabled = true;
            this.cbbtensach1.Location = new System.Drawing.Point(120, 40);
            this.cbbtensach1.Name = "cbbtensach1";
            this.cbbtensach1.Size = new System.Drawing.Size(280, 31);
            this.cbbtensach1.TabIndex = 42;
            this.cbbtensach1.SelectedIndexChanged += new System.EventHandler(this.cbbtensach1_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(15, 45);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(75, 23);
            this.label12.TabIndex = 41;
            this.label12.Text = "Tên sách";
            // 
            // cbbbss1
            // 
            this.cbbbss1.FormattingEnabled = true;
            this.cbbbss1.Location = new System.Drawing.Point(120, 80);
            this.cbbbss1.Name = "cbbbss1";
            this.cbbbss1.Size = new System.Drawing.Size(280, 31);
            this.cbbbss1.TabIndex = 43;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(15, 85);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(103, 23);
            this.label8.TabIndex = 35;
            this.label8.Text = "Mã bản sao:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 23);
            this.label3.TabIndex = 30;
            this.label3.Text = "Hạn trả sách:";
            // 
            // dtphantra
            // 
            this.dtphantra.CustomFormat = "dd/MM/yyyy";
            this.dtphantra.Enabled = false;
            this.dtphantra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtphantra.Location = new System.Drawing.Point(120, 120);
            this.dtphantra.Name = "dtphantra";
            this.dtphantra.Size = new System.Drawing.Size(280, 30);
            this.dtphantra.TabIndex = 39;
            // 
            // btnthemsach
            // 
            this.btnthemsach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnthemsach.FlatAppearance.BorderSize = 0;
            this.btnthemsach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnthemsach.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnthemsach.ForeColor = System.Drawing.Color.White;
            this.btnthemsach.Location = new System.Drawing.Point(30, 219);
            this.btnthemsach.Name = "btnthemsach";
            this.btnthemsach.Size = new System.Drawing.Size(380, 40);
            this.btnthemsach.TabIndex = 36;
            this.btnthemsach.Text = "Thêm sách vào phiếu";
            this.btnthemsach.UseVisualStyleBackColor = false;
            this.btnthemsach.Visible = false;
            this.btnthemsach.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnhoanthanhthem
            // 
            this.btnhoanthanhthem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnhoanthanhthem.FlatAppearance.BorderSize = 0;
            this.btnhoanthanhthem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnhoanthanhthem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnhoanthanhthem.ForeColor = System.Drawing.Color.White;
            this.btnhoanthanhthem.Location = new System.Drawing.Point(30, 265);
            this.btnhoanthanhthem.Name = "btnhoanthanhthem";
            this.btnhoanthanhthem.Size = new System.Drawing.Size(380, 40);
            this.btnhoanthanhthem.TabIndex = 60;
            this.btnhoanthanhthem.Text = "Hoàn thành";
            this.btnhoanthanhthem.UseVisualStyleBackColor = false;
            this.btnhoanthanhthem.Visible = false;
            this.btnhoanthanhthem.Click += new System.EventHandler(this.btnhoanthanhthem_Click);
            // 
            // btnxoact
            // 
            this.btnxoact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnxoact.FlatAppearance.BorderSize = 0;
            this.btnxoact.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnxoact.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnxoact.ForeColor = System.Drawing.Color.White;
            this.btnxoact.Location = new System.Drawing.Point(29, 173);
            this.btnxoact.Name = "btnxoact";
            this.btnxoact.Size = new System.Drawing.Size(380, 40);
            this.btnxoact.TabIndex = 40;
            this.btnxoact.Text = "Xóa sách khỏi phiếu";
            this.btnxoact.UseVisualStyleBackColor = false;
            this.btnxoact.Click += new System.EventHandler(this.btnxoact_Click);
            // 
            // tabTraGiaHan
            // 
            this.tabTraGiaHan.Controls.Add(this.grpTraGiaHan);
            this.tabTraGiaHan.Location = new System.Drawing.Point(4, 32);
            this.tabTraGiaHan.Name = "tabTraGiaHan";
            this.tabTraGiaHan.Padding = new System.Windows.Forms.Padding(3);
            this.tabTraGiaHan.Size = new System.Drawing.Size(432, 694);
            this.tabTraGiaHan.TabIndex = 2;
            this.tabTraGiaHan.Text = "3. Trả & Gia Hạn";
            this.tabTraGiaHan.UseVisualStyleBackColor = true;
            // 
            // grpTraGiaHan
            // 
            this.grpTraGiaHan.Controls.Add(this.label7);
            this.grpTraGiaHan.Controls.Add(this.nbsngh);
            this.grpTraGiaHan.Controls.Add(this.label10);
            this.grpTraGiaHan.Controls.Add(this.btngiahan);
            this.grpTraGiaHan.Controls.Add(this.label13);
            this.grpTraGiaHan.Controls.Add(this.dtpntra);
            this.grpTraGiaHan.Controls.Add(this.label17);
            this.grpTraGiaHan.Controls.Add(this.cbbtinhtrangmuon);
            this.grpTraGiaHan.Controls.Add(this.btntra);
            this.grpTraGiaHan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTraGiaHan.Location = new System.Drawing.Point(3, 3);
            this.grpTraGiaHan.Name = "grpTraGiaHan";
            this.grpTraGiaHan.Size = new System.Drawing.Size(426, 688);
            this.grpTraGiaHan.TabIndex = 0;
            this.grpTraGiaHan.TabStop = false;
            this.grpTraGiaHan.Text = "Xử lý trả/gia hạn";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 40);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(137, 23);
            this.label7.TabIndex = 54;
            this.label7.Text = "Số ngày gia hạn:";
            // 
            // nbsngh
            // 
            this.nbsngh.Location = new System.Drawing.Point(158, 35);
            this.nbsngh.Maximum = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.nbsngh.Name = "nbsngh";
            this.nbsngh.Size = new System.Drawing.Size(242, 30);
            this.nbsngh.TabIndex = 53;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.DimGray;
            this.label10.Location = new System.Drawing.Point(154, 67);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(164, 20);
            this.label10.TabIndex = 55;
            this.label10.Text = "Chỉ gia hạn tối đa 1 lần ";
            // 
            // btngiahan
            // 
            this.btngiahan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btngiahan.FlatAppearance.BorderSize = 0;
            this.btngiahan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btngiahan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btngiahan.ForeColor = System.Drawing.Color.White;
            this.btngiahan.Location = new System.Drawing.Point(20, 103);
            this.btngiahan.Name = "btngiahan";
            this.btngiahan.Size = new System.Drawing.Size(380, 40);
            this.btngiahan.TabIndex = 35;
            this.btngiahan.Text = "Gia hạn";
            this.btngiahan.UseVisualStyleBackColor = false;
            this.btngiahan.Click += new System.EventHandler(this.button1_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(15, 170);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(80, 23);
            this.label13.TabIndex = 56;
            this.label13.Text = "Ngày trả:";
            // 
            // dtpntra
            // 
            this.dtpntra.CustomFormat = "dd/MM/yyyy";
            this.dtpntra.Enabled = false;
            this.dtpntra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpntra.Location = new System.Drawing.Point(130, 165);
            this.dtpntra.Name = "dtpntra";
            this.dtpntra.Size = new System.Drawing.Size(270, 30);
            this.dtpntra.TabIndex = 57;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(15, 210);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(93, 23);
            this.label17.TabIndex = 59;
            this.label17.Text = "Tình trạng:";
            // 
            // cbbtinhtrangmuon
            // 
            this.cbbtinhtrangmuon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbtinhtrangmuon.FormattingEnabled = true;
            this.cbbtinhtrangmuon.Items.AddRange(new object[] {
            "Đã trả",
            "Đang mượn",
            "Quá hạn chưa trả",
            "Trả trễ hạn"});
            this.cbbtinhtrangmuon.Location = new System.Drawing.Point(130, 205);
            this.cbbtinhtrangmuon.Name = "cbbtinhtrangmuon";
            this.cbbtinhtrangmuon.Size = new System.Drawing.Size(270, 31);
            this.cbbtinhtrangmuon.TabIndex = 58;
            // 
            // btntra
            // 
            this.btntra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btntra.FlatAppearance.BorderSize = 0;
            this.btntra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btntra.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btntra.ForeColor = System.Drawing.Color.White;
            this.btntra.Location = new System.Drawing.Point(20, 250);
            this.btntra.Name = "btntra";
            this.btntra.Size = new System.Drawing.Size(380, 40);
            this.btntra.TabIndex = 38;
            this.btntra.Text = "Trả sách";
            this.btntra.UseVisualStyleBackColor = false;
            this.btntra.Click += new System.EventHandler(this.btntra_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.splitContainer1);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 60);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(10);
            this.pnlMain.Size = new System.Drawing.Size(950, 740);
            this.pnlMain.TabIndex = 2;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(10, 10);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.pnlGridPM);
            this.splitContainer1.Panel1.Controls.Add(this.pnlFilter);
            this.splitContainer1.Panel1.Controls.Add(this.label15);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.pnlGridCT);
            this.splitContainer1.Panel2.Controls.Add(this.label16);
            this.splitContainer1.Size = new System.Drawing.Size(930, 720);
            this.splitContainer1.SplitterDistance = 400;
            this.splitContainer1.TabIndex = 0;
            // 
            // pnlGridPM
            // 
            this.pnlGridPM.Controls.Add(this.dgvpm);
            this.pnlGridPM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridPM.Location = new System.Drawing.Point(0, 68);
            this.pnlGridPM.Name = "pnlGridPM";
            this.pnlGridPM.Size = new System.Drawing.Size(930, 332);
            this.pnlGridPM.TabIndex = 63;
            // 
            // dgvpm
            // 
            this.dgvpm.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvpm.BackgroundColor = System.Drawing.Color.White;
            this.dgvpm.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvpm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvpm.Location = new System.Drawing.Point(0, 0);
            this.dgvpm.Name = "dgvpm";
            this.dgvpm.RowHeadersWidth = 51;
            this.dgvpm.RowTemplate.Height = 24;
            this.dgvpm.Size = new System.Drawing.Size(930, 332);
            this.dgvpm.TabIndex = 13;
            this.dgvpm.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvpm_CellClick);
            // 
            // pnlFilter
            // 
            this.pnlFilter.Controls.Add(this.label14);
            this.pnlFilter.Controls.Add(this.cbblocpm);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 33);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(930, 35);
            this.pnlFilter.TabIndex = 62;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label14.Location = new System.Drawing.Point(5, 8);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(92, 23);
            this.label14.TabIndex = 60;
            this.label14.Text = "Lọc phiếu:";
            // 
            // cbblocpm
            // 
            this.cbblocpm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbblocpm.FormattingEnabled = true;
            this.cbblocpm.Items.AddRange(new object[] {
            "Đã trả đầy đủ",
            "Đang mượn",
            "Trễ hạn",
            "Tất cả"});
            this.cbblocpm.Location = new System.Drawing.Point(100, 5);
            this.cbblocpm.Name = "cbblocpm";
            this.cbblocpm.Size = new System.Drawing.Size(200, 24);
            this.cbblocpm.TabIndex = 59;
            this.cbblocpm.SelectedIndexChanged += new System.EventHandler(this.cbblocpm_SelectedIndexChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Dock = System.Windows.Forms.DockStyle.Top;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.label15.Location = new System.Drawing.Point(0, 0);
            this.label15.Name = "label15";
            this.label15.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.label15.Size = new System.Drawing.Size(232, 33);
            this.label15.TabIndex = 61;
            this.label15.Text = "Danh sách Phiếu Mượn";
            // 
            // pnlGridCT
            // 
            this.pnlGridCT.Controls.Add(this.dgvctmt);
            this.pnlGridCT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridCT.Location = new System.Drawing.Point(0, 38);
            this.pnlGridCT.Name = "pnlGridCT";
            this.pnlGridCT.Size = new System.Drawing.Size(930, 278);
            this.pnlGridCT.TabIndex = 63;
            // 
            // dgvctmt
            // 
            this.dgvctmt.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvctmt.BackgroundColor = System.Drawing.Color.White;
            this.dgvctmt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvctmt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvctmt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvctmt.Location = new System.Drawing.Point(0, 0);
            this.dgvctmt.Name = "dgvctmt";
            this.dgvctmt.RowHeadersWidth = 51;
            this.dgvctmt.RowTemplate.Height = 24;
            this.dgvctmt.Size = new System.Drawing.Size(930, 278);
            this.dgvctmt.TabIndex = 37;
            this.dgvctmt.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvctmt_CellClick);
            this.dgvctmt.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvctmt_CellContentClick);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Dock = System.Windows.Forms.DockStyle.Top;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.label16.Location = new System.Drawing.Point(0, 0);
            this.label16.Name = "label16";
            this.label16.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.label16.Size = new System.Drawing.Size(160, 38);
            this.label16.TabIndex = 62;
            this.label16.Text = "Chi tiết bản sao";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(14, 166);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(0, 13);
            this.label9.TabIndex = 38;
            // 
            // FrmPhieuMuon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FrmPhieuMuon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Phiếu Mượn";
            this.Load += new System.EventHandler(this.FrmPhieuMuon_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.tabControlXuLy.ResumeLayout(false);
            this.tabPhieu.ResumeLayout(false);
            this.grpPhieu.ResumeLayout(false);
            this.grpPhieu.PerformLayout();
            this.tabChiTiet.ResumeLayout(false);
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            this.tabTraGiaHan.ResumeLayout(false);
            this.grpTraGiaHan.ResumeLayout(false);
            this.grpTraGiaHan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nbsngh)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.pnlGridPM.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvpm)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlGridCT.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvctmt)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.TabControl tabControlXuLy;
        private System.Windows.Forms.TabPage tabPhieu;
        private System.Windows.Forms.GroupBox grpPhieu;
        private System.Windows.Forms.TabPage tabChiTiet;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.TabPage tabTraGiaHan;
        private System.Windows.Forms.GroupBox grpTraGiaHan;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel pnlGridPM;
        private System.Windows.Forms.DataGridView dgvpm;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel pnlGridCT;
        private System.Windows.Forms.DataGridView dgvctmt;
        private System.Windows.Forms.Label label16;

        // Controls trong Tab 1
        private System.Windows.Forms.Button btnktradk;
        private System.Windows.Forms.TextBox txtmapm;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtmatt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbdocgia;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpnmuon;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtslm;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnthemphieu;
        private System.Windows.Forms.Button btnxoa;
        private System.Windows.Forms.Button btnreload;

        // Controls trong Tab 2
        private System.Windows.Forms.ComboBox cbbtensach1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cbbbss1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtphantra;
        private System.Windows.Forms.Button btnthemsach;
        private System.Windows.Forms.Button btnhoanthanhthem;
        private System.Windows.Forms.Button btnxoact;
        private System.Windows.Forms.Label label9; // unused

        // Controls trong Tab 3
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nbsngh;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btngiahan;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DateTimePicker dtpntra;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.ComboBox cbbtinhtrangmuon;
        private System.Windows.Forms.Button btntra;

        // Filter
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cbblocpm;
    }
}