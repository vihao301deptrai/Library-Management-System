namespace QuanLyThuVien_CT
{
    partial class FrmPhieuPhat
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtmatt = new System.Windows.Forms.TextBox();
            this.lblSection1 = new System.Windows.Forms.Label();
            this.lblMaPP = new System.Windows.Forms.Label();
            this.txtMaPP = new System.Windows.Forms.TextBox();
            this.lblMaPM = new System.Windows.Forms.Label();
            this.txtMaPM = new System.Windows.Forms.TextBox();
            this.btnTimPhieu = new System.Windows.Forms.Button();
            this.lblMaBS = new System.Windows.Forms.Label();
            this.txtMaBS = new System.Windows.Forms.TextBox();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblSection2 = new System.Windows.Forms.Label();
            this.lblMaDG = new System.Windows.Forms.Label();
            this.txtMaDG = new System.Windows.Forms.TextBox();
            this.lblTenDG = new System.Windows.Forms.Label();
            this.txtTenDG = new System.Windows.Forms.TextBox();
            this.lblTenSach = new System.Windows.Forms.Label();
            this.txtTenSach = new System.Windows.Forms.TextBox();
            this.lblSection3 = new System.Windows.Forms.Label();
            this.lblThuThu = new System.Windows.Forms.Label();
            this.txtTenTT = new System.Windows.Forms.TextBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.cboLoiViPham = new System.Windows.Forms.ComboBox();
            this.lblTienPhat = new System.Windows.Forms.Label();
            this.txtSoTien = new System.Windows.Forms.TextBox();
            this.lblNgayTao = new System.Windows.Forms.Label();
            this.dtpNgayTao = new System.Windows.Forms.DateTimePicker();
            this.chkDaDongPhat = new System.Windows.Forms.CheckBox();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.dgvPhieuPhat = new System.Windows.Forms.DataGridView();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.cboTimTrangThai = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.chkLocNgay = new System.Windows.Forms.CheckBox();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.label13 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label12 = new System.Windows.Forms.Label();
            this.txtTuKhoa = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuPhat)).BeginInit();
            this.grpTimKiem.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1196, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 11);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(310, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ PHIẾU PHẠT";
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlRight.Controls.Add(this.grpThongTin);
            this.pnlRight.Controls.Add(this.pnlActions);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(816, 60);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(10);
            this.pnlRight.Size = new System.Drawing.Size(380, 693);
            this.pnlRight.TabIndex = 1;
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.label1);
            this.grpThongTin.Controls.Add(this.txtmatt);
            this.grpThongTin.Controls.Add(this.lblSection1);
            this.grpThongTin.Controls.Add(this.lblMaPP);
            this.grpThongTin.Controls.Add(this.txtMaPP);
            this.grpThongTin.Controls.Add(this.lblMaPM);
            this.grpThongTin.Controls.Add(this.txtMaPM);
            this.grpThongTin.Controls.Add(this.btnTimPhieu);
            this.grpThongTin.Controls.Add(this.lblMaBS);
            this.grpThongTin.Controls.Add(this.txtMaBS);
            this.grpThongTin.Controls.Add(this.lblBarcode);
            this.grpThongTin.Controls.Add(this.txtBarcode);
            this.grpThongTin.Controls.Add(this.lblSection2);
            this.grpThongTin.Controls.Add(this.lblMaDG);
            this.grpThongTin.Controls.Add(this.txtMaDG);
            this.grpThongTin.Controls.Add(this.lblTenDG);
            this.grpThongTin.Controls.Add(this.txtTenDG);
            this.grpThongTin.Controls.Add(this.lblTenSach);
            this.grpThongTin.Controls.Add(this.txtTenSach);
            this.grpThongTin.Controls.Add(this.lblSection3);
            this.grpThongTin.Controls.Add(this.lblThuThu);
            this.grpThongTin.Controls.Add(this.txtTenTT);
            this.grpThongTin.Controls.Add(this.lblLoi);
            this.grpThongTin.Controls.Add(this.cboLoiViPham);
            this.grpThongTin.Controls.Add(this.lblTienPhat);
            this.grpThongTin.Controls.Add(this.txtSoTien);
            this.grpThongTin.Controls.Add(this.lblNgayTao);
            this.grpThongTin.Controls.Add(this.dtpNgayTao);
            this.grpThongTin.Controls.Add(this.chkDaDongPhat);
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.grpThongTin.Location = new System.Drawing.Point(10, 10);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Padding = new System.Windows.Forms.Padding(10);
            this.grpThongTin.Size = new System.Drawing.Size(360, 536);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin xử lý";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.Location = new System.Drawing.Point(19, 280);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 20);
            this.label1.TabIndex = 15;
            this.label1.Text = "Mã thủ thư";
            // 
            // txtmatt
            // 
            this.txtmatt.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtmatt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmatt.Location = new System.Drawing.Point(18, 303);
            this.txtmatt.Name = "txtmatt";
            this.txtmatt.ReadOnly = true;
            this.txtmatt.Size = new System.Drawing.Size(97, 30);
            this.txtmatt.TabIndex = 14;
            // 
            // lblSection1
            // 
            this.lblSection1.AutoSize = true;
            this.lblSection1.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSection1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblSection1.Location = new System.Drawing.Point(15, 30);
            this.lblSection1.Name = "lblSection1";
            this.lblSection1.Size = new System.Drawing.Size(183, 20);
            this.lblSection1.TabIndex = 0;
            this.lblSection1.Text = "1. Thông tin Phiếu Mượn";
            // 
            // lblMaPP
            // 
            this.lblMaPP.AutoSize = true;
            this.lblMaPP.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMaPP.Location = new System.Drawing.Point(15, 55);
            this.lblMaPP.Name = "lblMaPP";
            this.lblMaPP.Size = new System.Drawing.Size(78, 20);
            this.lblMaPP.TabIndex = 1;
            this.lblMaPP.Text = "Mã Phiếu:";
            // 
            // txtMaPP
            // 
            this.txtMaPP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaPP.Location = new System.Drawing.Point(15, 75);
            this.txtMaPP.Name = "txtMaPP";
            this.txtMaPP.Size = new System.Drawing.Size(95, 30);
            this.txtMaPP.TabIndex = 0;
            // 
            // lblMaPM
            // 
            this.lblMaPM.AutoSize = true;
            this.lblMaPM.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaPM.Location = new System.Drawing.Point(120, 55);
            this.lblMaPM.Name = "lblMaPM";
            this.lblMaPM.Size = new System.Drawing.Size(76, 20);
            this.lblMaPM.TabIndex = 2;
            this.lblMaPM.Text = "Mã Mượn:";
            // 
            // txtMaPM
            // 
            this.txtMaPM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaPM.Location = new System.Drawing.Point(120, 75);
            this.txtMaPM.Name = "txtMaPM";
            this.txtMaPM.Size = new System.Drawing.Size(106, 30);
            this.txtMaPM.TabIndex = 1;
            // 
            // btnTimPhieu
            // 
            this.btnTimPhieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnTimPhieu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimPhieu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimPhieu.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimPhieu.ForeColor = System.Drawing.Color.White;
            this.btnTimPhieu.Location = new System.Drawing.Point(3, 485);
            this.btnTimPhieu.Name = "btnTimPhieu";
            this.btnTimPhieu.Size = new System.Drawing.Size(166, 45);
            this.btnTimPhieu.TabIndex = 2;
            this.btnTimPhieu.Text = "CHỌN PHIẾU";
            this.btnTimPhieu.UseVisualStyleBackColor = false;
            this.btnTimPhieu.Click += new System.EventHandler(this.btnTimPhieu_Click);
            // 
            // lblMaBS
            // 
            this.lblMaBS.AutoSize = true;
            this.lblMaBS.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaBS.Location = new System.Drawing.Point(238, 55);
            this.lblMaBS.Name = "lblMaBS";
            this.lblMaBS.Size = new System.Drawing.Size(54, 20);
            this.lblMaBS.TabIndex = 3;
            this.lblMaBS.Text = "Mã BS:";
            // 
            // txtMaBS
            // 
            this.txtMaBS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaBS.Location = new System.Drawing.Point(242, 75);
            this.txtMaBS.Name = "txtMaBS";
            this.txtMaBS.Size = new System.Drawing.Size(108, 30);
            this.txtMaBS.TabIndex = 3;
            // 
            // lblBarcode
            // 
            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBarcode.Location = new System.Drawing.Point(15, 110);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Size = new System.Drawing.Size(67, 20);
            this.lblBarcode.TabIndex = 4;
            this.lblBarcode.Text = "Barcode:";
            // 
            // txtBarcode
            // 
            this.txtBarcode.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBarcode.Location = new System.Drawing.Point(15, 130);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.ReadOnly = true;
            this.txtBarcode.Size = new System.Drawing.Size(100, 30);
            this.txtBarcode.TabIndex = 4;
            // 
            // lblSection2
            // 
            this.lblSection2.AutoSize = true;
            this.lblSection2.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.lblSection2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblSection2.Location = new System.Drawing.Point(15, 170);
            this.lblSection2.Name = "lblSection2";
            this.lblSection2.Size = new System.Drawing.Size(118, 20);
            this.lblSection2.TabIndex = 5;
            this.lblSection2.Text = "2.  Phạt Độc giả";
            // 
            // lblMaDG
            // 
            this.lblMaDG.AutoSize = true;
            this.lblMaDG.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaDG.Location = new System.Drawing.Point(15, 195);
            this.lblMaDG.Name = "lblMaDG";
            this.lblMaDG.Size = new System.Drawing.Size(58, 20);
            this.lblMaDG.TabIndex = 6;
            this.lblMaDG.Text = "Mã ĐG:";
            // 
            // txtMaDG
            // 
            this.txtMaDG.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtMaDG.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaDG.Location = new System.Drawing.Point(15, 215);
            this.txtMaDG.Name = "txtMaDG";
            this.txtMaDG.ReadOnly = true;
            this.txtMaDG.Size = new System.Drawing.Size(100, 30);
            this.txtMaDG.TabIndex = 5;
            // 
            // lblTenDG
            // 
            this.lblTenDG.AutoSize = true;
            this.lblTenDG.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTenDG.Location = new System.Drawing.Point(125, 195);
            this.lblTenDG.Name = "lblTenDG";
            this.lblTenDG.Size = new System.Drawing.Size(116, 20);
            this.lblTenDG.TabIndex = 7;
            this.lblTenDG.Text = "Họ Tên Độc Giả:";
            // 
            // txtTenDG
            // 
            this.txtTenDG.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTenDG.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenDG.Location = new System.Drawing.Point(125, 215);
            this.txtTenDG.Name = "txtTenDG";
            this.txtTenDG.ReadOnly = true;
            this.txtTenDG.Size = new System.Drawing.Size(225, 30);
            this.txtTenDG.TabIndex = 6;
            // 
            // lblTenSach
            // 
            this.lblTenSach.AutoSize = true;
            this.lblTenSach.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTenSach.Location = new System.Drawing.Point(125, 110);
            this.lblTenSach.Name = "lblTenSach";
            this.lblTenSach.Size = new System.Drawing.Size(101, 20);
            this.lblTenSach.TabIndex = 8;
            this.lblTenSach.Text = "Tên Đầu Sách:";
            // 
            // txtTenSach
            // 
            this.txtTenSach.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTenSach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenSach.Location = new System.Drawing.Point(125, 130);
            this.txtTenSach.Name = "txtTenSach";
            this.txtTenSach.ReadOnly = true;
            this.txtTenSach.Size = new System.Drawing.Size(225, 30);
            this.txtTenSach.TabIndex = 7;
            // 
            // lblSection3
            // 
            this.lblSection3.AutoSize = true;
            this.lblSection3.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.lblSection3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblSection3.Location = new System.Drawing.Point(15, 255);
            this.lblSection3.Name = "lblSection3";
            this.lblSection3.Size = new System.Drawing.Size(135, 20);
            this.lblSection3.TabIndex = 9;
            this.lblSection3.Text = "3. Nhân viên xử lý";
            // 
            // lblThuThu
            // 
            this.lblThuThu.AutoSize = true;
            this.lblThuThu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblThuThu.Location = new System.Drawing.Point(129, 280);
            this.lblThuThu.Name = "lblThuThu";
            this.lblThuThu.Size = new System.Drawing.Size(97, 20);
            this.lblThuThu.TabIndex = 10;
            this.lblThuThu.Text = "Thủ thư xử lý:";
            // 
            // txtTenTT
            // 
            this.txtTenTT.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTenTT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenTT.Location = new System.Drawing.Point(129, 303);
            this.txtTenTT.Name = "txtTenTT";
            this.txtTenTT.ReadOnly = true;
            this.txtTenTT.Size = new System.Drawing.Size(226, 30);
            this.txtTenTT.TabIndex = 8;
            // 
            // lblLoi
            // 
            this.lblLoi.AutoSize = true;
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLoi.Location = new System.Drawing.Point(16, 345);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(94, 20);
            this.lblLoi.TabIndex = 11;
            this.lblLoi.Text = "Lỗi vi phạm:";
            // 
            // cboLoiViPham
            // 
            this.cboLoiViPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoiViPham.FormattingEnabled = true;
            this.cboLoiViPham.Location = new System.Drawing.Point(16, 365);
            this.cboLoiViPham.Name = "cboLoiViPham";
            this.cboLoiViPham.Size = new System.Drawing.Size(335, 31);
            this.cboLoiViPham.TabIndex = 9;
            // 
            // lblTienPhat
            // 
            this.lblTienPhat.AutoSize = true;
            this.lblTienPhat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTienPhat.ForeColor = System.Drawing.Color.Crimson;
            this.lblTienPhat.Location = new System.Drawing.Point(16, 400);
            this.lblTienPhat.Name = "lblTienPhat";
            this.lblTienPhat.Size = new System.Drawing.Size(79, 20);
            this.lblTienPhat.TabIndex = 12;
            this.lblTienPhat.Text = "Tiền phạt:";
            // 
            // txtSoTien
            // 
            this.txtSoTien.BackColor = System.Drawing.Color.White;
            this.txtSoTien.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtSoTien.ForeColor = System.Drawing.Color.Crimson;
            this.txtSoTien.Location = new System.Drawing.Point(16, 420);
            this.txtSoTien.Name = "txtSoTien";
            this.txtSoTien.ReadOnly = true;
            this.txtSoTien.Size = new System.Drawing.Size(150, 34);
            this.txtSoTien.TabIndex = 10;
            this.txtSoTien.Text = "0";
            this.txtSoTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblNgayTao
            // 
            this.lblNgayTao.AutoSize = true;
            this.lblNgayTao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNgayTao.Location = new System.Drawing.Point(176, 400);
            this.lblNgayTao.Name = "lblNgayTao";
            this.lblNgayTao.Size = new System.Drawing.Size(72, 20);
            this.lblNgayTao.TabIndex = 13;
            this.lblNgayTao.Text = "Ngày lập:";
            // 
            // dtpNgayTao
            // 
            this.dtpNgayTao.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayTao.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayTao.Location = new System.Drawing.Point(176, 423);
            this.dtpNgayTao.Name = "dtpNgayTao";
            this.dtpNgayTao.Size = new System.Drawing.Size(175, 30);
            this.dtpNgayTao.TabIndex = 11;
            // 
            // chkDaDongPhat
            // 
            this.chkDaDongPhat.AutoSize = true;
            this.chkDaDongPhat.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.chkDaDongPhat.ForeColor = System.Drawing.Color.ForestGreen;
            this.chkDaDongPhat.Location = new System.Drawing.Point(18, 458);
            this.chkDaDongPhat.Name = "chkDaDongPhat";
            this.chkDaDongPhat.Size = new System.Drawing.Size(224, 27);
            this.chkDaDongPhat.TabIndex = 12;
            this.chkDaDongPhat.Text = "Đã thanh toán tiền phạt";
            this.chkDaDongPhat.UseVisualStyleBackColor = true;
            // 
            // pnlActions
            // 
            this.pnlActions.Controls.Add(this.btnXoa);
            this.pnlActions.Controls.Add(this.btnSua);
            this.pnlActions.Controls.Add(this.btnThem);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Location = new System.Drawing.Point(10, 546);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(360, 137);
            this.pnlActions.TabIndex = 1;
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(0, 90);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(360, 45);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "XÓA PHIẾU";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(0, 45);
            this.btnSua.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(360, 45);
            this.btnSua.TabIndex = 1;
            this.btnSua.Text = "SỬA THÔNG TIN";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(0, 0);
            this.btnThem.Margin = new System.Windows.Forms.Padding(3, 3, 3, 10);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(360, 45);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "THÊM MỚI";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click_1);
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.dgvPhieuPhat);
            this.pnlMain.Controls.Add(this.grpTimKiem);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 60);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(10);
            this.pnlMain.Size = new System.Drawing.Size(816, 693);
            this.pnlMain.TabIndex = 2;
            // 
            // dgvPhieuPhat
            // 
            this.dgvPhieuPhat.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhieuPhat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPhieuPhat.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPhieuPhat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvPhieuPhat.ColumnHeadersHeight = 45;
            this.dgvPhieuPhat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPhieuPhat.EnableHeadersVisualStyles = false;
            this.dgvPhieuPhat.GridColor = System.Drawing.Color.LightGray;
            this.dgvPhieuPhat.Location = new System.Drawing.Point(10, 140);
            this.dgvPhieuPhat.Name = "dgvPhieuPhat";
            this.dgvPhieuPhat.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvPhieuPhat.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvPhieuPhat.RowHeadersWidth = 51;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvPhieuPhat.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvPhieuPhat.RowTemplate.Height = 35;
            this.dgvPhieuPhat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieuPhat.Size = new System.Drawing.Size(796, 543);
            this.dgvPhieuPhat.TabIndex = 0;
            this.dgvPhieuPhat.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieuPhat_CellClick);
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.cboTimTrangThai);
            this.grpTimKiem.Controls.Add(this.label2);
            this.grpTimKiem.Controls.Add(this.btnLamMoi);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.chkLocNgay);
            this.grpTimKiem.Controls.Add(this.dtpDenNgay);
            this.grpTimKiem.Controls.Add(this.label13);
            this.grpTimKiem.Controls.Add(this.dtpTuNgay);
            this.grpTimKiem.Controls.Add(this.label12);
            this.grpTimKiem.Controls.Add(this.txtTuKhoa);
            this.grpTimKiem.Controls.Add(this.label8);
            this.grpTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpTimKiem.Location = new System.Drawing.Point(10, 10);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(796, 130);
            this.grpTimKiem.TabIndex = 11;
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Lọc & Tìm kiếm";
            // 
            // cboTimTrangThai
            // 
            this.cboTimTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimTrangThai.FormattingEnabled = true;
            this.cboTimTrangThai.Location = new System.Drawing.Point(450, 30);
            this.cboTimTrangThai.Name = "cboTimTrangThai";
            this.cboTimTrangThai.Size = new System.Drawing.Size(150, 28);
            this.cboTimTrangThai.TabIndex = 82;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(365, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 20);
            this.label2.TabIndex = 81;
            this.label2.Text = "Trạng thái:";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(620, 75);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(120, 35);
            this.btnLamMoi.TabIndex = 80;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(620, 29);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(120, 35);
            this.btnTimKiem.TabIndex = 79;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // chkLocNgay
            // 
            this.chkLocNgay.AutoSize = true;
            this.chkLocNgay.Location = new System.Drawing.Point(70, 85);
            this.chkLocNgay.Name = "chkLocNgay";
            this.chkLocNgay.Size = new System.Drawing.Size(18, 17);
            this.chkLocNgay.TabIndex = 74;
            this.chkLocNgay.UseVisualStyleBackColor = true;
            this.chkLocNgay.CheckedChanged += new System.EventHandler(this.chkLocNgay_CheckedChanged);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Enabled = false;
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(270, 80);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 27);
            this.dtpDenNgay.TabIndex = 73;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(235, 83);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(34, 20);
            this.label13.TabIndex = 72;
            this.label13.Text = "đến";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Enabled = false;
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(90, 80);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 27);
            this.dtpTuNgay.TabIndex = 71;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(20, 83);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(47, 20);
            this.label12.TabIndex = 70;
            this.label12.Text = "Ngày:";
            // 
            // txtTuKhoa
            // 
            this.txtTuKhoa.Location = new System.Drawing.Point(90, 31);
            this.txtTuKhoa.Name = "txtTuKhoa";
            this.txtTuKhoa.Size = new System.Drawing.Size(250, 27);
            this.txtTuKhoa.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 34);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 20);
            this.label8.TabIndex = 0;
            this.label8.Text = "Từ khóa:";
            // 
            // FrmPhieuPhat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1196, 753);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FrmPhieuPhat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Phiếu Phạt";
            this.Load += new System.EventHandler(this.FrmPhieuPhat_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuPhat)).EndInit();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.DataGridView dgvPhieuPhat;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.GroupBox grpThongTin;

        // Group 1: Transaction
        private System.Windows.Forms.Label lblSection1;
        private System.Windows.Forms.Label lblMaPP;
        private System.Windows.Forms.TextBox txtMaPP;
        private System.Windows.Forms.Label lblMaPM;
        private System.Windows.Forms.TextBox txtMaPM;
        private System.Windows.Forms.Button btnTimPhieu;
        private System.Windows.Forms.Label lblMaBS;
        private System.Windows.Forms.TextBox txtMaBS;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;

        // Group 2: Reader & Book
        private System.Windows.Forms.Label lblSection2;
        private System.Windows.Forms.Label lblMaDG;
        private System.Windows.Forms.TextBox txtMaDG;
        private System.Windows.Forms.Label lblTenDG;
        private System.Windows.Forms.TextBox txtTenDG;
        private System.Windows.Forms.Label lblTenSach;
        private System.Windows.Forms.TextBox txtTenSach;

        // Group 3: Violation Info
        private System.Windows.Forms.Label lblSection3;
        private System.Windows.Forms.Label lblThuThu;
        private System.Windows.Forms.TextBox txtTenTT;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.ComboBox cboLoiViPham;
        private System.Windows.Forms.Label lblTienPhat;
        private System.Windows.Forms.TextBox txtSoTien;
        private System.Windows.Forms.Label lblNgayTao;
        private System.Windows.Forms.DateTimePicker dtpNgayTao;
        private System.Windows.Forms.CheckBox chkDaDongPhat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtmatt;

        // Search Group (Đã bỏ giá tiền)
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.TextBox txtTuKhoa;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.CheckBox chkLocNgay;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.ComboBox cboTimTrangThai;
        private System.Windows.Forms.Label label2;
    }
}