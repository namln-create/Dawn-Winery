using System.Data;
using DawnWinery.DTO;
using Microsoft.Data.SqlClient;
using static DawnWinery.DAL.DataProvider;

namespace DawnWinery.DAL;

public class NhanVienDAL
{
    private const string SelectNhanVien = @"
        SELECT n.MaNV, n.HoTen, n.GioiTinh, n.NgaySinh, n.SoDienThoai, n.ChucVu, n.CaLam,
               n.NgayVaoLam, n.Luong, n.TrangThai, t.TenDangNhap
        FROM NhanVien n LEFT JOIN TaiKhoan t ON t.MaNV = n.MaNV";

    /// <summary>Tìm theo tên hoặc mã; chucVu = null là tất cả chức vụ.</summary>
    public List<NhanVienDTO> TimKiem(string tuKhoa, string? chucVu)
    {
        var dt = ExecuteQuery(SelectNhanVien + @"
            WHERE (@kw = N'' OR n.HoTen LIKE @like OR n.MaNV LIKE @like)
              AND (@cv IS NULL OR n.ChucVu = @cv)
            ORDER BY n.MaNV",
            P("@kw", SqlDbType.NVarChar, tuKhoa, 100),
            P("@like", SqlDbType.NVarChar, "%" + tuKhoa + "%", 102),
            P("@cv", SqlDbType.NVarChar, chucVu, 30));
        return dt.AsEnumerable().Select(Map).ToList();
    }

    public NhanVienDTO? LayTheoMa(string maNV)
    {
        var dt = ExecuteQuery(SelectNhanVien + " WHERE n.MaNV = @ma",
            P("@ma", SqlDbType.VarChar, maNV, 10));
        return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
    }

    /// <summary>
    /// Thêm nhân viên (và tài khoản nếu có) trong MỘT transaction. Mã NV được sinh tự động
    /// (NV001, NV002…) ngay trong transaction nên không bị trùng. Trả về mã vừa tạo.
    /// </summary>
    public string Them(NhanVienDTO nv, TaiKhoanDTO? tk) =>
        ChayTrongTransaction((conn, tran) =>
        {
            using (var cmd = CreateCommand(conn, @"
                SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaNV, 3, 8) AS INT)), 0) + 1
                FROM NhanVien WITH (UPDLOCK, HOLDLOCK)
                WHERE MaNV LIKE 'NV[0-9]%'", tran))
            {
                nv.MaNV = "NV" + Convert.ToInt32(cmd.ExecuteScalar()).ToString("D3");
            }

            using (var cmd = CreateCommand(conn, @"
                INSERT INTO NhanVien (MaNV, HoTen, GioiTinh, NgaySinh, SoDienThoai, ChucVu, CaLam, NgayVaoLam, Luong, TrangThai)
                VALUES (@ma, @ten, @gt, @ns, @sdt, @cv, @ca, @nv, @luong, @tt)", tran, ThamSo(nv)))
            {
                cmd.ExecuteNonQuery();
            }

            if (tk != null)
            {
                tk.MaNV = nv.MaNV;
                TaiKhoanDAL.Them(conn, tran, tk);
            }
            return nv.MaNV;
        });

    /// <summary>Sửa nhân viên + tài khoản. tk = null nghĩa là nhân viên không có tài khoản (xóa nếu đang có).</summary>
    public void Sua(NhanVienDTO nv, TaiKhoanDTO? tk)
    {
        ChayTrongTransaction<object?>((conn, tran) =>
        {
            using (var cmd = CreateCommand(conn, @"
                UPDATE NhanVien
                SET HoTen = @ten, GioiTinh = @gt, NgaySinh = @ns, SoDienThoai = @sdt, ChucVu = @cv,
                    CaLam = @ca, NgayVaoLam = @nv, Luong = @luong, TrangThai = @tt
                WHERE MaNV = @ma", tran, ThamSo(nv)))
            {
                if (cmd.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException($"Không tìm thấy nhân viên {nv.MaNV}.");
            }

            if (tk == null) TaiKhoanDAL.XoaTheoMaNV(conn, tran, nv.MaNV);
            else TaiKhoanDAL.Luu(conn, tran, tk);
            return null;
        });
    }

    /// <summary>Xóa tài khoản rồi xóa nhân viên trong một transaction.</summary>
    public void Xoa(string maNV)
    {
        ChayTrongTransaction<object?>((conn, tran) =>
        {
            TaiKhoanDAL.XoaTheoMaNV(conn, tran, maNV);
            using var cmd = CreateCommand(conn, "DELETE FROM NhanVien WHERE MaNV = @ma", tran,
                P("@ma", SqlDbType.VarChar, maNV, 10));
            if (cmd.ExecuteNonQuery() == 0)
                throw new InvalidOperationException($"Không tìm thấy nhân viên {maNV}.");
            return null;
        });
    }

    /// <summary>Nhân viên đã lập hóa đơn hoặc phiếu nhập → không được xóa (khóa ngoại + mất lịch sử).</summary>
    public bool DaPhatSinhDuLieu(string maNV) =>
        Convert.ToInt32(ExecuteScalar(@"
            SELECT (SELECT COUNT(*) FROM HoaDon   WHERE MaNV = @ma)
                 + (SELECT COUNT(*) FROM PhieuNhap WHERE MaNV = @ma)",
            P("@ma", SqlDbType.VarChar, maNV, 10))) > 0;

    private static SqlParameter[] ThamSo(NhanVienDTO nv) => new[]
    {
        P("@ma", SqlDbType.VarChar, nv.MaNV, 10),
        P("@ten", SqlDbType.NVarChar, nv.HoTen, 100),
        P("@gt", SqlDbType.NVarChar, nv.GioiTinh, 5),
        P("@ns", SqlDbType.Date, nv.NgaySinh.Date),
        P("@sdt", SqlDbType.VarChar, nv.SoDienThoai, 10),
        P("@cv", SqlDbType.NVarChar, nv.ChucVu, 30),
        P("@ca", SqlDbType.NVarChar, nv.CaLam, 10),
        P("@nv", SqlDbType.Date, nv.NgayVaoLam.Date),
        P("@luong", SqlDbType.Decimal, nv.Luong),
        P("@tt", SqlDbType.NVarChar, nv.TrangThai, 20)
    };

    private static NhanVienDTO Map(DataRow r) => new()
    {
        MaNV = (string)r["MaNV"],
        HoTen = (string)r["HoTen"],
        GioiTinh = (string)r["GioiTinh"],
        NgaySinh = (DateTime)r["NgaySinh"],
        SoDienThoai = (string)r["SoDienThoai"],
        ChucVu = (string)r["ChucVu"],
        CaLam = (string)r["CaLam"],
        NgayVaoLam = (DateTime)r["NgayVaoLam"],
        Luong = (decimal)r["Luong"],
        TrangThai = (string)r["TrangThai"],
        TenDangNhap = r["TenDangNhap"] as string
    };
}