using DawnWinery.DAL;
using DawnWinery.DTO;

namespace DawnWinery.BUS;

/// <summary>Nghiệp vụ báo cáo: kiểm tra khoảng ngày rồi gọi DAL.</summary>
public class BaoCaoBUS
{
    public const int LoaiHoaDon = 0, LoaiDoanhThuNgay = 1, LoaiMonBanChay = 2, LoaiSapHet = 3;

    public static readonly string[] DsLoai =
    {
        "Danh sách hóa đơn", "Doanh thu theo ngày", "Món bán chạy", "Sản phẩm sắp hết"
    };

    private readonly BaoCaoDAL dal = new();
    private readonly SanPhamDAL spDal = new();

    private static (DateTime Tu, DateTime Den) Khoang(DateTime tu, DateTime den)
    {
        if (tu.Date > den.Date)
            throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
        return (tu.Date, den.Date.AddDays(1));   // lấy trọn ngày cuối
    }

    public List<HoaDonBaoCaoDTO> LayHoaDon(DateTime tu, DateTime den)
    {
        var k = Khoang(tu, den);
        return dal.LayHoaDon(k.Tu, k.Den);
    }

    public List<DoanhThuNgayDTO> DoanhThuTheoNgay(DateTime tu, DateTime den)
    {
        var k = Khoang(tu, den);
        return dal.DoanhThuTheoNgay(k.Tu, k.Den);
    }

    public List<MonBanChayDTO> MonBanChay(DateTime tu, DateTime den, int top = 20)
    {
        var k = Khoang(tu, den);
        return dal.MonBanChay(k.Tu, k.Den, top);
    }

    /// <summary>Sản phẩm sắp hết hoặc hết hàng (không phụ thuộc khoảng ngày), ít nhất lên trước.</summary>
    public List<SanPhamDTO> SanPhamSapHet() =>
        spDal.TimKiem("", null, null, false)
             .Where(s => s.SapHet)
             .OrderBy(s => s.SoLuongTon).ThenBy(s => s.MaSP)
             .ToList();

    /// <summary>Số liệu cho 4 thẻ phía trên.</summary>
    public TongHopBaoCaoDTO TongHop(DateTime tu, DateTime den)
    {
        var k = Khoang(tu, den);
        var (soDon, tong) = dal.TongHop(k.Tu, k.Den);
        var top = dal.MonBanChay(k.Tu, k.Den, 1).FirstOrDefault();
        return new TongHopBaoCaoDTO
        {
            SoDon = soDon,
            TongDoanhThu = tong,
            MonBanChay = top == null ? "-" : $"{top.TenSP} ({top.SoLuong})"
        };
    }

    public int SoDonCho() => dal.DemDonCho();
}