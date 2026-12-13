using DawnWinery.BUS;
using DawnWinery.DAL;
using DawnWinery.DTO;

namespace WinFormsApp1;

/// <summary>Màn CRUD: quản lý sản phẩm (rượu, món nhắm, đồ uống) và nhập kho.</summary>
public partial class frmKho : Form
{
    private readonly SanPhamBUS bus = new();
    private string? anhMoi;          // file ảnh người dùng vừa chọn, chưa lưu
    private bool dangSua;            // true = đang xem/sửa 1 sản phẩm có sẵn
    private bool dangNap;            // bỏ qua SelectionChanged khi đang nạp lại lưới

    public frmKho()
    {
        InitializeComponent();
        Theme.StyleGrid(dgvSanPham);
        dgvSanPham.ColumnHeadersHeight = 50;   // đủ chỗ cho tiêu đề 2 dòng
        TaoCot();

        var loai = bus.LayLoai();
        cboLoai.DataSource = loai;
        cboLoai.DisplayMember = nameof(LoaiSanPhamDTO.TenLoai);
        cboLoai.ValueMember = nameof(LoaiSanPhamDTO.MaLoai);

        var loaiLoc = new List<LoaiSanPhamDTO> { new() { MaLoai = 0, TenLoai = "Tất cả loại" } };
        loaiLoc.AddRange(loai);
        cboLoaiLoc.DataSource = loaiLoc;
        cboLoaiLoc.DisplayMember = nameof(LoaiSanPhamDTO.TenLoai);
        cboLoaiLoc.ValueMember = nameof(LoaiSanPhamDTO.MaLoai);

        cboTinhTrang.Items.AddRange(SanPhamBUS.DsTinhTrang);
        cboTinhTrang.SelectedIndex = 0;

        dgvSanPham.SelectionChanged += dgvSanPham_SelectionChanged;
        dgvSanPham.CellFormatting += dgvSanPham_CellFormatting;
        txtTim.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnLoc.PerformClick(); } };

        NapDuLieu();
        LamMoiForm();
    }

    private void TaoCot()
    {
        dgvSanPham.AutoGenerateColumns = false;
        Theme.AddColumn(dgvSanPham, nameof(SanPhamDTO.MaSP), "Mã", 55);
        Theme.AddColumn(dgvSanPham, nameof(SanPhamDTO.TenSP), "Tên", 170);
        Theme.AddColumn(dgvSanPham, nameof(SanPhamDTO.TenLoai), "Loại", 105);
        Theme.AddColumn(dgvSanPham, nameof(SanPhamDTO.XuatXu), "Xuất xứ", 85);
        Theme.AddColumn(dgvSanPham, nameof(SanPhamDTO.GiaNhap), "Giá nhập", 85, "N0", canPhai: true);
        Theme.AddColumn(dgvSanPham, nameof(SanPhamDTO.GiaBan), "Giá bán", 85, "N0", canPhai: true);
        Theme.AddColumn(dgvSanPham, nameof(SanPhamDTO.SoLuongTon), "Tồn", 50, canPhai: true);
    }

    private void NapDuLieu(string? chonMa = null)
    {
        dangNap = true;
        try
        {
            int maLoai = (int)(cboLoaiLoc.SelectedValue ?? 0);
            dgvSanPham.DataSource = bus.TimKiem(txtTim.Text, maLoai == 0 ? null : maLoai, cboTinhTrang.SelectedIndex);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được dữ liệu: " + ex.Message, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            dgvSanPham.ClearSelection();
            dangNap = false;
        }

        if (chonMa == null) return;
        foreach (DataGridViewRow r in dgvSanPham.Rows)
            if (r.DataBoundItem is SanPhamDTO s && s.MaSP == chonMa)
            {
                dgvSanPham.CurrentCell = r.Cells[1];
                break;
            }
    }

    // Sắp hết hàng → số tồn màu đỏ; ngừng bán → cả dòng màu xám
    private void dgvSanPham_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvSanPham.Rows[e.RowIndex].DataBoundItem is not SanPhamDTO s || e.CellStyle == null) return;
        if (s.NgungBan) e.CellStyle.ForeColor = Color.Gray;
        else if (s.SapHet && dgvSanPham.Columns[e.ColumnIndex].Name == nameof(SanPhamDTO.SoLuongTon))
        {
            e.CellStyle.ForeColor = Theme.Red;
            e.CellStyle.Font = new Font(dgvSanPham.Font, FontStyle.Bold);
        }
    }

    private void dgvSanPham_SelectionChanged(object? sender, EventArgs e)
    {
        if (dangNap) return;
        if (DongDangChon() is SanPhamDTO s) HienSanPham(s);
    }

    private SanPhamDTO? DongDangChon() =>
        dgvSanPham.SelectedRows.Count > 0 ? dgvSanPham.SelectedRows[0].DataBoundItem as SanPhamDTO : null;

    private void HienSanPham(SanPhamDTO s)
    {
        dangSua = true;
        anhMoi = null;
        txtMa.Text = s.MaSP;
        txtMa.ReadOnly = true;                 // không cho sửa khóa chính
        cboLoai.SelectedValue = s.MaLoai;
        txtTen.Text = s.TenSP;
        txtXuatXu.Text = s.XuatXu ?? "";
        txtNamSX.Text = s.NamSX?.ToString() ?? "";
        txtDoCon.Text = s.DoCon?.ToString("0.#") ?? "";
        nudTon.Value = s.SoLuongTon;
        nudTon.Enabled = false;                // tồn kho chỉ đổi qua Nhập kho / Thanh toán
        nudGiaNhap.Value = s.GiaNhap;
        nudGiaBan.Value = s.GiaBan;
        chkNgungBan.Checked = s.NgungBan;
        lblCanhBao.Visible = s.SapHet;
        lblCanhBao.Text = s.SoLuongTon == 0 ? "Hết hàng" : "Sắp hết hàng";
        Theme.HienAnh(picAnh, SanPhamBUS.DuongDanAnh(s.HinhAnh));
        btnSua.Enabled = btnXoa.Enabled = btnNhapKho.Enabled = true;
    }

    private void LamMoiForm()
    {
        dangSua = false;
        anhMoi = null;
        dangNap = true;
        dgvSanPham.ClearSelection();
        dangNap = false;
        txtMa.ReadOnly = false;
        txtMa.Clear(); txtTen.Clear(); txtXuatXu.Clear(); txtNamSX.Clear(); txtDoCon.Clear();
        if (cboLoai.Items.Count > 0) cboLoai.SelectedIndex = 0;
        nudTon.Enabled = true;
        nudTon.Value = 0; nudGiaNhap.Value = 0; nudGiaBan.Value = 0;
        chkNgungBan.Checked = false;
        lblCanhBao.Visible = false;
        Theme.HienAnh(picAnh, null);
        btnSua.Enabled = btnXoa.Enabled = btnNhapKho.Enabled = false;
        txtMa.Focus();
    }

    /// <summary>Đọc form thành DTO. Năm SX / Độ cồn để trống = không có (món nhắm, đồ uống).</summary>
    private SanPhamDTO DocForm(string? hinhAnhCu)
    {
        int? nam = null; decimal? doCon = null;
        if (txtNamSX.Text.Trim() != "")
            nam = int.TryParse(txtNamSX.Text.Trim(), out int n) ? n : throw new ArgumentException("Năm SX phải là số.");
        if (txtDoCon.Text.Trim() != "")
            doCon = decimal.TryParse(txtDoCon.Text.Trim().Replace(',', '.'),
                        System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal d)
                    ? d : throw new ArgumentException("Độ cồn phải là số, ví dụ 13.5");

        return new SanPhamDTO
        {
            MaSP = txtMa.Text,
            TenSP = txtTen.Text,
            MaLoai = (int)(cboLoai.SelectedValue ?? 0),
            XuatXu = txtXuatXu.Text,
            NamSX = nam,
            DoCon = doCon,
            GiaNhap = nudGiaNhap.Value,
            GiaBan = nudGiaBan.Value,
            SoLuongTon = (int)nudTon.Value,
            NgungBan = chkNgungBan.Checked,
            HinhAnh = hinhAnhCu
        };
    }

    private void ThucHien(Action action, string thongBao, string? chonMa)
    {
        try
        {
            action();
            NapDuLieu(chonMa);
            if (chonMa == null) LamMoiForm();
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
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi CSDL: " + ex.Message, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string? LuuAnhNeuCo(string maSP, string? hinhAnhCu) =>
        anhMoi == null ? hinhAnhCu : SanPhamBUS.LuuAnh(anhMoi, maSP.Trim().ToUpperInvariant());

    // ------------------------------------------------------------ sự kiện nút
    private void btnLoc_Click(object sender, EventArgs e) => NapDuLieu();

    private void btnChonAnh_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Chọn ảnh sản phẩm",
            Filter = "Ảnh (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        anhMoi = dlg.FileName;
        Theme.HienAnh(picAnh, anhMoi);
    }

    private void btnThem_Click(object sender, EventArgs e)
    {
        if (dangSua)
        {
            // Đang xem một sản phẩm có sẵn → chuyển sang nhập mới
            LamMoiForm();
            return;
        }
        ThucHien(() =>
        {
            var s = DocForm(null);
            bus.Them(s);                                  // kiểm tra hợp lệ trước
            if (anhMoi != null)
            {
                s.HinhAnh = LuuAnhNeuCo(s.MaSP, null);    // rồi mới chép ảnh
                bus.Sua(s);
            }
        }, "Đã thêm sản phẩm.", txtMa.Text.Trim().ToUpperInvariant());
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        if (!dangSua || DongDangChon() is not SanPhamDTO cu) return;
        ThucHien(() =>
        {
            var s = DocForm(cu.HinhAnh);
            s.HinhAnh = LuuAnhNeuCo(s.MaSP, cu.HinhAnh);
            bus.Sua(s);
        }, $"Đã cập nhật \"{txtTen.Text.Trim()}\".", cu.MaSP);
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (!dangSua) return;
        string ma = txtMa.Text;
        if (MessageBox.Show($"Xóa sản phẩm \"{txtTen.Text}\" ({ma})?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        ThucHien(() => bus.Xoa(ma), "Đã xóa sản phẩm.", null);
    }

    private void btnLamMoi_Click(object sender, EventArgs e) => LamMoiForm();

    private void btnNhapKho_Click(object sender, EventArgs e)
    {
        if (!dangSua || DongDangChon() is not SanPhamDTO s) return;
        using var dlg = new frmNhapKho(s);
        if (dlg.ShowDialog(this) == DialogResult.OK) NapDuLieu(s.MaSP);
    }
}
