using DawnWinery.BUS;
using DawnWinery.DAL;
using DawnWinery.DTO;

namespace WinFormsApp1;

/// <summary>Sơ đồ bàn theo trạng thái + quản lý lượt đặt bàn (đặt / sửa / nhận bàn / hủy).</summary>
public partial class frmDatBan : Form
{
    private const string TatCa = "Tất cả khu vực";

    private readonly BanBUS banBus = new();
    private readonly DatBanBUS datBus = new();
    private List<BanDTO> dsBan = new();
    private int maDatBanDangChon;        // 0 = đang nhập lượt đặt mới
    private bool dangNap;

    public frmDatBan()
    {
        InitializeComponent();
        Theme.StyleGrid(dgvDatBan);
        dgvDatBan.ColumnHeadersHeight = 50;   // đủ chỗ cho tiêu đề 2 dòng
        TaoCot();

        var khuVuc = banBus.LayKhuVuc();
        cboKhuVuc.Items.Add(TatCa);
        cboKhuVuc.Items.AddRange(khuVuc.ToArray<object>());
        cboKhuVuc.SelectedIndex = 0;
        cboKhuVucDat.Items.AddRange(khuVuc.ToArray<object>());

        // Hiển thị bàn trong combobox: "B03 · 4 ghế · Đã đặt"
        cboBan.Format += (_, e) =>
        {
            if (e.ListItem is BanDTO b) e.Value = $"{b.MaBan} · {b.SoGhe} ghế · {b.TrangThai}";
        };

        cboKhuVuc.SelectedIndexChanged += (_, _) => NapDuLieu();
        txtTim.TextChanged += (_, _) => NapLuotDat();
        cboKhuVucDat.SelectedIndexChanged += (_, _) => NapComboBan(null);
        dgvDatBan.SelectionChanged += dgvDatBan_SelectionChanged;
        dgvDatBan.CellFormatting += dgvDatBan_CellFormatting;

        NapDuLieu();
        LamMoiForm();
    }

    private void TaoCot()
    {
        dgvDatBan.AutoGenerateColumns = false;
        Theme.AddColumn(dgvDatBan, nameof(DatBanDTO.MaHienThi), "Mã", 60);
        Theme.AddColumn(dgvDatBan, nameof(DatBanDTO.TenKhach), "Khách", 140);
        Theme.AddColumn(dgvDatBan, nameof(DatBanDTO.SoDienThoai), "SĐT", 100);
        Theme.AddColumn(dgvDatBan, nameof(DatBanDTO.MaBan), "Bàn", 55);
        Theme.AddColumn(dgvDatBan, nameof(DatBanDTO.ThoiGian), "Ngày giờ", 95, "dd/MM HH:mm");
        Theme.AddColumn(dgvDatBan, nameof(DatBanDTO.SoNguoi), "Số người", 70, canPhai: true);
        Theme.AddColumn(dgvDatBan, nameof(DatBanDTO.TrangThai), "Trạng thái", 85);
    }

    private string? KhuVucLoc => cboKhuVuc.SelectedIndex <= 0 ? null : cboKhuVuc.Text;

    // ================================================================ Nạp dữ liệu
    private void NapDuLieu()
    {
        try
        {
            dsBan = banBus.LayTatCa();
            VeSoDo();
            NapLuotDat();
            NapComboBan((cboBan.SelectedItem as BanDTO)?.MaBan);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được dữ liệu: " + ex.Message, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Sơ đồ bàn: mỗi bàn là 1 ô 92×64, màu theo trạng thái.</summary>
    private void VeSoDo()
    {
        flpBan.SuspendLayout();
        foreach (var c in flpBan.Controls.Cast<Control>().ToList()) c.Dispose();
        flpBan.Controls.Clear();
        foreach (var b in dsBan.Where(b => KhuVucLoc == null || b.KhuVuc == KhuVucLoc))
        {
            var o = new Button
            {
                Size = new Size(96, 64),
                Margin = new Padding(0, 0, 6, 8),
                Text = $"{b.MaBan}\n{b.TrangThai}",
                BackColor = Theme.MauTrangThaiBan(b.TrangThai),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Tag = b
            };
            o.FlatAppearance.BorderSize = 0;
            o.Click += (_, _) => ChonBanTrenSoDo(b);
            flpBan.Controls.Add(o);
        }
        flpBan.ResumeLayout();
    }

    private void NapLuotDat(int chonMa = 0)
    {
        dangNap = true;
        dgvDatBan.DataSource = datBus.TimKiem(txtTim.Text, KhuVucLoc);
        dgvDatBan.ClearSelection();
        dangNap = false;
        if (chonMa == 0) return;
        foreach (DataGridViewRow r in dgvDatBan.Rows)
            if (r.DataBoundItem is DatBanDTO d && d.MaDatBan == chonMa) { dgvDatBan.CurrentCell = r.Cells[1]; break; }
    }

    /// <summary>Ô "Bàn" chỉ liệt kê bàn thuộc khu vực đang chọn ở form.</summary>
    private void NapComboBan(string? chonMa)
    {
        string? kv = cboKhuVucDat.SelectedItem as string;
        var ds = dsBan.Where(b => kv == null || b.KhuVuc == kv).ToList();
        cboBan.DataSource = ds;
        cboBan.SelectedItem = ds.FirstOrDefault(b => b.MaBan == chonMa) ?? ds.FirstOrDefault();
    }

    private void ChonBanTrenSoDo(BanDTO b)
    {
        // Bàn đang có lượt đặt → chọn lượt đó; ngược lại → điền sẵn bàn cho lượt đặt mới
        var luot = (dgvDatBan.DataSource as List<DatBanDTO>)?
            .FirstOrDefault(d => d.MaBan == b.MaBan && d.TrangThai == DatBanDTO.DaDat);
        if (luot != null) { NapLuotDat(luot.MaDatBan); return; }

        LamMoiForm();
        cboKhuVucDat.SelectedItem = b.KhuVuc;
        NapComboBan(b.MaBan);
        nudSoNguoi.Maximum = b.SoGhe;
        txtTenKhach.Focus();
    }

    // ================================================================ Lưới lượt đặt
    private void dgvDatBan_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvDatBan.Rows[e.RowIndex].DataBoundItem is not DatBanDTO d || e.CellStyle == null) return;
        if (d.TrangThai == DatBanDTO.DaHuy) e.CellStyle.ForeColor = Color.Gray;
        else if (d.TrangThai == DatBanDTO.DaNhan) e.CellStyle.ForeColor = Theme.Green;
    }

