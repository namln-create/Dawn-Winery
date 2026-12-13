namespace WinFormsApp1
{
    partial class frmKho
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            txtTim = new TextBox();
            cboLoaiLoc = new ComboBox();
            cboTinhTrang = new ComboBox();
            btnLoc = new Button();
            pnlChiTiet = new Panel();
            btnNhapKho = new Button();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            chkNgungBan = new CheckBox();
            lblCanhBao = new Label();
            nudGiaBan = new NumericUpDown();
            nudGiaNhap = new NumericUpDown();
            nudTon = new NumericUpDown();
            txtDoCon = new TextBox();
            txtNamSX = new TextBox();
            txtXuatXu = new TextBox();
            cboLoai = new ComboBox();
            txtTen = new TextBox();
            txtMa = new TextBox();
            lblGiaBan = new Label();
            lblGiaNhap = new Label();
            lblTon = new Label();
            lblDoCon = new Label();
            lblNamSX = new Label();
            lblMa = new Label();
            lblXuatXu = new Label();
            btnChonAnh = new Button();
            lblTen = new Label();
            picAnh = new PictureBox();
            lblLoai = new Label();
            dgvSanPham = new DataGridView();
            pnlHeader.SuspendLayout();
            pnlChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGiaNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAnh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1040, 64);
            pnlHeader.TabIndex = 5;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.FromArgb(255, 247, 237);
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(92, 26, 43);
            lblTitle.Location = new Point(24, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(280, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "KHO VÀ THỰC ĐƠN";
            // 
            // txtTim
            // 
            txtTim.BorderStyle = BorderStyle.FixedSingle;
            txtTim.Font = new Font("Segoe UI", 10.2F);
            txtTim.Location = new Point(20, 82);
            txtTim.Name = "txtTim";
            txtTim.PlaceholderText = "Tìm theo tên / mã";
            txtTim.Size = new Size(220, 30);
            txtTim.TabIndex = 6;
            // 
            // cboLoaiLoc
            // 
            cboLoaiLoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiLoc.Font = new Font("Segoe UI", 10.2F);
            cboLoaiLoc.FormattingEnabled = true;
            cboLoaiLoc.Location = new Point(250, 81);
            cboLoaiLoc.Name = "cboLoaiLoc";
            cboLoaiLoc.Size = new Size(170, 31);
            cboLoaiLoc.TabIndex = 7;
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.Font = new Font("Segoe UI", 10.2F);
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(430, 81);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(160, 31);
            cboTinhTrang.TabIndex = 8;
            // 
            // btnLoc
            // 
            btnLoc.BackColor = Color.FromArgb(243, 156, 74);
            btnLoc.ForeColor = Color.FromArgb(40, 20, 20);
            btnLoc.Location = new Point(600, 79);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(60, 34);
            btnLoc.TabIndex = 9;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = false;
            btnLoc.Click += btnLoc_Click;
            // 
            // pnlChiTiet
            // 
            pnlChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlChiTiet.BackColor = Color.White;
            pnlChiTiet.Controls.Add(btnNhapKho);
            pnlChiTiet.Controls.Add(btnLamMoi);
            pnlChiTiet.Controls.Add(btnXoa);
            pnlChiTiet.Controls.Add(btnSua);
            pnlChiTiet.Controls.Add(btnThem);
            pnlChiTiet.Controls.Add(chkNgungBan);
            pnlChiTiet.Controls.Add(lblCanhBao);
            pnlChiTiet.Controls.Add(nudGiaBan);
            pnlChiTiet.Controls.Add(nudGiaNhap);
            pnlChiTiet.Controls.Add(nudTon);
            pnlChiTiet.Controls.Add(txtDoCon);
            pnlChiTiet.Controls.Add(txtNamSX);
            pnlChiTiet.Controls.Add(txtXuatXu);
            pnlChiTiet.Controls.Add(cboLoai);
            pnlChiTiet.Controls.Add(txtTen);
            pnlChiTiet.Controls.Add(txtMa);
            pnlChiTiet.Controls.Add(lblGiaBan);
            pnlChiTiet.Controls.Add(lblGiaNhap);
            pnlChiTiet.Controls.Add(lblTon);
            pnlChiTiet.Controls.Add(lblDoCon);
            pnlChiTiet.Controls.Add(lblNamSX);
            pnlChiTiet.Controls.Add(lblMa);
            pnlChiTiet.Controls.Add(lblXuatXu);
            pnlChiTiet.Controls.Add(btnChonAnh);
            pnlChiTiet.Controls.Add(lblTen);
            pnlChiTiet.Controls.Add(picAnh);
            pnlChiTiet.Controls.Add(lblLoai);
            pnlChiTiet.Location = new Point(680, 80);
            pnlChiTiet.Name = "pnlChiTiet";
            pnlChiTiet.Size = new Size(342, 613);
            pnlChiTiet.TabIndex = 11;
            // 
            // btnNhapKho
            // 
            btnNhapKho.BackColor = Color.FromArgb(243, 156, 74);
            btnNhapKho.ForeColor = Color.FromArgb(40, 20, 20);
            btnNhapKho.Location = new Point(174, 562);
            btnNhapKho.Name = "btnNhapKho";
            btnNhapKho.Size = new Size(152, 38);
            btnNhapKho.TabIndex = 36;
            btnNhapKho.Text = "Nhập kho";
            btnNhapKho.UseVisualStyleBackColor = false;
            btnNhapKho.Click += btnNhapKho_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(232, 223, 208);
            btnLamMoi.ForeColor = Color.FromArgb(40, 20, 20);
            btnLamMoi.Location = new Point(16, 562);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(152, 38);
            btnLamMoi.TabIndex = 35;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(192, 57, 43);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(226, 518);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 38);
            btnXoa.TabIndex = 34;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(31, 94, 168);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(121, 518);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(100, 38);
            btnSua.TabIndex = 33;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(46, 125, 80);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(16, 518);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(100, 38);
            btnThem.TabIndex = 32;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // chkNgungBan
            // 
            chkNgungBan.AutoSize = true;
            chkNgungBan.Font = new Font("Segoe UI", 10.2F);
            chkNgungBan.ForeColor = Color.FromArgb(40, 20, 20);
            chkNgungBan.Location = new Point(176, 482);
            chkNgungBan.Name = "chkNgungBan";
            chkNgungBan.Size = new Size(119, 27);
            chkNgungBan.TabIndex = 31;
            chkNgungBan.Text = "Ngừng bán";
            chkNgungBan.UseVisualStyleBackColor = true;
            // 
            // lblCanhBao
            // 
            lblCanhBao.AutoSize = true;
            lblCanhBao.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCanhBao.ForeColor = Color.FromArgb(192, 57, 43);
            lblCanhBao.Location = new Point(16, 484);
            lblCanhBao.Name = "lblCanhBao";
            lblCanhBao.Size = new Size(116, 23);
            lblCanhBao.TabIndex = 30;
            lblCanhBao.Text = "Sắp hết hàng";
            lblCanhBao.Visible = false;
            // 
            // nudGiaBan
            // 
            nudGiaBan.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            nudGiaBan.Location = new Point(176, 444);
            nudGiaBan.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudGiaBan.Name = "nudGiaBan";
            nudGiaBan.Size = new Size(150, 27);
            nudGiaBan.TabIndex = 29;
            nudGiaBan.ThousandsSeparator = true;
            // 
            // nudGiaNhap
            // 
            nudGiaNhap.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            nudGiaNhap.Location = new Point(16, 444);
            nudGiaNhap.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudGiaNhap.Name = "nudGiaNhap";
            nudGiaNhap.Size = new Size(150, 27);
            nudGiaNhap.TabIndex = 28;
            nudGiaNhap.ThousandsSeparator = true;
            // 
            // nudTon
            // 
            nudTon.Location = new Point(176, 382);
            nudTon.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudTon.Name = "nudTon";
            nudTon.Size = new Size(150, 27);
            nudTon.TabIndex = 27;
            // 
            // txtDoCon
            // 
            txtDoCon.Location = new Point(16, 382);
            txtDoCon.MaxLength = 5;
            txtDoCon.Name = "txtDoCon";
            txtDoCon.Size = new Size(150, 27);
            txtDoCon.TabIndex = 26;
            // 
            // txtNamSX
            // 
            txtNamSX.Location = new Point(176, 320);
            txtNamSX.MaxLength = 4;
            txtNamSX.Name = "txtNamSX";
            txtNamSX.Size = new Size(150, 27);
            txtNamSX.TabIndex = 25;
            // 
            // txtXuatXu
            // 
            txtXuatXu.Location = new Point(16, 320);
            txtXuatXu.MaxLength = 50;
            txtXuatXu.Name = "txtXuatXu";
            txtXuatXu.Size = new Size(150, 27);
            txtXuatXu.TabIndex = 24;
            // 
            // cboLoai
            // 
            cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoai.FormattingEnabled = true;
            cboLoai.Location = new Point(176, 196);
            cboLoai.Name = "cboLoai";
            cboLoai.Size = new Size(150, 28);
            cboLoai.TabIndex = 23;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(16, 258);
            txtTen.MaxLength = 100;
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(310, 27);
            txtTen.TabIndex = 22;
            // 
            // txtMa
            // 
            txtMa.CharacterCasing = CharacterCasing.Upper;
            txtMa.Location = new Point(16, 196);
            txtMa.MaxLength = 10;
            txtMa.Name = "txtMa";
            txtMa.Size = new Size(150, 27);
            txtMa.TabIndex = 21;
            // 
            // lblGiaBan
            // 
            lblGiaBan.AutoSize = true;
            lblGiaBan.Location = new Point(176, 422);
            lblGiaBan.Name = "lblGiaBan";
            lblGiaBan.Size = new Size(60, 20);
            lblGiaBan.TabIndex = 20;
            lblGiaBan.Text = "Giá bán";
            // 
            // lblGiaNhap
            // 
            lblGiaNhap.AutoSize = true;
            lblGiaNhap.Location = new Point(16, 422);
            lblGiaNhap.Name = "lblGiaNhap";
            lblGiaNhap.Size = new Size(68, 20);
            lblGiaNhap.TabIndex = 19;
            lblGiaNhap.Text = "Giá nhập";
            // 
            // lblTon
            // 
            lblTon.AutoSize = true;
            lblTon.Location = new Point(176, 360);
            lblTon.Name = "lblTon";
            lblTon.Size = new Size(62, 20);
            lblTon.TabIndex = 18;
            lblTon.Text = "Tồn kho";
            // 
            // lblDoCon
            // 
            lblDoCon.AutoSize = true;
            lblDoCon.Location = new Point(16, 360);
            lblDoCon.Name = "lblDoCon";
            lblDoCon.Size = new Size(83, 20);
            lblDoCon.TabIndex = 17;
            lblDoCon.Text = "Độ cồn (%)";
            // 
            // lblNamSX
            // 
            lblNamSX.AutoSize = true;
            lblNamSX.Location = new Point(176, 298);
            lblNamSX.Name = "lblNamSX";
            lblNamSX.Size = new Size(62, 20);
            lblNamSX.TabIndex = 16;
            lblNamSX.Text = "Năm SX";
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Location = new Point(16, 174);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(30, 20);
            lblMa.TabIndex = 12;
            lblMa.Text = "Mã";
            // 
            // lblXuatXu
            // 
            lblXuatXu.AutoSize = true;
            lblXuatXu.Location = new Point(16, 298);
            lblXuatXu.Name = "lblXuatXu";
            lblXuatXu.Size = new Size(59, 20);
            lblXuatXu.TabIndex = 15;
            lblXuatXu.Text = "Xuất xứ";
            // 
            // btnChonAnh
            // 
            btnChonAnh.BackColor = Color.FromArgb(232, 223, 208);
            btnChonAnh.ForeColor = Color.FromArgb(40, 20, 20);
            btnChonAnh.Location = new Point(16, 132);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(310, 32);
            btnChonAnh.TabIndex = 1;
            btnChonAnh.Text = "Chọn ảnh";
            btnChonAnh.UseVisualStyleBackColor = false;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Location = new Point(16, 236);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(100, 20);
            lblTen.TabIndex = 14;
            lblTen.Text = "Tên sản phẩm";
            // 
            // picAnh
            // 
            picAnh.BackColor = Color.FromArgb(237, 227, 211);
            picAnh.Location = new Point(16, 16);
            picAnh.Name = "picAnh";
            picAnh.Size = new Size(310, 110);
            picAnh.SizeMode = PictureBoxSizeMode.Zoom;
            picAnh.TabIndex = 0;
            picAnh.TabStop = false;
            // 
            // lblLoai
            // 
            lblLoai.AutoSize = true;
            lblLoai.Location = new Point(176, 174);
            lblLoai.Name = "lblLoai";
            lblLoai.Size = new Size(37, 20);
            lblLoai.TabIndex = 13;
            lblLoai.Text = "Loại";
            // 
            // dgvSanPham
            // 
            dgvSanPham.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSanPham.Location = new Point(20, 126);
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.RowHeadersWidth = 51;
            dgvSanPham.Size = new Size(640, 567);
            dgvSanPham.TabIndex = 10;
            // 
            // frmKho
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 247, 237);
            ClientSize = new Size(1040, 705);
            Controls.Add(pnlChiTiet);
            Controls.Add(dgvSanPham);
            Controls.Add(btnLoc);
            Controls.Add(cboTinhTrang);
            Controls.Add(cboLoaiLoc);
            Controls.Add(txtTim);
            Controls.Add(pnlHeader);
            Name = "frmKho";
            Text = "Kho và thực đơn";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlChiTiet.ResumeLayout(false);
            pnlChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGiaNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTon).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAnh).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBox1;
        private ComboBox comboBox1;
        private NumericUpDown numericUpDown1;
        private Panel pnlHeader;
        private TextBox txtTim;
        private ComboBox cboLoaiLoc;
        private ComboBox cboTinhTrang;
        private Button btnLoc;
        private Panel pnlChiTiet;
        private Label lblTitle;
        private Button btnChonAnh;
        private PictureBox picAnh;
        private Label lblLoai;
        private Label lblMa;
        private Label lblTen;
        private Label lblXuatXu;
        private DataGridView dgvSanPham;
        private TextBox txtTen;
        private TextBox txtMa;
        private Label lblGiaBan;
        private Label lblGiaNhap;
        private Label lblTon;
        private Label lblDoCon;
        private Label lblNamSX;
        private ComboBox cboLoai;
        private NumericUpDown nudGiaBan;
        private NumericUpDown nudGiaNhap;
        private NumericUpDown nudTon;
        private TextBox txtDoCon;
        private TextBox txtNamSX;
        private TextBox txtXuatXu;
        private Button btnThem;
        private CheckBox chkNgungBan;
        private Label lblCanhBao;
        private Button btnSua;
        private Button btnNhapKho;
        private Button btnLamMoi;
        private Button btnXoa;
    }
}