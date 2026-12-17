using System.Text.RegularExpressions;
using DawnWinery.DAL;
using DawnWinery.DTO;

namespace DawnWinery.BUS;

public class NhanVienBUS
{
    public static readonly string[] DsChucVu = { "Quản lý", "Thu ngân", "Sommelier", "Phục vụ", "Bếp" };
    public static readonly string[] DsCaLam = { "Sáng", "Chiều", "Tối" };

    public const int TuoiToiThieu = 18;
    public const int MatKhauToiThieu = 6;

    private readonly NhanVienDAL dal = new();
    private readonly TaiKhoanDAL taiKhoanDal = new();

    public List<NhanVienDTO> TimKiem(string tuKhoa, string? chucVu) => dal.TimKiem(tuKhoa.Trim(), chucVu);

    public NhanVienDTO? LayTheoMa(string maNV) => dal.LayTheoMa(maNV);

    /// <summary>
    /// Thêm nhân viên. <paramref name="matKhau"/> là mật khẩu THÔ người dùng gõ; chỉ cần khi nv.TenDangNhap có giá trị.
    /// Trả về mã NV vừa được sinh.
    /// </summary>
    public string Them(NhanVienDTO nv, string matKhau)
    {
        KiemTra(nv);
        var tk = TaoTaiKhoan(nv, matKhau, daCoTaiKhoan: false);
        return dal.Them(nv, tk);
    }

    /// <summary>
    /// Sửa nhân viên. Mật khẩu để trống = giữ nguyên mật khẩu cũ.
    /// Tên đăng nhập để trống = nhân viên không có tài khoản (tài khoản cũ nếu có sẽ bị xóa).
    /// </summary>
    public void Sua(NhanVienDTO nv, string matKhau, string maNVDangNhap)
    {
        if (string.IsNullOrWhiteSpace(nv.MaNV))
            throw new ArgumentException("Hãy chọn một nhân viên trong danh sách để sửa.");
        var cu = dal.LayTheoMa(nv.MaNV) ?? throw new ArgumentException("Không tìm thấy nhân viên (có thể đã bị xóa).");
        KiemTra(nv);

        // Người đang đăng nhập không được tự khóa mình (nếu không có thể không còn ai là Quản lý).
        if (nv.MaNV == maNVDangNhap)
        {
            if (nv.TrangThai != NhanVienDTO.DangLam)
                throw new ArgumentException("Không thể chuyển chính tài khoản đang đăng nhập sang Nghỉ việc.");
            if (nv.ChucVu != cu.ChucVu)
                throw new ArgumentException("Không thể tự đổi chức vụ của chính mình. Hãy nhờ một quản lý khác thực hiện.");
            if (string.IsNullOrWhiteSpace(nv.TenDangNhap))
                throw new ArgumentException("Không thể xóa tài khoản của chính người đang đăng nhập.");
        }

        var tk = TaoTaiKhoan(nv, matKhau, daCoTaiKhoan: cu.TenDangNhap != null);
        dal.Sua(nv, tk);
    }

    public void Xoa(string maNV, string maNVDangNhap)
    {
        if (string.IsNullOrWhiteSpace(maNV))
            throw new ArgumentException("Hãy chọn một nhân viên trong danh sách để xóa.");
        if (maNV == maNVDangNhap)
            throw new ArgumentException("Không thể xóa chính tài khoản đang đăng nhập.");
        if (dal.DaPhatSinhDuLieu(maNV))
            throw new ArgumentException(
                "Nhân viên này đã lập hóa đơn / phiếu nhập nên không thể xóa (sẽ mất lịch sử).\n" +
                "Hãy bỏ chọn \"Đang làm việc\" rồi bấm Sửa để chuyển sang Nghỉ việc.");
        dal.Xoa(maNV);
    }

    /// <summary>Chuẩn hóa SĐT: bỏ khoảng trắng, dấu chấm, gạch ngang.</summary>
    public static string ChuanHoaSdt(string sdt) => Regex.Replace(sdt, @"[\s.\-]", "");

