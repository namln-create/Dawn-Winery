using System.Data;
using System.Globalization;
using System.Reflection;

namespace WinFormsApp1;

public partial class frmTongQuan : Form
{
    private readonly CultureInfo vi = new CultureInfo("vi-VN");

    // Dữ liệu mẫu cho biểu đồ (đơn vị: triệu đồng)
    private readonly string[] nhan = { "T2", "T3", "T4", "T5", "T6", "T7", "CN" };
    private readonly double[] doanhThu = { 8.5, 10.2, 6.1, 12.0, 9.4, 14.0, 12.48 };

    public frmTongQuan()
    {
        InitializeComponent();

        Theme.StyleGrid(dgvDonGanDay);

        // Chống nhấp nháy khi vẽ biểu đồ
        typeof(Panel).GetProperty("DoubleBuffered",
            BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(pnlChart, true);

        // Nối sự kiện vẽ biểu đồ
        pnlChart.Paint += pnlChart_Paint;
        pnlChart.Resize += (_, _) => pnlChart.Invalidate();

        lblHello.Text = $"Xin chào, {Session.FullName} · {DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}";

        dtpTu.Value = DateTime.Today.AddDays(-6);
        dtpDen.Value = DateTime.Today;

        LoadThongKe();
        LoadDonGanDay();
    }

    // 4 thẻ thống kê (dữ liệu mẫu)
    private void LoadThongKe()
    {
        decimal doanhThuHomNay = 12480000;
        int banDung = 9, tongBan = 24;
        int donCho = 4;
        int ruouSapHet = 6;

        lblDoanhThu.Text = doanhThuHomNay.ToString("N0", vi) + " đ";
        lblBanDung.Text = $"{banDung}/{tongBan}";
        lblDonCho.Text = donCho.ToString();
        lblRuouSapHet.Text = ruouSapHet.ToString();

        // Sau này lấy từ database, ví dụ:
        // ruouSapHet = (int)DB.Scalar("SELECT COUNT(*) FROM Ruou WHERE Ton <= 5");
    }

    // Bảng đơn gần đây (dữ liệu mẫu)
    private void LoadDonGanDay()
    {
        var dt = new DataTable();
        dt.Columns.Add("MaDon", typeof(string));
        dt.Columns.Add("Ban", typeof(string));
        dt.Columns.Add("TongTien", typeof(decimal));
        dt.Columns.Add("Gio", typeof(string));

        dt.Rows.Add("HD0142", "B03", 1850000m, "20:15");
        dt.Rows.Add("HD0141", "B07", 720000m, "19:40");
        dt.Rows.Add("HD0140", "VIP1", 4200000m, "19:05");
        dt.Rows.Add("HD0139", "B01", 560000m, "18:30");

        dgvDonGanDay.DataSource = dt;

        dgvDonGanDay.Columns["MaDon"].HeaderText = "Mã đơn";
        dgvDonGanDay.Columns["Ban"].HeaderText = "Bàn";
        dgvDonGanDay.Columns["TongTien"].HeaderText = "Tổng tiền";
        dgvDonGanDay.Columns["Gio"].HeaderText = "Giờ";

        var colTien = dgvDonGanDay.Columns["TongTien"];
        colTien.DefaultCellStyle.Format = "N0";
        colTien.DefaultCellStyle.FormatProvider = vi;
        colTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
    }

    // Vẽ biểu đồ cột
    private void pnlChart_Paint(object sender, PaintEventArgs e)
    {
        var g = e.Graphics;

        int left = 30, right = 30, top = 60, bottom = 44;
        var area = new Rectangle(left, top,
            pnlChart.Width - left - right,
            pnlChart.Height - top - bottom);
        if (area.Width <= 0 || area.Height <= 0) return;

        double max = doanhThu.Max();
        int n = doanhThu.Length;
        float slot = area.Width / (float)n;
        float barW = slot * 0.6f;

        using var font = new Font("Segoe UI", 10);
        using var fmt = new StringFormat { Alignment = StringAlignment.Center };

        for (int i = 0; i < n; i++)
        {
            float h = (float)(doanhThu[i] / max * area.Height);
            float x = area.Left + slot * i + (slot - barW) / 2;
            float y = area.Bottom - h;

            // Cột cuối (hôm nay) màu cam, các cột còn lại màu đỏ rượu
            using var brush = new SolidBrush(i == n - 1 ? Theme.Orange : Theme.Maroon);
            g.FillRectangle(brush, x, y, barW, h);

            g.DrawString(nhan[i], font, Brushes.DimGray, x + barW / 2, area.Bottom + 8, fmt);
        }
    }

    private void btnXemBaoCao_Click(object sender, EventArgs e)
    {
        if (dtpTu.Value.Date > dtpDen.Value.Date)
        {
            MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc", "Dawn");
            return;
        }

        // TODO: truy vấn doanh thu theo khoảng ngày từ database rồi cập nhật
        // mảng doanhThu / nhan, sau đó gọi pnlChart.Invalidate();
        MessageBox.Show($"Báo cáo từ {dtpTu.Value:dd/MM/yyyy} đến {dtpDen.Value:dd/MM/yyyy}", "Dawn");
    }
}