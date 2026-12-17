using DawnWinery.BUS;
using DawnWinery.DAL;
using DawnWinery.DTO;

namespace WinFormsApp1;

/// <summary>Màn CRUD: quản lý nhân viên và tài khoản đăng nhập.</summary>
public partial class frmNhanVien : Form
{
    private readonly NhanVienBUS bus = new();
    private bool dangNap;       // bỏ qua SelectionChanged khi đang nạp lại lưới
    private bool dangSua;       // true = đang xem/sửa 1 nhân viên có sẵn
    private bool coTaiKhoan;    // nhân viên đang chọn đã có tài khoản chưa

    public frmNhanVien()
    {
        InitializeComponent();
        CauHinhGiaoDien();
        Theme.StyleGrid(dgvNhanVien);
        dgvNhanVien.ColumnHeadersHeight = 50;
        TaoCot();

        cboChucVu.Items.AddRange(NhanVienBUS.DsChucVu);
        cboCaLam.Items.AddRange(NhanVienBUS.DsCaLam);
        cboChucVuLoc.Items.Add("Tất cả chức vụ");
        cboChucVuLoc.Items.AddRange(NhanVienBUS.DsChucVu);
        cboChucVuLoc.SelectedIndex = 0;

        dgvNhanVien.SelectionChanged += dgvNhanVien_SelectionChanged;
        dgvNhanVien.CellFormatting += dgvNhanVien_CellFormatting;
        txtTim.TextChanged += (_, _) => NapDuLieu();
        cboChucVuLoc.SelectedIndexChanged += (_, _) => NapDuLieu();

        NapDuLieu();
        LamMoiForm();
    }

    /// <summary>Màu sắc, định dạng… làm bằng code để khi kéo thả chỉ cần đặt Name / Text / vị trí.</summary>
    private void CauHinhGiaoDien()
    {
        BackColor = Theme.Cream;
        pnlChiTiet.BackColor = Color.White;

        foreach (var l in pnlChiTiet.Controls.OfType<Label>()) l.ForeColor = Theme.TextGray;
        lblTieuDe.ForeColor = Theme.Maroon;
        lblTieuDe.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

        txtTim.PlaceholderText = "Tìm theo tên / mã";
        cboChucVuLoc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboChucVu.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCaLam.DropDownStyle = ComboBoxStyle.DropDownList;

        txtMaNV.ReadOnly = true;
        txtMaNV.TabStop = false;
        txtMaNV.BackColor = Color.FromArgb(232, 232, 232);

        dtpNgaySinh.Format = DateTimePickerFormat.Custom;
        dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
        dtpNgayVao.Format = DateTimePickerFormat.Custom;
        dtpNgayVao.CustomFormat = "dd/MM/yyyy";

        nudLuong.Maximum = 1_000_000_000;
        nudLuong.Increment = 500_000;
        nudLuong.ThousandsSeparator = true;

        txtMatKhau.UseSystemPasswordChar = true;

        StyleNut(btnThem, Theme.Green, Color.White);
        StyleNut(btnSua, Theme.Blue, Color.White);
        StyleNut(btnXoa, Theme.Red, Color.White);
        StyleNut(btnLamMoi, Theme.Beige, Theme.TextDark);
    }

