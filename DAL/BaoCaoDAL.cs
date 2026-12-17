using System.Data;
using DawnWinery.DTO;
using static DawnWinery.DAL.DataProvider;

namespace DawnWinery.DAL;

/// <summary>
/// Truy vấn báo cáo. Chỉ tính hóa đơn "Đã thanh toán".
/// Khoảng thời gian là [tu, denKhongBao): bao gồm tu, KHÔNG bao gồm denKhongBao
/// (truyền vào ngày kết thúc + 1 ngày để lấy trọn ngày cuối).
/// </summary>
public class BaoCaoDAL
{
    private const string DaThanhToan = "N'Đã thanh toán'";

    public List<HoaDonBaoCaoDTO> LayHoaDon(DateTime tu, DateTime denKhongBao)
    {
        var dt = ExecuteQuery($@"
            SELECT h.MaHD, h.NgayLap, h.MaBan, n.HoTen, h.PhuongThucTT, h.TongTien,
                   ISNULL((SELECT SUM(c.SoLuong) FROM ChiTietHoaDon c WHERE c.MaHD = h.MaHD), 0) AS SoMon
            FROM HoaDon h JOIN NhanVien n ON n.MaNV = h.MaNV
            WHERE h.TrangThai = {DaThanhToan} AND h.NgayLap >= @tu AND h.NgayLap < @den
            ORDER BY h.NgayLap DESC",
            P("@tu", SqlDbType.DateTime, tu),
            P("@den", SqlDbType.DateTime, denKhongBao));

        return dt.AsEnumerable().Select(r => new HoaDonBaoCaoDTO
        {
            MaHD = (int)r["MaHD"],
            NgayLap = (DateTime)r["NgayLap"],
            MaBan = (string)r["MaBan"],
            TenNV = (string)r["HoTen"],
            SoMon = Convert.ToInt32(r["SoMon"]),
            PhuongThucTT = r["PhuongThucTT"] as string,
            TongTien = (decimal)r["TongTien"]
        }).ToList();
    }

    public List<DoanhThuNgayDTO> DoanhThuTheoNgay(DateTime tu, DateTime denKhongBao)
    {
        var dt = ExecuteQuery($@"
            SELECT CAST(NgayLap AS DATE) AS Ngay, COUNT(*) AS SoDon, SUM(TongTien) AS DoanhThu
            FROM HoaDon
            WHERE TrangThai = {DaThanhToan} AND NgayLap >= @tu AND NgayLap < @den
            GROUP BY CAST(NgayLap AS DATE)
            ORDER BY Ngay DESC",
            P("@tu", SqlDbType.DateTime, tu),
            P("@den", SqlDbType.DateTime, denKhongBao));

        return dt.AsEnumerable().Select(r => new DoanhThuNgayDTO
        {
            Ngay = (DateTime)r["Ngay"],
            SoDon = Convert.ToInt32(r["SoDon"]),
            DoanhThu = (decimal)r["DoanhThu"]
        }).ToList();
    }

    public List<MonBanChayDTO> MonBanChay(DateTime tu, DateTime denKhongBao, int top)
    {
        var dt = ExecuteQuery($@"
            SELECT TOP (@top) s.MaSP, s.TenSP, l.TenLoai,
                   SUM(c.SoLuong) AS SoLuong,
                   SUM(c.SoLuong * c.DonGia * (100 - h.GiamGia) / 100) AS DoanhSo   -- đã trừ giảm giá hóa đơn
            FROM ChiTietHoaDon c
            JOIN HoaDon h ON h.MaHD = c.MaHD
            JOIN SanPham s ON s.MaSP = c.MaSP
            JOIN LoaiSanPham l ON l.MaLoai = s.MaLoai
            WHERE h.TrangThai = {DaThanhToan} AND h.NgayLap >= @tu AND h.NgayLap < @den
            GROUP BY s.MaSP, s.TenSP, l.TenLoai
            ORDER BY SUM(c.SoLuong) DESC, SUM(c.SoLuong * c.DonGia * (100 - h.GiamGia) / 100) DESC",
            P("@top", SqlDbType.Int, top),
            P("@tu", SqlDbType.DateTime, tu),
            P("@den", SqlDbType.DateTime, denKhongBao));

        return dt.AsEnumerable().Select(r => new MonBanChayDTO
        {
            MaSP = (string)r["MaSP"],
            TenSP = (string)r["TenSP"],
            TenLoai = (string)r["TenLoai"],
            SoLuong = Convert.ToInt32(r["SoLuong"]),
            DoanhSo = Convert.ToDecimal(r["DoanhSo"])
        }).ToList();
    }

    /// <summary>Tổng số đơn và tổng doanh thu trong khoảng thời gian.</summary>
    public (int SoDon, decimal TongTien) TongHop(DateTime tu, DateTime denKhongBao)
    {
        var dt = ExecuteQuery($@"
            SELECT COUNT(*) AS SoDon, ISNULL(SUM(TongTien), 0) AS Tong
            FROM HoaDon
            WHERE TrangThai = {DaThanhToan} AND NgayLap >= @tu AND NgayLap < @den",
            P("@tu", SqlDbType.DateTime, tu),
            P("@den", SqlDbType.DateTime, denKhongBao));

        var r = dt.Rows[0];
        return (Convert.ToInt32(r["SoDon"]), Convert.ToDecimal(r["Tong"]));
    }
    /// <summary>Số đơn đang chờ thanh toán (mọi bàn).</summary>
    public int DemDonCho() => Convert.ToInt32(ExecuteScalar(
        "SELECT COUNT(*) FROM HoaDon WHERE TrangThai = N'Chờ thanh toán'"));
}