    private static void KiemTra(NhanVienDTO nv)
    {
        nv.HoTen = Regex.Replace(nv.HoTen.Trim(), @"\s+", " ");
        nv.SoDienThoai = ChuanHoaSdt(nv.SoDienThoai);
        nv.NgaySinh = nv.NgaySinh.Date;
        nv.NgayVaoLam = nv.NgayVaoLam.Date;

        if (nv.HoTen == "") throw new ArgumentException("Vui lòng nhập họ tên.");
        if (nv.HoTen.Length > 100) throw new ArgumentException("Họ tên tối đa 100 ký tự.");
        if (nv.GioiTinh != NhanVienDTO.Nam && nv.GioiTinh != NhanVienDTO.Nu)
            throw new ArgumentException("Vui lòng chọn giới tính.");
        if (!Regex.IsMatch(nv.SoDienThoai, @"^0\d{9}$"))
            throw new ArgumentException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.");
        if (!DsChucVu.Contains(nv.ChucVu)) throw new ArgumentException("Vui lòng chọn chức vụ.");
        if (!DsCaLam.Contains(nv.CaLam)) throw new ArgumentException("Vui lòng chọn ca làm.");

        if (nv.NgaySinh > DateTime.Today.AddYears(-TuoiToiThieu))
            throw new ArgumentException($"Nhân viên phải đủ {TuoiToiThieu} tuổi.");
        if (nv.NgayVaoLam > DateTime.Today)
            throw new ArgumentException("Ngày vào làm không được ở tương lai.");
        if (nv.NgayVaoLam < nv.NgaySinh.AddYears(TuoiToiThieu))
            throw new ArgumentException($"Ngày vào làm phải sau khi nhân viên đủ {TuoiToiThieu} tuổi.");

        if (nv.Luong <= 0) throw new ArgumentException("Lương phải lớn hơn 0.");
        if (nv.TrangThai != NhanVienDTO.DangLam && nv.TrangThai != NhanVienDTO.NghiViec)
            throw new ArgumentException("Trạng thái không hợp lệ.");
    }

    /// <summary>
    /// Kiểm tra phần tài khoản và dựng TaiKhoanDTO (mật khẩu đã băm).
    /// Trả về null nếu nhân viên không có tài khoản.
    /// </summary>
    private TaiKhoanDTO? TaoTaiKhoan(NhanVienDTO nv, string matKhau, bool daCoTaiKhoan)
    {
        string ten = (nv.TenDangNhap ?? "").Trim();
        nv.TenDangNhap = ten == "" ? null : ten;

        if (ten == "")
        {
            if (matKhau != "")
                throw new ArgumentException("Bạn đã nhập mật khẩu nhưng chưa nhập tên đăng nhập.");
            return null;
        }

        if (!Regex.IsMatch(ten, @"^[A-Za-z0-9._]{3,30}$"))
            throw new ArgumentException("Tên đăng nhập gồm 3–30 ký tự: chữ không dấu, số, dấu chấm hoặc gạch dưới.");
        if (taiKhoanDal.TonTaiTenDangNhap(ten, string.IsNullOrEmpty(nv.MaNV) ? null : nv.MaNV))
            throw new ArgumentException($"Tên đăng nhập \"{ten}\" đã có người dùng.");

        if (matKhau == "")
        {
            if (!daCoTaiKhoan)
                throw new ArgumentException("Nhân viên chưa có tài khoản, vui lòng nhập mật khẩu.");
        }
        else if (matKhau.Length < MatKhauToiThieu)
        {
            throw new ArgumentException($"Mật khẩu tối thiểu {MatKhauToiThieu} ký tự.");
        }

        return new TaiKhoanDTO
        {
            TenDangNhap = ten,
            MaNV = nv.MaNV,
            VaiTro = TaiKhoanBUS.VaiTroTheoChucVu(nv.ChucVu),
            MatKhauHash = matKhau == "" ? "" : TaiKhoanBUS.BamMatKhau(matKhau)   // "" = giữ mật khẩu cũ
        };
    }
}