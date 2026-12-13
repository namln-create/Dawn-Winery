namespace DawnWinery.DTO;

public class HoaDonDTO
{
    public const string ChoThanhToan = "Chờ thanh toán";
    public const string DaThanhToan = "Đã thanh toán";

    public int MaHD { get; set; }
    public string MaBan { get; set; } = "";
    public string MaNV { get; set; } = "";
    public DateTime NgayLap { get; set; }
    public decimal TamTinh { get; set; }
    /// <summary>Phần trăm giảm giá, 0–100.</summary>
    public decimal GiamGia { get; set; }
    public decimal TongTien { get; set; }
    public string? PhuongThucTT { get; set; }
    public string TrangThai { get; set; } = ChoThanhToan;
    public List<ChiTietHoaDonDTO> ChiTiet { get; set; } = new();
}
