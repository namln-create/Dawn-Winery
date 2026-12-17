using System.Data;
using System.Globalization;
using System.Reflection;
using DawnWinery.BUS;
using DawnWinery.DTO;

namespace WinFormsApp1;

public partial class frmTongQuan : Form
{
    private readonly CultureInfo vi = new("vi-VN");
    private readonly BaoCaoBUS baoCao = new();
    private readonly BanBUS banBus = new();

    // Dữ liệu biểu đồ (triệu đồng), nạp từ CSDL trong NapDuLieu()
    private string[] nhan = Array.Empty<string>();
    private double[] doanhThu = Array.Empty<double>();

    public frmTongQuan()
    {
        InitializeComponent();

        Theme.StyleGrid(dgvDonGanDay);

        typeof(Panel).GetProperty("DoubleBuffered",
            BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(pnlChart, true);
        pnlChart.Paint += pnlChart_Paint;
        pnlChart.Resize += (_, _) => pnlChart.Invalidate();

        lblHello.Text = $"Xin chào, {Session.FullName} · {DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}";
        dtpTu.Value = DateTime.Today.AddDays(-6);
        dtpDen.Value = DateTime.Today;

        // Nạp trong Load (không nạp trong constructor) để Design view không bị lỗi kết nối CSDL
        Load += (_, _) => NapDuLieu();
    }

    private void NapDuLieu()
    {
        try
        {
            LoadThongKe();
            LoadBieuDo();
            LoadDonGanDay();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được số liệu tổng quan: " + ex.Message, "Dawn",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // 4 thẻ thống kê
    private void LoadThongKe()
    {
        var homNay = DateTime.Today;
        var dsBan = banBus.LayTatCa();

        lblDoanhThu.Text = baoCao.TongHop(homNay, homNay).TongDoanhThu.ToString("N0", vi) + " đ";
        lblBanDung.Text = $"{dsBan.Count(b => b.TrangThai == BanDTO.DangDung)}/{dsBan.Count}";
        lblDonCho.Text = baoCao.SoDonCho().ToString();
        lblRuouSapHet.Text = baoCao.SanPhamSapHet().Count(s => s.Nhom is "Rượu vang" or "Rượu mạnh").ToString();
    }

    // Biểu đồ 7 ngày gần nhất (ngày không có đơn = 0)
    private void LoadBieuDo()
    {
        var den = DateTime.Today;
        var tu = den.AddDays(-6);
        var theoNgay = baoCao.DoanhThuTheoNgay(tu, den)
                             .ToDictionary(x => x.Ngay.Date, x => x.DoanhThu);

        nhan = new string[7];
        doanhThu = new double[7];
        for (int i = 0; i < 7; i++)
        {
            var ngay = tu.AddDays(i);
            nhan[i] = ngay.DayOfWeek == DayOfWeek.Sunday ? "CN" : "T" + ((int)ngay.DayOfWeek + 1);
            doanhThu[i] = theoNgay.TryGetValue(ngay, out var tien) ? (double)tien / 1_000_000 : 0;
        }
        pnlChart.Invalidate();
    }

    // Bảng đơn gần đây: 4 hóa đơn đã thanh toán mới nhất trong 7 ngày
    private void LoadDonGanDay()
    {
        var dt = new DataTable();
        dt.Columns.Add("MaDon", typeof(string));
        dt.Columns.Add("Ban", typeof(string));
        dt.Columns.Add("TongTien", typeof(decimal));
        dt.Columns.Add("Gio", typeof(string));

        foreach (var h in baoCao.LayHoaDon(DateTime.Today.AddDays(-6), DateTime.Today).Take(4))
            dt.Rows.Add(h.MaDon, h.MaBan, h.TongTien, h.NgayLap.ToString("dd/MM HH:mm"));

        dgvDonGanDay.DataSource = dt;
        dgvDonGanDay.Columns["MaDon"]!.HeaderText = "Mã đơn";
        dgvDonGanDay.Columns["Ban"]!.HeaderText = "Bàn";
        dgvDonGanDay.Columns["TongTien"]!.HeaderText = "Tổng tiền";
        dgvDonGanDay.Columns["Gio"]!.HeaderText = "Giờ";

        var colTien = dgvDonGanDay.Columns["TongTien"]!;
        colTien.DefaultCellStyle.Format = "N0";
        colTien.DefaultCellStyle.FormatProvider = vi;
        colTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
    }

    // Vẽ biểu đồ cột
    private void pnlChart_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;

        int left = 30, right = 30, top = 60, bottom = 44;
        var area = new Rectangle(left, top,
            pnlChart.Width - left - right,
            pnlChart.Height - top - bottom);
        if (area.Width <= 0 || area.Height <= 0) return;

        int n = doanhThu.Length;
        if (n == 0) return;                // chưa có dữ liệu thì không vẽ

        double max = doanhThu.Max();
        if (max <= 0) max = 1;             // cả tuần doanh thu 0 thì tránh chia cho 0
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

        using var f = new frmBaoCao(dtpTu.Value.Date, dtpDen.Value.Date);
        f.StartPosition = FormStartPosition.CenterScreen;
        f.ShowDialog();
    }
}