namespace DawnWinery.DTO;

/// <summary>Một dòng trong báo cáo "Danh sách hóa đơn".</summary>
public class HoaDonBaoCaoDTO
{
    public int MaHD { get; set; }
    public string MaDon => "HD" + MaHD.ToString("D4");
    public DateTime NgayLap { get; set; }
    public string MaBan { get; set; } = "";
    public string TenNV { get; set; } = "";
    public int SoMon { get; set; }
    public string? PhuongThucTT { get; set; }
    public decimal TongTien { get; set; }
}

/// <summary>Một dòng trong báo cáo "Doanh thu theo ngày".</summary>
public class DoanhThuNgayDTO
{
    public DateTime Ngay { get; set; }
    public int SoDon { get; set; }
    public decimal DoanhThu { get; set; }
    public decimal TrungBinh => SoDon > 0 ? Math.Round(DoanhThu / SoDon, 0) : 0;
}

/// <summary>Một dòng trong báo cáo "Món bán chạy".</summary>
public class MonBanChayDTO
{
    public string MaSP { get; set; } = "";
    public string TenSP { get; set; } = "";
    public string TenLoai { get; set; } = "";
    public int SoLuong { get; set; }
    /// <summary>Doanh số = số lượng × đơn giá (chưa trừ giảm giá hóa đơn).</summary>
    public decimal DoanhSo { get; set; }
}

/// <summary>Số liệu cho 4 thẻ thống kê phía trên form báo cáo.</summary>
public class TongHopBaoCaoDTO
{
    public decimal TongDoanhThu { get; set; }
    public int SoDon { get; set; }
    public decimal TrungBinh => SoDon > 0 ? Math.Round(TongDoanhThu / SoDon, 0) : 0;
    public string MonBanChay { get; set; } = "-";
}