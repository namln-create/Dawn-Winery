using System.Globalization;
using System.Text;
using DawnWinery.BUS;
using DawnWinery.DTO;

namespace WinFormsApp1;

/// <summary>Báo cáo: danh sách hóa đơn, doanh thu theo ngày, món bán chạy, sản phẩm sắp hết.</summary>
public partial class frmBaoCao : Form
{
    private readonly BaoCaoBUS bus = new();
    private readonly CultureInfo vi = new("vi-VN");
    private readonly DateTime tuBanDau, denBanDau;

    private readonly ToolTip tipBanChay = new();

    public frmBaoCao() : this(DateTime.Today.AddDays(-6), DateTime.Today) { }

    public frmBaoCao(DateTime tu, DateTime den)
    {
        InitializeComponent();
        tuBanDau = tu;
        denBanDau = den;
    }

    private void SapXepThe()
    {
        const int le = 24, khe = 12;
        double[] tiLe = { 1.1, 0.65, 1.0, 1.75 };
        var the = new[] { pnlThe1, pnlThe2, pnlThe3, pnlThe4 };

        int rongCoThe = Math.Max(pnlThe.ClientSize.Width - 2 * le - khe * (the.Length - 1), 4 * 120);
        double tong = tiLe.Sum();
        int x = le;
        for (int i = 0; i < the.Length; i++)
        {
            int w = i == the.Length - 1 ? le + rongCoThe + khe * (the.Length - 1) - x
                                        : (int)(rongCoThe * tiLe[i] / tong);
            the[i].SetBounds(x, the[i].Top, w, the[i].Height);
            x += w + khe;
        }
        lblBanChay.Width = Math.Max(pnlThe4.Width - 24, 50);
    }

    private void frmBaoCao_Load(object sender, EventArgs e)
    {
        BackColor = Theme.Cream;
        Theme.StyleGrid(dgvBaoCao);
        dgvBaoCao.ColumnHeadersHeight = 50;
        dgvBaoCao.AutoGenerateColumns = false;
        dgvBaoCao.CellFormatting += dgvBaoCao_CellFormatting;

        lblTenBanChay.Text = "Món bán chạy nhất";

        // Tên món có thể dài: nhãn nằm trong thẻ, quá rộng thì cắt bằng "…" (rê chuột xem đủ tên)
        lblBanChay.AutoSize = false;
        lblBanChay.AutoEllipsis = true;
        lblBanChay.Font = new Font(lblBanChay.Font.FontFamily, 13F, FontStyle.Bold);
        lblBanChay.Height = 38;
        lblBanChay.TextAlign = ContentAlignment.MiddleLeft;

        // 4 thẻ tự co giãn theo chiều rộng form (thẻ "Món bán chạy nhất" rộng nhất)
        pnlThe.Resize += (_, _) => SapXepThe();
        SapXepThe();

        dtpTuNgay.Value = tuBanDau;
        dtpDenNgay.Value = denBanDau;

        cboLoai.Items.Clear();
        cboLoai.Items.AddRange(BaoCaoBUS.DsLoai);
        cboLoai.SelectedIndexChanged += (_, _) =>
            dtpTuNgay.Enabled = dtpDenNgay.Enabled = cboLoai.SelectedIndex != BaoCaoBUS.LoaiSapHet;
        cboLoai.SelectedIndex = BaoCaoBUS.LoaiHoaDon;

        XemBaoCao();
    }

    private void btnXem_Click(object sender, EventArgs e) => XemBaoCao();

    private void btnDong_Click(object sender, EventArgs e) => Close();

