namespace WinFormsApp1
{
    partial class frmBaoCao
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
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            pnlTieuDe = new Panel();
            lblKhoang = new Label();
            lblTieuDe = new Label();
            pnlLoc = new Panel();
            btnXem = new Button();
            cboLoai = new ComboBox();
            dtpDenNgay = new DateTimePicker();
            dtpTuNgay = new DateTimePicker();
            lblLoai = new Label();
            lblDenNgay = new Label();
            lblTuNgay = new Label();
            pnlThe = new Panel();
            pnlThe4 = new Panel();
            lblTenBanChay = new Label();
            lblBanChay = new Label();
            pnlThe3 = new Panel();
            lblTenTrungBinh = new Label();
            lblTrungBinh = new Label();
            pnlThe2 = new Panel();
            lblTenSoDon = new Label();
            lblSoDon = new Label();
            pnlThe1 = new Panel();
            lblTenDoanhThu = new Label();
            lblTongDoanhThu = new Label();
            pnlDuoi = new Panel();
            dgvBaoCao = new DataGridView();
            btnXuat = new Button();
            btnDong = new Button();
            colMaDon = new DataGridViewTextBoxColumn();
            colNgay = new DataGridViewTextBoxColumn();
            colBan = new DataGridViewTextBoxColumn();
            colNhanVien = new DataGridViewTextBoxColumn();
            colSoMon = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            pnlTieuDe.SuspendLayout();
            pnlLoc.SuspendLayout();
            pnlThe.SuspendLayout();
            pnlThe4.SuspendLayout();
            pnlThe3.SuspendLayout();
            pnlThe2.SuspendLayout();
            pnlThe1.SuspendLayout();
            pnlDuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.BackColor = Color.Transparent;
            pnlTieuDe.Controls.Add(lblKhoang);
            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Dock = DockStyle.Top;
            pnlTieuDe.Location = new Point(0, 0);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(982, 60);
            pnlTieuDe.TabIndex = 0;
            // 
            // lblKhoang
            // 
            lblKhoang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblKhoang.AutoSize = true;
            lblKhoang.BackColor = Color.Transparent;
            lblKhoang.ForeColor = SystemColors.WindowFrame;
            lblKhoang.Location = new Point(750, 22);
            lblKhoang.Name = "lblKhoang";
            lblKhoang.Size = new Size(199, 23);
            lblKhoang.TabIndex = 1;
            lblKhoang.Text = "11/12/2026 - 17/12/2026";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(92, 26, 43);
            lblTieuDe.Location = new Point(24, 8);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(388, 46);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "BÁO CÁO DOANH THU";
            // 
            // pnlLoc
            // 
            pnlLoc.Controls.Add(btnXem);
            pnlLoc.Controls.Add(cboLoai);
            pnlLoc.Controls.Add(dtpDenNgay);
            pnlLoc.Controls.Add(dtpTuNgay);
            pnlLoc.Controls.Add(lblLoai);
            pnlLoc.Controls.Add(lblDenNgay);
            pnlLoc.Controls.Add(lblTuNgay);
            pnlLoc.Dock = DockStyle.Top;
            pnlLoc.Location = new Point(0, 60);
            pnlLoc.Name = "pnlLoc";
            pnlLoc.Size = new Size(982, 56);
            pnlLoc.TabIndex = 1;
            // 
            // btnXem
            // 
            btnXem.BackColor = Color.FromArgb(244, 157, 72);
            btnXem.FlatAppearance.BorderSize = 0;
            btnXem.FlatStyle = FlatStyle.Flat;
            btnXem.Location = new Point(594, 22);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(100, 34);
            btnXem.TabIndex = 6;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = false;
            btnXem.Click += btnXem_Click;
            // 
            // cboLoai
            // 
            cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoai.FormattingEnabled = true;
            cboLoai.Items.AddRange(new object[] { "Doanh thu theo ngày", "Món bán chạy", "Rượu sắp hết" });
            cboLoai.Location = new Point(344, 24);
            cboLoai.Name = "cboLoai";
            cboLoai.Size = new Size(230, 31);
            cboLoai.TabIndex = 5;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(184, 24);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(140, 30);
            dtpDenNgay.TabIndex = 4;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(24, 24);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(140, 30);
            dtpTuNgay.TabIndex = 3;
            // 
            // lblLoai
            // 
            lblLoai.AutoSize = true;
            lblLoai.Location = new Point(344, 4);
            lblLoai.Name = "lblLoai";
            lblLoai.Size = new Size(107, 23);
            lblLoai.TabIndex = 2;
            lblLoai.Text = "Loại báo cáo";
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Location = new Point(184, 4);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(83, 23);
            lblDenNgay.TabIndex = 1;
            lblDenNgay.Text = "Đến ngày";
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Location = new Point(24, 4);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(71, 23);
            lblTuNgay.TabIndex = 0;
            lblTuNgay.Text = "Từ ngày";
            // 
            // pnlThe
            // 
            pnlThe.Controls.Add(pnlThe4);
            pnlThe.Controls.Add(pnlThe3);
            pnlThe.Controls.Add(pnlThe2);
            pnlThe.Controls.Add(pnlThe1);
            pnlThe.Dock = DockStyle.Top;
            pnlThe.Location = new Point(0, 116);
            pnlThe.Name = "pnlThe";
            pnlThe.Size = new Size(982, 100);
            pnlThe.TabIndex = 2;
            // 
            // pnlThe4
            // 
            pnlThe4.BackColor = Color.White;
            pnlThe4.Controls.Add(lblTenBanChay);
            pnlThe4.Controls.Add(lblBanChay);
            pnlThe4.Location = new Point(735, 10);
            pnlThe4.Name = "pnlThe4";
            pnlThe4.Size = new Size(225, 80);
            pnlThe4.TabIndex = 3;
            // 
            // lblTenBanChay
            // 
            lblTenBanChay.AutoSize = true;
            lblTenBanChay.ForeColor = SystemColors.WindowFrame;
            lblTenBanChay.Location = new Point(16, 46);
            lblTenBanChay.Name = "lblTenBanChay";
            lblTenBanChay.Size = new Size(196, 23);
            lblTenBanChay.TabIndex = 1;
            lblTenBanChay.Text = "Bàn doanh thu cao nhất";
            // 
            // lblBanChay
            // 
            lblBanChay.AutoSize = true;
            lblBanChay.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblBanChay.ForeColor = Color.FromArgb(92, 26, 43);
            lblBanChay.Location = new Point(16, 8);
            lblBanChay.Name = "lblBanChay";
            lblBanChay.Size = new Size(28, 38);
            lblBanChay.TabIndex = 0;
            lblBanChay.Text = "-";
            // 
            // pnlThe3
            // 
            pnlThe3.BackColor = Color.White;
            pnlThe3.Controls.Add(lblTenTrungBinh);
            pnlThe3.Controls.Add(lblTrungBinh);
            pnlThe3.Location = new Point(498, 10);
            pnlThe3.Name = "pnlThe3";
            pnlThe3.Size = new Size(225, 80);
            pnlThe3.TabIndex = 2;
            // 
            // lblTenTrungBinh
            // 
            lblTenTrungBinh.AutoSize = true;
            lblTenTrungBinh.ForeColor = SystemColors.WindowFrame;
            lblTenTrungBinh.Location = new Point(16, 46);
            lblTenTrungBinh.Name = "lblTenTrungBinh";
            lblTenTrungBinh.Size = new Size(140, 23);
            lblTenTrungBinh.TabIndex = 1;
            lblTenTrungBinh.Text = "Trung bình / đơn";
            // 
            // lblTrungBinh
            // 
            lblTrungBinh.AutoSize = true;
            lblTrungBinh.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblTrungBinh.ForeColor = Color.FromArgb(92, 26, 43);
            lblTrungBinh.Location = new Point(16, 8);
            lblTrungBinh.Name = "lblTrungBinh";
            lblTrungBinh.Size = new Size(59, 38);
            lblTrungBinh.TabIndex = 0;
            lblTrungBinh.Text = "0 đ";
            // 
            // pnlThe2
            // 
            pnlThe2.BackColor = Color.White;
            pnlThe2.Controls.Add(lblTenSoDon);
            pnlThe2.Controls.Add(lblSoDon);
            pnlThe2.Location = new Point(261, 10);
            pnlThe2.Name = "pnlThe2";
            pnlThe2.Size = new Size(225, 80);
            pnlThe2.TabIndex = 1;
            // 
            // lblTenSoDon
            // 
            lblTenSoDon.AutoSize = true;
            lblTenSoDon.ForeColor = SystemColors.WindowFrame;
            lblTenSoDon.Location = new Point(16, 46);
            lblTenSoDon.Name = "lblTenSoDon";
            lblTenSoDon.Size = new Size(64, 23);
            lblTenSoDon.TabIndex = 1;
            lblTenSoDon.Text = "Số đơn";
            // 
            // lblSoDon
            // 
            lblSoDon.AutoSize = true;
            lblSoDon.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblSoDon.ForeColor = Color.FromArgb(92, 26, 43);
            lblSoDon.Location = new Point(16, 8);
            lblSoDon.Name = "lblSoDon";
            lblSoDon.Size = new Size(33, 38);
            lblSoDon.TabIndex = 0;
            lblSoDon.Text = "0";
            // 
            // pnlThe1
            // 
            pnlThe1.BackColor = Color.White;
            pnlThe1.Controls.Add(lblTenDoanhThu);
            pnlThe1.Controls.Add(lblTongDoanhThu);
            pnlThe1.Location = new Point(24, 10);
            pnlThe1.Name = "pnlThe1";
            pnlThe1.Size = new Size(225, 80);
            pnlThe1.TabIndex = 0;
            // 
            // lblTenDoanhThu
            // 
            lblTenDoanhThu.AutoSize = true;
            lblTenDoanhThu.ForeColor = SystemColors.WindowFrame;
            lblTenDoanhThu.Location = new Point(16, 46);
            lblTenDoanhThu.Name = "lblTenDoanhThu";
            lblTenDoanhThu.Size = new Size(134, 23);
            lblTenDoanhThu.TabIndex = 1;
            lblTenDoanhThu.Text = "Tổng doanh thu";
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.AutoSize = true;
            lblTongDoanhThu.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblTongDoanhThu.ForeColor = Color.FromArgb(92, 26, 43);
            lblTongDoanhThu.Location = new Point(16, 8);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(59, 38);
            lblTongDoanhThu.TabIndex = 0;
            lblTongDoanhThu.Text = "0 đ";
            // 
            // pnlDuoi
            // 
            pnlDuoi.Controls.Add(btnDong);
            pnlDuoi.Controls.Add(btnXuat);
            pnlDuoi.Dock = DockStyle.Bottom;
            pnlDuoi.Location = new Point(0, 547);
            pnlDuoi.Name = "pnlDuoi";
            pnlDuoi.Size = new Size(982, 56);
            pnlDuoi.TabIndex = 3;
            // 
            // dgvBaoCao
            // 
            dgvBaoCao.AllowUserToAddRows = false;
            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBaoCao.BackgroundColor = Color.White;
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = Color.FromArgb(92, 26, 43);
            dataGridViewCellStyle17.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle17.ForeColor = Color.White;
            dataGridViewCellStyle17.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = DataGridViewTriState.True;
            dgvBaoCao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            dgvBaoCao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBaoCao.Columns.AddRange(new DataGridViewColumn[] { colMaDon, colNgay, colBan, colNhanVien, colSoMon, colTongTien });
            dgvBaoCao.Dock = DockStyle.Fill;
            dgvBaoCao.EnableHeadersVisualStyles = false;
            dgvBaoCao.Location = new Point(0, 216);
            dgvBaoCao.Name = "dgvBaoCao";
            dgvBaoCao.ReadOnly = true;
            dgvBaoCao.RowHeadersVisible = false;
            dgvBaoCao.RowHeadersWidth = 51;
            dgvBaoCao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBaoCao.Size = new Size(982, 331);
            dgvBaoCao.TabIndex = 4;
            // 
            // btnXuat
            // 
            btnXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXuat.BackColor = Color.FromArgb(235, 224, 208);
            btnXuat.FlatAppearance.BorderSize = 0;
            btnXuat.FlatStyle = FlatStyle.Flat;
            btnXuat.ForeColor = Color.Black;
            btnXuat.Location = new Point(728, 9);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(120, 38);
            btnXuat.TabIndex = 0;
            btnXuat.Text = "Xuất Excel";
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnDong
            // 
            btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDong.BackColor = Color.FromArgb(192, 57, 43);
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(860, 9);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(100, 38);
            btnDong.TabIndex = 1;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // colMaDon
            // 
            colMaDon.FillWeight = 70F;
            colMaDon.HeaderText = "Mã đơn";
            colMaDon.MinimumWidth = 6;
            colMaDon.Name = "colMaDon";
            colMaDon.ReadOnly = true;
            // 
            // colNgay
            // 
            dataGridViewCellStyle18.Format = "g";
            dataGridViewCellStyle18.NullValue = null;
            colNgay.DefaultCellStyle = dataGridViewCellStyle18;
            colNgay.HeaderText = "Ngày";
            colNgay.MinimumWidth = 6;
            colNgay.Name = "colNgay";
            colNgay.ReadOnly = true;
            // 
            // colBan
            // 
            colBan.HeaderText = "Bàn";
            colBan.MinimumWidth = 6;
            colBan.Name = "colBan";
            colBan.ReadOnly = true;
            // 
            // colNhanVien
            // 
            colNhanVien.HeaderText = "Nhân Viên";
            colNhanVien.MinimumWidth = 6;
            colNhanVien.Name = "colNhanVien";
            colNhanVien.ReadOnly = true;
            // 
            // colSoMon
            // 
            dataGridViewCellStyle19.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoMon.DefaultCellStyle = dataGridViewCellStyle19;
            colSoMon.FillWeight = 60F;
            colSoMon.HeaderText = "Số món";
            colSoMon.MinimumWidth = 6;
            colSoMon.Name = "colSoMon";
            colSoMon.ReadOnly = true;
            // 
            // colTongTien
            // 
            dataGridViewCellStyle20.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle20.Format = "N0";
            colTongTien.DefaultCellStyle = dataGridViewCellStyle20;
            colTongTien.HeaderText = "Tổng tiền";
            colTongTien.MinimumWidth = 6;
            colTongTien.Name = "colTongTien";
            colTongTien.ReadOnly = true;
            // 
            // frmBaoCao
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 236);
            ClientSize = new Size(982, 603);
            Controls.Add(dgvBaoCao);
            Controls.Add(pnlDuoi);
            Controls.Add(pnlThe);
            Controls.Add(pnlLoc);
            Controls.Add(pnlTieuDe);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmBaoCao";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Báo cáo";
            Load += frmBaoCao_Load;
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            pnlLoc.ResumeLayout(false);
            pnlLoc.PerformLayout();
            pnlThe.ResumeLayout(false);
            pnlThe4.ResumeLayout(false);
            pnlThe4.PerformLayout();
            pnlThe3.ResumeLayout(false);
            pnlThe3.PerformLayout();
            pnlThe2.ResumeLayout(false);
            pnlThe2.PerformLayout();
            pnlThe1.ResumeLayout(false);
            pnlThe1.PerformLayout();
            pnlDuoi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTieuDe;
        private Panel pnlLoc;
        private Panel pnlThe;
        private Panel pnlDuoi;
        private DataGridView dgvBaoCao;
        private Label lblKhoang;
        private Label lblTieuDe;
        private Label lblLoai;
        private Label lblDenNgay;
        private Label lblTuNgay;
        private ComboBox cboLoai;
        private DateTimePicker dtpDenNgay;
        private DateTimePicker dtpTuNgay;
        private Button btnXem;
        private Panel pnlThe4;
        private Panel pnlThe3;
        private Panel pnlThe2;
        private Panel pnlThe1;
        private Label lblTongDoanhThu;
        private Label lblTenBanChay;
        private Label lblBanChay;
        private Label lblTenTrungBinh;
        private Label lblTrungBinh;
        private Label lblTenSoDon;
        private Label lblSoDon;
        private Label lblTenDoanhThu;
        private Button btnDong;
        private Button btnXuat;
        private DataGridViewTextBoxColumn colMaDon;
        private DataGridViewTextBoxColumn colNgay;
        private DataGridViewTextBoxColumn colBan;
        private DataGridViewTextBoxColumn colNhanVien;
        private DataGridViewTextBoxColumn colSoMon;
        private DataGridViewTextBoxColumn colTongTien;
    }
}