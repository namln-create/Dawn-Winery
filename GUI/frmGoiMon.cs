using System.ComponentModel;
using System.Globalization;
using DawnWinery.BUS;
using DawnWinery.DAL;
using DawnWinery.DTO;

namespace WinFormsApp1;

/// <summary>
/// Màn nghiệp vụ chính: gọi món cho bàn → Lưu đơn (chờ thanh toán) → Thanh toán.
/// Thanh toán chạy trong 1 SqlTransaction (HoaDonDAL.ThanhToan): lỗi ở bất kỳ bước nào → Rollback.
/// </summary>
public partial class frmGoiMon : Form
{
    private readonly SanPhamBUS spBus = new();
    private readonly BanBUS banBus = new();
    private readonly HoaDonBUS hdBus = new();
    private readonly CultureInfo vi = new("vi-VN");
    private readonly BindingList<ChiTietHoaDonDTO> gioHang = new();

    private string? nhomDangChon;        // null = tất cả
    private string? banHienTai;          // bàn đang hiển thị giỏ hàng
    private bool gioHangThayDoi;         // có thay đổi chưa lưu
    private bool dangNapBan;
    private Bitmap? anhChai;             // ảnh giữ chỗ dùng chung cho các thẻ

    public frmGoiMon()
    {
        InitializeComponent();

        Theme.StyleGrid(dgvGioHang);
        dgvGioHang.ColumnHeadersHeight = 50;   // đủ chỗ cho tiêu đề 2 dòng
        dgvGioHang.AutoGenerateColumns = false;
        Theme.AddColumn(dgvGioHang, nameof(ChiTietHoaDonDTO.TenSP), "Tên món", 150);
        Theme.AddColumn(dgvGioHang, nameof(ChiTietHoaDonDTO.SoLuong), "SL", 40, canPhai: true);
        Theme.AddColumn(dgvGioHang, nameof(ChiTietHoaDonDTO.DonGia), "Đơn giá", 85, "N0", canPhai: true);
        Theme.AddColumn(dgvGioHang, nameof(ChiTietHoaDonDTO.ThanhTien), "Thành tiền", 95, "N0", canPhai: true);
        dgvGioHang.DataSource = gioHang;
        dgvGioHang.SelectionChanged += (_, _) =>
        {
            if (dgvGioHang.CurrentRow?.DataBoundItem is ChiTietHoaDonDTO c) nudSL.Value = Math.Min(c.SoLuong, (int)nudSL.Maximum);
        };
        gioHang.ListChanged += (_, _) => CapNhatTien();

        cboPhuongThuc.Items.AddRange(HoaDonBUS.DsPhuongThuc);
        cboPhuongThuc.SelectedIndex = 0;
        nudGiamGia.ValueChanged += (_, _) => CapNhatTien();

        // Tab nhóm món
        foreach (var (rdo, nhom) in new (RadioButton, string?)[]
                 { (rdoTatCa, null), (rdoVang, "Rượu vang"), (rdoManh, "Rượu mạnh"), (rdoNham, "Món nhắm"), (rdoKhac, "Đồ uống khác") })
        {
            rdo.CheckedChanged += (_, _) =>
            {
                rdo.ForeColor = rdo.Checked ? Color.White : Theme.Maroon;
                if (!rdo.Checked) return;
                nhomDangChon = nhom;
                NapThucDon();
            };
        }
        rdoTatCa.ForeColor = Color.White;
        txtTimMon.TextChanged += (_, _) => NapThucDon();
        cboBan.SelectedIndexChanged += cboBan_SelectedIndexChanged;

        NapBan(null);
        NapThucDon();
    }

    // ================================================================ Bàn & đơn chờ
    private void NapBan(string? chonMa)
    {
        dangNapBan = true;
        var ds = banBus.LayTatCa();
        cboBan.DataSource = ds;
        // Mặc định chọn bàn đang có khách
        chonMa ??= ds.FirstOrDefault(b => b.TrangThai == BanDTO.DangDung)?.MaBan ?? ds.FirstOrDefault()?.MaBan;
        cboBan.SelectedItem = ds.FirstOrDefault(b => b.MaBan == chonMa);
        dangNapBan = false;
        NapDonCho();
    }

    private void cboBan_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (dangNapBan) return;
        var moi = (cboBan.SelectedItem as BanDTO)?.MaBan;
        if (moi == banHienTai) return;

