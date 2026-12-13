using System.Data;
using DawnWinery.DTO;
using Microsoft.Data.SqlClient;
using static DawnWinery.DAL.DataProvider;

namespace DawnWinery.DAL;

public class DatBanDAL
{
    /// <summary>Lượt đặt từ hôm nay trở đi, lọc theo tên/SĐT và khu vực.</summary>
    public List<DatBanDTO> TimKiem(string tuKhoa, string? khuVuc)
    {
        var dt = ExecuteQuery(@"
            SELECT d.MaDatBan, d.MaBan, b.KhuVuc, d.TenKhach, d.SoDienThoai, d.ThoiGian, d.SoNguoi, d.GhiChu, d.TrangThai
            FROM DatBan d JOIN Ban b ON b.MaBan = d.MaBan
            WHERE CAST(d.ThoiGian AS DATE) >= CAST(GETDATE() AS DATE)
              AND (@kw = N'' OR d.TenKhach LIKE @like OR d.SoDienThoai LIKE @like)
              AND (@kv IS NULL OR b.KhuVuc = @kv)
            ORDER BY CASE d.TrangThai WHEN N'Đã đặt' THEN 0 WHEN N'Đã nhận' THEN 1 ELSE 2 END, d.ThoiGian",
            P("@kw", SqlDbType.NVarChar, tuKhoa, 100),
            P("@like", SqlDbType.NVarChar, "%" + tuKhoa + "%", 102),
            P("@kv", SqlDbType.NVarChar, khuVuc, 30));
        return dt.AsEnumerable().Select(Map).ToList();
    }

    public DatBanDTO? LayTheoMa(int maDatBan)
    {
        var dt = ExecuteQuery(@"
            SELECT d.MaDatBan, d.MaBan, b.KhuVuc, d.TenKhach, d.SoDienThoai, d.ThoiGian, d.SoNguoi, d.GhiChu, d.TrangThai
            FROM DatBan d JOIN Ban b ON b.MaBan = d.MaBan WHERE d.MaDatBan = @ma",
            P("@ma", SqlDbType.Int, maDatBan));
        return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
    }

    /// <summary>Cùng bàn đã có lượt "Đã đặt" cách nhau dưới <paramref name="phut"/> phút.</summary>
    public bool TrungLich(string maBan, DateTime thoiGian, int boQuaMa, int phut) =>
        Convert.ToInt32(ExecuteScalar(@"
            SELECT COUNT(*) FROM DatBan
            WHERE MaBan = @ban AND TrangThai = N'Đã đặt' AND MaDatBan <> @bo
              AND ABS(DATEDIFF(MINUTE, ThoiGian, @tg)) < @phut",
            P("@ban", SqlDbType.VarChar, maBan, 10),
            P("@tg", SqlDbType.DateTime, thoiGian),
            P("@bo", SqlDbType.Int, boQuaMa),
            P("@phut", SqlDbType.Int, phut))) > 0;

    public int Them(DatBanDTO d) => ChayTrongTransaction((conn, tran) =>
    {
        using var cmd = CreateCommand(conn, @"
            INSERT INTO DatBan (MaBan, TenKhach, SoDienThoai, ThoiGian, SoNguoi, GhiChu)
            VALUES (@ban, @ten, @sdt, @tg, @sn, @gc);
            SELECT CAST(SCOPE_IDENTITY() AS INT);", tran, Params(d));
        int ma = (int)cmd.ExecuteScalar()!;
        BanDAL.TinhLaiTrangThai(conn, tran, d.MaBan, giuDangDung: true);
        return ma;
    });

    public void Sua(DatBanDTO d) => ChayTrongTransaction((conn, tran) =>
    {
        string banCu;
        using (var cmd = CreateCommand(conn, "SELECT MaBan FROM DatBan WHERE MaDatBan = @ma", tran,
                   P("@ma", SqlDbType.Int, d.MaDatBan)))
            banCu = cmd.ExecuteScalar() as string ?? throw new InvalidOperationException("Không tìm thấy lượt đặt.");

        using (var cmd = CreateCommand(conn, @"
            UPDATE DatBan SET MaBan = @ban, TenKhach = @ten, SoDienThoai = @sdt, ThoiGian = @tg,
                              SoNguoi = @sn, GhiChu = @gc
            WHERE MaDatBan = @ma AND TrangThai = N'Đã đặt'", tran,
            Params(d).Append(P("@ma", SqlDbType.Int, d.MaDatBan)).ToArray()))
            if (cmd.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Chỉ sửa được lượt đặt đang ở trạng thái \"Đã đặt\".");

        BanDAL.TinhLaiTrangThai(conn, tran, banCu, giuDangDung: true);
        if (banCu != d.MaBan) BanDAL.TinhLaiTrangThai(conn, tran, d.MaBan, giuDangDung: true);
        return 0;
    });

    public void Huy(int maDatBan) => DoiTrangThai(maDatBan, DatBanDTO.DaHuy, nhanBan: false);

    public void NhanBan(int maDatBan) => DoiTrangThai(maDatBan, DatBanDTO.DaNhan, nhanBan: true);

    private void DoiTrangThai(int maDatBan, string trangThai, bool nhanBan) => ChayTrongTransaction((conn, tran) =>
    {
        string? maBan;
        using (var cmd = CreateCommand(conn, @"
            UPDATE DatBan SET TrangThai = @tt
            OUTPUT inserted.MaBan
            WHERE MaDatBan = @ma AND TrangThai = N'Đã đặt'", tran,
            P("@tt", SqlDbType.NVarChar, trangThai, 20),
            P("@ma", SqlDbType.Int, maDatBan)))
            maBan = cmd.ExecuteScalar() as string;

        if (maBan == null) throw new InvalidOperationException("Lượt đặt không còn ở trạng thái \"Đã đặt\".");

        if (nhanBan) BanDAL.DatTrangThai(conn, tran, maBan, BanDTO.DangDung);
        else BanDAL.TinhLaiTrangThai(conn, tran, maBan, giuDangDung: true);
        return 0;
    });

    private static SqlParameter[] Params(DatBanDTO d) => new[]
    {
        P("@ban", SqlDbType.VarChar, d.MaBan, 10),
        P("@ten", SqlDbType.NVarChar, d.TenKhach, 100),
        P("@sdt", SqlDbType.VarChar, d.SoDienThoai, 10),
        P("@tg", SqlDbType.DateTime, d.ThoiGian),
        P("@sn", SqlDbType.Int, d.SoNguoi),
        P("@gc", SqlDbType.NVarChar, d.GhiChu, 200)
    };

    private static DatBanDTO Map(DataRow r) => new()
    {
        MaDatBan = (int)r["MaDatBan"],
        MaBan = (string)r["MaBan"],
        KhuVuc = (string)r["KhuVuc"],
        TenKhach = (string)r["TenKhach"],
        SoDienThoai = (string)r["SoDienThoai"],
        ThoiGian = (DateTime)r["ThoiGian"],
        SoNguoi = (int)r["SoNguoi"],
        GhiChu = r["GhiChu"] as string,
        TrangThai = (string)r["TrangThai"]
    };
}
