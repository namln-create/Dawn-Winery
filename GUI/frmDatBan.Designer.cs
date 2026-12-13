namespace WinFormsApp1
{
    partial class frmDatBan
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
            cboKhuVuc = new ComboBox();
            pnlSoDo = new Panel();
            flpBan = new FlowLayoutPanel();
            pnlMauTrong = new Panel();
            lblTrong = new Label();
            pnlMauDaDat = new Panel();
            lblDaDat = new Label();
            pnlMauDangDung = new Panel();
            lblDangDung = new Label();
            dgvDatBan = new DataGridView();
            pnlThongTin = new Panel();
            lblThongTin = new Label();
            lblTenKhach = new Label();
            txtTenKhach = new TextBox();
            lblSdt = new Label();
            txtSdt = new TextBox();
            lblNgay = new Label();
            dtpNgay = new DateTimePicker();
            lblGio = new Label();
            dtpGio = new DateTimePicker();
            lblSoNguoi = new Label();
            nudSoNguoi = new NumericUpDown();
            lblKhuVucDat = new Label();
            cboKhuVucDat = new ComboBox();
            lblBan = new Label();
            cboBan = new ComboBox();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            btnDatBan = new Button();
            btnSua = new Button();
            btnNhanBan = new Button();
            btnHuy = new Button();
            btnLamMoi = new Button();
            pnlHeader.SuspendLayout();
            pnlSoDo.SuspendLayout();
            pnlThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoNguoi).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.BackColor = Color.White;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1042, 64);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(92, 26, 43);
            lblTitle.Location = new Point(24, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(130, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "ĐẶT BÀN";
            // 
            // txtTim
            // 
            txtTim.Location = new Point(20, 80);
            txtTim.Name = "txtTim";
            txtTim.PlaceholderText = "Tìm theo tên / SĐT";
            txtTim.Size = new Size(300, 30);
            txtTim.TabIndex = 2;
            // 
            // cboKhuVuc
            // 
            cboKhuVuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhuVuc.FormattingEnabled = true;
            cboKhuVuc.Location = new Point(330, 79);
            cboKhuVuc.Name = "cboKhuVuc";
            cboKhuVuc.Size = new Size(200, 31);
            cboKhuVuc.TabIndex = 3;
            // 
            // pnlSoDo
            // 
            pnlSoDo.Controls.Add(flpBan);
            pnlSoDo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSoDo.BackColor = Color.White;
            pnlSoDo.Location = new Point(20, 122);
            pnlSoDo.Name = "pnlSoDo";
            pnlSoDo.Size = new Size(640, 196);
            pnlSoDo.TabIndex = 4;
            // 
            // flpBan
            // 
            flpBan.AutoScroll = true;
            flpBan.Dock = DockStyle.Fill;
            flpBan.Location = new Point(0, 0);
            flpBan.Name = "flpBan";
            flpBan.Padding = new Padding(12);
            flpBan.Size = new Size(640, 196);
            flpBan.TabIndex = 5;
            // 
            // pnlMauTrong
            // 
            pnlMauTrong.BackColor = Color.FromArgb(46, 125, 80);
            pnlMauTrong.Location = new Point(20, 334);
            pnlMauTrong.Name = "pnlMauTrong";
            pnlMauTrong.Size = new Size(14, 14);
            pnlMauTrong.TabIndex = 6;
            // 
            // lblTrong
            // 
            lblTrong.AutoSize = true;
            lblTrong.ForeColor = Color.FromArgb(90, 90, 90);
            lblTrong.Location = new Point(38, 329);
            lblTrong.Name = "lblTrong";
            lblTrong.Size = new Size(100, 23);
            lblTrong.TabIndex = 7;
            lblTrong.Text = "Trống";
            // 
            // pnlMauDaDat
            // 
            pnlMauDaDat.BackColor = Color.FromArgb(176, 96, 26);
            pnlMauDaDat.Location = new Point(100, 334);
            pnlMauDaDat.Name = "pnlMauDaDat";
            pnlMauDaDat.Size = new Size(14, 14);
            pnlMauDaDat.TabIndex = 8;
            // 
            // lblDaDat
            // 
            lblDaDat.AutoSize = true;
            lblDaDat.ForeColor = Color.FromArgb(90, 90, 90);
            lblDaDat.Location = new Point(118, 329);
            lblDaDat.Name = "lblDaDat";
            lblDaDat.Size = new Size(100, 23);
            lblDaDat.TabIndex = 9;
            lblDaDat.Text = "Đã đặt";
            // 
            // pnlMauDangDung
            // 
            pnlMauDangDung.BackColor = Color.FromArgb(192, 57, 43);
            pnlMauDangDung.Location = new Point(190, 334);
            pnlMauDangDung.Name = "pnlMauDangDung";
            pnlMauDangDung.Size = new Size(14, 14);
            pnlMauDangDung.TabIndex = 10;
            // 
            // lblDangDung
            // 
            lblDangDung.AutoSize = true;
            lblDangDung.ForeColor = Color.FromArgb(90, 90, 90);
            lblDangDung.Location = new Point(208, 329);
            lblDangDung.Name = "lblDangDung";
            lblDangDung.Size = new Size(100, 23);
            lblDangDung.TabIndex = 11;
            lblDangDung.Text = "Đang dùng";
            // 
            // dgvDatBan
            // 
            dgvDatBan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDatBan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatBan.Location = new Point(20, 362);
            dgvDatBan.Name = "dgvDatBan";
            dgvDatBan.RowHeadersWidth = 51;
            dgvDatBan.Size = new Size(640, 331);
            dgvDatBan.TabIndex = 12;
            // 
            // pnlThongTin
            // 
            pnlThongTin.Controls.Add(lblThongTin);
            pnlThongTin.Controls.Add(lblTenKhach);
            pnlThongTin.Controls.Add(txtTenKhach);
            pnlThongTin.Controls.Add(lblSdt);
            pnlThongTin.Controls.Add(txtSdt);
            pnlThongTin.Controls.Add(lblNgay);
            pnlThongTin.Controls.Add(dtpNgay);
            pnlThongTin.Controls.Add(lblGio);
            pnlThongTin.Controls.Add(dtpGio);
            pnlThongTin.Controls.Add(lblSoNguoi);
            pnlThongTin.Controls.Add(nudSoNguoi);
            pnlThongTin.Controls.Add(lblKhuVucDat);
            pnlThongTin.Controls.Add(cboKhuVucDat);
            pnlThongTin.Controls.Add(lblBan);
            pnlThongTin.Controls.Add(cboBan);
            pnlThongTin.Controls.Add(lblGhiChu);
            pnlThongTin.Controls.Add(txtGhiChu);
            pnlThongTin.Controls.Add(btnDatBan);
            pnlThongTin.Controls.Add(btnSua);
            pnlThongTin.Controls.Add(btnNhanBan);
            pnlThongTin.Controls.Add(btnHuy);
            pnlThongTin.Controls.Add(btnLamMoi);
            pnlThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlThongTin.BackColor = Color.White;
            pnlThongTin.Location = new Point(680, 80);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Size = new Size(342, 613);
            pnlThongTin.TabIndex = 13;
            // 
            // lblThongTin
            // 
            lblThongTin.AutoSize = true;
            lblThongTin.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongTin.ForeColor = Color.FromArgb(92, 26, 43);
            lblThongTin.Location = new Point(16, 14);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Size = new Size(180, 25);
            lblThongTin.TabIndex = 14;
            lblThongTin.Text = "Thông tin đặt bàn";
            // 
            // lblTenKhach
            // 
            lblTenKhach.AutoSize = true;
            lblTenKhach.ForeColor = Color.FromArgb(90, 90, 90);
            lblTenKhach.Location = new Point(16, 50);
            lblTenKhach.Name = "lblTenKhach";
            lblTenKhach.Size = new Size(100, 23);
            lblTenKhach.TabIndex = 15;
            lblTenKhach.Text = "Tên khách";
            // 
            // txtTenKhach
            // 
            txtTenKhach.BorderStyle = BorderStyle.FixedSingle;
            txtTenKhach.Location = new Point(16, 72);
            txtTenKhach.MaxLength = 100;
            txtTenKhach.Name = "txtTenKhach";
            txtTenKhach.Size = new Size(310, 30);
            txtTenKhach.TabIndex = 16;
            // 
            // lblSdt
            // 
            lblSdt.AutoSize = true;
            lblSdt.ForeColor = Color.FromArgb(90, 90, 90);
            lblSdt.Location = new Point(16, 112);
            lblSdt.Name = "lblSdt";
            lblSdt.Size = new Size(100, 23);
            lblSdt.TabIndex = 17;
            lblSdt.Text = "Số điện thoại";
            // 
            // txtSdt
            // 
            txtSdt.BorderStyle = BorderStyle.FixedSingle;
            txtSdt.Location = new Point(16, 134);
            txtSdt.MaxLength = 13;
            txtSdt.Name = "txtSdt";
            txtSdt.Size = new Size(310, 30);
            txtSdt.TabIndex = 18;
            // 
            // lblNgay
            // 
            lblNgay.AutoSize = true;
            lblNgay.ForeColor = Color.FromArgb(90, 90, 90);
            lblNgay.Location = new Point(16, 174);
            lblNgay.Name = "lblNgay";
            lblNgay.Size = new Size(100, 23);
            lblNgay.TabIndex = 19;
            lblNgay.Text = "Ngày";
            // 
            // dtpNgay
            // 
            dtpNgay.CustomFormat = "dd/MM/yyyy";
            dtpNgay.Format = DateTimePickerFormat.Custom;
            dtpNgay.Location = new Point(16, 196);
            dtpNgay.Name = "dtpNgay";
            dtpNgay.Size = new Size(150, 30);
            dtpNgay.TabIndex = 20;
            // 
            // lblGio
            // 
            lblGio.AutoSize = true;
            lblGio.ForeColor = Color.FromArgb(90, 90, 90);
            lblGio.Location = new Point(176, 174);
            lblGio.Name = "lblGio";
            lblGio.Size = new Size(100, 23);
            lblGio.TabIndex = 21;
            lblGio.Text = "Giờ";
            // 
            // dtpGio
            // 
            dtpGio.CustomFormat = "HH:mm";
            dtpGio.Format = DateTimePickerFormat.Custom;
            dtpGio.Location = new Point(176, 196);
            dtpGio.Name = "dtpGio";
            dtpGio.ShowUpDown = true;
            dtpGio.Size = new Size(150, 30);
            dtpGio.TabIndex = 22;
            // 
            // lblSoNguoi
            // 
            lblSoNguoi.AutoSize = true;
            lblSoNguoi.ForeColor = Color.FromArgb(90, 90, 90);
            lblSoNguoi.Location = new Point(16, 236);
            lblSoNguoi.Name = "lblSoNguoi";
            lblSoNguoi.Size = new Size(100, 23);
            lblSoNguoi.TabIndex = 23;
            lblSoNguoi.Text = "Số người";
            // 
            // nudSoNguoi
            // 
            nudSoNguoi.Location = new Point(16, 258);
            nudSoNguoi.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudSoNguoi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoNguoi.Name = "nudSoNguoi";
            nudSoNguoi.Size = new Size(150, 30);
            nudSoNguoi.TabIndex = 24;
            nudSoNguoi.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblKhuVucDat
            // 
            lblKhuVucDat.AutoSize = true;
            lblKhuVucDat.ForeColor = Color.FromArgb(90, 90, 90);
            lblKhuVucDat.Location = new Point(176, 236);
            lblKhuVucDat.Name = "lblKhuVucDat";
            lblKhuVucDat.Size = new Size(100, 23);
            lblKhuVucDat.TabIndex = 25;
            lblKhuVucDat.Text = "Khu vực";
            // 
            // cboKhuVucDat
            // 
            cboKhuVucDat.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhuVucDat.FormattingEnabled = true;
            cboKhuVucDat.Location = new Point(176, 258);
            cboKhuVucDat.Name = "cboKhuVucDat";
            cboKhuVucDat.Size = new Size(150, 31);
            cboKhuVucDat.TabIndex = 26;
            // 
            // lblBan
            // 
            lblBan.AutoSize = true;
            lblBan.ForeColor = Color.FromArgb(90, 90, 90);
            lblBan.Location = new Point(16, 298);
            lblBan.Name = "lblBan";
            lblBan.Size = new Size(100, 23);
            lblBan.TabIndex = 27;
            lblBan.Text = "Bàn";
            // 
            // cboBan
            // 
            cboBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBan.FormattingEnabled = true;
            cboBan.Location = new Point(16, 320);
            cboBan.Name = "cboBan";
            cboBan.Size = new Size(310, 31);
            cboBan.TabIndex = 28;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.ForeColor = Color.FromArgb(90, 90, 90);
            lblGhiChu.Location = new Point(16, 360);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(100, 23);
            lblGhiChu.TabIndex = 29;
            lblGhiChu.Text = "Ghi chú";
            // 
            // txtGhiChu
            // 
            txtGhiChu.BorderStyle = BorderStyle.FixedSingle;
            txtGhiChu.Location = new Point(16, 382);
            txtGhiChu.MaxLength = 200;
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(310, 70);
            txtGhiChu.TabIndex = 30;
            // 
            // btnDatBan
            // 
            btnDatBan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDatBan.BackColor = Color.FromArgb(46, 125, 80);
            btnDatBan.Cursor = Cursors.Hand;
            btnDatBan.FlatStyle = FlatStyle.Flat;
            btnDatBan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDatBan.ForeColor = Color.White;
            btnDatBan.Location = new Point(16, 516);
            btnDatBan.Name = "btnDatBan";
            btnDatBan.Size = new Size(150, 38);
            btnDatBan.TabIndex = 31;
            btnDatBan.Text = "Đặt bàn";
            btnDatBan.UseVisualStyleBackColor = false;
            btnDatBan.FlatAppearance.BorderSize = 0;
            btnDatBan.Click += btnDatBan_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSua.BackColor = Color.FromArgb(31, 94, 168);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(176, 516);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(150, 38);
            btnSua.TabIndex = 32;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.Click += btnSua_Click;
            // 
            // btnNhanBan
            // 
            btnNhanBan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnNhanBan.BackColor = Color.FromArgb(243, 156, 74);
            btnNhanBan.Cursor = Cursors.Hand;
            btnNhanBan.FlatStyle = FlatStyle.Flat;
            btnNhanBan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNhanBan.ForeColor = Color.FromArgb(40, 20, 20);
            btnNhanBan.Location = new Point(16, 562);
            btnNhanBan.Name = "btnNhanBan";
            btnNhanBan.Size = new Size(98, 38);
            btnNhanBan.TabIndex = 33;
            btnNhanBan.Text = "Nhận bàn";
            btnNhanBan.UseVisualStyleBackColor = false;
            btnNhanBan.FlatAppearance.BorderSize = 0;
            btnNhanBan.Click += btnNhanBan_Click;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnHuy.BackColor = Color.FromArgb(192, 57, 43);
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(120, 562);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(100, 38);
            btnHuy.TabIndex = 34;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLamMoi.BackColor = Color.FromArgb(232, 223, 208);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.FromArgb(40, 20, 20);
            btnLamMoi.Location = new Point(226, 562);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 38);
            btnLamMoi.TabIndex = 35;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // frmDatBan
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 247, 237);
            ClientSize = new Size(1042, 713);
            Controls.Add(txtTim);
            Controls.Add(cboKhuVuc);
            Controls.Add(pnlSoDo);
            Controls.Add(pnlMauTrong);
            Controls.Add(lblTrong);
            Controls.Add(pnlMauDaDat);
            Controls.Add(lblDaDat);
            Controls.Add(pnlMauDangDung);
            Controls.Add(lblDangDung);
            Controls.Add(dgvDatBan);
            Controls.Add(pnlThongTin);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10.2F);
            Name = "frmDatBan";
            Text = "Đặt bàn";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSoDo.ResumeLayout(false);
            pnlSoDo.PerformLayout();
            pnlThongTin.ResumeLayout(false);
            pnlThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoNguoi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private TextBox txtTim;
        private ComboBox cboKhuVuc;
        private Panel pnlSoDo;
        private FlowLayoutPanel flpBan;
        private Panel pnlMauTrong;
        private Label lblTrong;
        private Panel pnlMauDaDat;
        private Label lblDaDat;
        private Panel pnlMauDangDung;
        private Label lblDangDung;
        private DataGridView dgvDatBan;
        private Panel pnlThongTin;
        private Label lblThongTin;
        private Label lblTenKhach;
        private TextBox txtTenKhach;
        private Label lblSdt;
        private TextBox txtSdt;
        private Label lblNgay;
        private DateTimePicker dtpNgay;
        private Label lblGio;
        private DateTimePicker dtpGio;
        private Label lblSoNguoi;
        private NumericUpDown nudSoNguoi;
        private Label lblKhuVucDat;
        private ComboBox cboKhuVucDat;
        private Label lblBan;
        private ComboBox cboBan;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Button btnDatBan;
        private Button btnSua;
        private Button btnNhanBan;
        private Button btnHuy;
        private Button btnLamMoi;
    }
}
