using System.Data;
using DawnWinery.DTO;
using Microsoft.Data.SqlClient;
using static DawnWinery.DAL.DataProvider;

namespace DawnWinery.DAL;

public class TaiKhoanDAL
{
    /// <summary>Trả về tài khoản nếu đúng tên + mật khẩu băm và nhân viên còn đang làm; ngược lại null.</summary>
    public TaiKhoanDTO? DangNhap(string tenDangNhap, string matKhauHash)
    {
        var dt = ExecuteQuery(@"
            SELECT t.TenDangNhap, t.MaNV, t.VaiTro, n.HoTen
            FROM TaiKhoan t JOIN NhanVien n ON n.MaNV = t.MaNV
            WHERE t.TenDangNhap = @u AND t.MatKhauHash = @h AND n.TrangThai = N'Đang làm'",
            P("@u", SqlDbType.VarChar, tenDangNhap, 30),
            P("@h", SqlDbType.Char, matKhauHash, 64));
        if (dt.Rows.Count == 0) return null;
        var r = dt.Rows[0];
        return new TaiKhoanDTO
        {
            TenDangNhap = (string)r["TenDangNhap"],
            MaNV = (string)r["MaNV"],
            VaiTro = (string)r["VaiTro"],
            HoTen = (string)r["HoTen"]
        };
    }

    /// <summary>Tên đăng nhập đã có người dùng chưa (bỏ qua tài khoản của nhân viên <paramref name="boQuaMaNV"/>).</summary>
    public bool TonTaiTenDangNhap(string tenDangNhap, string? boQuaMaNV) =>
        Convert.ToInt32(ExecuteScalar(@"
            SELECT COUNT(*) FROM TaiKhoan
            WHERE TenDangNhap = @u AND (@bo IS NULL OR MaNV <> @bo)",
            P("@u", SqlDbType.VarChar, tenDangNhap, 30),
            P("@bo", SqlDbType.VarChar, boQuaMaNV, 10))) > 0;

    // ---- Các hàm dưới đây chạy BÊN TRONG transaction của NhanVienDAL ----

    internal static void Them(SqlConnection conn, SqlTransaction tran, TaiKhoanDTO tk)
    {
        using var cmd = CreateCommand(conn, @"
            INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, MaNV, VaiTro)
            VALUES (@u, @h, @ma, @vt)", tran,
            P("@u", SqlDbType.VarChar, tk.TenDangNhap, 30),
            P("@h", SqlDbType.Char, tk.MatKhauHash, 64),
            P("@ma", SqlDbType.VarChar, tk.MaNV, 10),
            P("@vt", SqlDbType.NVarChar, tk.VaiTro, 20));
        cmd.ExecuteNonQuery();
    }

    /// <summary>Cập nhật tài khoản của nhân viên; chưa có thì tạo mới. MatKhauHash rỗng = giữ mật khẩu cũ.</summary>
    internal static void Luu(SqlConnection conn, SqlTransaction tran, TaiKhoanDTO tk)
    {
        int soDong;
        using (var cmd = CreateCommand(conn, @"
            UPDATE TaiKhoan
            SET TenDangNhap = @u, VaiTro = @vt, MatKhauHash = ISNULL(@h, MatKhauHash)
            WHERE MaNV = @ma", tran,
            P("@u", SqlDbType.VarChar, tk.TenDangNhap, 30),
            P("@vt", SqlDbType.NVarChar, tk.VaiTro, 20),
            P("@h", SqlDbType.Char, string.IsNullOrEmpty(tk.MatKhauHash) ? null : tk.MatKhauHash, 64),
            P("@ma", SqlDbType.VarChar, tk.MaNV, 10)))
        {
            soDong = cmd.ExecuteNonQuery();
        }
        if (soDong == 0) Them(conn, tran, tk);
    }

    internal static void XoaTheoMaNV(SqlConnection conn, SqlTransaction tran, string maNV)
    {
        using var cmd = CreateCommand(conn, "DELETE FROM TaiKhoan WHERE MaNV = @ma", tran,
            P("@ma", SqlDbType.VarChar, maNV, 10));
        cmd.ExecuteNonQuery();
    }
}