    private void XemBaoCao()
    {
        DateTime tu = dtpTuNgay.Value.Date, den = dtpDenNgay.Value.Date;
        try
        {
            // 4 thẻ thống kê luôn tính theo khoảng ngày đang chọn
            var th = bus.TongHop(tu, den);
            lblTongDoanhThu.Text = th.TongDoanhThu.ToString("N0", vi) + " đ";
            lblSoDon.Text = th.SoDon.ToString();
            lblTrungBinh.Text = th.TrungBinh.ToString("N0", vi) + " đ";
            lblBanChay.Text = th.MonBanChay;
            tipBanChay.SetToolTip(lblBanChay, th.MonBanChay);
            tipBanChay.SetToolTip(pnlThe4, th.MonBanChay);

            // Bảng chi tiết theo loại báo cáo
            dgvBaoCao.DataSource = null;
            dgvBaoCao.Columns.Clear();

            switch (cboLoai.SelectedIndex)
            {
                case BaoCaoBUS.LoaiDoanhThuNgay:
                    Theme.AddColumn(dgvBaoCao, nameof(DoanhThuNgayDTO.Ngay), "Ngày", 100, "dd/MM/yyyy");
                    Theme.AddColumn(dgvBaoCao, nameof(DoanhThuNgayDTO.SoDon), "Số đơn", 70, canPhai: true);
                    Theme.AddColumn(dgvBaoCao, nameof(DoanhThuNgayDTO.DoanhThu), "Doanh thu", 110, "N0", canPhai: true);
                    Theme.AddColumn(dgvBaoCao, nameof(DoanhThuNgayDTO.TrungBinh), "TB / đơn", 110, "N0", canPhai: true);
                    dgvBaoCao.DataSource = bus.DoanhThuTheoNgay(tu, den);
                    lblKhoang.Text = $"{tu:dd/MM/yyyy} - {den:dd/MM/yyyy}";
                    break;

                case BaoCaoBUS.LoaiMonBanChay:
                    Theme.AddColumn(dgvBaoCao, nameof(MonBanChayDTO.MaSP), "Mã", 60);
                    Theme.AddColumn(dgvBaoCao, nameof(MonBanChayDTO.TenSP), "Tên", 180);
                    Theme.AddColumn(dgvBaoCao, nameof(MonBanChayDTO.TenLoai), "Loại", 110);
                    Theme.AddColumn(dgvBaoCao, nameof(MonBanChayDTO.SoLuong), "Số lượng bán", 90, canPhai: true);
                    Theme.AddColumn(dgvBaoCao, nameof(MonBanChayDTO.DoanhSo), "Doanh số", 110, "N0", canPhai: true);
                    dgvBaoCao.DataSource = bus.MonBanChay(tu, den);
                    lblKhoang.Text = $"{tu:dd/MM/yyyy} - {den:dd/MM/yyyy}";
                    break;

                case BaoCaoBUS.LoaiSapHet:
                    Theme.AddColumn(dgvBaoCao, nameof(SanPhamDTO.MaSP), "Mã", 60);
                    Theme.AddColumn(dgvBaoCao, nameof(SanPhamDTO.TenSP), "Tên", 180);
                    Theme.AddColumn(dgvBaoCao, nameof(SanPhamDTO.TenLoai), "Loại", 110);
                    Theme.AddColumn(dgvBaoCao, nameof(SanPhamDTO.SoLuongTon), "Tồn kho", 70, canPhai: true);
                    Theme.AddColumn(dgvBaoCao, nameof(SanPhamDTO.TinhTrang), "Tình trạng", 90);
                    dgvBaoCao.DataSource = bus.SanPhamSapHet();
                    lblKhoang.Text = "Tình trạng kho hiện tại";
                    break;

                default: // Danh sách hóa đơn
                    Theme.AddColumn(dgvBaoCao, nameof(HoaDonBaoCaoDTO.MaDon), "Mã đơn", 70);
                    Theme.AddColumn(dgvBaoCao, nameof(HoaDonBaoCaoDTO.NgayLap), "Thời gian", 120, "dd/MM/yyyy HH:mm");
                    Theme.AddColumn(dgvBaoCao, nameof(HoaDonBaoCaoDTO.MaBan), "Bàn", 60);
                    Theme.AddColumn(dgvBaoCao, nameof(HoaDonBaoCaoDTO.TenNV), "Nhân viên", 130);
                    Theme.AddColumn(dgvBaoCao, nameof(HoaDonBaoCaoDTO.SoMon), "Số món", 60, canPhai: true);
                    Theme.AddColumn(dgvBaoCao, nameof(HoaDonBaoCaoDTO.PhuongThucTT), "Thanh toán", 100);
                    Theme.AddColumn(dgvBaoCao, nameof(HoaDonBaoCaoDTO.TongTien), "Tổng tiền", 110, "N0", canPhai: true);
                    dgvBaoCao.DataSource = bus.LayHoaDon(tu, den);
                    lblKhoang.Text = $"{tu:dd/MM/yyyy} - {den:dd/MM/yyyy}";
                    break;
            }
        }
        catch (ArgumentException ex)   // lỗi nghiệp vụ (vd: sai khoảng ngày)
        {
            MessageBox.Show(ex.Message, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)           // lỗi kết nối / SQL
        {
            MessageBox.Show("Không tải được báo cáo:\n" + ex.Message, "Dawn",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Tồn kho thấp thì tô đỏ, giống màn Kho
    private void dgvBaoCao_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (cboLoai.SelectedIndex == BaoCaoBUS.LoaiSapHet && e.RowIndex >= 0 &&
            dgvBaoCao.Columns[e.ColumnIndex].Name == nameof(SanPhamDTO.SoLuongTon))
        {
            e.CellStyle!.ForeColor = Theme.Red;
            e.CellStyle.Font = new Font(dgvBaoCao.Font, FontStyle.Bold);
        }
    }

    // Xuất CSV (mở được bằng Excel). Dấu phân cách theo cài đặt vùng của máy.
    private void btnXuat_Click(object sender, EventArgs e)
    {
        if (dgvBaoCao.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu để xuất.", "Dawn",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "File CSV (*.csv)|*.csv",
            FileName = $"BaoCao_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        string sep = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(sep,
            dgvBaoCao.Columns.Cast<DataGridViewColumn>().Select(c => Escape(c.HeaderText))));
        foreach (DataGridViewRow row in dgvBaoCao.Rows)
            sb.AppendLine(string.Join(sep,
                row.Cells.Cast<DataGridViewCell>().Select(c => Escape(c.FormattedValue?.ToString()))));

        try
        {
            File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
            MessageBox.Show("Xuất file thành công.", "Dawn",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (IOException ex)
        {
            MessageBox.Show("Không ghi được file (đang mở trong Excel?):\n" + ex.Message, "Dawn",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string Escape(string? s) => "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
}