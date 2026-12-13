using DawnWinery.DAL;
using DawnWinery.DTO;

namespace DawnWinery.BUS;

public class HoaDonBUS
{
    public static readonly string[] DsPhuongThuc = { "Tiền mặt", "Chuyển khoản", "Thẻ" };

    private readonly HoaDonDAL dal = new();
    private readonly SanPhamDAL spDal = new();

    public HoaDonDTO? LayDonCho(string maBan) => dal.LayDonCho(maBan);

    public static decimal TinhTamTinh(IEnumerable<ChiTietHoaDonDTO> gioHang) => gioHang.Sum(c => c.ThanhTien);

    /// <summary>Tổng thanh toán sau giảm giá, làm tròn tới đồng.</summary>
    public static decimal TinhTongTien(decimal tamTinh, decimal giamGiaPhanTram) =>
        Math.Round(tamTinh * (100 - giamGiaPhanTram) / 100m, 0, MidpointRounding.AwayFromZero);

    /// <summary>Kiểm tra mềm trước khi thêm món: số lượng trong giỏ không vượt tồn kho hiện tại.</summary>
    public void KiemTraTonKho(string maSP, int soLuongTrongGio)
    {
        var sp = spDal.LayTheoMa(maSP) ?? throw new ArgumentException("Sản phẩm không còn tồn tại.");
        if (sp.NgungBan) throw new ArgumentException($"\"{sp.TenSP}\" đã ngừng bán.");
        if (soLuongTrongGio > sp.SoLuongTon)
            throw new ArgumentException($"\"{sp.TenSP}\" chỉ còn {sp.SoLuongTon} trong kho.");
    }

    public int LuuDon(string maBan, string maNV, IList<ChiTietHoaDonDTO> gioHang, decimal giamGia)
    {
        var hd = TaoHoaDon(maBan, maNV, gioHang, giamGia, null);
        return dal.LuuDonCho(hd);
    }

    /// <summary>
    /// Thanh toán. Tồn kho được kiểm tra lại NGAY TRONG Transaction (nguồn sự thật là CSDL);
    /// không đủ hàng → TransactionRollbackException, không có gì bị ghi.
    /// </summary>
    public int ThanhToan(string maBan, string maNV, IList<ChiTietHoaDonDTO> gioHang, decimal giamGia, string phuongThuc)
    {
        if (!DsPhuongThuc.Contains(phuongThuc)) throw new ArgumentException("Vui lòng chọn phương thức thanh toán.");
        var hd = TaoHoaDon(maBan, maNV, gioHang, giamGia, phuongThuc);
        return dal.ThanhToan(hd);
    }

    public void HuyDon(string maBan)
    {
        if (string.IsNullOrEmpty(maBan)) throw new ArgumentException("Vui lòng chọn bàn.");
        dal.HuyDonCho(maBan);
    }

    private static HoaDonDTO TaoHoaDon(string maBan, string maNV, IList<ChiTietHoaDonDTO> gioHang,
        decimal giamGia, string? phuongThuc)
    {
        if (string.IsNullOrEmpty(maBan)) throw new ArgumentException("Vui lòng chọn bàn.");
        if (string.IsNullOrEmpty(maNV)) throw new ArgumentException("Chưa đăng nhập.");
        if (gioHang.Count == 0) throw new ArgumentException("Đơn hàng chưa có món nào.");
        if (gioHang.Any(c => c.SoLuong <= 0)) throw new ArgumentException("Số lượng mỗi món phải lớn hơn 0.");
        if (giamGia < 0 || giamGia > 100) throw new ArgumentException("Giảm giá phải từ 0 đến 100%.");

        decimal tamTinh = TinhTamTinh(gioHang);
        return new HoaDonDTO
        {
            MaBan = maBan,
            MaNV = maNV,
            TamTinh = tamTinh,
            GiamGia = giamGia,
            TongTien = TinhTongTien(tamTinh, giamGia),
            PhuongThucTT = phuongThuc,
            ChiTiet = gioHang.ToList()
        };
    }
}
