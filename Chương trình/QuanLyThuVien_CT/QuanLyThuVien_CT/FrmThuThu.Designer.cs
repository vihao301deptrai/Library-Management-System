namespace QuanLyThuVien_CT
{
    partial class FrmThuThu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvthuthu = new System.Windows.Forms.DataGridView();
            this.rdsdt = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.btnhuy = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.txtemail = new System.Windows.Forms.TextBox();
            this.rdgtnu = new System.Windows.Forms.RadioButton();
            this.rdgtnam = new System.Windows.Forms.RadioButton();
            this.btnthemclear = new System.Windows.Forms.Button();
            this.bttnload = new System.Windows.Forms.Button();
            this.btnthem = new System.Windows.Forms.Button();
            this.btnsua = new System.Windows.Forms.Button();
            this.cbbcv = new System.Windows.Forms.ComboBox();
            this.btnxoa = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtmk = new System.Windows.Forms.TextBox();
            this.txttk = new System.Windows.Forms.TextBox();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtdc = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txttim = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtmatt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txttentt = new System.Windows.Forms.TextBox();
            this.txtsdt = new System.Windows.Forms.TextBox();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvthuthu)).BeginInit();
            this.rdsdt.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.ForeColor = System.Drawing.Color.White;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1284, 60);
            this.panel2.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(23, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(292, 41);
            this.label1.TabIndex = 2;
            this.label1.Text = "QUẢN LÝ THỦ THƯ";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvthuthu);
            this.panel1.Controls.Add(this.rdsdt);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1284, 761);
            this.panel1.TabIndex = 8;
            // 
            // dgvthuthu
            // 
            this.dgvthuthu.AllowUserToAddRows = false;
            this.dgvthuthu.AllowUserToDeleteRows = false;
            this.dgvthuthu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvthuthu.BackgroundColor = System.Drawing.Color.White;
            this.dgvthuthu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvthuthu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvthuthu.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvthuthu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvthuthu.ColumnHeadersHeight = 40;
            this.dgvthuthu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvthuthu.EnableHeadersVisualStyles = false;
            this.dgvthuthu.GridColor = System.Drawing.Color.WhiteSmoke;
            this.dgvthuthu.Location = new System.Drawing.Point(0, 60);
            this.dgvthuthu.Name = "dgvthuthu";
            this.dgvthuthu.ReadOnly = true;
            this.dgvthuthu.RowHeadersVisible = false;
            this.dgvthuthu.RowHeadersWidth = 51;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvthuthu.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvthuthu.RowTemplate.Height = 35;
            this.dgvthuthu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvthuthu.Size = new System.Drawing.Size(843, 701);
            this.dgvthuthu.TabIndex = 9;
            this.dgvthuthu.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvthuthu_CellContentClick);
            // 
            // rdsdt
            // 
            this.rdsdt.BackColor = System.Drawing.Color.WhiteSmoke;
            this.rdsdt.Controls.Add(this.label12);
            this.rdsdt.Controls.Add(this.txttentt);
            this.rdsdt.Controls.Add(this.btnhuy);
            this.rdsdt.Controls.Add(this.label2);
            this.rdsdt.Controls.Add(this.label11);
            this.rdsdt.Controls.Add(this.txtemail);
            this.rdsdt.Controls.Add(this.rdgtnu);
            this.rdsdt.Controls.Add(this.rdgtnam);
            this.rdsdt.Controls.Add(this.btnthemclear);
            this.rdsdt.Controls.Add(this.bttnload);
            this.rdsdt.Controls.Add(this.btnthem);
            this.rdsdt.Controls.Add(this.btnsua);
            this.rdsdt.Controls.Add(this.cbbcv);
            this.rdsdt.Controls.Add(this.btnxoa);
            this.rdsdt.Controls.Add(this.label10);
            this.rdsdt.Controls.Add(this.label9);
            this.rdsdt.Controls.Add(this.txtmk);
            this.rdsdt.Controls.Add(this.txttk);
            this.rdsdt.Controls.Add(this.dtpNgaySinh);
            this.rdsdt.Controls.Add(this.label8);
            this.rdsdt.Controls.Add(this.label7);
            this.rdsdt.Controls.Add(this.txtdc);
            this.rdsdt.Controls.Add(this.label3);
            this.rdsdt.Controls.Add(this.txttim);
            this.rdsdt.Controls.Add(this.label6);
            this.rdsdt.Controls.Add(this.txtmatt);
            this.rdsdt.Controls.Add(this.label4);
            this.rdsdt.Controls.Add(this.label5);
            this.rdsdt.Controls.Add(this.txtsdt);
            this.rdsdt.Dock = System.Windows.Forms.DockStyle.Right;
            this.rdsdt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdsdt.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdsdt.Location = new System.Drawing.Point(843, 60);
            this.rdsdt.Name = "rdsdt";
            this.rdsdt.Padding = new System.Windows.Forms.Padding(10);
            this.rdsdt.Size = new System.Drawing.Size(441, 701);
            this.rdsdt.TabIndex = 26;
            this.rdsdt.TabStop = false;
            this.rdsdt.Text = "Thông tin chi tiết";
            this.rdsdt.Enter += new System.EventHandler(this.rdsdt_Enter);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.DimGray;
            this.label12.Location = new System.Drawing.Point(18, 520);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(86, 23);
            this.label12.TabIndex = 63;
            this.label12.Text = "Tìm kiếm";
            // 
            // btnhuy
            // 
            this.btnhuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnhuy.FlatAppearance.BorderSize = 0;
            this.btnhuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnhuy.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnhuy.ForeColor = System.Drawing.Color.White;
            this.btnhuy.Location = new System.Drawing.Point(145, 638);
            this.btnhuy.Name = "btnhuy";
            this.btnhuy.Size = new System.Drawing.Size(115, 40);
            this.btnhuy.TabIndex = 62;
            this.btnhuy.Text = "Hủy bỏ";
            this.btnhuy.UseVisualStyleBackColor = false;
            this.btnhuy.Click += new System.EventHandler(this.btnhuy_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.DimGray;
            this.label11.Location = new System.Drawing.Point(13, 292);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(98, 23);
            this.label11.TabIndex = 61;
            this.label11.Text = "Điện thoại:";
            // 
            // txtemail
            // 
            this.txtemail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtemail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtemail.Location = new System.Drawing.Point(135, 334);
            this.txtemail.Name = "txtemail";
            this.txtemail.Size = new System.Drawing.Size(277, 32);
            this.txtemail.TabIndex = 22;
            this.txtemail.TextChanged += new System.EventHandler(this.txtemail_TextChanged);
            this.txtemail.Leave += new System.EventHandler(this.txtemail_Leave);
            // 
            // rdgtnu
            // 
            this.rdgtnu.AutoSize = true;
            this.rdgtnu.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.rdgtnu.Location = new System.Drawing.Point(232, 249);
            this.rdgtnu.Name = "rdgtnu";
            this.rdgtnu.Size = new System.Drawing.Size(54, 27);
            this.rdgtnu.TabIndex = 59;
            this.rdgtnu.TabStop = true;
            this.rdgtnu.Text = "Nữ";
            this.rdgtnu.UseVisualStyleBackColor = true;
            // 
            // rdgtnam
            // 
            this.rdgtnam.AutoSize = true;
            this.rdgtnam.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.rdgtnam.Location = new System.Drawing.Point(135, 249);
            this.rdgtnam.Name = "rdgtnam";
            this.rdgtnam.Size = new System.Drawing.Size(68, 27);
            this.rdgtnam.TabIndex = 58;
            this.rdgtnam.TabStop = true;
            this.rdgtnam.Text = "Nam";
            this.rdgtnam.UseVisualStyleBackColor = true;
            // 
            // btnthemclear
            // 
            this.btnthemclear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnthemclear.FlatAppearance.BorderSize = 0;
            this.btnthemclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnthemclear.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnthemclear.ForeColor = System.Drawing.Color.White;
            this.btnthemclear.Location = new System.Drawing.Point(22, 582);
            this.btnthemclear.Name = "btnthemclear";
            this.btnthemclear.Size = new System.Drawing.Size(115, 40);
            this.btnthemclear.TabIndex = 57;
            this.btnthemclear.Text = "Thêm mới";
            this.btnthemclear.UseVisualStyleBackColor = false;
            this.btnthemclear.Click += new System.EventHandler(this.btnthemclear_Click);
            // 
            // bttnload
            // 
            this.bttnload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.bttnload.FlatAppearance.BorderSize = 0;
            this.bttnload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bttnload.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.bttnload.ForeColor = System.Drawing.Color.White;
            this.bttnload.Location = new System.Drawing.Point(268, 638);
            this.bttnload.Name = "bttnload";
            this.bttnload.Size = new System.Drawing.Size(115, 40);
            this.bttnload.TabIndex = 35;
            this.bttnload.Text = "Làm mới";
            this.bttnload.UseVisualStyleBackColor = false;
            this.bttnload.Click += new System.EventHandler(this.bttnload_Click_1);
            // 
            // btnthem
            // 
            this.btnthem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnthem.FlatAppearance.BorderSize = 0;
            this.btnthem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnthem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnthem.ForeColor = System.Drawing.Color.White;
            this.btnthem.Location = new System.Drawing.Point(22, 638);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(115, 40);
            this.btnthem.TabIndex = 27;
            this.btnthem.Text = "Lưu lại";
            this.btnthem.UseVisualStyleBackColor = false;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
            // 
            // btnsua
            // 
            this.btnsua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnsua.FlatAppearance.BorderSize = 0;
            this.btnsua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnsua.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnsua.ForeColor = System.Drawing.Color.White;
            this.btnsua.Location = new System.Drawing.Point(145, 582);
            this.btnsua.Name = "btnsua";
            this.btnsua.Size = new System.Drawing.Size(115, 40);
            this.btnsua.TabIndex = 55;
            this.btnsua.Text = "Sửa TT";
            this.btnsua.UseVisualStyleBackColor = false;
            this.btnsua.Click += new System.EventHandler(this.btnsua_Click);
            // 
            // cbbcv
            // 
            this.cbbcv.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbcv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbcv.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cbbcv.FormattingEnabled = true;
            this.cbbcv.Location = new System.Drawing.Point(135, 42);
            this.cbbcv.Name = "cbbcv";
            this.cbbcv.Size = new System.Drawing.Size(277, 33);
            this.cbbcv.TabIndex = 22;
            this.cbbcv.SelectedIndexChanged += new System.EventHandler(this.cbbcv_SelectedIndexChanged);
            // 
            // btnxoa
            // 
            this.btnxoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnxoa.FlatAppearance.BorderSize = 0;
            this.btnxoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnxoa.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnxoa.ForeColor = System.Drawing.Color.White;
            this.btnxoa.Location = new System.Drawing.Point(268, 582);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(115, 40);
            this.btnxoa.TabIndex = 56;
            this.btnxoa.Text = "Xóa";
            this.btnxoa.UseVisualStyleBackColor = false;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.DimGray;
            this.label10.Location = new System.Drawing.Point(13, 474);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(91, 23);
            this.label10.TabIndex = 44;
            this.label10.Text = "Mật khẩu:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.DimGray;
            this.label9.Location = new System.Drawing.Point(13, 428);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(92, 23);
            this.label9.TabIndex = 43;
            this.label9.Text = "Tài khoản:";
            // 
            // txtmk
            // 
            this.txtmk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmk.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtmk.Location = new System.Drawing.Point(135, 470);
            this.txtmk.Name = "txtmk";
            this.txtmk.Size = new System.Drawing.Size(277, 32);
            this.txtmk.TabIndex = 26;
            this.txtmk.UseSystemPasswordChar = true;
            // 
            // txttk
            // 
            this.txttk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttk.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txttk.Location = new System.Drawing.Point(135, 424);
            this.txttk.Name = "txttk";
            this.txttk.Size = new System.Drawing.Size(277, 32);
            this.txttk.TabIndex = 25;
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(135, 199);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(277, 32);
            this.dtpNgaySinh.TabIndex = 24;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.Location = new System.Drawing.Point(13, 205);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(94, 23);
            this.label8.TabIndex = 39;
            this.label8.Text = "Ngày sinh:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.DimGray;
            this.label7.Location = new System.Drawing.Point(13, 382);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 23);
            this.label7.TabIndex = 37;
            this.label7.Text = "Địa chỉ:";
            // 
            // txtdc
            // 
            this.txtdc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtdc.Location = new System.Drawing.Point(135, 378);
            this.txtdc.Name = "txtdc";
            this.txtdc.Size = new System.Drawing.Size(277, 32);
            this.txtdc.TabIndex = 23;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(13, 46);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 23);
            this.label3.TabIndex = 34;
            this.label3.Text = "Chức vụ:";
            // 
            // txttim
            // 
            this.txttim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttim.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txttim.Location = new System.Drawing.Point(22, 542);
            this.txttim.Name = "txttim";
            this.txttim.Size = new System.Drawing.Size(390, 32);
            this.txttim.TabIndex = 30;
            this.txttim.TextChanged += new System.EventHandler(this.txttim_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.DimGray;
            this.label6.Location = new System.Drawing.Point(13, 251);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 23);
            this.label6.TabIndex = 27;
            this.label6.Text = "Giới tính:";
            // 
            // txtmatt
            // 
            this.txtmatt.BackColor = System.Drawing.Color.White;
            this.txtmatt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmatt.Enabled = false;
            this.txtmatt.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtmatt.Location = new System.Drawing.Point(135, 87);
            this.txtmatt.Name = "txtmatt";
            this.txtmatt.ReadOnly = true;
            this.txtmatt.Size = new System.Drawing.Size(277, 32);
            this.txtmatt.TabIndex = 18;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(13, 338);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 23);
            this.label4.TabIndex = 24;
            this.label4.Text = "Email:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.DimGray;
            this.label5.Location = new System.Drawing.Point(13, 91);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 23);
            this.label5.TabIndex = 26;
            this.label5.Text = "Mã thủ thư:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(13, 143);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 23);
            this.label2.TabIndex = 20;
            this.label2.Text = "Tên thủ thư:";
            // 
            // txttentt
            // 
            this.txttentt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttentt.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txttentt.Location = new System.Drawing.Point(135, 139);
            this.txttentt.Name = "txttentt";
            this.txttentt.Size = new System.Drawing.Size(277, 32);
            this.txttentt.TabIndex = 19;
            // 
            // txtsdt
            // 
            this.txtsdt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsdt.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtsdt.Location = new System.Drawing.Point(135, 288);
            this.txtsdt.Name = "txtsdt";
            this.txtsdt.Size = new System.Drawing.Size(277, 32);
            this.txtsdt.TabIndex = 21;
            this.txtsdt.TextChanged += new System.EventHandler(this.txtsdt_TextChanged);
            this.txtsdt.Leave += new System.EventHandler(this.txtsdt_Leave);
            // 
            // FrmThuThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1284, 761);
            this.Controls.Add(this.panel1);
            this.Name = "FrmThuThu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmThuThu";
            this.Load += new System.EventHandler(this.FrmThuThu_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvthuthu)).EndInit();
            this.rdsdt.ResumeLayout(false);
            this.rdsdt.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox rdsdt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txttim;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtmatt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txttentt;
        private System.Windows.Forms.TextBox txtsdt;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtdc;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtmk;
        private System.Windows.Forms.TextBox txttk;
        private System.Windows.Forms.ComboBox cbbcv;
        private System.Windows.Forms.Button bttnload;
        private System.Windows.Forms.Button btnthem;
        private System.Windows.Forms.Button btnsua;
        private System.Windows.Forms.DataGridView dgvthuthu;
        private System.Windows.Forms.Button btnxoa;
        private System.Windows.Forms.Button btnthemclear;
        private System.Windows.Forms.RadioButton rdgtnu;
        private System.Windows.Forms.RadioButton rdgtnam;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtemail;
        private System.Windows.Forms.Button btnhuy;
        private System.Windows.Forms.Label label12;
    }
}