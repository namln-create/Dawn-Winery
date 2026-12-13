namespace WinFormsApp1
{
    partial class frmMain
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
            pnlSidebar = new Panel();
            btnDangXuat = new Button();
            btnNhanVien = new Button();
            btnKho = new Button();
            btnGoiMon = new Button();
            btnDatBan = new Button();
            btnTrangChu = new Button();
            lblLogo = new Label();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(92, 26, 43);
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Controls.Add(btnNhanVien);
            pnlSidebar.Controls.Add(btnKho);
            pnlSidebar.Controls.Add(btnGoiMon);
            pnlSidebar.Controls.Add(btnDatBan);
            pnlSidebar.Controls.Add(btnTrangChu);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 713);
            pnlSidebar.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.Dock = DockStyle.Top;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 10.8F);
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Location = new Point(0, 358);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Padding = new Padding(20, 0, 0, 0);
            btnDangXuat.Size = new Size(220, 46);
            btnDangXuat.TabIndex = 7;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.Cursor = Cursors.Hand;
            btnNhanVien.Dock = DockStyle.Top;
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = new Font("Segoe UI", 10.8F);
            btnNhanVien.ForeColor = Color.White;
            btnNhanVien.Location = new Point(0, 312);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Padding = new Padding(20, 0, 0, 0);
            btnNhanVien.Size = new Size(220, 46);
            btnNhanVien.TabIndex = 6;
            btnNhanVien.Text = "Nhân viên";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnKho
            // 
            btnKho.Cursor = Cursors.Hand;
            btnKho.Dock = DockStyle.Top;
            btnKho.FlatAppearance.BorderSize = 0;
            btnKho.FlatStyle = FlatStyle.Flat;
            btnKho.Font = new Font("Segoe UI", 10.8F);
            btnKho.ForeColor = Color.White;
            btnKho.Location = new Point(0, 266);
            btnKho.Name = "btnKho";
            btnKho.Padding = new Padding(20, 0, 0, 0);
            btnKho.Size = new Size(220, 46);
            btnKho.TabIndex = 3;
            btnKho.Text = "Kho và thực đơn";
            btnKho.TextAlign = ContentAlignment.MiddleLeft;
            btnKho.UseVisualStyleBackColor = true;
            btnKho.Click += btnKho_Click;
            // 
            // btnGoiMon
            // 
            btnGoiMon.Cursor = Cursors.Hand;
            btnGoiMon.Dock = DockStyle.Top;
            btnGoiMon.FlatAppearance.BorderSize = 0;
            btnGoiMon.FlatStyle = FlatStyle.Flat;
            btnGoiMon.Font = new Font("Segoe UI", 10.8F);
            btnGoiMon.ForeColor = Color.White;
            btnGoiMon.Location = new Point(0, 202);
            btnGoiMon.Name = "btnGoiMon";
            btnGoiMon.Padding = new Padding(20, 0, 0, 0);
            btnGoiMon.Size = new Size(220, 64);
            btnGoiMon.TabIndex = 5;
            btnGoiMon.Text = "Gọi món và thanh toán";
            btnGoiMon.TextAlign = ContentAlignment.MiddleLeft;
            btnGoiMon.UseVisualStyleBackColor = true;
            btnGoiMon.Click += btnGoiMon_Click;
            // 
            // btnDatBan
            // 
            btnDatBan.Cursor = Cursors.Hand;
            btnDatBan.Dock = DockStyle.Top;
            btnDatBan.FlatAppearance.BorderSize = 0;
            btnDatBan.FlatStyle = FlatStyle.Flat;
            btnDatBan.Font = new Font("Segoe UI", 10.8F);
            btnDatBan.ForeColor = Color.White;
            btnDatBan.Location = new Point(0, 156);
            btnDatBan.Name = "btnDatBan";
            btnDatBan.Padding = new Padding(20, 0, 0, 0);
            btnDatBan.Size = new Size(220, 46);
            btnDatBan.TabIndex = 4;
            btnDatBan.Text = "Đặt bàn";
            btnDatBan.TextAlign = ContentAlignment.MiddleLeft;
            btnDatBan.UseVisualStyleBackColor = true;
            btnDatBan.Click += btnDatBan_Click;
            // 
            // btnTrangChu
            // 
            btnTrangChu.Cursor = Cursors.Hand;
            btnTrangChu.Dock = DockStyle.Top;
            btnTrangChu.FlatAppearance.BorderSize = 0;
            btnTrangChu.FlatStyle = FlatStyle.Flat;
            btnTrangChu.Font = new Font("Segoe UI", 10.8F);
            btnTrangChu.ForeColor = Color.White;
            btnTrangChu.Location = new Point(0, 110);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Padding = new Padding(20, 0, 0, 0);
            btnTrangChu.Size = new Size(220, 46);
            btnTrangChu.TabIndex = 2;
            btnTrangChu.Text = "Trang chủ";
            btnTrangChu.TextAlign = ContentAlignment.MiddleLeft;
            btnTrangChu.UseVisualStyleBackColor = true;
            btnTrangChu.Click += btnTrangChu_Click;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(243, 156, 74);
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(220, 110);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "D A W N";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(220, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1042, 713);
            pnlContent.TabIndex = 1;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 247, 237);
            ClientSize = new Size(1262, 713);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DAWN";
            pnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblLogo;
        private Button btnDangXuat;
        private Button btnNhanVien;
        private Button btnGoiMon;
        private Button btnDatBan;
        private Button btnKho;
        private Button btnTrangChu;
        private Panel pnlContent;
    }
}