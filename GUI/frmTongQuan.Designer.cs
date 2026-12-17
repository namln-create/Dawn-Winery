namespace WinFormsApp1
{
    partial class frmTongQuan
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblHello = new Label();
            lblTitle = new Label();
            tlpStats = new TableLayoutPanel();
            pnlCard1 = new Panel();
            lblCap1 = new Label();
            lblDoanhThu = new Label();
            pnlCard2 = new Panel();
            lblCap2 = new Label();
            lblBanDung = new Label();
            pnlCard3 = new Panel();
            lblCap3 = new Label();
            lblDonCho = new Label();
            pnlCard4 = new Panel();
            lblCap4 = new Label();
            lblRuouSapHet = new Label();
            dtpTu = new DateTimePicker();
            dtpDen = new DateTimePicker();
            btnXemBaoCao = new Button();
            tlpBottom = new TableLayoutPanel();
            pnlChart = new Panel();
            lblChartTitle = new Label();
            pnlOrders = new Panel();
            lblOrdersTitle = new Label();
            dgvDonGanDay = new DataGridView();
            pnlHeader.SuspendLayout();
            tlpStats.SuspendLayout();
            pnlCard1.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlCard4.SuspendLayout();
            tlpBottom.SuspendLayout();
            pnlChart.SuspendLayout();
            pnlOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonGanDay).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblHello);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1042, 64);
            pnlHeader.TabIndex = 0;
            // 
            // lblHello
            // 
            lblHello.Dock = DockStyle.Right;
            lblHello.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHello.ForeColor = Color.FromArgb(90, 90, 90);
            lblHello.Location = new Point(622, 0);
            lblHello.Name = "lblHello";
            lblHello.Padding = new Padding(0, 0, 24, 0);
            lblHello.Size = new Size(420, 64);
            lblHello.TabIndex = 2;
            lblHello.Text = "Xin Chào";
            lblHello.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(92, 26, 43);
            lblTitle.Location = new Point(24, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(186, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "TỔNG QUAN";
            // 
            // tlpStats
            // 
            tlpStats.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpStats.ColumnCount = 4;
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.Controls.Add(pnlCard1, 0, 0);
            tlpStats.Controls.Add(pnlCard2, 1, 0);
            tlpStats.Controls.Add(pnlCard3, 2, 0);
            tlpStats.Controls.Add(pnlCard4, 3, 0);
            tlpStats.Location = new Point(20, 80);
            tlpStats.Name = "tlpStats";
            tlpStats.RowCount = 1;
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpStats.Size = new Size(1020, 92);
            tlpStats.TabIndex = 1;
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.White;
            pnlCard1.Controls.Add(lblCap1);
            pnlCard1.Controls.Add(lblDoanhThu);
            pnlCard1.Dock = DockStyle.Fill;
            pnlCard1.Location = new Point(0, 0);
            pnlCard1.Margin = new Padding(0, 0, 12, 0);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(243, 92);
            pnlCard1.TabIndex = 0;
            // 
            // lblCap1
            // 
            lblCap1.AutoSize = true;
            lblCap1.Font = new Font("Segoe UI", 10.2F);
            lblCap1.ForeColor = Color.FromArgb(90, 90, 90);
            lblCap1.Location = new Point(18, 58);
            lblCap1.Name = "lblCap1";
            lblCap1.Size = new Size(164, 23);
            lblCap1.TabIndex = 1;
            lblCap1.Text = "Doanh thu hôm nay";
            // 
            // lblDoanhThu
            // 
            lblDoanhThu.AutoSize = true;
            lblDoanhThu.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblDoanhThu.ForeColor = Color.FromArgb(92, 26, 43);
            lblDoanhThu.Location = new Point(16, 10);
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Size = new Size(197, 41);
            lblDoanhThu.TabIndex = 0;
            lblDoanhThu.Text = "12.480.000 đ";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.White;
            pnlCard2.Controls.Add(lblCap2);
            pnlCard2.Controls.Add(lblBanDung);
            pnlCard2.Dock = DockStyle.Fill;
            pnlCard2.Location = new Point(255, 0);
            pnlCard2.Margin = new Padding(0, 0, 12, 0);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(243, 92);
            pnlCard2.TabIndex = 1;
            // 
            // lblCap2
            // 
            lblCap2.AutoSize = true;
            lblCap2.Font = new Font("Segoe UI", 10.2F);
            lblCap2.ForeColor = Color.FromArgb(90, 90, 90);
            lblCap2.Location = new Point(18, 58);
            lblCap2.Name = "lblCap2";
            lblCap2.Size = new Size(128, 23);
            lblCap2.TabIndex = 1;
            lblCap2.Text = "Bàn đang dùng";
            // 
            // lblBanDung
            // 
            lblBanDung.AutoSize = true;
            lblBanDung.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBanDung.ForeColor = Color.FromArgb(92, 26, 43);
            lblBanDung.Location = new Point(16, 10);
            lblBanDung.Name = "lblBanDung";
            lblBanDung.Size = new Size(82, 41);
            lblBanDung.TabIndex = 0;
            lblBanDung.Text = "9/24";
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.White;
            pnlCard3.Controls.Add(lblCap3);
            pnlCard3.Controls.Add(lblDonCho);
            pnlCard3.Dock = DockStyle.Fill;
            pnlCard3.Location = new Point(510, 0);
            pnlCard3.Margin = new Padding(0, 0, 12, 0);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(243, 92);
            pnlCard3.TabIndex = 2;
            // 
            // lblCap3
            // 
            lblCap3.AutoSize = true;
            lblCap3.Font = new Font("Segoe UI", 10.2F);
            lblCap3.ForeColor = Color.FromArgb(90, 90, 90);
            lblCap3.Location = new Point(18, 58);
            lblCap3.Name = "lblCap3";
            lblCap3.Size = new Size(165, 23);
            lblCap3.TabIndex = 1;
            lblCap3.Text = "Đơn chờ thanh toán";
            // 
            // lblDonCho
            // 
            lblDonCho.AutoSize = true;
            lblDonCho.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblDonCho.ForeColor = Color.FromArgb(92, 26, 43);
            lblDonCho.Location = new Point(16, 10);
            lblDonCho.Name = "lblDonCho";
            lblDonCho.Size = new Size(35, 41);
            lblDonCho.TabIndex = 0;
            lblDonCho.Text = "4";
            // 
            // pnlCard4
            // 
            pnlCard4.BackColor = Color.White;
            pnlCard4.Controls.Add(lblCap4);
            pnlCard4.Controls.Add(lblRuouSapHet);
            pnlCard4.Dock = DockStyle.Fill;
            pnlCard4.Location = new Point(765, 0);
            pnlCard4.Margin = new Padding(0, 0, 12, 0);
            pnlCard4.Name = "pnlCard4";
            pnlCard4.Size = new Size(243, 92);
            pnlCard4.TabIndex = 3;
            // 
            // lblCap4
            // 
            lblCap4.AutoSize = true;
            lblCap4.Font = new Font("Segoe UI", 10.2F);
            lblCap4.ForeColor = Color.FromArgb(90, 90, 90);
            lblCap4.Location = new Point(18, 58);
            lblCap4.Name = "lblCap4";
            lblCap4.Size = new Size(111, 23);
            lblCap4.TabIndex = 1;
            lblCap4.Text = "Rượu sắp hết";
            // 
            // lblRuouSapHet
            // 
            lblRuouSapHet.AutoSize = true;
            lblRuouSapHet.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRuouSapHet.ForeColor = Color.FromArgb(192, 57, 43);
            lblRuouSapHet.Location = new Point(16, 10);
            lblRuouSapHet.Name = "lblRuouSapHet";
            lblRuouSapHet.Size = new Size(35, 41);
            lblRuouSapHet.TabIndex = 0;
            lblRuouSapHet.Text = "6";
            // 
            // dtpTu
            // 
            dtpTu.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTu.CustomFormat = "dd/MM/yyyy";
            dtpTu.Location = new Point(20, 188);
            dtpTu.Name = "dtpTu";
            dtpTu.Size = new Size(140, 27);
            dtpTu.TabIndex = 2;
            // 
            // dtpDen
            // 
            dtpDen.CustomFormat = "dd/MM/yyyy";
            dtpDen.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDen.Format = DateTimePickerFormat.Custom;
            dtpDen.Location = new Point(172, 188);
            dtpDen.Name = "dtpDen";
            dtpDen.Size = new Size(140, 30);
            dtpDen.TabIndex = 3;
            // 
            // btnXemBaoCao
            // 
            btnXemBaoCao.BackColor = Color.FromArgb(243, 156, 74);
            btnXemBaoCao.Cursor = Cursors.Hand;
            btnXemBaoCao.FlatAppearance.BorderSize = 0;
            btnXemBaoCao.FlatStyle = FlatStyle.Flat;
            btnXemBaoCao.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXemBaoCao.ForeColor = Color.FromArgb(40, 20, 20);
            btnXemBaoCao.Location = new Point(324, 186);
            btnXemBaoCao.Name = "btnXemBaoCao";
            btnXemBaoCao.Size = new Size(140, 32);
            btnXemBaoCao.TabIndex = 4;
            btnXemBaoCao.Text = "Xem báo cáo";
            btnXemBaoCao.UseVisualStyleBackColor = false;
            btnXemBaoCao.Click += btnXemBaoCao_Click;
            // 
            // tlpBottom
            // 
            tlpBottom.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tlpBottom.ColumnCount = 2;
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpBottom.Controls.Add(pnlChart, 0, 0);
            tlpBottom.Controls.Add(pnlOrders, 1, 0);
            tlpBottom.Location = new Point(20, 240);
            tlpBottom.Name = "tlpBottom";
            tlpBottom.RowCount = 1;
            tlpBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpBottom.Size = new Size(1020, 453);
            tlpBottom.TabIndex = 5;
            // 
            // pnlChart
            // 
            pnlChart.BackColor = Color.White;
            pnlChart.Controls.Add(lblChartTitle);
            pnlChart.Dock = DockStyle.Fill;
            pnlChart.Location = new Point(0, 0);
            pnlChart.Margin = new Padding(0, 0, 12, 0);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(620, 500);
            pnlChart.TabIndex = 0;
            // 
            // lblChartTitle
            // 
            lblChartTitle.AutoSize = true;
            lblChartTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChartTitle.ForeColor = Color.FromArgb(90, 90, 90);
            lblChartTitle.Location = new Point(16, 14);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(243, 23);
            lblChartTitle.TabIndex = 0;
            lblChartTitle.Text = "Doanh thu 7 ngày (triệu đồng)";
            // 
            // pnlOrders
            // 
            pnlOrders.BackColor = Color.White;
            pnlOrders.Controls.Add(dgvDonGanDay);
            pnlOrders.Controls.Add(lblOrdersTitle);
            pnlOrders.Dock = DockStyle.Fill;
            pnlOrders.Location = new Point(632, 0);
            pnlOrders.Margin = new Padding(0);
            pnlOrders.Name = "pnlOrders";
            pnlOrders.Size = new Size(388, 500);
            pnlOrders.TabIndex = 1;
            // 
            // lblOrdersTitle
            // 
            lblOrdersTitle.AutoSize = true;
            lblOrdersTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOrdersTitle.ForeColor = Color.FromArgb(90, 90, 90);
            lblOrdersTitle.Location = new Point(16, 14);
            lblOrdersTitle.Name = "lblOrdersTitle";
            lblOrdersTitle.Size = new Size(108, 23);
            lblOrdersTitle.TabIndex = 0;
            lblOrdersTitle.Text = "Đơn gần đây";
            // 
            // dgvDonGanDay
            // 
            dgvDonGanDay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDonGanDay.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDonGanDay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDonGanDay.Location = new Point(16, 48);
            dgvDonGanDay.Name = "dgvDonGanDay";
            dgvDonGanDay.RowHeadersWidth = 51;
            dgvDonGanDay.Size = new Size(356, 200);
            dgvDonGanDay.TabIndex = 1;
            // 
            // frmTongQuan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 247, 237);
            ClientSize = new Size(1042, 713);
            Controls.Add(tlpBottom);
            Controls.Add(btnXemBaoCao);
            Controls.Add(dtpDen);
            Controls.Add(dtpTu);
            Controls.Add(tlpStats);
            Controls.Add(pnlHeader);
            Name = "frmTongQuan";
            Text = "frmTongQuan";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpStats.ResumeLayout(false);
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            pnlCard2.ResumeLayout(false);
            pnlCard2.PerformLayout();
            pnlCard3.ResumeLayout(false);
            pnlCard3.PerformLayout();
            pnlCard4.ResumeLayout(false);
            pnlCard4.PerformLayout();
            tlpBottom.ResumeLayout(false);
            pnlChart.ResumeLayout(false);
            pnlChart.PerformLayout();
            pnlOrders.ResumeLayout(false);
            pnlOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonGanDay).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHello;
        private Label lblTitle;
        private TableLayoutPanel tlpStats;
        private Panel pnlCard1;
        private Panel pnlCard2;
        private Panel pnlCard3;
        private Panel pnlCard4;
        private Label lblDoanhThu;
        private Label lblCap2;
        private Label lblBanDung;
        private Label lblCap1;
        private Label lblDonCho;
        private Label lblCap3;
        private Label lblCap4;
        private Label lblRuouSapHet;
        private DateTimePicker dtpTu;
        private DateTimePicker dtpDen;
        private Button btnXemBaoCao;
        private TableLayoutPanel tlpBottom;
        private Panel pnlChart;
        private Label lblChartTitle;
        private Panel pnlOrders;
        private Label lblOrdersTitle;
        private DataGridView dgvDonGanDay;
    }
}