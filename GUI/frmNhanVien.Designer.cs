namespace WinFormsApp1
{
    partial class frmNhanVien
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
            pnlChiTiet = new Panel();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            chkDangLam = new CheckBox();
            txtMatKhau = new TextBox();
            lblMatKhau = new Label();
            txtTaiKhoan = new TextBox();
            lblTaiKhoan = new Label();
            nudLuong = new NumericUpDown();
            lblLuong = new Label();
            dtpNgayVao = new DateTimePicker();
            lblNgayVao = new Label();
            lblCaLam = new Label();
            cboCaLam = new ComboBox();
            cboChucVu = new ComboBox();
            lblChucVu = new Label();
            txtSDT = new TextBox();
            lblSDT = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblNgaySinh = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            lblGioiTinh = new Label();
            txtMaNV = new TextBox();
            lblMa = new Label();
            lblTieuDe = new Label();
            pnlTrai = new Panel();
            dgvNhanVien = new DataGridView();
            cboChucVuLoc = new ComboBox();
            txtTim = new TextBox();
            pnlTieuDe = new Panel();
            lblTieuDeForm = new Label();
            pnlChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudLuong).BeginInit();
            pnlTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            pnlTieuDe.SuspendLayout();
            SuspendLayout();
            // 
            // pnlChiTiet
            // 
            pnlChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlChiTiet.Controls.Add(btnLamMoi);
            pnlChiTiet.Controls.Add(btnXoa);
            pnlChiTiet.Controls.Add(btnSua);
            pnlChiTiet.Controls.Add(btnThem);
            pnlChiTiet.Controls.Add(chkDangLam);
            pnlChiTiet.Controls.Add(txtMatKhau);
            pnlChiTiet.Controls.Add(lblMatKhau);
            pnlChiTiet.Controls.Add(txtTaiKhoan);
            pnlChiTiet.Controls.Add(lblTaiKhoan);
            pnlChiTiet.Controls.Add(nudLuong);
            pnlChiTiet.Controls.Add(lblLuong);
            pnlChiTiet.Controls.Add(dtpNgayVao);
            pnlChiTiet.Controls.Add(lblNgayVao);
            pnlChiTiet.Controls.Add(lblCaLam);
            pnlChiTiet.Controls.Add(cboCaLam);
            pnlChiTiet.Controls.Add(cboChucVu);
            pnlChiTiet.Controls.Add(lblChucVu);
            pnlChiTiet.Controls.Add(txtSDT);
            pnlChiTiet.Controls.Add(lblSDT);
            pnlChiTiet.Controls.Add(dtpNgaySinh);
            pnlChiTiet.Controls.Add(lblNgaySinh);
            pnlChiTiet.Controls.Add(txtHoTen);
            pnlChiTiet.Controls.Add(lblHoTen);
            pnlChiTiet.Controls.Add(rdoNu);
            pnlChiTiet.Controls.Add(rdoNam);
            pnlChiTiet.Controls.Add(lblGioiTinh);
            pnlChiTiet.Controls.Add(txtMaNV);
            pnlChiTiet.Controls.Add(lblMa);
            pnlChiTiet.Controls.Add(lblTieuDe);
            pnlChiTiet.Location = new Point(642, 50);
            pnlChiTiet.Name = "pnlChiTiet";
            pnlChiTiet.Size = new Size(380, 608);
            pnlChiTiet.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLamMoi.Location = new Point(282, 556);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(92, 40);
            btnLamMoi.TabIndex = 29;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXoa.Location = new Point(196, 556);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(80, 40);
            btnXoa.TabIndex = 28;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSua.Location = new Point(110, 556);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(80, 40);
            btnSua.TabIndex = 27;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnThem.Location = new Point(24, 556);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(80, 40);
            btnThem.TabIndex = 26;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // chkDangLam
            // 
            chkDangLam.AutoSize = true;
            chkDangLam.Location = new Point(24, 450);
            chkDangLam.Name = "chkDangLam";
            chkDangLam.Size = new Size(140, 27);
            chkDangLam.TabIndex = 25;
            chkDangLam.Text = "Đang làm việc";
            chkDangLam.UseVisualStyleBackColor = true;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(196, 404);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(160, 30);
            txtMatKhau.TabIndex = 24;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(196, 382);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(82, 23);
            lblMatKhau.TabIndex = 23;
            lblMatKhau.Text = "Mật khẩu";
            // 
            // txtTaiKhoan
            // 
            txtTaiKhoan.Location = new Point(24, 404);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.Size = new Size(160, 30);
            txtTaiKhoan.TabIndex = 22;
            // 
            // lblTaiKhoan
            // 
            lblTaiKhoan.AutoSize = true;
            lblTaiKhoan.Location = new Point(24, 382);
            lblTaiKhoan.Name = "lblTaiKhoan";
            lblTaiKhoan.Size = new Size(82, 23);
            lblTaiKhoan.TabIndex = 21;
            lblTaiKhoan.Text = "Tài khoản";
            // 
            // nudLuong
            // 
            nudLuong.Location = new Point(196, 340);
            nudLuong.Name = "nudLuong";
            nudLuong.Size = new Size(160, 30);
            nudLuong.TabIndex = 20;
            // 
            // lblLuong
            // 
            lblLuong.AutoSize = true;
            lblLuong.Location = new Point(196, 318);
            lblLuong.Name = "lblLuong";
            lblLuong.Size = new Size(58, 23);
            lblLuong.TabIndex = 19;
            lblLuong.Text = "Lương";
            // 
            // dtpNgayVao
            // 
            dtpNgayVao.Location = new Point(24, 340);
            dtpNgayVao.Name = "dtpNgayVao";
            dtpNgayVao.Size = new Size(160, 30);
            dtpNgayVao.TabIndex = 18;
            // 
            // lblNgayVao
            // 
            lblNgayVao.AutoSize = true;
            lblNgayVao.Location = new Point(24, 318);
            lblNgayVao.Name = "lblNgayVao";
            lblNgayVao.Size = new Size(115, 23);
            lblNgayVao.TabIndex = 17;
            lblNgayVao.Text = "Ngày vào làm";
            // 
            // lblCaLam
            // 
            lblCaLam.AutoSize = true;
            lblCaLam.Location = new Point(196, 254);
            lblCaLam.Name = "lblCaLam";
            lblCaLam.Size = new Size(63, 23);
            lblCaLam.TabIndex = 16;
            lblCaLam.Text = "Ca làm";
            // 
            // cboCaLam
            // 
            cboCaLam.FormattingEnabled = true;
            cboCaLam.Location = new Point(196, 276);
            cboCaLam.Name = "cboCaLam";
            cboCaLam.Size = new Size(160, 31);
            cboCaLam.TabIndex = 14;
            // 
            // cboChucVu
            // 
            cboChucVu.FormattingEnabled = true;
            cboChucVu.Location = new Point(24, 276);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(160, 31);
            cboChucVu.TabIndex = 13;
            // 
            // lblChucVu
            // 
            lblChucVu.AutoSize = true;
            lblChucVu.Location = new Point(24, 254);
            lblChucVu.Name = "lblChucVu";
            lblChucVu.Size = new Size(72, 23);
            lblChucVu.TabIndex = 12;
            lblChucVu.Text = "Chức vụ";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(196, 212);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(160, 30);
            txtSDT.TabIndex = 11;
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(196, 190);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(40, 23);
            lblSDT.TabIndex = 10;
            lblSDT.Text = "SĐT";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Location = new Point(24, 212);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(160, 30);
            dtpNgaySinh.TabIndex = 9;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(24, 190);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(86, 23);
            lblNgaySinh.TabIndex = 8;
            lblNgaySinh.Text = "Ngày sinh";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(24, 148);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(332, 30);
            txtHoTen.TabIndex = 7;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(24, 126);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(62, 23);
            lblHoTen.TabIndex = 6;
            lblHoTen.Text = "Họ tên";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(268, 86);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(54, 27);
            rdoNu.TabIndex = 5;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(204, 86);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(68, 27);
            rdoNam.TabIndex = 4;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(204, 62);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(75, 23);
            lblGioiTinh.TabIndex = 3;
            lblGioiTinh.Text = "Giới tính";
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(24, 84);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(160, 30);
            txtMaNV.TabIndex = 2;
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Location = new Point(24, 62);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(63, 23);
            lblMa.TabIndex = 1;
            lblMa.Text = "Mã NV";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(24, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(164, 23);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Thông tin nhân viên";
            // 
            // pnlTrai
            // 
            pnlTrai.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlTrai.Controls.Add(dgvNhanVien);
            pnlTrai.Controls.Add(cboChucVuLoc);
            pnlTrai.Controls.Add(txtTim);
            pnlTrai.Location = new Point(0, 50);
            pnlTrai.Name = "pnlTrai";
            pnlTrai.Size = new Size(642, 608);
            pnlTrai.TabIndex = 1;
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Location = new Point(24, 70);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.Size = new Size(598, 510);
            dgvNhanVien.TabIndex = 2;
            // 
            // cboChucVuLoc
            // 
            cboChucVuLoc.FormattingEnabled = true;
            cboChucVuLoc.Location = new Point(306, 20);
            cboChucVuLoc.Name = "cboChucVuLoc";
            cboChucVuLoc.Size = new Size(190, 31);
            cboChucVuLoc.TabIndex = 1;
            // 
            // txtTim
            // 
            txtTim.Location = new Point(24, 20);
            txtTim.Name = "txtTim";
            txtTim.Size = new Size(270, 30);
            txtTim.TabIndex = 0;
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.BackColor = Color.FromArgb(255, 245, 236);
            pnlTieuDe.Controls.Add(lblTieuDeForm);
            pnlTieuDe.Dock = DockStyle.Top;
            pnlTieuDe.Location = new Point(0, 0);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(1022, 50);
            pnlTieuDe.TabIndex = 3;
            // 
            // lblTieuDeForm
            // 
            lblTieuDeForm.AutoSize = true;
            lblTieuDeForm.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDeForm.ForeColor = Color.FromArgb(92, 26, 43);
            lblTieuDeForm.Location = new Point(24, 8);
            lblTieuDeForm.Name = "lblTieuDeForm";
            lblTieuDeForm.Size = new Size(212, 46);
            lblTieuDeForm.TabIndex = 0;
            lblTieuDeForm.Text = "NHÂN VIÊN";
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1022, 658);
            Controls.Add(pnlTieuDe);
            Controls.Add(pnlTrai);
            Controls.Add(pnlChiTiet);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmNhanVien";
            Text = "frmNhanVien";
            pnlChiTiet.ResumeLayout(false);
            pnlChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudLuong).EndInit();
            pnlTrai.ResumeLayout(false);
            pnlTrai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlChiTiet;
        private Panel pnlTrai;
        private Label lblMa;
        private Label lblTieuDe;
        private DataGridView dgvNhanVien;
        private ComboBox cboChucVuLoc;
        private TextBox txtTim;
        private Label lblGioiTinh;
        private TextBox txtMaNV;
        private RadioButton rdoNu;
        private RadioButton rdoNam;
        private TextBox txtHoTen;
        private Label lblHoTen;
        private ComboBox cboChucVu;
        private Label lblChucVu;
        private TextBox txtSDT;
        private Label lblSDT;
        private DateTimePicker dtpNgaySinh;
        private Label lblNgaySinh;
        private Label lblCaLam;
        private ComboBox cboCaLam;
        private NumericUpDown nudLuong;
        private Label lblLuong;
        private DateTimePicker dtpNgayVao;
        private Label lblNgayVao;
        private TextBox txtTaiKhoan;
        private Label lblTaiKhoan;
        private TextBox txtMatKhau;
        private Label lblMatKhau;
        private CheckBox chkDangLam;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Panel pnlTieuDe;
        private Label lblTieuDeForm;
    }
}