    private void dgvDatBan_SelectionChanged(object? sender, EventArgs e)
    {
        if (dangNap || dgvDatBan.SelectedRows.Count == 0) return;
        if (dgvDatBan.SelectedRows[0].DataBoundItem is not DatBanDTO d) return;

        maDatBanDangChon = d.MaDatBan;
        txtTenKhach.Text = d.TenKhach;
        txtSdt.Text = d.SoDienThoai;
        dtpNgay.Value = d.ThoiGian.Date;
        dtpGio.Value = DateTime.Today + d.ThoiGian.TimeOfDay;
        cboKhuVucDat.SelectedItem = d.KhuVuc;
        NapComboBan(d.MaBan);
        nudSoNguoi.Maximum = 50;
        nudSoNguoi.Value = d.SoNguoi;
        txtGhiChu.Text = d.GhiChu ?? "";

        bool conHieuLuc = d.TrangThai == DatBanDTO.DaDat;
        btnSua.Enabled = btnHuy.Enabled = btnNhanBan.Enabled = conHieuLuc;
    }

    // ================================================================ Form
    private DatBanDTO DocForm() => new()
    {
        MaDatBan = maDatBanDangChon,
        MaBan = (cboBan.SelectedItem as BanDTO)?.MaBan ?? "",
        TenKhach = txtTenKhach.Text,
        SoDienThoai = txtSdt.Text,
        ThoiGian = dtpNgay.Value.Date + new TimeSpan(dtpGio.Value.Hour, dtpGio.Value.Minute, 0),
        SoNguoi = (int)nudSoNguoi.Value,
        GhiChu = txtGhiChu.Text
    };

    private void LamMoiForm()
    {
        maDatBanDangChon = 0;
        dangNap = true;
        dgvDatBan.ClearSelection();
        dangNap = false;
        txtTenKhach.Clear(); txtSdt.Clear(); txtGhiChu.Clear();
        dtpNgay.MinDate = DateTime.Today;
        dtpNgay.Value = DateTime.Today;
        dtpGio.Value = DateTime.Today.AddHours(Math.Clamp(DateTime.Now.Hour + 1, 17, 22));
        nudSoNguoi.Maximum = 50;
        nudSoNguoi.Value = 2;
        if (cboKhuVucDat.SelectedIndex < 0 && cboKhuVucDat.Items.Count > 0) cboKhuVucDat.SelectedIndex = 0;
        btnSua.Enabled = btnHuy.Enabled = btnNhanBan.Enabled = false;
    }

    private void ThucHien(Func<int> action, string thongBao)
    {
        try
        {
            int chon = action();
            dsBan = banBus.LayTatCa();
            VeSoDo();
            NapLuotDat(chon);
            if (chon == 0) LamMoiForm();
            MessageBox.Show(thongBao, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (TransactionRollbackException ex)
        {
            MessageBox.Show("Thao tác thất bại, dữ liệu đã được khôi phục (Rollback).\n\n" + ex.Message,
                "Transaction Rollback", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ================================================================ Nút
    private void btnDatBan_Click(object sender, EventArgs e)
    {
        var d = DocForm();
        d.MaDatBan = 0;                     // luôn tạo lượt đặt mới
        ThucHien(() => datBus.Dat(d), $"Đã đặt bàn {d.MaBan} cho {d.TenKhach.Trim()}.");
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        var d = DocForm();
        ThucHien(() => { datBus.Sua(d); return d.MaDatBan; }, "Đã cập nhật lượt đặt.");
    }

    private void btnNhanBan_Click(object sender, EventArgs e)
    {
        int ma = maDatBanDangChon;
        ThucHien(() => { datBus.NhanBan(ma); return ma; }, "Khách đã nhận bàn. Bàn chuyển sang \"Đang dùng\".");
    }

    private void btnHuy_Click(object sender, EventArgs e)
    {
        if (maDatBanDangChon == 0) return;
        if (MessageBox.Show($"Hủy lượt đặt của {txtTenKhach.Text}?", "Hủy đặt bàn",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        int ma = maDatBanDangChon;
        ThucHien(() => { datBus.Huy(ma); return 0; }, "Đã hủy lượt đặt.");
    }

    private void btnLamMoi_Click(object sender, EventArgs e) => LamMoiForm();
}