        if (gioHangThayDoi && gioHang.Count > 0 &&
            MessageBox.Show($"Đơn của bàn {banHienTai} chưa lưu. Bỏ các thay đổi?", "Dawn",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            dangNapBan = true;
            cboBan.SelectedItem = ((List<BanDTO>)cboBan.DataSource!).First(b => b.MaBan == banHienTai);
            dangNapBan = false;
            return;
        }
        NapDonCho();
    }

    /// <summary>Đưa đơn "Chờ thanh toán" của bàn đang chọn (nếu có) vào giỏ hàng.</summary>
    private void NapDonCho()
    {
        banHienTai = (cboBan.SelectedItem as BanDTO)?.MaBan;
        gioHang.RaiseListChangedEvents = false;
        gioHang.Clear();
        nudGiamGia.Value = 0;
        if (banHienTai != null && hdBus.LayDonCho(banHienTai) is HoaDonDTO don)
        {
            foreach (var c in don.ChiTiet) gioHang.Add(c);
            nudGiamGia.Value = Math.Min(don.GiamGia, nudGiamGia.Maximum);
        }
        gioHang.RaiseListChangedEvents = true;
        gioHang.ResetBindings();
        gioHangThayDoi = false;
    }

    private string? MaBanDangChon => (cboBan.SelectedItem as BanDTO)?.MaBan;

    // ================================================================ Thực đơn dạng thẻ
    private void NapThucDon()
    {
        List<SanPhamDTO> ds;
        try { ds = spBus.LayThucDon(txtTimMon.Text, nhomDangChon); }
        catch (Exception ex) { MessageBox.Show("Không tải được thực đơn: " + ex.Message); return; }

        flpThucDon.SuspendLayout();
        foreach (var c in flpThucDon.Controls.Cast<Control>().ToList()) c.Dispose();
        flpThucDon.Controls.Clear();
        foreach (var sp in ds) flpThucDon.Controls.Add(TaoThe(sp));
        flpThucDon.ResumeLayout();

        // Chỉ cuộn dọc: ẩn thanh cuộn ngang thừa
        flpThucDon.AutoScroll = false;
        flpThucDon.HorizontalScroll.Maximum = 0;
        flpThucDon.HorizontalScroll.Enabled = false;
        flpThucDon.HorizontalScroll.Visible = false;
        flpThucDon.AutoScroll = true;
    }

    /// <summary>Một thẻ món 142×212: ảnh, tên, giá, nút "+ Thêm".</summary>
    private Panel TaoThe(SanPhamDTO sp)
    {
        var the = new Panel { Size = new Size(142, 212), Margin = new Padding(0, 0, 8, 8), BackColor = Color.White };

        var pic = new PictureBox
        {
            Location = new Point(8, 8), Size = new Size(126, 90),
            BackColor = Theme.ImageBack, SizeMode = PictureBoxSizeMode.Zoom
        };
        string? anh = SanPhamBUS.DuongDanAnh(sp.HinhAnh);
        if (anh != null) Theme.HienAnh(pic, anh);
        else pic.Image = anhChai ??= Theme.AnhChai(126, 90);

        var lblTen = new Label
        {
            Location = new Point(8, 104), Size = new Size(126, 40), Text = sp.TenSP,
            Font = new Font("Segoe UI", 9.75F, FontStyle.Bold), ForeColor = Theme.TextDark
        };
        var lblGia = new Label
        {
            Location = new Point(8, 146), Size = new Size(126, 22),
            Text = sp.GiaBan.ToString("N0", vi) + " đ" + (sp.SapHet ? $"  · còn {sp.SoLuongTon}" : ""),
            Font = new Font("Segoe UI", 9.75F, FontStyle.Bold), ForeColor = Theme.BanDaDat
        };
        var btn = new Button
        {
            Location = new Point(8, 172), Size = new Size(126, 32), Text = "+ Thêm",
            BackColor = Theme.Orange, ForeColor = Theme.TextDark, FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.2F, FontStyle.Bold), Cursor = Cursors.Hand, Tag = sp
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += (_, _) => ThemMon(sp, 1);

        the.Controls.AddRange(new Control[] { pic, lblTen, lblGia, btn });
        return the;
    }

