namespace DawnWinery.DTO;

public class TaiKhoanDTO
{
    public const string QuanLy = "Quản lý";
    public const string ThuNgan = "Thu Ngân";   // chữ N viết hoa – đúng theo CHECK của bảng TaiKhoan
    public const string PhucVu = "Phục vụ";

    public string TenDangNhap { get; set; } = "";

    /// <summary>SHA-256 dạng HEX (64 ký tự). Rỗng khi sửa = giữ nguyên mật khẩu cũ.</summary>
    public string MatKhauHash { get; set; } = "";

    public string MaNV { get; set; } = "";
    public string VaiTro { get; set; } = PhucVu;

    /// <summary>Họ tên nhân viên – chỉ được điền khi đăng nhập (để hiện lên thanh chào).</summary>
    public string HoTen { get; set; } = "";

    public override string ToString() => $"{TenDangNhap} ({VaiTro})";
}