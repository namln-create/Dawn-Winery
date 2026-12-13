using System.Data;
using DawnWinery.DTO;
using Microsoft.Data.SqlClient;
using static DawnWinery.DAL.DataProvider;

namespace DawnWinery.DAL;

public class BanDAL
{
    public List<BanDTO> LayTatCa(string? khuVuc = null)
    {
        var dt = ExecuteQuery(@"
            SELECT MaBan, KhuVuc, SoGhe, TrangThai FROM Ban
            WHERE @kv IS NULL OR KhuVuc = @kv
            ORDER BY CASE WHEN MaBan LIKE 'VIP%' THEN 1 ELSE 0 END, MaBan",
            P("@kv", SqlDbType.NVarChar, khuVuc, 30));
        return dt.AsEnumerable().Select(r => new BanDTO
        {
            MaBan = (string)r["MaBan"],
            KhuVuc = (string)r["KhuVuc"],
            SoGhe = (int)r["SoGhe"],
            TrangThai = (string)r["TrangThai"]
        }).ToList();
    }

    public List<string> LayKhuVuc()
    {
        var dt = ExecuteQuery("SELECT DISTINCT KhuVuc FROM Ban ORDER BY KhuVuc");
        return dt.AsEnumerable().Select(r => (string)r["KhuVuc"]).ToList();
    }

    /// <summary>
    /// Tính lại trạng thái một bàn theo dữ liệu thật (gọi bên trong Transaction):
    ///   - có đơn "Chờ thanh toán"                          → Đang dùng
    ///   - đang "Đang dùng" và <paramref name="giuDangDung"/> → giữ Đang dùng (khách đã nhận bàn)
    ///   - có lượt đặt "Đã đặt" trong hôm nay                → Đã đặt
    ///   - còn lại                                           → Trống
    /// </summary>
    internal static void TinhLaiTrangThai(SqlConnection conn, SqlTransaction tran, string maBan, bool giuDangDung)
    {
        using var cmd = CreateCommand(conn, @"
            UPDATE Ban SET TrangThai =
                CASE
                    WHEN EXISTS (SELECT 1 FROM HoaDon WHERE MaBan = @ban AND TrangThai = N'Chờ thanh toán') THEN N'Đang dùng'
                    WHEN @giu = 1 AND TrangThai = N'Đang dùng' THEN N'Đang dùng'
                    WHEN EXISTS (SELECT 1 FROM DatBan WHERE MaBan = @ban AND TrangThai = N'Đã đặt'
                                 AND CAST(ThoiGian AS DATE) = CAST(GETDATE() AS DATE)) THEN N'Đã đặt'
                    ELSE N'Trống'
                END
            WHERE MaBan = @ban", tran,
            P("@ban", SqlDbType.VarChar, maBan, 10),
            P("@giu", SqlDbType.Bit, giuDangDung));
        if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException($"Không tìm thấy bàn {maBan}.");
    }

    internal static void DatTrangThai(SqlConnection conn, SqlTransaction tran, string maBan, string trangThai)
    {
        using var cmd = CreateCommand(conn, "UPDATE Ban SET TrangThai = @tt WHERE MaBan = @ban", tran,
            P("@tt", SqlDbType.NVarChar, trangThai, 20),
            P("@ban", SqlDbType.VarChar, maBan, 10));
        if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException($"Không tìm thấy bàn {maBan}.");
    }
}
