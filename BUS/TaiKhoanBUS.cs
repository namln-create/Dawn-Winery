using System.Security.Cryptography;
using System.Text;
using DawnWinery.DAL;
using DawnWinery.DTO;

namespace DawnWinery.BUS;

public class TaiKhoanBUS
{
    private readonly TaiKhoanDAL dal = new();

    /// <summary>Băm SHA-256, trả về 64 ký tự HEX (đúng định dạng cột MatKhauHash). Không bao giờ lưu mật khẩu thô.</summary>
    public static string BamMatKhau(string matKhau) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(matKhau)));

    /// <summary>Chức vụ của nhân viên → vai trò phân quyền (Quản lý / Thu Ngân / Phục vụ).</summary>
    public static string VaiTroTheoChucVu(string chucVu) => chucVu switch
    {
        "Quản lý" => TaiKhoanDTO.QuanLy,
        "Thu ngân" => TaiKhoanDTO.ThuNgan,
        _ => TaiKhoanDTO.PhucVu      // Sommelier, Phục vụ, Bếp
    };

    /// <summary>Dùng cho frmLogin. Trả về null nếu sai tên/mật khẩu hoặc nhân viên đã nghỉ việc.</summary>
    public TaiKhoanDTO? DangNhap(string tenDangNhap, string matKhau)
    {
        tenDangNhap = tenDangNhap.Trim();
        if (tenDangNhap == "" || matKhau == "")
            throw new ArgumentException("Vui lòng nhập đầy đủ thông tin.");
        return dal.DangNhap(tenDangNhap, BamMatKhau(matKhau));
    }
}