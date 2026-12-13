using System.Data;
using DawnWinery.DTO;
using Microsoft.Data.SqlClient;
using static DawnWinery.DAL.DataProvider;

namespace DawnWinery.DAL;

public class SanPhamDAL
{
    private const string SelectSql = @"
        SELECT s.MaSP, s.TenSP, s.MaLoai, l.TenLoai, l.Nhom, s.XuatXu, s.NamSX, s.DoCon,
               s.GiaNhap, s.GiaBan, s.SoLuongTon, s.HinhAnh, s.NgungBan
        FROM SanPham s JOIN LoaiSanPham l ON l.MaLoai = s.MaLoai";

    /// <summary>
    /// Tìm sản phẩm. Mọi điều kiện đều truyền bằng tham số (chống SQL Injection);
    /// tham số NULL nghĩa là "không lọc theo điều kiện đó".
    /// </summary>
    public List<SanPhamDTO> TimKiem(string tuKhoa, int? maLoai, string? nhom, bool chiDangBan)
    {
        string sql = SelectSql + @"
            WHERE (@kw = N'' OR s.MaSP LIKE @like OR s.TenSP LIKE @like OR s.XuatXu LIKE @like)
              AND (@loai IS NULL OR s.MaLoai = @loai)
              AND (@nhom IS NULL OR l.Nhom = @nhom)
              AND (@dangBan = 0 OR (s.NgungBan = 0 AND s.SoLuongTon > 0))
            ORDER BY s.MaSP";
        var dt = ExecuteQuery(sql,
            P("@kw", SqlDbType.NVarChar, tuKhoa, 100),
            P("@like", SqlDbType.NVarChar, "%" + tuKhoa + "%", 102),
            P("@loai", SqlDbType.Int, maLoai),
            P("@nhom", SqlDbType.NVarChar, nhom, 20),
            P("@dangBan", SqlDbType.Bit, chiDangBan));
        return dt.AsEnumerable().Select(Map).ToList();
    }

    public SanPhamDTO? LayTheoMa(string maSP)
    {
        var dt = ExecuteQuery(SelectSql + " WHERE s.MaSP = @ma", P("@ma", SqlDbType.VarChar, maSP, 10));
        return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
    }

    public bool TonTai(string maSP) =>
        Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM SanPham WHERE MaSP = @ma",
            P("@ma", SqlDbType.VarChar, maSP, 10))) > 0;

    /// <summary>Sản phẩm đã nằm trong hóa đơn / phiếu nhập thì không được xóa cứng.</summary>
    public bool DaPhatSinhGiaoDich(string maSP) =>
        Convert.ToInt32(ExecuteScalar(@"
            SELECT (SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaSP = @ma)
                 + (SELECT COUNT(*) FROM ChiTietPhieuNhap WHERE MaSP = @ma)",
            P("@ma", SqlDbType.VarChar, maSP, 10))) > 0;

    public void Them(SanPhamDTO s) => ExecuteNonQuery(@"
        INSERT INTO SanPham (MaSP, TenSP, MaLoai, XuatXu, NamSX, DoCon, GiaNhap, GiaBan, SoLuongTon, HinhAnh, NgungBan)
        VALUES (@ma, @ten, @loai, @xx, @nam, @dc, @gn, @gb, @ton, @anh, @ngung)", Params(s));

    /// <summary>Sửa thông tin. KHÔNG sửa tồn kho ở đây – tồn kho chỉ thay đổi qua Nhập kho / Thanh toán.</summary>
    public bool Sua(SanPhamDTO s) => ExecuteNonQuery(@"
        UPDATE SanPham SET TenSP = @ten, MaLoai = @loai, XuatXu = @xx, NamSX = @nam, DoCon = @dc,
                           GiaNhap = @gn, GiaBan = @gb, HinhAnh = @anh, NgungBan = @ngung
        WHERE MaSP = @ma", Params(s)) > 0;

    public bool Xoa(string maSP) =>
        ExecuteNonQuery("DELETE FROM SanPham WHERE MaSP = @ma", P("@ma", SqlDbType.VarChar, maSP, 10)) > 0;

    /// <summary>
    /// Nhập kho trong MỘT Transaction: tạo phiếu nhập → chi tiết → cộng tồn kho và cập nhật giá nhập.
    /// Lỗi ở bất kỳ bước nào → Rollback.
    /// </summary>
    public void NhapKho(PhieuNhapDTO pn) => ChayTrongTransaction((conn, tran) =>
    {
        int maPN;
        using (var cmd = CreateCommand(conn, @"
            INSERT INTO PhieuNhap (MaNV, GhiChu) VALUES (@nv, @gc);
            SELECT CAST(SCOPE_IDENTITY() AS INT);", tran,
            P("@nv", SqlDbType.VarChar, pn.MaNV, 10),
            P("@gc", SqlDbType.NVarChar, pn.GhiChu, 200)))
            maPN = (int)cmd.ExecuteScalar()!;

        using (var cmd = CreateCommand(conn, @"
            INSERT INTO ChiTietPhieuNhap (MaPN, MaSP, SoLuong, GiaNhap) VALUES (@pn, @sp, @sl, @gia)", tran,
            P("@pn", SqlDbType.Int, maPN),
            P("@sp", SqlDbType.VarChar, pn.MaSP, 10),
            P("@sl", SqlDbType.Int, pn.SoLuong),
            P("@gia", SqlDbType.Decimal, pn.GiaNhap)))
            cmd.ExecuteNonQuery();

        using (var cmd = CreateCommand(conn, @"
            UPDATE SanPham SET SoLuongTon = SoLuongTon + @sl, GiaNhap = @gia WHERE MaSP = @sp", tran,
            P("@sl", SqlDbType.Int, pn.SoLuong),
            P("@gia", SqlDbType.Decimal, pn.GiaNhap),
            P("@sp", SqlDbType.VarChar, pn.MaSP, 10)))
            if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("Không tìm thấy sản phẩm.");
        return maPN;
    });

    private static SqlParameter[] Params(SanPhamDTO s) => new[]
    {
        P("@ma", SqlDbType.VarChar, s.MaSP, 10),
        P("@ten", SqlDbType.NVarChar, s.TenSP, 100),
        P("@loai", SqlDbType.Int, s.MaLoai),
        P("@xx", SqlDbType.NVarChar, s.XuatXu, 50),
        P("@nam", SqlDbType.Int, s.NamSX),
        P("@dc", SqlDbType.Decimal, s.DoCon),
        P("@gn", SqlDbType.Decimal, s.GiaNhap),
        P("@gb", SqlDbType.Decimal, s.GiaBan),
        P("@ton", SqlDbType.Int, s.SoLuongTon),
        P("@anh", SqlDbType.NVarChar, s.HinhAnh, 260),
        P("@ngung", SqlDbType.Bit, s.NgungBan)
    };

    private static SanPhamDTO Map(DataRow r) => new()
    {
        MaSP = (string)r["MaSP"],
        TenSP = (string)r["TenSP"],
        MaLoai = (int)r["MaLoai"],
        TenLoai = (string)r["TenLoai"],
        Nhom = (string)r["Nhom"],
        XuatXu = r["XuatXu"] as string,
        NamSX = r["NamSX"] as int?,
        DoCon = r["DoCon"] as decimal?,
        GiaNhap = (decimal)r["GiaNhap"],
        GiaBan = (decimal)r["GiaBan"],
        SoLuongTon = (int)r["SoLuongTon"],
        HinhAnh = r["HinhAnh"] as string,
        NgungBan = (bool)r["NgungBan"]
    };
}
