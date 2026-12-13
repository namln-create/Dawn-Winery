using System.Data;
using DawnWinery.DTO;
using Microsoft.Data.SqlClient;
using static DawnWinery.DAL.DataProvider;

namespace DawnWinery.DAL;

public class HoaDonDAL
{
    /// <summary>Đơn đang chờ thanh toán của một bàn (kèm chi tiết), null nếu bàn chưa gọi món.</summary>
    public HoaDonDTO? LayDonCho(string maBan)
    {
        var dt = ExecuteQuery(@"
            SELECT MaHD, MaBan, MaNV, NgayLap, TamTinh, GiamGia, TongTien, PhuongThucTT, TrangThai
            FROM HoaDon WHERE MaBan = @ban AND TrangThai = N'Chờ thanh toán'",
            P("@ban", SqlDbType.VarChar, maBan, 10));
        if (dt.Rows.Count == 0) return null;

        var r = dt.Rows[0];
        var hd = new HoaDonDTO
        {
            MaHD = (int)r["MaHD"],
            MaBan = (string)r["MaBan"],
            MaNV = (string)r["MaNV"],
            NgayLap = (DateTime)r["NgayLap"],
            TamTinh = (decimal)r["TamTinh"],
            GiamGia = (decimal)r["GiamGia"],
            TongTien = (decimal)r["TongTien"],
            PhuongThucTT = r["PhuongThucTT"] as string,
            TrangThai = (string)r["TrangThai"]
        };

        var ct = ExecuteQuery(@"
            SELECT c.MaSP, s.TenSP, c.SoLuong, c.DonGia
            FROM ChiTietHoaDon c JOIN SanPham s ON s.MaSP = c.MaSP
            WHERE c.MaHD = @hd ORDER BY s.TenSP",
            P("@hd", SqlDbType.Int, hd.MaHD));
        hd.ChiTiet = ct.AsEnumerable().Select(x => new ChiTietHoaDonDTO
        {
            MaSP = (string)x["MaSP"],
            TenSP = (string)x["TenSP"],
            SoLuong = (int)x["SoLuong"],
            DonGia = (decimal)x["DonGia"]
        }).ToList();
        return hd;
    }

    /// <summary>Lưu (tạo mới hoặc ghi đè) đơn chờ thanh toán của bàn. Không trừ kho.</summary>
    public int LuuDonCho(HoaDonDTO hd) => ChayTrongTransaction((conn, tran) =>
    {
        int maHD = GhiDon(conn, tran, hd);
        BanDAL.DatTrangThai(conn, tran, hd.MaBan, BanDTO.DangDung);
        return maHD;
    });

    /// <summary>
    /// Thanh toán trong MỘT SqlTransaction:
    ///   1. Ghi đơn (header + chi tiết)
    ///   2. Trừ tồn kho từng món – chỉ trừ khi còn đủ hàng, không đủ → ném lỗi
    ///   3. Chuyển hóa đơn sang "Đã thanh toán"
    ///   4. Tính lại trạng thái bàn
    /// Bất kỳ bước nào lỗi → Rollback toàn bộ: không có hóa đơn, tồn kho và bàn giữ nguyên.
    /// </summary>
    public int ThanhToan(HoaDonDTO hd) => ChayTrongTransaction((conn, tran) =>
    {
        int maHD = GhiDon(conn, tran, hd);

        foreach (var ct in hd.ChiTiet)
        {
            using var cmd = CreateCommand(conn, @"
                UPDATE SanPham SET SoLuongTon = SoLuongTon - @sl
                WHERE MaSP = @sp AND SoLuongTon >= @sl", tran,
                P("@sl", SqlDbType.Int, ct.SoLuong),
                P("@sp", SqlDbType.VarChar, ct.MaSP, 10));
            if (cmd.ExecuteNonQuery() == 0)
            {
                using var cmdTon = CreateCommand(conn, "SELECT SoLuongTon FROM SanPham WHERE MaSP = @sp", tran,
                    P("@sp", SqlDbType.VarChar, ct.MaSP, 10));
                var ton = cmdTon.ExecuteScalar();
                throw new InvalidOperationException(
                    $"\"{ct.TenSP}\" chỉ còn {ton ?? 0} trong kho, không đủ {ct.SoLuong}.");
            }
        }

        using (var cmd = CreateCommand(conn, @"
            UPDATE HoaDon SET TrangThai = N'Đã thanh toán', NgayLap = GETDATE(), PhuongThucTT = @pt
            WHERE MaHD = @hd", tran,
            P("@pt", SqlDbType.NVarChar, hd.PhuongThucTT, 20),
            P("@hd", SqlDbType.Int, maHD)))
            cmd.ExecuteNonQuery();

        BanDAL.TinhLaiTrangThai(conn, tran, hd.MaBan, giuDangDung: false);
        return maHD;
    });

    /// <summary>Hủy đơn chờ của bàn (nếu có) và giải phóng bàn.</summary>
    public void HuyDonCho(string maBan) => ChayTrongTransaction((conn, tran) =>
    {
        using (var cmd = CreateCommand(conn,
                   "DELETE FROM HoaDon WHERE MaBan = @ban AND TrangThai = N'Chờ thanh toán'", tran,
                   P("@ban", SqlDbType.VarChar, maBan, 10)))
            cmd.ExecuteNonQuery();
        BanDAL.TinhLaiTrangThai(conn, tran, maBan, giuDangDung: false);
        return 0;
    });

    /// <summary>Ghi header + chi tiết cho đơn chờ của bàn (tạo nếu chưa có), trả về MaHD.</summary>
    private static int GhiDon(SqlConnection conn, SqlTransaction tran, HoaDonDTO hd)
    {
        int maHD;
        using (var cmd = CreateCommand(conn, @"
            DECLARE @ma INT = (SELECT MaHD FROM HoaDon WITH (UPDLOCK)
                               WHERE MaBan = @ban AND TrangThai = N'Chờ thanh toán');
            IF @ma IS NULL
            BEGIN
                INSERT INTO HoaDon (MaBan, MaNV, TamTinh, GiamGia, TongTien, PhuongThucTT)
                VALUES (@ban, @nv, @tt, @gg, @tong, @pt);
                SET @ma = SCOPE_IDENTITY();
            END
            ELSE
                UPDATE HoaDon SET MaNV = @nv, TamTinh = @tt, GiamGia = @gg, TongTien = @tong, PhuongThucTT = @pt
                WHERE MaHD = @ma;
            DELETE FROM ChiTietHoaDon WHERE MaHD = @ma;
            SELECT @ma;", tran,
            P("@ban", SqlDbType.VarChar, hd.MaBan, 10),
            P("@nv", SqlDbType.VarChar, hd.MaNV, 10),
            P("@tt", SqlDbType.Decimal, hd.TamTinh),
            P("@gg", SqlDbType.Decimal, hd.GiamGia),
            P("@tong", SqlDbType.Decimal, hd.TongTien),
            P("@pt", SqlDbType.NVarChar, hd.PhuongThucTT, 20)))
            maHD = Convert.ToInt32(cmd.ExecuteScalar());

        foreach (var ct in hd.ChiTiet)
        {
            using var cmd = CreateCommand(conn, @"
                INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@hd, @sp, @sl, @gia)", tran,
                P("@hd", SqlDbType.Int, maHD),
                P("@sp", SqlDbType.VarChar, ct.MaSP, 10),
                P("@sl", SqlDbType.Int, ct.SoLuong),
                P("@gia", SqlDbType.Decimal, ct.DonGia));
            cmd.ExecuteNonQuery();
        }
        return maHD;
    }
}
