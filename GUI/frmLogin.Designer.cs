namespace WinFormsApp1
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            lblSlogan = new Label();
            lblBrand = new Label();
            pnlRight = new Panel();
            btnExit = new Button();
            btnLogin = new Button();
            chkShow = new CheckBox();
            cboRole = new ComboBox();
            lblRole = new Label();
            txtPass = new TextBox();
            lblPass = new Label();
            txtUser = new TextBox();
            lblUser = new Label();
            lblTitle = new Label();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(92, 26, 43);
            pnlLeft.Controls.Add(lblSlogan);
            pnlLeft.Controls.Add(lblBrand);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(500, 573);
            pnlLeft.TabIndex = 0;
            // 
            // lblSlogan
            // 
            lblSlogan.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSlogan.ForeColor = Color.White;
            lblSlogan.Location = new Point(0, 319);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.Size = new Size(500, 40);
            lblSlogan.TabIndex = 0;
            lblSlogan.Text = "Tửu Trang – Rượu ngon đón bình minh";
            lblSlogan.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBrand
            // 
            lblBrand.Font = new Font("Segoe UI", 49.8000031F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrand.ForeColor = Color.FromArgb(243, 156, 74);
            lblBrand.Location = new Point(3, 199);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(500, 120);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "D A W N";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(btnExit);
            pnlRight.Controls.Add(btnLogin);
            pnlRight.Controls.Add(chkShow);
            pnlRight.Controls.Add(cboRole);
            pnlRight.Controls.Add(lblRole);
            pnlRight.Controls.Add(txtPass);
            pnlRight.Controls.Add(lblPass);
            pnlRight.Controls.Add(txtUser);
            pnlRight.Controls.Add(lblUser);
            pnlRight.Controls.Add(lblTitle);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlRight.Location = new Point(500, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(482, 573);
            pnlRight.TabIndex = 1;
            // 
            // btnExit
            // 
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.ForeColor = Color.FromArgb(92, 26, 43);
            btnExit.Location = new Point(167, 486);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(148, 40);
            btnExit.TabIndex = 9;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(243, 156, 74);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.FromArgb(40, 20, 20);
            btnLogin.Location = new Point(60, 430);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(373, 50);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // chkShow
            // 
            chkShow.AutoSize = true;
            chkShow.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShow.Location = new Point(60, 392);
            chkShow.Name = "chkShow";
            chkShow.Size = new Size(149, 29);
            chkShow.TabIndex = 7;
            chkShow.Text = "Hiện mật khẩu";
            chkShow.UseVisualStyleBackColor = true;
            chkShow.CheckedChanged += chkShow_CheckedChanged;
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRole.ForeColor = SystemColors.WindowText;
            cboRole.FormattingEnabled = true;
            cboRole.Items.AddRange(new object[] { "Quản lý", "Thu Ngân", "Phục vụ" });
            cboRole.Location = new Point(60, 338);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(334, 36);
            cboRole.TabIndex = 6;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRole.Location = new Point(60, 310);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(63, 25);
            lblRole.TabIndex = 5;
            lblRole.Text = "Vai trò";
            // 
            // txtPass
            // 
            txtPass.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPass.Location = new Point(60, 253);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(334, 34);
            txtPass.TabIndex = 4;
            txtPass.UseSystemPasswordChar = true;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPass.Location = new Point(60, 225);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(86, 25);
            lblPass.TabIndex = 3;
            lblPass.Text = "Mật khẩu";
            // 
            // txtUser
            // 
            txtUser.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUser.Location = new Point(60, 168);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "Tên đăng nhập";
            txtUser.Size = new Size(334, 34);
            txtUser.TabIndex = 2;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUser.Location = new Point(60, 140);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(129, 25);
            lblUser.TabIndex = 1;
            lblUser.Text = "Tên đăng nhập";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(92, 26, 43);
            lblTitle.Location = new Point(60, 60);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(313, 62);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG NHẬP";
            // 
            // frmLogin
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 247, 237);
            ClientSize = new Size(982, 573);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Tửu trang Dawn";
            pnlLeft.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private Label lblSlogan;
        private Label lblBrand;
        private Panel pnlRight;
        private Label lblTitle;
        private TextBox txtUser;
        private Label lblUser;
        private TextBox txtPass;
        private Label lblPass;
        private ComboBox cboRole;
        private Label lblRole;
        private CheckBox chkShow;
        private Button btnLogin;
        private Button btnExit;
    }
}
