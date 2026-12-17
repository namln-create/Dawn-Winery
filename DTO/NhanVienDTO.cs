namespace DawnWinery.DTO;

public class NhanVienDTO
{
    public const string Nam = "Nam";
    public const string Nu = "Nữ";
    public const string DangLam = "Đang làm";
    public const string NghiViec = "Nghỉ việc";

    public string MaNV { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string GioiTinh { get; set; } = Nam;
    public DateTime NgaySinh { get; set; } = DateTime.Today.AddYears(-20);
    public string SoDienThoai { get; set; } = "";
    public string ChucVu { get; set; } = "";
    public string CaLam { get; set; } = "Sáng";
    public DateTime NgayVaoLam { get; set; } = DateTime.Today;
    public decimal Luong { get; set; }
    public string TrangThai { get; set; } = DangLam;

    /// <summary>Tên đăng nhập của nhân viên (null = chưa có tài khoản). Lấy từ LEFT JOIN bảng TaiKhoan.</summary>
    public string? TenDangNhap { get; set; }

    public override string ToString() => $"{MaNV} – {HoTen}";
}