    // ================================================================ Giỏ hàng
    private void ThemMon(SanPhamDTO sp, int soLuong)
    {
        if (MaBanDangChon == null) { MessageBox.Show("Vui lòng chọn bàn.", "Dawn"); return; }
        var mon = gioHang.FirstOrDefault(c => c.MaSP == sp.MaSP);
        int slMoi = (mon?.SoLuong ?? 0) + soLuong;
        try
        {
            hdBus.KiemTraTonKho(sp.MaSP, slMoi);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Không đủ hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (mon == null)
            gioHang.Add(new ChiTietHoaDonDTO { MaSP = sp.MaSP, TenSP = sp.TenSP, DonGia = sp.GiaBan, SoLuong = slMoi });
        else
        {
            mon.SoLuong = slMoi;
            gioHang.ResetBindings();
        }
        gioHangThayDoi = true;
    }

    private void CapNhatTien()
    {
        decimal tamTinh = HoaDonBUS.TinhTamTinh(gioHang);
        lblTamTinh.Text = tamTinh.ToString("N0", vi) + " đ";
        lblTongTien.Text = HoaDonBUS.TinhTongTien(tamTinh, nudGiamGia.Value).ToString("N0", vi) + " đ";
    }

    private void btnCapNhat_Click(object sender, EventArgs e)
    {
        if (dgvGioHang.CurrentRow?.DataBoundItem is not ChiTietHoaDonDTO c) return;
        try
        {
            hdBus.KiemTraTonKho(c.MaSP, (int)nudSL.Value);
            c.SoLuong = (int)nudSL.Value;
            gioHang.ResetBindings();
            gioHangThayDoi = true;
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Không đủ hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnXoaMon_Click(object sender, EventArgs e)
    {
        if (dgvGioHang.CurrentRow?.DataBoundItem is not ChiTietHoaDonDTO c) return;
        gioHang.Remove(c);
        gioHangThayDoi = true;
    }

    // ================================================================ Lưu / Thanh toán / Hủy
    private void btnLuuDon_Click(object sender, EventArgs e)
    {
        string? ban = MaBanDangChon;
        try
        {
            hdBus.LuuDon(ban ?? "", Session.MaNV, gioHang, nudGiamGia.Value);
            gioHangThayDoi = false;
            MessageBox.Show($"Đã lưu đơn của bàn {ban}.", "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapBan(ban);
        }
        catch (ArgumentException ex) { MessageBox.Show(ex.Message, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { MessageBox.Show("Lưu đơn thất bại: " + ex.Message, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnThanhToan_Click(object sender, EventArgs e)
    {
        string? ban = MaBanDangChon;
        if (gioHang.Count > 0 && MessageBox.Show(
                $"Thanh toán bàn {ban}: {lblTongTien.Text} ({cboPhuongThuc.Text})?", "Xác nhận thanh toán",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            int maHD = hdBus.ThanhToan(ban ?? "", Session.MaNV, gioHang, nudGiamGia.Value, cboPhuongThuc.Text);
            MessageBox.Show($"Thanh toán thành công!\n\nHóa đơn: HD{maHD:D4}\nBàn: {ban}\nTổng tiền: {lblTongTien.Text}",
                "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            gioHangThayDoi = false;
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        catch (TransactionRollbackException ex)
        {
            MessageBox.Show(
                "Thanh toán THẤT BẠI – giao dịch đã được ROLLBACK.\n\n" +
                $"Lý do: {ex.Message}\n\n" +
                "Không có hóa đơn nào được ghi; tồn kho và trạng thái bàn giữ nguyên như trước khi thanh toán.",
                "Transaction Rollback", MessageBoxButtons.OK, MessageBoxIcon.Error);
            NapThucDon();               // cập nhật lại số tồn mới nhất, giữ nguyên giỏ hàng
            return;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi CSDL: " + ex.Message, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        NapBan(ban);
        NapThucDon();
    }

    private void btnHuyDon_Click(object sender, EventArgs e)
    {
        string? ban = MaBanDangChon;
        if (ban == null) return;
        if (MessageBox.Show($"Hủy toàn bộ đơn của bàn {ban} và trả bàn?", "Hủy đơn",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            hdBus.HuyDon(ban);
            gioHangThayDoi = false;
            NapBan(ban);
        }
        catch (Exception ex) { MessageBox.Show("Hủy đơn thất bại: " + ex.Message, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