    private static void StyleNut(Button b, Color nen, Color chu)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.BackColor = nen;
        b.ForeColor = chu;
        b.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
        b.Cursor = Cursors.Hand;
        b.UseVisualStyleBackColor = false;
    }

    private void TaoCot()
    {
        dgvNhanVien.AutoGenerateColumns = false;
        Theme.AddColumn(dgvNhanVien, nameof(NhanVienDTO.MaNV), "Mã NV", 60);
        Theme.AddColumn(dgvNhanVien, nameof(NhanVienDTO.HoTen), "Họ tên", 140);
        Theme.AddColumn(dgvNhanVien, nameof(NhanVienDTO.ChucVu), "Chức vụ", 90);
        Theme.AddColumn(dgvNhanVien, nameof(NhanVienDTO.SoDienThoai), "SĐT", 100);
        Theme.AddColumn(dgvNhanVien, nameof(NhanVienDTO.CaLam), "Ca", 55);
        Theme.AddColumn(dgvNhanVien, nameof(NhanVienDTO.NgayVaoLam), "Ngày vào", 95, "dd/MM/yyyy");
        Theme.AddColumn(dgvNhanVien, nameof(NhanVienDTO.TrangThai), "Trạng thái", 90);
    }

    private void NapDuLieu(string? chonMa = null)
    {
        dangNap = true;
        try
        {
            string? chucVu = cboChucVuLoc.SelectedIndex <= 0 ? null : cboChucVuLoc.Text;
            dgvNhanVien.DataSource = bus.TimKiem(txtTim.Text, chucVu);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được dữ liệu: " + ex.Message, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            dgvNhanVien.ClearSelection();
            dangNap = false;
        }

        if (chonMa == null) return;
        foreach (DataGridViewRow r in dgvNhanVien.Rows)
            if (r.DataBoundItem is NhanVienDTO nv && nv.MaNV == chonMa)
            {
                dgvNhanVien.CurrentCell = r.Cells[1];
                break;
            }
    }

    // Nhân viên đã nghỉ việc → cả dòng màu xám
    private void dgvNhanVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle == null) return;
        if (dgvNhanVien.Rows[e.RowIndex].DataBoundItem is NhanVienDTO nv && nv.TrangThai == NhanVienDTO.NghiViec)
            e.CellStyle.ForeColor = Color.Gray;
    }

    private void dgvNhanVien_SelectionChanged(object? sender, EventArgs e)
    {
        if (dangNap) return;
        if (dgvNhanVien.SelectedRows.Count > 0 && dgvNhanVien.SelectedRows[0].DataBoundItem is NhanVienDTO nv)
            HienNhanVien(nv);
    }

    private void HienNhanVien(NhanVienDTO nv)
    {
        dangSua = true;
        coTaiKhoan = nv.TenDangNhap != null;

        txtMaNV.Text = nv.MaNV;
        (nv.GioiTinh == NhanVienDTO.Nu ? rdoNu : rdoNam).Checked = true;
        txtHoTen.Text = nv.HoTen;
        dtpNgaySinh.Value = nv.NgaySinh;
        txtSDT.Text = nv.SoDienThoai;
        cboChucVu.SelectedItem = nv.ChucVu;
        cboCaLam.SelectedItem = nv.CaLam;
        dtpNgayVao.Value = nv.NgayVaoLam;
        nudLuong.Value = Math.Min(nv.Luong, nudLuong.Maximum);
        txtTaiKhoan.Text = nv.TenDangNhap ?? "";
        txtMatKhau.Clear();
        txtMatKhau.PlaceholderText = coTaiKhoan ? "Để trống = giữ nguyên" : "Nhập mật khẩu";
        chkDangLam.Checked = nv.TrangThai == NhanVienDTO.DangLam;

        btnThem.Enabled = false;                       // đang xem người có sẵn → muốn thêm phải bấm Làm mới
        btnSua.Enabled = btnXoa.Enabled = true;
    }

    private void LamMoiForm()
    {
        dangSua = false;
        coTaiKhoan = false;

        dangNap = true;
        dgvNhanVien.ClearSelection();
        dangNap = false;

        txtMaNV.Text = "(tự sinh)";
        rdoNam.Checked = true;
        txtHoTen.Clear();
        dtpNgaySinh.Value = DateTime.Today.AddYears(-NhanVienBUS.TuoiToiThieu - 2);
        txtSDT.Clear();
        cboChucVu.SelectedIndex = -1;
        cboCaLam.SelectedIndex = 0;
        dtpNgayVao.Value = DateTime.Today;
        nudLuong.Value = 0;
        txtTaiKhoan.Clear();
        txtMatKhau.Clear();
        txtMatKhau.PlaceholderText = "Nhập mật khẩu";
        chkDangLam.Checked = true;

        btnThem.Enabled = true;
        btnSua.Enabled = btnXoa.Enabled = false;
        txtHoTen.Focus();
    }

    private NhanVienDTO DocForm() => new()
    {
        MaNV = dangSua ? txtMaNV.Text : "",
        HoTen = txtHoTen.Text,
        GioiTinh = rdoNu.Checked ? NhanVienDTO.Nu : NhanVienDTO.Nam,
        NgaySinh = dtpNgaySinh.Value.Date,
        SoDienThoai = txtSDT.Text,
        ChucVu = cboChucVu.SelectedItem as string ?? "",
        CaLam = cboCaLam.SelectedItem as string ?? "",
        NgayVaoLam = dtpNgayVao.Value.Date,
        Luong = nudLuong.Value,
        TrangThai = chkDangLam.Checked ? NhanVienDTO.DangLam : NhanVienDTO.NghiViec,
        TenDangNhap = txtTaiKhoan.Text
    };

    /// <summary>Chạy một thao tác và hiện thông báo lỗi phù hợp. Trả về true nếu thành công.</summary>
    private static bool ThucHien(Action action)
    {
        try
        {
            action();
            return true;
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
        return false;
    }

    // ------------------------------------------------------------ sự kiện nút
    private void btnThem_Click(object sender, EventArgs e)
    {
        string maMoi = "";
        if (!ThucHien(() => maMoi = bus.Them(DocForm(), txtMatKhau.Text))) return;

        NapDuLieu();
        LamMoiForm();
        MessageBox.Show($"Đã thêm nhân viên {maMoi}.", "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        if (!dangSua) return;

        if (coTaiKhoan && txtTaiKhoan.Text.Trim() == "" &&
            MessageBox.Show("Ô Tài khoản đang trống nên tài khoản đăng nhập của nhân viên này sẽ bị xóa. Tiếp tục?",
                "Dawn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        var nv = DocForm();
        if (!ThucHien(() => bus.Sua(nv, txtMatKhau.Text, Session.MaNV))) return;

        NapDuLieu(nv.MaNV);
        MessageBox.Show("Đã cập nhật thông tin nhân viên.", "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (!dangSua) return;

        string ma = txtMaNV.Text;
        if (MessageBox.Show($"Xóa nhân viên {ma} – {txtHoTen.Text}?", "Dawn",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;
        if (!ThucHien(() => bus.Xoa(ma, Session.MaNV))) return;

        NapDuLieu();
        LamMoiForm();
        MessageBox.Show("Đã xóa nhân viên.", "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        NapDuLieu();
        LamMoiForm();
    }
}