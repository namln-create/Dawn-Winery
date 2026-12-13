namespace WinFormsApp1
{
    partial class frmGoiMon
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
            txtTimMon = new TextBox();
            rdoTatCa = new RadioButton();
            rdoVang = new RadioButton();
            rdoManh = new RadioButton();
            rdoNham = new RadioButton();
            rdoKhac = new RadioButton();
            flpThucDon = new FlowLayoutPanel();
            pnlDon = new Panel();
            cboBan = new ComboBox();
            dgvGioHang = new DataGridView();
            lblSL = new Label();
            nudSL = new NumericUpDown();
            btnCapNhat = new Button();
            btnXoaMon = new Button();
            lblTamTinhCap = new Label();
            lblTamTinh = new Label();
            lblGiamGiaCap = new Label();
            nudGiamGia = new NumericUpDown();
            lblThanhToanCap = new Label();
            lblTongTien = new Label();
            cboPhuongThuc = new ComboBox();
            btnThanhToan = new Button();
            btnLuuDon = new Button();
            btnHuyDon = new Button();
            pnlHeader.SuspendLayout();
            pnlDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSL).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGiamGia).BeginInit();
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
            lblTitle.Size = new Size(385, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "GỌI MÓN VÀ THANH TOÁN";
            // 
            // txtTimMon
            // 
            txtTimMon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimMon.Location = new Point(20, 80);
            txtTimMon.Name = "txtTimMon";
            txtTimMon.PlaceholderText = "Tìm món / rượu...";
            txtTimMon.Size = new Size(620, 30);
            txtTimMon.TabIndex = 2;
            // 
            // rdoTatCa
            // 
            rdoTatCa.Appearance = Appearance.Button;
            rdoTatCa.BackColor = Color.White;
            rdoTatCa.Checked = true;
            rdoTatCa.Cursor = Cursors.Hand;
            rdoTatCa.FlatStyle = FlatStyle.Flat;
            rdoTatCa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoTatCa.ForeColor = Color.White;
            rdoTatCa.Location = new Point(20, 120);
            rdoTatCa.Name = "rdoTatCa";
            rdoTatCa.Size = new Size(90, 34);
            rdoTatCa.TabIndex = 3;
            rdoTatCa.TabStop = true;
            rdoTatCa.Text = "Tất cả";
            rdoTatCa.TextAlign = ContentAlignment.MiddleCenter;
            rdoTatCa.UseVisualStyleBackColor = false;
            rdoTatCa.FlatAppearance.BorderSize = 0;
            rdoTatCa.FlatAppearance.CheckedBackColor = Color.FromArgb(92, 26, 43);
            // 
            // rdoVang
            // 
            rdoVang.Appearance = Appearance.Button;
            rdoVang.BackColor = Color.White;
            rdoVang.Cursor = Cursors.Hand;
            rdoVang.FlatStyle = FlatStyle.Flat;
            rdoVang.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoVang.ForeColor = Color.FromArgb(92, 26, 43);
            rdoVang.Location = new Point(114, 120);
            rdoVang.Name = "rdoVang";
            rdoVang.Size = new Size(116, 34);
            rdoVang.TabIndex = 4;
            rdoVang.Text = "Rượu vang";
            rdoVang.TextAlign = ContentAlignment.MiddleCenter;
            rdoVang.UseVisualStyleBackColor = false;
            rdoVang.FlatAppearance.BorderSize = 0;
            rdoVang.FlatAppearance.CheckedBackColor = Color.FromArgb(92, 26, 43);
            // 
            // rdoManh
            // 
            rdoManh.Appearance = Appearance.Button;
            rdoManh.BackColor = Color.White;
            rdoManh.Cursor = Cursors.Hand;
            rdoManh.FlatStyle = FlatStyle.Flat;
            rdoManh.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoManh.ForeColor = Color.FromArgb(92, 26, 43);
            rdoManh.Location = new Point(234, 120);
            rdoManh.Name = "rdoManh";
            rdoManh.Size = new Size(120, 34);
            rdoManh.TabIndex = 5;
            rdoManh.Text = "Rượu mạnh";
            rdoManh.TextAlign = ContentAlignment.MiddleCenter;
            rdoManh.UseVisualStyleBackColor = false;
            rdoManh.FlatAppearance.BorderSize = 0;
            rdoManh.FlatAppearance.CheckedBackColor = Color.FromArgb(92, 26, 43);
            // 
            // rdoNham
            // 
            rdoNham.Appearance = Appearance.Button;
            rdoNham.BackColor = Color.White;
            rdoNham.Cursor = Cursors.Hand;
            rdoNham.FlatStyle = FlatStyle.Flat;
            rdoNham.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoNham.ForeColor = Color.FromArgb(92, 26, 43);
            rdoNham.Location = new Point(358, 120);
            rdoNham.Name = "rdoNham";
            rdoNham.Size = new Size(116, 34);
            rdoNham.TabIndex = 6;
            rdoNham.Text = "Món nhắm";
            rdoNham.TextAlign = ContentAlignment.MiddleCenter;
            rdoNham.UseVisualStyleBackColor = false;
            rdoNham.FlatAppearance.BorderSize = 0;
            rdoNham.FlatAppearance.CheckedBackColor = Color.FromArgb(92, 26, 43);
            // 
            // rdoKhac
            // 
            rdoKhac.Appearance = Appearance.Button;
            rdoKhac.BackColor = Color.White;
            rdoKhac.Cursor = Cursors.Hand;
            rdoKhac.FlatStyle = FlatStyle.Flat;
            rdoKhac.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoKhac.ForeColor = Color.FromArgb(92, 26, 43);
            rdoKhac.Location = new Point(478, 120);
            rdoKhac.Name = "rdoKhac";
            rdoKhac.Size = new Size(142, 34);
            rdoKhac.TabIndex = 7;
            rdoKhac.Text = "Đồ uống khác";
            rdoKhac.TextAlign = ContentAlignment.MiddleCenter;
            rdoKhac.UseVisualStyleBackColor = false;
            rdoKhac.FlatAppearance.BorderSize = 0;
            rdoKhac.FlatAppearance.CheckedBackColor = Color.FromArgb(92, 26, 43);
            // 
            // flpThucDon
            // 
            flpThucDon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpThucDon.AutoScroll = true;
            flpThucDon.BackColor = Color.FromArgb(255, 247, 237);
            flpThucDon.Location = new Point(20, 164);
            flpThucDon.Name = "flpThucDon";
            flpThucDon.Size = new Size(620, 529);
            flpThucDon.TabIndex = 8;
            // 
            // pnlDon
            // 
            pnlDon.Controls.Add(cboBan);
            pnlDon.Controls.Add(dgvGioHang);
            pnlDon.Controls.Add(lblSL);
            pnlDon.Controls.Add(nudSL);
            pnlDon.Controls.Add(btnCapNhat);
            pnlDon.Controls.Add(btnXoaMon);
            pnlDon.Controls.Add(lblTamTinhCap);
            pnlDon.Controls.Add(lblTamTinh);
            pnlDon.Controls.Add(lblGiamGiaCap);
            pnlDon.Controls.Add(nudGiamGia);
            pnlDon.Controls.Add(lblThanhToanCap);
            pnlDon.Controls.Add(lblTongTien);
            pnlDon.Controls.Add(cboPhuongThuc);
            pnlDon.Controls.Add(btnThanhToan);
            pnlDon.Controls.Add(btnLuuDon);
            pnlDon.Controls.Add(btnHuyDon);
            pnlDon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlDon.BackColor = Color.White;
            pnlDon.Location = new Point(660, 80);
            pnlDon.Name = "pnlDon";
            pnlDon.Size = new Size(362, 613);
            pnlDon.TabIndex = 9;
            // 
            // cboBan
            // 
            cboBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBan.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cboBan.FormattingEnabled = true;
            cboBan.Location = new Point(16, 16);
            cboBan.Name = "cboBan";
            cboBan.Size = new Size(330, 33);
            cboBan.TabIndex = 10;
            // 
            // dgvGioHang
            // 
            dgvGioHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGioHang.Location = new Point(16, 58);
            dgvGioHang.Name = "dgvGioHang";
            dgvGioHang.RowHeadersWidth = 51;
            dgvGioHang.Size = new Size(330, 240);
            dgvGioHang.TabIndex = 11;
            // 
            // lblSL
            // 
            lblSL.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSL.AutoSize = true;
            lblSL.Location = new Point(16, 316);
            lblSL.Name = "lblSL";
            lblSL.Size = new Size(27, 23);
            lblSL.TabIndex = 12;
            lblSL.Text = "SL";
            // 
            // nudSL
            // 
            nudSL.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            nudSL.Location = new Point(46, 312);
            nudSL.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudSL.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSL.Name = "nudSL";
            nudSL.Size = new Size(70, 30);
            nudSL.TabIndex = 13;
            nudSL.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnCapNhat
            // 
            btnCapNhat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCapNhat.BackColor = Color.FromArgb(31, 94, 168);
            btnCapNhat.Cursor = Cursors.Hand;
            btnCapNhat.FlatStyle = FlatStyle.Flat;
            btnCapNhat.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.Location = new Point(124, 310);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(104, 34);
            btnCapNhat.TabIndex = 14;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.FlatAppearance.BorderSize = 0;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnXoaMon
            // 
            btnXoaMon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXoaMon.BackColor = Color.FromArgb(192, 57, 43);
            btnXoaMon.Cursor = Cursors.Hand;
            btnXoaMon.FlatStyle = FlatStyle.Flat;
            btnXoaMon.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaMon.ForeColor = Color.White;
            btnXoaMon.Location = new Point(234, 310);
            btnXoaMon.Name = "btnXoaMon";
            btnXoaMon.Size = new Size(112, 34);
            btnXoaMon.TabIndex = 15;
            btnXoaMon.Text = "Xóa món";
            btnXoaMon.UseVisualStyleBackColor = false;
            btnXoaMon.FlatAppearance.BorderSize = 0;
            btnXoaMon.Click += btnXoaMon_Click;
            // 
            // lblTamTinhCap
            // 
            lblTamTinhCap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTamTinhCap.AutoSize = true;
            lblTamTinhCap.Location = new Point(16, 360);
            lblTamTinhCap.Name = "lblTamTinhCap";
            lblTamTinhCap.Size = new Size(78, 23);
            lblTamTinhCap.TabIndex = 16;
            lblTamTinhCap.Text = "Tạm tính";
            // 
            // lblTamTinh
            // 
            lblTamTinh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTamTinh.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTamTinh.ForeColor = Color.FromArgb(40, 20, 20);
            lblTamTinh.Location = new Point(166, 356);
            lblTamTinh.Name = "lblTamTinh";
            lblTamTinh.Size = new Size(180, 28);
            lblTamTinh.TabIndex = 17;
            lblTamTinh.Text = "0 đ";
            lblTamTinh.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGiamGiaCap
            // 
            lblGiamGiaCap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblGiamGiaCap.AutoSize = true;
            lblGiamGiaCap.Location = new Point(16, 398);
            lblGiamGiaCap.Name = "lblGiamGiaCap";
            lblGiamGiaCap.Size = new Size(107, 23);
            lblGiamGiaCap.TabIndex = 18;
            lblGiamGiaCap.Text = "Giảm giá (%)";
            // 
            // nudGiamGia
            // 
            nudGiamGia.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            nudGiamGia.Location = new Point(266, 394);
            nudGiamGia.Name = "nudGiamGia";
            nudGiamGia.Size = new Size(80, 30);
            nudGiamGia.TabIndex = 19;
            // 
            // lblThanhToanCap
            // 
            lblThanhToanCap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblThanhToanCap.AutoSize = true;
            lblThanhToanCap.Location = new Point(16, 442);
            lblThanhToanCap.Name = "lblThanhToanCap";
            lblThanhToanCap.Size = new Size(98, 23);
            lblThanhToanCap.TabIndex = 20;
            lblThanhToanCap.Text = "Thanh toán";
            // 
            // lblTongTien
            // 
            lblTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongTien.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongTien.ForeColor = Color.FromArgb(92, 26, 43);
            lblTongTien.Location = new Point(139, 432);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(207, 40);
            lblTongTien.TabIndex = 21;
            lblTongTien.Text = "0 đ";
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboPhuongThuc
            // 
            cboPhuongThuc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cboPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhuongThuc.FormattingEnabled = true;
            cboPhuongThuc.Location = new Point(16, 480);
            cboPhuongThuc.Name = "cboPhuongThuc";
            cboPhuongThuc.Size = new Size(330, 31);
            cboPhuongThuc.TabIndex = 22;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnThanhToan.BackColor = Color.FromArgb(46, 125, 80);
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(16, 520);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(330, 44);
            btnThanhToan.TabIndex = 23;
            btnThanhToan.Text = "THANH TOÁN";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // btnLuuDon
            // 
            btnLuuDon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLuuDon.BackColor = Color.FromArgb(232, 223, 208);
            btnLuuDon.Cursor = Cursors.Hand;
            btnLuuDon.FlatStyle = FlatStyle.Flat;
            btnLuuDon.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuuDon.ForeColor = Color.FromArgb(40, 20, 20);
            btnLuuDon.Location = new Point(16, 570);
            btnLuuDon.Name = "btnLuuDon";
            btnLuuDon.Size = new Size(162, 34);
            btnLuuDon.TabIndex = 24;
            btnLuuDon.Text = "Lưu đơn";
            btnLuuDon.UseVisualStyleBackColor = false;
            btnLuuDon.FlatAppearance.BorderSize = 0;
            btnLuuDon.Click += btnLuuDon_Click;
            // 
            // btnHuyDon
            // 
            btnHuyDon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnHuyDon.BackColor = Color.FromArgb(192, 57, 43);
            btnHuyDon.Cursor = Cursors.Hand;
            btnHuyDon.FlatStyle = FlatStyle.Flat;
            btnHuyDon.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuyDon.ForeColor = Color.White;
            btnHuyDon.Location = new Point(184, 570);
            btnHuyDon.Name = "btnHuyDon";
            btnHuyDon.Size = new Size(162, 34);
            btnHuyDon.TabIndex = 25;
            btnHuyDon.Text = "Hủy đơn";
            btnHuyDon.UseVisualStyleBackColor = false;
            btnHuyDon.FlatAppearance.BorderSize = 0;
            btnHuyDon.Click += btnHuyDon_Click;
            // 
            // frmGoiMon
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 247, 237);
            ClientSize = new Size(1042, 713);
            Controls.Add(txtTimMon);
            Controls.Add(rdoTatCa);
            Controls.Add(rdoVang);
            Controls.Add(rdoManh);
            Controls.Add(rdoNham);
            Controls.Add(rdoKhac);
            Controls.Add(flpThucDon);
            Controls.Add(pnlDon);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10.2F);
            Name = "frmGoiMon";
            Text = "Gọi món và thanh toán";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDon.ResumeLayout(false);
            pnlDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSL).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGiamGia).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private TextBox txtTimMon;
        private RadioButton rdoTatCa;
        private RadioButton rdoVang;
        private RadioButton rdoManh;
        private RadioButton rdoNham;
        private RadioButton rdoKhac;
        private FlowLayoutPanel flpThucDon;
        private Panel pnlDon;
        private ComboBox cboBan;
        private DataGridView dgvGioHang;
        private Label lblSL;
        private NumericUpDown nudSL;
        private Button btnCapNhat;
        private Button btnXoaMon;
        private Label lblTamTinhCap;
        private Label lblTamTinh;
        private Label lblGiamGiaCap;
        private NumericUpDown nudGiamGia;
        private Label lblThanhToanCap;
        private Label lblTongTien;
        private ComboBox cboPhuongThuc;
        private Button btnThanhToan;
        private Button btnLuuDon;
        private Button btnHuyDon;
    }
}
