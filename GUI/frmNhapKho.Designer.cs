namespace WinFormsApp1
{
    partial class frmNhapKho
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
            lblTieuDe = new Label();
            lblSanPham = new Label();
            lblSoLuong = new Label();
            lblGhiChu = new Label();
            lblGiaNhap = new Label();
            nudGiaNhap = new NumericUpDown();
            nudSoLuong = new NumericUpDown();
            txtGhiChu = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            ((System.ComponentModel.ISupportInitialize)nudGiaNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(92, 26, 43);
            lblTieuDe.Location = new Point(20, 16);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(109, 25);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "NHẬP KHO";
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSanPham.ForeColor = Color.FromArgb(40, 20, 20);
            lblSanPham.Location = new Point(12, 41);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(141, 25);
            lblSanPham.TabIndex = 1;
            lblSanPham.Text = "(tên sản phẩm)";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(20, 84);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(106, 20);
            lblSoLuong.TabIndex = 2;
            lblSoLuong.Text = "Số lượng nhập";
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(20, 146);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(58, 20);
            lblGhiChu.TabIndex = 3;
            lblGhiChu.Text = "Ghi chú";
            // 
            // lblGiaNhap
            // 
            lblGiaNhap.AutoSize = true;
            lblGiaNhap.Location = new Point(196, 84);
            lblGiaNhap.Name = "lblGiaNhap";
            lblGiaNhap.Size = new Size(91, 20);
            lblGiaNhap.TabIndex = 4;
            lblGiaNhap.Text = "Giá nhập (đ)";
            // 
            // nudGiaNhap
            // 
            nudGiaNhap.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            nudGiaNhap.Location = new Point(196, 106);
            nudGiaNhap.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudGiaNhap.Name = "nudGiaNhap";
            nudGiaNhap.Size = new Size(164, 27);
            nudGiaNhap.TabIndex = 5;
            nudGiaNhap.ThousandsSeparator = true;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Location = new Point(20, 106);
            nudSoLuong.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(160, 27);
            nudSoLuong.TabIndex = 6;
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(20, 168);
            txtGhiChu.MaxLength = 200;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(340, 27);
            txtGhiChu.TabIndex = 7;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(243, 156, 74);
            btnLuu.Location = new Point(20, 226);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(165, 40);
            btnLuu.TabIndex = 8;
            btnLuu.Text = "Nhập kho";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(232, 223, 208);
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Location = new Point(195, 226);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(165, 40);
            btnHuy.TabIndex = 9;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // frmNhapKho
            // 
            AcceptButton = btnLuu;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnHuy;
            ClientSize = new Size(389, 282);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(txtGhiChu);
            Controls.Add(nudSoLuong);
            Controls.Add(nudGiaNhap);
            Controls.Add(lblGiaNhap);
            Controls.Add(lblGhiChu);
            Controls.Add(lblSoLuong);
            Controls.Add(lblSanPham);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmNhapKho";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nhập kho";
            ((System.ComponentModel.ISupportInitialize)nudGiaNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblSanPham;
        private Label lblSoLuong;
        private Label lblGhiChu;
        private Label lblGiaNhap;
        private NumericUpDown nudGiaNhap;
        private NumericUpDown nudSoLuong;
        private TextBox txtGhiChu;
        private Button btnLuu;
        private Button btnHuy;
    }
}